'use strict';
// =====================================================================================
//  Employee Grievance Dashboard
//  upanelApp.js এ যোগ করো:  upanelApp.controller("GrievanceDashboardController", GrievanceDashboardController);
//  $scope.path : যে MVC কন্ট্রোলারে C# region বসাবে, তার পাথ দাও।
//  চার্ট SVG দিয়ে আঁকা, আলাদা কোনো চার্ট লাইব্রেরি লাগে না।
// =====================================================================================
employeeGrievanceDashboardController.$inject = ["$scope", "$rootScope", "$http", "commonMessage", "$interval", "$window"];
function employeeGrievanceDashboardController($scope, $rootScope, $http, commonMessage, $interval, $window) {
    $rootScope.title = "Employee Grievance Dashboard";
    $scope.path = 'Employees/HRDashboard/';      // <-- তোমার চালু ফাইলের পাথটাই এখানে বসাও

    var STANDARD_SHIFT = "SF2512";   // Power BI-এর মতো: নির্ধারিত সময় এই শিফটের মাস্টার থেকে
    var FLAGS = ["Active", "Closed", "Overdue"];
    var MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    var COLORS = ["#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17", "#6a4ce2", "#ec4647"];
    var issues = [], master = [], colorOf = {}, request = 0, version = null, loaded = null, lastCheck = 0;

    function filter(title, field) {
        return { title: title, field: field, options: [], checked: {}, count: 0, text: "All" };
    }

    $scope.gd = {
        FromDate: null, ToDate: null, loading: false, loaded: "",
        auto: 0, updated: "", failed: false,      // Auto Refresh (মিনিট), 0 = বন্ধ
        autoList: [{ value: 0, text: "Off" }, { value: 1, text: "1 min" }, { value: 2, text: "2 min" }, { value: 5, text: "5 min" }],
        tab: 1,
        tabs: [{ id: 1, name: "Final Summary" }, { id: 2, name: "Categorywise Summary" }, { id: 3, name: "ResponsiblePerson wise Summary" }],
        level: "Day", levels: ["Year", "Month", "Day"],
        // Responsible Person = ইস্যুর আসল দায়িত্বপ্রাপ্ত ব্যক্তি (মাস্টার টেবিলের নাম নয়)
        filters: [filter("Importance", "Importance"), filter("Responsible Person", "ResponsiblePerson"),
        filter("Issue Flag", "IssueFlag"), filter("Shift", "Shift")],
        open: null, sel: null, tip: null,
        cards: {}, trend: { points: [] }, top: { flags: FLAGS, rows: [] }, pies: [], category: [], persons: []
    };
    var gd = $scope.gd;

    // ---------- ছোট হেল্পার ----------
    function text(v) { return v === null || v === undefined ? "" : String(v).trim(); }
    function compare(a, b) { return a < b ? -1 : a > b ? 1 : 0; }
    function groupBy(rows, key) {
        var map = {}, list = [];
        rows.forEach(function (r) {
            var k = key(r);
            if (!map["$" + k]) { map["$" + k] = { key: k, rows: [] }; list.push(map["$" + k]); }
            map["$" + k].rows.push(r);
        });
        return list;
    }
    // Total Issues = EmployeeCode আছে এমন রো (Power BI-এর COUNT(EmployeeCode))
    function count(rows) { return rows.filter(function (r) { return text(r.EmployeeCode) !== ""; }).length; }
    function average(list) {
        var v = list.filter(function (x) { return x !== null && x !== undefined && x !== ""; }).map(Number);
        return v.length ? v.reduce(function (a, b) { return a + b; }, 0) / v.length : null;
    }
    // বড় থেকে ছোট; সমান হলে নাম অনুযায়ী
    function byCount(a, b) { return b.n - a.n || compare(a.key, b.key); }
    // Top N, শেষ জায়গায় সমান হলে সবাই থাকে (Power BI-এর মতো)
    function topN(groups, n) {
        groups.sort(byCount);
        return groups.filter(function (g) { return g.n > 0 && (groups.length <= n || g.n >= groups[n - 1].n); });
    }
    function counted(rows, key) {
        return groupBy(rows, key).map(function (g) { g.n = count(g.rows); return g; });
    }

    // সার্ভার লিস্ট, JSON টেক্সট বা { Data: [...] } যেভাবেই পাঠাক, এখানে লিস্ট বানানো হয়; না পারলে null
    function toList(v) {
        if (v === null || v === undefined || v === "") return [];
        if (typeof v === "string") { try { v = JSON.parse(v); } catch (e) { return null; } }
        if (angular.isArray(v)) return v;
        var key = Object.keys(v || {}).filter(function (k) { return angular.isArray(v[k]); })[0];
        return key ? v[key] : null;
    }

    // ---------- Load ----------
    $scope.GetGrievanceDashboard = function () {
        if (!gd.FromDate || !gd.ToDate) { ShowResult("From Date and To Date are required.", "failure"); return; }
        load(gd.FromDate, gd.ToDate, false);
    };

    // auto = true : টাইমার থেকে। শেষ Load করা তারিখই যায়, ডাটা না বদলালে সার্ভার পুরো ডাটা পাঠায় না।
    function load(from, to, auto) {
        var no = ++request;
        lastCheck = Date.now();
        if (!auto) gd.loading = true;
        $http({
            method: "GET", url: $scope.path + "GetGrievanceDashboard",
            params: { fromDate: from, toDate: to, version: auto ? version : null }
        }).then(function (response) {
            if (no !== request) return;
            var d = response.data || {};
            if (d.Error !== false) { fail(auto, d.Message || "Dashboard data could not be loaded."); return; }
            if (d.Changed !== false) {
                var issueList = toList(d.Issues), masterList = toList(d.Master);
                if (!issueList || !masterList) { fail(auto, "Dashboard data format is not valid."); return; }
                issues = issueList;
                master = masterList;
                version = d.Version;
                if (!auto) { gd.sel = null; colorOf = {}; }
                prepare(auto);
                $scope.gdRefresh();
            }
            loaded = { from: from, to: to };
            gd.loaded = from + " to " + to;
            gd.loading = false;
            gd.failed = false;
            gd.updated = new Date().toTimeString().substr(0, 8);
        }, function () {
            if (no === request) fail(auto, commonMessage.NetworkError);
        });
    }
    // টাইমারে ভুল হলে বারবার মেসেজ না দেখিয়ে কোনায় "Refresh failed" দেখায়, আগের ডাটা থাকে
    function fail(auto, message) {
        gd.loading = false;
        if (auto) gd.failed = true;
        else ShowResult(message, "failure");
    }

    // ফিল্টারের অপশন ও রং। Auto Refresh-এ বাছাই করা ফিল্টার ও আগের রং ঠিক থাকে।
    function prepare(auto) {
        gd.filters.forEach(function (f) {
            f.options = groupBy(issues, function (r) { return text(r[f.field]) || "(Blank)"; }).map(function (g) { return g.key; });
            Object.keys(f.checked).forEach(function (k) {
                if (f.options.indexOf(k) >= 0) return;
                if (auto && f.checked[k]) f.options.push(k); else delete f.checked[k];
            });
            f.options.sort();
        });
        ["Issue", "ResponsiblePerson", "Importance"].forEach(function (field) {
            var used = Object.keys(colorOf).filter(function (k) { return k.indexOf(field + "|") === 0; }).length;
            counted(issues, function (r) { return text(r[field]); }).sort(byCount).forEach(function (g) {
                var key = field + "|" + g.key;
                if (!colorOf[key]) colorOf[key] = COLORS[used++] || "#8a8a8a";
            });
        });
    }

    // ---------- Auto Refresh ----------
    // ব্রাউজারের অন্য ট্যাবে থাকলে থেমে থাকে, ফিরে এলে সময় পেরিয়ে থাকলে সাথে সাথে আনে
    function tick() {
        if (!gd.auto || !loaded || gd.loading || document.hidden || Date.now() - lastCheck < gd.auto * 60000) return;
        load(loaded.from, loaded.to, true);
    }
    $scope.gdSetAuto = function () {
        try { localStorage.setItem("grievanceAutoRefresh", gd.auto); } catch (e) { }
        gd.failed = false;
        if (gd.auto && loaded && !gd.loading) load(loaded.from, loaded.to, true);
    };
    try { gd.auto = Number(localStorage.getItem("grievanceAutoRefresh")) || 0; } catch (e) { }
    if (!gd.autoList.some(function (o) { return o.value === gd.auto; })) gd.auto = 0;
    var timer = $interval(tick, 5000, 0, false);
    document.addEventListener("visibilitychange", tick);
    $scope.$on("$destroy", function () {
        $interval.cancel(timer);
        document.removeEventListener("visibilitychange", tick);
        request++;
    });

    // ---------- Excel : স্ক্রিনের তারিখ, ফিল্টার আর চার্টে ক্লিক করা বাছাই অনুযায়ী ----------
    $scope.gdExcel = function () {
        var filters = {};
        gd.filters.forEach(function (f) {
            var on = f.options.filter(function (o) { return f.checked[o]; });
            if (on.length && on.length < f.options.length) filters[f.field] = on;
        });
        if (gd.sel) gd.sel.match.forEach(function (m) {
            filters[m.field.indexOf("Date:") === 0 ? "IssueRaiseDate" : m.field] = [m.value || "(Blank)"];
        });
        $window.open($scope.path + "GrievanceExcelReport?fromDate=" + encodeURIComponent(loaded.from) + "&toDate=" + encodeURIComponent(loaded.to)
            + "&filters=" + encodeURIComponent(JSON.stringify(filters)), "_blank");
    };

    // ---------- PDF : খোলা ট্যাবটা আলাদা ফ্রেমে নিয়ে প্রিন্ট, তাই সাইটের মেনু আসে না ----------
    $scope.gdPrint = function () {
        var old = document.getElementById("gdPrintFrame");
        if (old) old.parentNode.removeChild(old);
        var on = gd.filters.filter(function (f) { return f.count; }).map(function (f) { return f.title + ": " + f.text; }).join(" | ");
        var css = [].map.call(document.querySelectorAll('link[rel="stylesheet"]'), function (l) {
            return '<link rel="stylesheet" href="' + l.href + '">';
        }).join("");
        var note = document.createElement("p");
        note.textContent = on;
        var frame = document.createElement("iframe");
        frame.id = "gdPrintFrame";
        frame.style.cssText = "position:fixed;left:-3000px;top:0;width:1500px;height:900px;border:0;";
        document.body.appendChild(frame);
        var doc = frame.contentWindow.document, done = false;
        function print() {
            if (done) return;
            done = true;
            frame.contentWindow.focus();
            frame.contentWindow.print();
        }
        doc.open();
        frame.contentWindow.onload = print;      // open() এর পরে দিতে হয়, আগে দিলে মুছে যায়
        doc.write('<!DOCTYPE html><html><head><meta charset="utf-8"><title>Employee Grievance Dashboard</title>' + css
            + "<style>" + document.getElementById("gdStyle").textContent + '</style></head><body class="gd gd-print">'
            + '<div class="gd-title">Employee Grievance Dashboard</div>' + note.outerHTML
            + document.querySelector(".gd .gd-main").outerHTML + "</body></html>");
        doc.close();
    };

    // ---------- ফিল্টার ----------
    function passes(r) {
        return gd.filters.every(function (f) { return !f.count || f.checked[text(r[f.field]) || "(Blank)"]; });
    }
    function selected(r) {
        return gd.sel.match.every(function (m) { return keyOf(r, m.field) === m.value; });
    }
    function keyOf(r, field) {
        return field.indexOf("Date:") === 0 ? dateKey(r, field.substr(5)) : text(r[field]);
    }
    function isDim(source, match) {
        return !!gd.sel && gd.sel.source === source && !angular.equals(gd.sel.match, match);
    }

    $scope.gdOpen = function (f) { gd.open = gd.open === f ? null : f; };
    $scope.gdAll = function (f) { f.checked = {}; $scope.gdRefresh(); };
    $scope.gdClear = function () {
        gd.filters.forEach(function (f) { f.checked = {}; });
        gd.sel = null;
        $scope.gdRefresh();
    };
    $scope.gdSetTab = function (id) { gd.tab = id; gd.sel = null; gd.tip = null; $scope.gdRefresh(); };
    $scope.gdSetLevel = function (l) {
        gd.level = l;
        if (gd.sel && gd.sel.source === "trend") gd.sel = null;
        $scope.gdRefresh();
    };
    // চার্ট বা টেবিলে ক্লিক : বাকি সব ভিজ্যুয়াল ফিল্টার হয়, আবার ক্লিক করলে উঠে যায়
    $scope.gdSelect = function (source, item, $event) {
        if ($event) $event.stopPropagation();
        gd.open = null;
        var same = gd.sel && gd.sel.source === source && angular.equals(gd.sel.match, item.match);
        gd.sel = same ? null : { source: source, match: item.match, label: item.label };
        $scope.gdRefresh();
    };
    $scope.gdUnselect = function () { gd.sel = null; $scope.gdRefresh(); };
    $scope.gdTip = function ($event, label) {
        gd.tip = $event ? { x: $event.clientX + 12, y: $event.clientY + 12, text: label } : null;
    };

    // ---------- সব ভিজ্যুয়ালের হিসাব ----------
    $scope.gdRefresh = function () {
        gd.filters.forEach(function (f) {
            var on = f.options.filter(function (o) { return f.checked[o]; });
            f.count = on.length;
            f.text = on.length ? on.join(", ") : "All";
        });
        var base = issues.filter(passes);
        function rowsFor(source) { return gd.sel && gd.sel.source !== source ? base.filter(selected) : base; }
        function open(r) { return r.IssueFlag !== "Closed"; }

        buildCards(rowsFor(null));
        buildTrend(rowsFor("trend"));
        buildTop(rowsFor("top"));
        gd.pies = [
            pie("importance", "Avoidable vs Unavoidable Issues", rowsFor("importance").filter(open), "Importance", true, 0),
            pie("issue", "Top 5 Issues", rowsFor("issue"), "Issue", false, 0),
            pie("person", "Responsible Person wise Issue Summary", rowsFor("person").filter(open), "ResponsiblePerson", true, 55)
        ];
        buildCategory(rowsFor("category"));
        buildPersons(rowsFor(null).filter(open));
    };

    function buildCards(rows) {
        function flag(f) { return rows.filter(function (r) { return r.IssueFlag === f; }); }
        gd.cards = {
            Total: count(rows), Active: count(flag("Active")), Closed: count(flag("Closed")), Overdue: count(flag("Overdue")),
            Rate: rows.length ? flag("Closed").length * 100 / rows.length : 0
        };
    }

    // IssueRaiseDate = "2026-12-15 10:20:30"
    function dateKey(r, level) {
        return text(r.IssueRaiseDate).substr(0, level === "Year" ? 4 : level === "Month" ? 7 : 10);
    }
    function dateLabel(key) {
        var p = key.split("-"), month = p[1] && MONTHS[p[1] - 1];
        return p.length === 1 ? p[0] : (p[2] ? p[2] + "-" : "") + month + "-" + p[0];
    }
    function buildTrend(rows) {
        var level = gd.level, field = "Date:" + level;
        var list = counted(rows, function (r) { return dateKey(r, level); }).sort(function (a, b) { return compare(a.key, b.key); });
        var max = list.reduce(function (m, g) { return Math.max(m, g.n); }, 0);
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
            var match = [{ field: field, value: g.key }], label = dateLabel(g.key);
            return {
                n: g.n, x: 40 + step * (i + 0.5), y: y(g.n), label: label, short: level === "Day" ? label.substr(0, 6) : label,
                showLabel: i % everyLabel === 0, showValue: i % everyValue === 0 || g.n === max,
                match: match, dim: isDim("trend", match)
            };
        });
        gd.trend = {
            points: points, ticks: ticks, step: step,
            path: points.map(function (p, i) { return (i ? "L" : "M") + p.x.toFixed(1) + " " + p.y.toFixed(1); }).join(" ")
        };
    }

    // একই নামের আলাদা কর্মী যেন এক না হয়, তাই EmployeeId দিয়ে গোনা হয়
    function buildTop(rows) {
        var out = [], max = 1;
        topN(counted(rows, function (r) { return text(r.EmployeeId); }), 5).forEach(function (e) {
            var list = counted(e.rows, function (r) { return text(r.Issue); }).sort(byCount);
            list.forEach(function (g, i) {
                var match = [{ field: "EmployeeId", value: e.key }, { field: "Issue", value: g.key }];
                out.push({
                    first: i === 0, span: list.length, name: text(e.rows[0].EmployeeName), code: text(e.rows[0].EmployeeCode), issue: g.key,
                    label: text(e.rows[0].EmployeeName) + ", " + g.key, match: match, dim: isDim("top", match),
                    cells: FLAGS.map(function (f) {
                        var n = count(g.rows.filter(function (r) { return r.IssueFlag === f; }));
                        max = Math.max(max, n);
                        return { n: n };
                    })
                });
            });
        });
        out.forEach(function (r) { r.cells.forEach(function (c) { c.w = c.n / max * 70; }); });
        gd.top = { flags: FLAGS, rows: out };
    }

    // splitFlag = true হলে প্রতিটা ভাগ Active / Overdue এ আলাদা (হালকা রং = Active)
    function pie(id, title, rows, field, splitFlag, hole) {
        var groups = counted(rows, function (r) { return text(r[field]); });
        groups = (splitFlag ? groups.sort(byCount) : topN(groups, 5));
        var slices = [];
        groups.forEach(function (g) {
            (splitFlag ? counted(g.rows, function (r) { return r.IssueFlag; }).sort(byCount) : [g]).forEach(function (s) {
                if (!s.n) return;
                var match = [{ field: field, value: g.key }];
                if (splitFlag) match.push({ field: "IssueFlag", value: s.key });
                slices.push({
                    n: s.n, label: (g.key || "(Blank)") + (splitFlag ? " - " + s.key : ""), color: colorOf[field + "|" + g.key],
                    fade: splitFlag && s.key === "Active" ? 0.6 : 1, match: match, dim: isDim(id, match)
                });
            });
        });
        var total = slices.reduce(function (t, s) { return t + s.n; }, 0), at = 0;
        slices.forEach(function (s) {
            var a = at / total * 2 * Math.PI, b = (at += s.n) / total * 2 * Math.PI, mid = (a + b) / 2;
            s.pct = Math.round(s.n * 1000 / total) / 10;
            s.path = arc(a, b, 88, hole);
            s.tx = 130 + 101 * Math.sin(mid);
            s.ty = 114 - 101 * Math.cos(mid);
            s.show = s.n / total >= 0.04;
        });
        return { id: id, title: title, slices: slices };
    }
    function arc(a, b, r, hole) {
        function at(angle, radius) { return (130 + radius * Math.sin(angle)).toFixed(2) + " " + (110 - radius * Math.cos(angle)).toFixed(2); }
        function ring(radius) {
            var c = " A" + radius + " " + radius + " 0 1 1 ";
            return "M" + at(0, radius) + c + at(Math.PI, radius) + c + at(0, radius) + "Z";
        }
        if (b - a > 2 * Math.PI - 0.0001) return ring(r) + (hole ? ring(hole) : "");
        var large = b - a > Math.PI ? 1 : 0;
        return "M" + at(a, r) + " A" + r + " " + r + " 0 " + large + " 1 " + at(b, r)
            + (hole ? " L" + at(b, hole) + " A" + hole + " " + hole + " 0 " + large + " 0 " + at(a, hole) : " L130 110") + "Z";
    }

    // Standard = মাস্টারের ResolveTime (মিনিট / ৬০), Actual = তোলা থেকে Closed পর্যন্ত ঘণ্টার গড়
    function buildCategory(rows) {
        var types = {}, out = [];
        rows.forEach(function (r) { types["$" + text(r.Issue)] = true; });
        var std = master.filter(function (m) { return m.ShiftId === STANDARD_SHIFT && types["$" + text(m.IssueType)]; });
        function hours(m) { return m.ResolveTime === null || m.ResolveTime === undefined ? null : m.ResolveTime / 60; }
        function line(o, stdRows, actRows) {
            o.std = average(stdRows.map(hours));
            o.act = average(actRows.map(function (r) { return r.ResolutionHours; }));
            if (o.match) o.dim = isDim("category", o.match);
            out.push(o);
        }
        groupBy(rows, function (r) { return text(r.Category); }).sort(function (a, b) { return compare(a.key, b.key); }).forEach(function (c) {
            var list = groupBy(c.rows, function (r) { return text(r.Issue); }).sort(function (a, b) { return compare(a.key, b.key); });
            var inCategory = std.filter(function (m) { return text(m.Category) === c.key; });
            list.forEach(function (g, i) {
                line({
                    first: i === 0, span: list.length + 1, category: c.key, issue: g.key, label: g.key,
                    match: [{ field: "Category", value: c.key }, { field: "Issue", value: g.key }]
                }, inCategory.filter(function (m) { return text(m.IssueType) === g.key; }), g.rows);
            });
            line({ total: true, issue: "Total", label: c.key, match: [{ field: "Category", value: c.key }] }, inCategory, c.rows);
        });
        if (out.length) line({ total: true, grand: true, first: true, span: 1, category: "Total", issue: "" }, std, rows);
        gd.category = out;
    }

    function buildPersons(rows) {
        var out = [];
        groupBy(rows, function (r) { return text(r.ResponsiblePerson); }).sort(function (a, b) { return compare(a.key, b.key); }).forEach(function (p) {
            p.rows.sort(function (a, b) { return compare(text(a.Issue), text(b.Issue)) || compare(text(a.EmployeeCode), text(b.EmployeeCode)); });
            p.rows.forEach(function (r, i) { out.push({ row: r, first: i === 0, span: p.rows.length }); });
        });
        gd.persons = out;
    }

    // ---------- পেজ খুললে : চলতি মাসের ১ তারিখ থেকে আজ ----------
    function format(d) { return ("0" + d.getDate()).slice(-2) + "-" + MONTHS[d.getMonth()] + "-" + d.getFullYear(); }
    var today = new Date();
    gd.FromDate = format(new Date(today.getFullYear(), today.getMonth(), 1));
    gd.ToDate = format(today);
    $scope.GetGrievanceDashboard();
}
