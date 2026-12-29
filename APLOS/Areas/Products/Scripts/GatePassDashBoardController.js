'use strict';
// =====================================================================================
//  Gate Pass Dashboard
//  upanelApp.js এ যোগ করো:  upanelApp.controller("GatePassDashboardController", GatePassDashboardController);
//  $scope.path : যে MVC কন্ট্রোলারে C# region বসাবে, তার পাথ দাও।
//  চার্ট SVG দিয়ে আঁকা, আলাদা কোনো চার্ট লাইব্রেরি লাগে না।
// =====================================================================================
GatePassDashboardController.$inject = ["$scope", "$rootScope", "$http", "commonMessage", "$interval", "$timeout", "$window"];
function GatePassDashboardController($scope, $rootScope, $http, commonMessage, $interval, $timeout, $window) {
    $rootScope.title = "GatePass Dashboard";
    $scope.path = 'Products/GatePassRegister/';      // <-- তোমার আসল পাথ বসাও (Grievance-এর কন্ট্রোলারে দিলে সেটার পাথ)

    var MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    var COLORS = ["#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17", "#6a4ce2", "#ec4647"];
    var LIST_LIMIT = 300;      // লিস্টে প্রথমে এতগুলি রো, "Show all" দিলে সব
    var passesAll = [], colorOf = {}, request = 0, version = null, loaded = null, lastCheck = 0, listAll = false;

    function filter(title, field) {
        return { title: title, field: field, options: [], checked: {}, count: 0, text: "All" };
    }

    $scope.gp = {
        FromDate: null, ToDate: null, loading: false, loaded: "",
        period: "month",
        periods: [{ value: "", text: "Custom Date" }, { value: "today", text: "Today" }, { value: "yesterday", text: "Yesterday" },
        { value: "week", text: "This Week" }, { value: "month", text: "This Month" }, { value: "year", text: "This Year" }],
        auto: 0, updated: "", failed: false,      // Auto Refresh (মিনিট), 0 = বন্ধ
        autoList: [{ value: 0, text: "Off" }, { value: 1, text: "1 min" }, { value: 2, text: "2 min" }, { value: 5, text: "5 min" }],
        tab: 1,
        tabs: [{ id: 1, name: "Quick Summary" }, { id: 2, name: "ResponsiblePerson Wise Summary" }, { id: 3, name: "Gate Pass List" }],
        level: "Day", levels: ["Year", "Month", "Day"],
        filters: [filter("AddedBy", "AddedBy"), filter("Employee Designation", "EmployeeDesignation"), filter("Gatepass Status", "GatepassStatus")],
        open: null, sel: null, tip: null,
        cards: { Total: 0, Avg: null, Planned: 0, Actual: 0 }, pie: [], trend: { points: [] }, employee: { keys: [], rows: [], total: 0 }, hours: [],
        listMode: "list", list: [], listTotal: 0
    };
    var gp = $scope.gp;

    // ---------- ছোট হেল্পার ----------
    function text(v) { return v === null || v === undefined ? "" : String(v).trim(); }
    function name(v) { return text(v) || "(Blank)"; }
    function compare(a, b) { a = a.toLowerCase(); b = b.toLowerCase(); return a < b ? -1 : a > b ? 1 : 0; }
    function has(v) { return v !== null && v !== undefined && v !== ""; }
    function groupBy(rows, key) {
        var map = {}, list = [];
        rows.forEach(function (r) {
            var k = key(r);
            if (!map["$" + k]) { map["$" + k] = { key: k, rows: [] }; list.push(map["$" + k]); }
            map["$" + k].rows.push(r);
        });
        return list;
    }
    function byField(field) { return function (r) { return name(r[field]); }; }
    // বড় থেকে ছোট; সমান হলে নাম অনুযায়ী
    function byCount(a, b) { return b.rows.length - a.rows.length || compare(a.key, b.key); }
    function sum(rows, field) {
        return rows.reduce(function (t, r) { return t + (has(r[field]) ? Number(r[field]) : 0); }, 0);
    }
    function fixed(v) { return v.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ","); }

    // সার্ভার লিস্ট, JSON টেক্সট বা { Data: [...] } যেভাবেই পাঠাক, এখানে লিস্ট বানানো হয়; না পারলে null
    function toList(v) {
        if (v === null || v === undefined || v === "") return [];
        if (typeof v === "string") { try { v = JSON.parse(v); } catch (e) { return null; } }
        if (angular.isArray(v)) return v;
        var key = Object.keys(v || {}).filter(function (k) { return angular.isArray(v[k]); })[0];
        return key ? v[key] : null;
    }

    // ---------- Period : তারিখ বসিয়ে দেয় (সপ্তাহ সোমবার থেকে, Power BI-এর মতো) ----------
    function format(d) { return ("0" + d.getDate()).slice(-2) + "-" + MONTHS[d.getMonth()] + "-" + d.getFullYear(); }
    function range(period) {
        var now = new Date(), y = now.getFullYear(), m = now.getMonth(), d = now.getDate(), from = new Date(y, m, d), to = from;
        if (period === "yesterday") from = to = new Date(y, m, d - 1);
        else if (period === "week") from = new Date(y, m, d - (now.getDay() + 6) % 7);
        else if (period === "month") from = new Date(y, m, 1);
        else if (period === "year") from = new Date(y, 0, 1);
        return { from: format(from), to: format(to) };
    }
    $scope.gpSetPeriod = function () {
        if (!gp.period) return;
        var r = range(gp.period);
        gp.FromDate = r.from;
        gp.ToDate = r.to;
        load(r.from, r.to, false);
    };

    // ---------- Load ----------
    $scope.GetGatePassDashboard = function () {
        if (!gp.FromDate || !gp.ToDate) { ShowResult("From Date and To Date are required.", "failure"); return; }
        var r = range(gp.period);
        if (r.from !== gp.FromDate || r.to !== gp.ToDate) gp.period = "";      // হাতে তারিখ বদলালে Custom Date
        load(gp.FromDate, gp.ToDate, false);
    };

    // auto = true : টাইমার থেকে। শেষ Load করা তারিখই যায়, ডাটা না বদলালে সার্ভার পুরো ডাটা পাঠায় না।
    function load(from, to, auto) {
        var no = ++request, period = auto ? loaded.period : gp.period;
        var same = !!loaded && loaded.from === from && loaded.to === to;
        lastCheck = Date.now();
        if (!auto) gp.loading = true;
        $http({
            method: "GET", url: $scope.path + "GetGatePassDashboard",
            params: { fromDate: from, toDate: to, version: auto && same ? version : null }
        }).then(function (response) {
            if (no !== request) return;
            var d = response.data || {};
            if (d.Error !== false) { fail(auto, d.Message || "Dashboard data could not be loaded."); return; }
            if (d.Changed !== false) {
                var list = toList(d.GatePasses);
                if (!list) { fail(auto, "Dashboard data format is not valid."); return; }
                passesAll = list;
                version = d.Version;
                if (!auto) { gp.sel = null; colorOf = {}; listAll = false; }
                prepare(auto);
                $scope.gpRefresh();
            }
            // রাত ১২টার পরে "Today" নিজে থেকেই নতুন দিনে যায়, তখন তারিখের ঘরও বদলায়
            if (auto && !same && gp.FromDate === loaded.from && gp.ToDate === loaded.to) { gp.FromDate = from; gp.ToDate = to; }
            loaded = { from: from, to: to, period: period };
            gp.loaded = from + " to " + to;
            gp.loading = false;
            gp.failed = false;
            gp.updated = new Date().toTimeString().substr(0, 8);
        }, function () {
            if (no === request) fail(auto, commonMessage.NetworkError);
        });
    }
    // টাইমারে ভুল হলে বারবার মেসেজ না দেখিয়ে কোনায় "Refresh failed" দেখায়, আগের ডাটা থাকে
    function fail(auto, message) {
        gp.loading = false;
        if (auto) gp.failed = true;
        else ShowResult(message, "failure");
    }

    // ফিল্টারের অপশন ও রং। Auto Refresh-এ বাছাই করা ফিল্টার ও আগের রং ঠিক থাকে।
    function prepare(auto) {
        gp.filters.forEach(function (f) {
            f.options = groupBy(passesAll, byField(f.field)).map(function (g) { return g.key; });
            Object.keys(f.checked).forEach(function (k) {
                if (f.options.indexOf(k) >= 0) return;
                if (auto && f.checked[k]) f.options.push(k); else delete f.checked[k];
            });
            f.options.sort(compare);
        });
        var used = Object.keys(colorOf).length;
        groupBy(passesAll, byField("Reason")).sort(byCount).forEach(function (g) {
            if (!colorOf[g.key]) colorOf[g.key] = COLORS[used++] || "#8a8a8a";
        });
    }

    // ---------- Auto Refresh ----------
    // ব্রাউজারের অন্য ট্যাবে থাকলে থেমে থাকে, ফিরে এলে সময় পেরিয়ে থাকলে সাথে সাথে আনে
    function reload() {
        var r = loaded.period ? range(loaded.period) : loaded;
        load(r.from, r.to, true);
    }
    function tick() {
        if (!gp.auto || !loaded || gp.loading || document.hidden || Date.now() - lastCheck < gp.auto * 60000) return;
        reload();
    }
    $scope.gpSetAuto = function () {
        try { localStorage.setItem("gatePassAutoRefresh", gp.auto); } catch (e) { }
        gp.failed = false;
        if (gp.auto && loaded && !gp.loading) reload();
    };
    try { gp.auto = Number(localStorage.getItem("gatePassAutoRefresh")) || 0; } catch (e) { }
    if (!gp.autoList.some(function (o) { return o.value === gp.auto; })) gp.auto = 0;
    var timer = $interval(tick, 5000, 0, false);
    document.addEventListener("visibilitychange", tick);
    $scope.$on("$destroy", function () {
        $interval.cancel(timer);
        document.removeEventListener("visibilitychange", tick);
        request++;
    });

    // ---------- Excel : overall = সব শিট, না হলে শুধু ঐ রিপোর্ট। স্ক্রিনের তারিখ, ফিল্টার ও বাছাই অনুযায়ী ----------
    $scope.gpExcel = function (report) {
        var filters = {};
        gp.filters.forEach(function (f) {
            var on = f.options.filter(function (o) { return f.checked[o]; });
            if (on.length && on.length < f.options.length) filters[f.field] = on;
        });
        // যে চার্টে ক্লিক করা হয়েছে সেটা স্ক্রিনে পুরোটাই থাকে, তাই তার নিজের রিপোর্টেও পুরোটা যায়
        if (gp.sel && gp.sel.source !== report) gp.sel.match.forEach(function (m) {
            filters[m.field.indexOf("Date:") === 0 ? "GatepassDate" : m.field] = [m.value];
        });
        $window.open($scope.path + "GatePassExcelReport?report=" + report + "&fromDate=" + encodeURIComponent(loaded.from)
            + "&toDate=" + encodeURIComponent(loaded.to) + "&filters=" + encodeURIComponent(JSON.stringify(filters)), "_blank");
    };

    // ---------- PDF : overall = কার্ড + প্রথম দুই ট্যাব, না হলে শুধু ঐ বক্স। আলাদা ফ্রেমে প্রিন্ট, তাই সাইটের মেনু আসে না ----------
    $scope.gpPrint = function (id) {
        if (id === "gpList") $scope.gpListAll();
        $timeout(function () { print(id); });      // লিস্টের সব রো আঁকা শেষ হওয়ার পরে
    };
    function print(id) {
        var old = document.getElementById("gpPrintFrame");
        if (old) old.parentNode.removeChild(old);
        var css = [].map.call(document.querySelectorAll('link[rel="stylesheet"]'), function (l) {
            return '<link rel="stylesheet" href="' + l.href + '">';
        }).join("");
        var body = document.querySelector(id === "overall" ? ".gp .gp-main" : "#" + id).cloneNode(true);
        [].forEach.call(body.querySelectorAll(".ng-hide"), function (n) { n.classList.remove("ng-hide"); });
        var pane = body.querySelector(".gp-listpane");
        if (pane) pane.parentNode.removeChild(pane);
        var note = document.createElement("p");
        note.textContent = [id === "overall" ? "" : gp.loaded].concat(gp.filters.filter(function (f) { return f.count; })
            .map(function (f) { return f.title + ": " + f.text; }), id !== "overall" && gp.sel ? "Selected: " + gp.sel.label : "")
            .filter(function (t) { return t; }).join(" | ");
        var frame = document.createElement("iframe");
        frame.id = "gpPrintFrame";
        frame.style.cssText = "position:fixed;left:-3000px;top:0;width:1500px;height:900px;border:0;";
        document.body.appendChild(frame);
        var doc = frame.contentWindow.document, done = false;
        doc.open();
        frame.contentWindow.onload = function () {      // open() এর পরে দিতে হয়, আগে দিলে মুছে যায়
            if (done) return;
            done = true;
            frame.contentWindow.focus();
            frame.contentWindow.print();
        };
        doc.write('<!DOCTYPE html><html><head><meta charset="utf-8"><title>GatePass Dashboard</title>' + css
            + "<style>" + document.getElementById("gpStyle").textContent + '</style></head><body class="gp gp-print">'
            + '<div class="gp-title">GatePass Dashboard</div>' + note.outerHTML + body.outerHTML + "</body></html>");
        doc.close();
    }

    // ---------- ফিল্টার ----------
    function passes(r) {
        return gp.filters.every(function (f) { return !f.count || f.checked[name(r[f.field])]; });
    }
    function selected(r) {
        return gp.sel.match.every(function (m) { return keyOf(r, m.field) === m.value; });
    }
    function keyOf(r, field) {
        return field.indexOf("Date:") === 0 ? dateKey(r, field.substr(5)) : name(r[field]);
    }
    function isDim(source, match) {
        return !!gp.sel && gp.sel.source === source && !angular.equals(gp.sel.match, match);
    }

    $scope.gpOpen = function (f) { gp.open = gp.open === f ? null : f; };
    $scope.gpAll = function (f) { f.checked = {}; $scope.gpRefresh(); };
    $scope.gpClear = function () {
        gp.filters.forEach(function (f) { f.checked = {}; });
        gp.sel = null;
        $scope.gpRefresh();
    };
    // চার্টে করা বাছাই অন্য ট্যাবেও থাকে, যেমন একটা Reason বেছে তার লিস্ট দেখা যায়
    $scope.gpSetTab = function (id) { gp.tab = id; gp.tip = null; listAll = false; $scope.gpRefresh(); };
    $scope.gpSetLevel = function (l) {
        gp.level = l;
        if (gp.sel && gp.sel.source === "date") gp.sel = null;
        $scope.gpRefresh();
    };
    $scope.gpSetList = function (mode) { gp.listMode = mode; listAll = false; $scope.gpRefresh(); };
    $scope.gpListAll = function () { listAll = true; $scope.gpRefresh(); };
    // চার্ট বা টেবিলে ক্লিক : বাকি সব ভিজ্যুয়াল ফিল্টার হয়, আবার ক্লিক করলে উঠে যায়
    $scope.gpSelect = function (source, item, $event) {
        if ($event) $event.stopPropagation();
        gp.open = null;
        var same = gp.sel && gp.sel.source === source && angular.equals(gp.sel.match, item.match);
        gp.sel = same ? null : { source: source, match: item.match, label: item.label };
        $scope.gpRefresh();
    };
    $scope.gpUnselect = function () { gp.sel = null; $scope.gpRefresh(); };
    $scope.gpTip = function ($event, label) {
        gp.tip = $event ? { x: $event.clientX + 12, y: $event.clientY + 12, text: label } : null;
    };

    // ---------- সব ভিজ্যুয়ালের হিসাব ----------
    $scope.gpRefresh = function () {
        gp.filters.forEach(function (f) {
            var on = f.options.filter(function (o) { return f.checked[o]; });
            f.count = on.length;
            f.text = on.length ? on.join(", ") : "All";
        });
        var base = passesAll.filter(passes);
        function rowsFor(source) { return gp.sel && gp.sel.source !== source ? base.filter(selected) : base; }

        buildCards(rowsFor(null));
        buildPie(rowsFor("reason"));
        buildTrend(rowsFor("date"));
        buildEmployee(rowsFor("employee"));
        buildHours(rowsFor("hours"));
        buildList(rowsFor(null));
    };

    function buildCards(rows) {
        var done = rows.filter(function (r) { return has(r.OutsideMinutes); });
        gp.cards = {
            Total: rows.length, Avg: done.length ? sum(done, "OutsideMinutes") / done.length : null,
            Planned: sum(rows, "PlannedMinutes") / 60, Actual: sum(rows, "OutsideMinutes") / 60
        };
    }

    function buildPie(rows) {
        var at = 0;
        gp.pie = groupBy(rows, byField("Reason")).sort(byCount).map(function (g) {
            var n = g.rows.length, match = [{ field: "Reason", value: g.key }];
            var a = at / rows.length * 2 * Math.PI, b = (at += n) / rows.length * 2 * Math.PI, mid = (a + b) / 2;
            return {
                n: n, label: g.key, color: colorOf[g.key], match: match, dim: isDim("reason", match),
                pct: Math.round(n * 1000 / rows.length) / 10, path: arc(a, b, 88),
                tx: 130 + 101 * Math.sin(mid), ty: 114 - 101 * Math.cos(mid), show: n / rows.length >= 0.02
            };
        });
    }
    function arc(a, b, r) {
        function at(angle) { return (130 + r * Math.sin(angle)).toFixed(2) + " " + (110 - r * Math.cos(angle)).toFixed(2); }
        var c = " A" + r + " " + r + " 0 ";
        if (b - a > 2 * Math.PI - 0.0001) return "M" + at(0) + c + "1 1 " + at(Math.PI) + c + "1 1 " + at(0) + "Z";
        return "M" + at(a) + c + (b - a > Math.PI ? 1 : 0) + " 1 " + at(b) + " L130 110Z";
    }

    // GatepassDate = "2026-12-15 10:20:30"
    function dateKey(r, level) {
        return text(r.GatepassDate).substr(0, level === "Year" ? 4 : level === "Month" ? 7 : 10);
    }
    function dateLabel(key) {
        var p = key.split("-"), month = p[1] && MONTHS[p[1] - 1];
        return p.length === 1 ? p[0] : (p[2] ? p[2] + "-" : "") + month + "-" + p[0];
    }
    function dateGroups(rows, level) {
        return groupBy(rows, function (r) { return dateKey(r, level); }).sort(function (a, b) { return compare(a.key, b.key); });
    }
    function buildTrend(rows) {
        var level = gp.level, list = dateGroups(rows, level);
        var max = list.reduce(function (m, g) { return Math.max(m, g.rows.length); }, 0);
        var unit = Math.pow(10, Math.floor(Math.log(Math.max(max, 1)) / Math.LN10)), gap = unit;
        [0.25, 0.5, 1, 2].some(function (k) {
            gap = Math.max(1, Math.ceil(unit * k));
            return max / gap <= 5;
        });
        var top = Math.max(gap, Math.ceil(max / gap) * gap), step = list.length ? 590 / list.length : 590;
        function y(v) { return 250 - v / top * 215; }
        var ticks = [];
        for (var v = 0; v <= top; v += gap) ticks.push({ v: v, y: y(v) });
        // জায়গা কম হলে কিছু লেখা বাদ যায়; মাউস নিলে সব মান দেখা যায়
        var everyLabel = Math.ceil((level === "Day" ? 48 : 64) / step), everyValue = Math.ceil(20 / step);
        var points = list.map(function (g, i) {
            var n = g.rows.length, match = [{ field: "Date:" + level, value: g.key }], label = dateLabel(g.key);
            return {
                n: n, x: 40 + step * (i + 0.5), y: y(n), label: label, short: level === "Day" ? label.substr(0, 6) : label,
                showLabel: i % everyLabel === 0, showValue: i % everyValue === 0 || n === max,
                match: match, dim: isDim("date", match)
            };
        });
        gp.trend = {
            points: points, ticks: ticks, step: step,
            path: points.map(function (p, i) { return (i ? "L" : "M") + p.x.toFixed(1) + " " + p.y.toFixed(1); }).join(" ")
        };
    }

    // AddedBy > কর্মী, কলামে তারিখ। তারিখ ৩১টার বেশি হলে কলাম মাস অনুযায়ী।
    // একই নামের আলাদা কর্মী যেন এক না হয়, তাই EmployeeId দিয়ে গোনা হয়
    function buildEmployee(rows) {
        var level = "Day", days = dateGroups(rows, level), out = [];
        if (days.length > 31) { level = "Month"; days = dateGroups(rows, level); }
        groupBy(rows, byField("AddedBy")).sort(byCount).forEach(function (a) {
            var list = groupBy(a.rows, byField("EmployeeId")).sort(function (x, y) {
                return y.rows.length - x.rows.length || compare(text(x.rows[0].EmployeeName), text(y.rows[0].EmployeeName));
            });
            list.forEach(function (e, i) {
                var r = e.rows[0], match = [{ field: "AddedBy", value: a.key }, { field: "EmployeeId", value: e.key }];
                out.push({
                    first: i === 0, span: list.length, by: a.key, name: text(r.EmployeeName), code: text(r.EmployeeCode), n: e.rows.length,
                    label: a.key + ", " + text(r.EmployeeName), match: match, dim: isDim("employee", match),
                    cells: days.map(function (d) {
                        return { n: e.rows.filter(function (x) { return dateKey(x, level) === d.key; }).length || "" };
                    })
                });
            });
        });
        gp.employee = {
            rows: out, total: rows.length,
            keys: days.map(function (d) {
                var label = dateLabel(d.key);
                return { label: level === "Day" ? label.substr(0, 6) : label, n: d.rows.length };
            })
        };
    }

    // Excess = আসল সময় - নির্ধারিত সময়, শুধু যারা ফিরেছে তাদের; কেউ না ফিরলে খালি
    function hoursOf(o, rows) {
        function any(field) { return rows.some(function (r) { return has(r[field]); }); }
        var done = rows.filter(function (r) { return has(r.OutsideMinutes) && has(r.PlannedMinutes); });
        o.planned = any("PlannedMinutes") ? fixed(sum(rows, "PlannedMinutes") / 60) : "";
        o.actual = any("OutsideMinutes") ? fixed(sum(rows, "OutsideMinutes") / 60) : "";
        o.excess = done.length ? sum(done, "OutsideMinutes") - sum(done, "PlannedMinutes") : "";
        o.w = 0;
        return o;
    }
    function buildHours(rows) {
        var out = [];
        groupBy(rows, byField("AddedBy")).sort(function (a, b) { return compare(a.key, b.key); }).forEach(function (a) {
            var start = out.length;
            groupBy(a.rows, byField("EmployeeId")).sort(function (x, y) {
                return compare(text(x.rows[0].EmployeeName), text(y.rows[0].EmployeeName)) || compare(x.key, y.key);
            }).forEach(function (e) {
                var r = e.rows[0], list = groupBy(e.rows, byField("Reason")).sort(function (x, y) { return compare(x.key, y.key); });
                list.forEach(function (g, i) {
                    var match = [{ field: "AddedBy", value: a.key }, { field: "EmployeeId", value: e.key }, { field: "Reason", value: g.key }];
                    out.push(hoursOf({
                        first: false, firstName: i === 0, spanName: list.length, by: a.key, name: text(r.EmployeeName), code: text(r.EmployeeCode),
                        reason: g.key, label: text(r.EmployeeName) + ", " + g.key, match: match, dim: isDim("hours", match), total: false
                    }, g.rows));
                });
            });
            out[start].first = true;
            out[start].span = out.length - start;
        });
        var max = out.reduce(function (m, r) { return Math.max(m, r.excess || 0); }, 0);
        out.forEach(function (r) { r.w = r.excess > 0 ? r.excess / max * 70 : 0; });
        if (out.length) out.push(hoursOf({ total: true, dim: false, first: true, span: 1, firstName: true, spanName: 1, by: "Total", name: "", code: "", reason: "" }, rows));
        gp.hours = out;
    }

    // লিস্ট শুধু ৩ নম্বর ট্যাব খোলা থাকলে আঁকা হয়, যাতে বাকি ট্যাব হালকা থাকে
    function buildList(rows) {
        function time(v) { v = text(v); return v ? v.substr(8, 2) + "-" + MONTHS[v.substr(5, 2) - 1] + " " + v.substr(11, 5) : ""; }
        if (gp.listMode === "outside") rows = rows.filter(function (r) { return r.GatepassStatus === "Outside"; });
        gp.listTotal = rows.length;
        gp.list = gp.tab !== 3 ? [] : (listAll ? rows : rows.slice(0, LIST_LIMIT)).map(function (r) {
            var o = { date: time(r.GatepassDate), out: time(r.ActualOutTime), back: time(r.ActualInTime) };
            ["Id", "EmployeeName", "EmployeeCode", "EmployeeDesignation", "Reason", "FromTime", "ToTime", "PlannedMinutes", "OutsideMinutes",
                "GatepassStatus", "AddedBy", "Remark"].forEach(function (f) { o[f] = text(r[f]); });
            return o;
        });
    }

    // ---------- পেজ খুললে : চলতি মাসের ১ তারিখ থেকে আজ ----------
    $scope.gpSetPeriod();
}
