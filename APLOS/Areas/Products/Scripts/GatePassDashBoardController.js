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
    // Power BI-এর রং; নতুন কোনো Reason এলে COLORS থেকে পরপর নেয়
    var REASON_COLORS = { "FAMILY EMERGENCY": "#0e1a77", "BANK WORK": "#414fb1", "OFFICE WORK": "#717bc5", "FEVER": "#a0a7d8", "OTHER": "#118dff" };
    var COLORS = ["#e66c37", "#6b007b", "#e044a7", "#744ec2", "#d9b300", "#d64550", "#197278", "#1aab40"];
    var passesAll = [], colorOf = {}, request = 0, version = null, loaded = null, wanted = null, lastCheck = 0, lastDay = "";

    function filter(title, field) {
        return { title: title, field: field, options: [], checked: {}, count: 0, text: "All" };
    }

    $scope.gp = {
        FromDate: null, ToDate: null, loading: false, loaded: "",
        period: "yesterday",      // পেজ খুললে Power BI-এর মতো Yesterday
        periods: [{ value: "", text: "All" }, { value: "today", text: "Today" }, { value: "yesterday", text: "Yesterday" },
        { value: "week", text: "This Week" }, { value: "month", text: "This Month" }, { value: "year", text: "This Year" }],
        auto: 0, updated: "", failed: false,      // Auto Refresh (মিনিট), 0 = বন্ধ
        autoList: [{ value: 0, text: "Off" }, { value: 1, text: "1 min" }, { value: 2, text: "2 min" }, { value: 5, text: "5 min" }],
        tab: 1,
        tabs: [{ id: 1, name: "Quick Summary" }, { id: 2, name: "ResponsiblePerson Wise Summary" }],
        filters: [filter("AddedBy", "AddedBy"), filter("EmployeeDesignation", "EmployeeDesignation")],
        open: null, sel: null, tip: null,
        cards: { Total: 0, Avg: "--", Planned: 0, Actual: 0 }, pie: [], trend: { points: [] }, employee: { keys: [], rows: [] }, minutes: []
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
    // সার্ভার লিস্ট, JSON টেক্সট বা { Data: [...] } যেভাবেই পাঠাক, এখানে লিস্ট বানানো হয়; না পারলে null
    function toList(v) {
        if (v === null || v === undefined || v === "") return [];
        if (typeof v === "string") { try { v = JSON.parse(v); } catch (e) { return null; } }
        if (angular.isArray(v)) return v;
        var key = Object.keys(v || {}).filter(function (k) { return angular.isArray(v[k]); })[0];
        return key ? v[key] : null;
    }

    // ---------- তারিখ ----------
    function pad(n) { return ("0" + n).slice(-2); }
    function format(d) { return pad(d.getDate()) + "-" + MONTHS[d.getMonth()] + "-" + d.getFullYear(); }
    function iso(d) { return d.getFullYear() + "-" + pad(d.getMonth() + 1) + "-" + pad(d.getDate()); }
    function today() { var n = new Date(); return new Date(n.getFullYear(), n.getMonth(), n.getDate()); }
    function addDays(d, n) { return new Date(d.getFullYear(), d.getMonth(), d.getDate() + n); }
    function daysBetween(a, b) { return Math.round((b - a) / 86400000); }
    // অর্থবছরের শুরু (১ এপ্রিল) = স্লাইডারের প্রথম তারিখ
    function yearStart() { var t = today(); return new Date(t.getFullYear() - (t.getMonth() < 3 ? 1 : 0), 3, 1); }
    // 01-Apr-2026, 01/04/2026, 01-04-2026 বা 2026-04-01; লেখা অসম্পূর্ণ হলে null
    function parse(v) {
        var m = /^(\d{1,2})[-\/]([A-Za-z]{3}|\d{1,2})[-\/](\d{4})$/.exec(text(v)), y, mon, d;
        if (m) {
            y = +m[3]; d = +m[1];
            mon = isNaN(m[2]) ? MONTHS.map(function (x) { return x.toLowerCase(); }).indexOf(m[2].toLowerCase()) : m[2] - 1;
        } else {
            m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(text(v));
            if (!m) return null;
            y = +m[1]; mon = m[2] - 1; d = +m[3];
        }
        var date = new Date(y, mon, d);
        return mon >= 0 && date.getMonth() === mon && date.getDate() === d ? date : null;
    }

    // Period : লোড করা ডাটার উপর ফিল্টার (সপ্তাহ সোমবার থেকে)। Power BI-এর মতো Datewise চার্টে এটা লাগে না।
    function periodRange() {
        var t = today(), from = t, to = t;
        if (!gp.period) return null;
        if (gp.period === "yesterday") from = to = addDays(t, -1);
        else if (gp.period === "week") from = addDays(t, -((t.getDay() + 6) % 7));
        else if (gp.period === "month") from = new Date(t.getFullYear(), t.getMonth(), 1);
        else if (gp.period === "year") from = new Date(t.getFullYear(), 0, 1);
        return { from: iso(from), to: iso(to) };
    }

    // ---------- Load ----------
    // তারিখের ঘর বা স্লাইডার বদলালে নিজে থেকেই লোড হয়; পাশের বাটনেও হয়
    $scope.GetGatePassDashboard = function () {
        var from = parse(gp.FromDate), to = parse(gp.ToDate), p = periodRange();
        if (!from || !to) { ShowResult("From Date and To Date are required.", "failure"); return; }
        if (from > to) { ShowResult("From Date cannot be after To Date.", "failure"); return; }
        // বাছাই করা Period নতুন তারিখের বাইরে পড়লে All হয়ে যায়, না হলে সব খালি দেখাত
        if (p && (p.to < iso(from) || p.from > iso(to))) gp.period = "";
        load(format(from), format(to), false);
    };
    $scope.$watchGroup(["gp.FromDate", "gp.ToDate"], function () {
        var from = parse(gp.FromDate), to = parse(gp.ToDate);
        if (!from || !to || from > to || (wanted && wanted.from === format(from) && wanted.to === format(to))) return;
        $scope.GetGatePassDashboard();
    });

    // স্লাইডার : অর্থবছরের শুরু থেকে আজ পর্যন্ত
    function slider(id) { return document.getElementById(id); }
    function sliderStart() {
        var start = yearStart(), from = parse(gp.FromDate);
        return from && from < start ? from : start;
    }
    function syncSlider() {
        var a = slider("gpSlideFrom"), b = slider("gpSlideTo"), from = parse(gp.FromDate), to = parse(gp.ToDate), start = sliderStart();
        if (!a || !b || !from || !to) return;
        a.min = b.min = 0;
        a.max = b.max = Math.max(1, daysBetween(start, today()), daysBetween(start, to));
        a.value = daysBetween(start, from);
        b.value = daysBetween(start, to);
        a.style.zIndex = Number(a.value) > a.max / 2 ? 2 : 1;      // দুই হাতল এক জায়গায় এলে যেটা সরানো যাবে সেটা উপরে
        b.style.zIndex = Number(a.value) > a.max / 2 ? 1 : 2;
    }
    $timeout(function () {
        [["gpSlideFrom", "FromDate"], ["gpSlideTo", "ToDate"]].forEach(function (s) {
            var el = slider(s[0]);
            if (!el) return;
            el.addEventListener("input", function () {
                var a = Number(slider("gpSlideFrom").value), b = Number(slider("gpSlideTo").value);
                if (a > b) el.value = s[1] === "FromDate" ? b : a;
            });
            el.addEventListener("change", function () {
                var date = format(addDays(sliderStart(), Number(el.value)));
                $scope.$apply(function () { gp[s[1]] = date; });
            });
        });
        syncSlider();
    });

    // auto = true : টাইমার থেকে। শেষ Load করা তারিখই যায়, ডাটা না বদলালে সার্ভার পুরো ডাটা পাঠায় না।
    function load(from, to, auto) {
        var no = ++request, same = !!loaded && loaded.from === from && loaded.to === to;
        wanted = { from: from, to: to };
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
                if (!auto) { gp.sel = null; colorOf = {}; }
                prepare(auto);
                $scope.gpRefresh();
            }
            // To Date আজকের হলে রাত ১২টার পরে নিজে থেকেই নতুন দিনে যায়, তখন তারিখের ঘরও বদলায়
            if (auto && !same && gp.ToDate === loaded.to) gp.ToDate = to;
            loaded = { from: from, to: to, follow: to === format(today()) };
            if (lastDay !== iso(today())) $scope.gpRefresh();      // দিন বদলালে Yesterday / Today-ও বদলায়
            syncSlider();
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
        var used = Object.keys(colorOf).filter(function (k) { return !REASON_COLORS[k.toUpperCase()]; }).length;
        groupBy(passesAll, byField("Reason")).sort(byCount).forEach(function (g) {
            if (!colorOf[g.key]) colorOf[g.key] = REASON_COLORS[g.key.toUpperCase()] || COLORS[used++] || "#8a8a8a";
        });
    }

    // ---------- Auto Refresh ----------
    // ব্রাউজারের অন্য ট্যাবে থাকলে থেমে থাকে, ফিরে এলে সময় পেরিয়ে থাকলে সাথে সাথে আনে
    function reload() {
        load(loaded.from, loaded.follow ? format(today()) : loaded.to, true);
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
        // Datewise অংশে Period লাগে না, সেটা সার্ভারে আলাদা করা আছে
        var period = periodRange();
        if (period) filters.Period = [period.from, period.to];
        // যে চার্টে ক্লিক করা হয়েছে সেটা স্ক্রিনে পুরোটাই থাকে, তাই তার নিজের রিপোর্টেও পুরোটা যায়
        if (gp.sel && gp.sel.source !== report) gp.sel.match.forEach(function (m) {
            filters[m.field] = [m.value];
        });
        $window.open($scope.path + "GatePassExcelReport?report=" + report + "&fromDate=" + encodeURIComponent(loaded.from)
            + "&toDate=" + encodeURIComponent(loaded.to) + "&filters=" + encodeURIComponent(JSON.stringify(filters)), "_blank");
    };

    // ---------- PDF : overall = দুই ট্যাব, না হলে শুধু ঐ বক্স। আলাদা ফ্রেমে প্রিন্ট, তাই সাইটের মেনু আসে না ----------
    function printPage(tab) {
        var grid = document.querySelector(".gp .gp-grid").cloneNode(true);
        grid.className = "gp-grid gp-t" + tab;
        [].forEach.call(grid.querySelectorAll("[data-tab]"), function (n) {
            if (n.getAttribute("data-tab") === String(tab)) n.classList.remove("ng-hide");
            else n.parentNode.removeChild(n);
        });
        return grid.outerHTML;
    }
    $scope.gpPrint = function (id) {
        var old = document.getElementById("gpPrintFrame");
        if (old) old.parentNode.removeChild(old);
        var css = [].map.call(document.querySelectorAll('link[rel="stylesheet"]'), function (l) {
            return '<link rel="stylesheet" href="' + l.href + '">';
        }).join("");
        var period = gp.periods.filter(function (p) { return p.value === gp.period; })[0].text;
        var note = document.createElement("p");
        note.textContent = [gp.loaded, id === "gpDate" ? "" : "Period: " + period].concat(gp.filters.filter(function (f) { return f.count; })
            .map(function (f) { return f.title + ": " + f.text; }), gp.sel ? "Selected: " + gp.sel.label : "")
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
            + '<div class="gp-title">GatePass Dashboard</div>' + note.outerHTML
            + (id === "overall" ? printPage(1) + printPage(2) : document.getElementById(id).outerHTML) + "</body></html>");
        doc.close();
    };

    // ---------- ফিল্টার ----------
    function passes(r) {
        return gp.filters.every(function (f) { return !f.count || f.checked[name(r[f.field])]; });
    }
    function selected(r) {
        return gp.sel.match.every(function (m) { return keyOf(r, m.field) === m.value; });
    }
    function keyOf(r, field) {
        return field === "GatepassDate" ? dayOf(r) : name(r[field]);
    }
    function isDim(source, match) {
        return !!gp.sel && gp.sel.source === source && !angular.equals(gp.sel.match, match);
    }

    $scope.gpOpen = function (f) { gp.open = gp.open === f ? null : f; };
    $scope.gpAll = function (f) { f.checked = {}; $scope.gpRefresh(); };
    $scope.gpSetTab = function (id) { gp.tab = id; gp.sel = null; gp.tip = null; $scope.gpRefresh(); };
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
        lastDay = iso(today());
        var all = passesAll.filter(passes), p = periodRange();
        var base = p ? all.filter(function (r) { return dayOf(r) >= p.from && dayOf(r) <= p.to; }) : all;
        function rowsFor(source, rows) { return gp.sel && gp.sel.source !== source ? rows.filter(selected) : rows; }

        buildCards(rowsFor(null, base));
        buildPie(rowsFor("reason", base));
        buildTrend(rowsFor("date", all));
        buildEmployee(rowsFor("employee", base));
        buildMinutes(rowsFor("minutes", base));
    };

    function buildCards(rows) {
        var done = rows.filter(function (r) { return has(r.OutsideMinutes); });
        gp.cards = {
            Total: rows.length, Avg: done.length ? (sum(done, "OutsideMinutes") / done.length).toFixed(2) : "--",
            Planned: sum(rows, "PlannedMinutes"), Actual: sum(rows, "OutsideMinutes")
        };
    }

    function buildPie(rows) {
        var at = 0, total = rows.length, R = 68, CX = 155, CY = 105;
        function point(angle, radius) { return [CX + radius * Math.sin(angle), CY - radius * Math.cos(angle)]; }
        function xy(p) { return p[0].toFixed(1) + " " + p[1].toFixed(1); }
        var list = groupBy(rows, byField("Reason")).sort(byCount).map(function (g) {
            var n = g.rows.length, match = [{ field: "Reason", value: g.key }];
            var a = at / total * 2 * Math.PI, b = (at += n) / total * 2 * Math.PI, c = "A" + R + " " + R + " 0 ";
            return {
                n: n, label: g.key, color: colorOf[g.key], match: match, dim: isDim("reason", match), mid: (a + b) / 2,
                pct: Math.round(n * 10000 / total) / 100,
                path: n === total ? "M" + xy(point(0, R)) + c + "1 1 " + xy(point(Math.PI, R)) + c + "1 1 " + xy(point(0, R)) + "Z"
                    : "M" + xy(point(a, R)) + c + (b - a > Math.PI ? 1 : 0) + " 1 " + xy(point(b, R)) + "L" + CX + " " + CY + "Z"
            };
        });
        // লেখাগুলি ডানে-বামে ভাগ করে উপর-নিচে সাজানো, যাতে একটার উপর আরেকটা না পড়ে
        [1, -1].forEach(function (side) {
            var part = list.filter(function (s) { return (Math.sin(s.mid) >= 0 ? 1 : -1) === side; });
            part.forEach(function (s) { s.y = point(s.mid, R + 16)[1]; });
            part.sort(function (p, q) { return p.y - q.y; });
            part.forEach(function (s, i) { s.y = Math.max(s.y, 10, i ? part[i - 1].y + 15 : 0); });
            for (var i = part.length - 1; i >= 0; i--) part[i].y = Math.min(part[i].y, i === part.length - 1 ? 202 : part[i + 1].y - 15);
            part.forEach(function (s) {
                var x = Math.max(24, Math.abs(point(s.mid, R + 12)[0] - CX)) * side + CX;
                s.tx = x + 9 * side;
                s.ty = s.y + 4;
                s.anchor = side > 0 ? "start" : "end";
                s.line = "M" + xy(point(s.mid, R + 1)) + "L" + xy([x, s.y]) + "H" + (x + 6 * side).toFixed(1);
            });
        });
        gp.pie = list;
    }

    // GatepassDate = "2026-12-15 10:20:30"
    function dayOf(r) { return text(r.GatepassDate).substr(0, 10); }
    function byDay(rows, length) {
        return groupBy(rows, function (r) { return dayOf(r).substr(0, length); }).sort(function (a, b) { return compare(a.key, b.key); });
    }
    function toDate(key) { var p = key.split("-"); return new Date(p[0], p[1] - 1, p[2]); }

    function buildTrend(rows) {
        var list = byDay(rows, 10), X0 = 48, X1 = 614, Y0 = 175, Y1 = 22;
        if (!list.length) { gp.trend = { points: [], ticks: [], path: "" }; return; }
        var max = list.reduce(function (m, g) { return Math.max(m, g.rows.length); }, 0);
        var unit = Math.pow(10, Math.floor(Math.log(max) / Math.LN10)), gap = unit;
        [0.25, 0.5, 1, 2].some(function (k) { gap = Math.max(1, Math.ceil(unit * k)); return max / gap <= 5; });
        var top = Math.ceil(max / gap) * gap, first = toDate(list[0].key), span = daysBetween(first, toDate(list[list.length - 1].key));
        function y(v) { return Y0 - v / top * (Y0 - Y1); }
        var ticks = [];
        for (var v = 0; v <= top; v += gap) ticks.push({ v: v, y: y(v) });

        // জায়গা কম হলে কিছু লেখা বাদ যায়; মাউস নিলে সব মান দেখা যায়
        var lastLabel = -1000, lastValue = -1000;
        var points = list.map(function (g) {
            var n = g.rows.length, d = toDate(g.key), match = [{ field: "GatepassDate", value: g.key }];
            var x = span ? X0 + daysBetween(first, d) / span * (X1 - X0) : (X0 + X1) / 2;
            var p = {
                n: n, x: x, y: y(n), label: format(d), short: MONTHS[d.getMonth()] + " " + d.getDate(),
                w: Math.max(3, span ? (X1 - X0) / span : 200), match: match, dim: isDim("date", match),
                showLabel: x - lastLabel >= 48, showValue: x - lastValue >= 20 || n === max
            };
            if (p.showLabel) lastLabel = x;
            if (p.showValue) lastValue = x;
            return p;
        });
        gp.trend = { points: points, ticks: ticks, path: curve(points) };
    }
    // মসৃণ লাইন; বিন্দুর উপরে বা নিচে বাড়তি বাঁক নেয় না (monotone cubic)
    function curve(p) {
        var n = p.length, slope = [], m = [], path = "M" + p[0].x.toFixed(1) + " " + p[0].y.toFixed(1), i;
        for (i = 0; i < n - 1; i++) slope.push((p[i + 1].y - p[i].y) / (p[i + 1].x - p[i].x));
        for (i = 0; i < n; i++) {
            var a = slope[i - 1], b = slope[i];
            m.push(a === undefined ? b || 0 : b === undefined ? a : a * b <= 0 ? 0 : 2 * a * b / (a + b));
        }
        for (i = 0; i < n - 1; i++) {
            var h = (p[i + 1].x - p[i].x) / 3;
            path += " C" + [p[i].x + h, p[i].y + m[i] * h, p[i + 1].x - h, p[i + 1].y - m[i + 1] * h, p[i + 1].x, p[i + 1].y]
                .map(function (v) { return v.toFixed(1); }).join(" ");
        }
        return path;
    }

    // একই নামের আলাদা কর্মী আলাদা রো (EmployeeId দিয়ে); তখন নামের পাশে কোডও দেখায়
    function people(rows) {
        var list = groupBy(rows, byField("EmployeeId")), used = {};
        list.forEach(function (e) {
            e.name = text(e.rows[0].EmployeeName);
            e.code = text(e.rows[0].EmployeeCode);
            used["$" + e.name] = (used["$" + e.name] || 0) + 1;
        });
        list.forEach(function (e) { e.label = e.name + (used["$" + e.name] > 1 ? " (" + e.code + ")" : ""); });
        return list;
    }

    // Approvedby > কর্মী, কলামে দিন (Power BI-এর মতো শুধু 29)। একাধিক মাস থাকলে 29-Dec, ৩১ দিনের বেশি হলে মাস।
    function buildEmployee(rows) {
        var length = 10, days = byDay(rows, 10), out = [];
        var oneMonth = byDay(rows, 7).length === 1;
        if (days.length > 31) { length = 7; days = byDay(rows, 7); }
        groupBy(rows, byField("Approvedby")).sort(byCount).forEach(function (a) {
            var list = people(a.rows).sort(function (x, y) { return y.rows.length - x.rows.length || compare(x.label, y.label); });
            list.forEach(function (e, i) {
                var match = [{ field: "Approvedby", value: a.key }, { field: "EmployeeId", value: e.key }];
                out.push({
                    first: i === 0, span: list.length, by: a.key, name: e.label, code: e.code, n: e.rows.length,
                    label: a.key + ", " + e.label, match: match, dim: isDim("employee", match),
                    cells: days.map(function (d) {
                        return e.rows.filter(function (x) { return dayOf(x).substr(0, length) === d.key; }).length || "";
                    })
                });
            });
        });
        gp.employee = {
            rows: out,
            keys: days.map(function (d) {
                var p = d.key.split("-"), month = MONTHS[p[1] - 1];
                return length === 7 ? month + "-" + p[0] : oneMonth ? String(Number(p[2])) : p[2] + "-" + month;
            })
        };
    }

    // Excess = আসল সময় - নির্ধারিত সময় (Power BI-এর মতো: না ফিরলে আসল সময় ০ ধরা হয়)
    function buildMinutes(rows) {
        var out = [];
        groupBy(rows, byField("Approvedby")).sort(function (a, b) { return compare(a.key, b.key); }).forEach(function (a) {
            var list = people(a.rows).sort(function (x, y) { return compare(x.label, y.label); });
            list.forEach(function (e, i) {
                var match = [{ field: "Approvedby", value: a.key }, { field: "EmployeeId", value: e.key }];
                var planned = e.rows.some(function (r) { return has(r.PlannedMinutes); }), actual = e.rows.some(function (r) { return has(r.OutsideMinutes); });
                var excess = sum(e.rows, "OutsideMinutes") - sum(e.rows, "PlannedMinutes");
                out.push({
                    first: i === 0, span: list.length, by: a.key, name: e.label, code: e.code,
                    planned: planned ? sum(e.rows, "PlannedMinutes") : "", actual: actual ? sum(e.rows, "OutsideMinutes") : "",
                    excess: excess, text: planned || actual ? excess.toFixed(2) : "",
                    label: a.key + ", " + e.label, match: match, dim: isDim("minutes", match)
                });
            });
        });
        var max = out.reduce(function (m, r) { return Math.max(m, r.excess); }, 0);
        out.forEach(function (r) { r.w = r.excess > 0 ? r.excess / max * 100 : 0; });
        gp.minutes = out;
    }

    // ---------- পেজ খুললে : অর্থবছরের শুরু থেকে আজ, Period = Yesterday ----------
    gp.FromDate = format(yearStart());
    gp.ToDate = format(today());
    $scope.GetGatePassDashboard();
}
