"use strict";
dailyBulletinManpowerController.$inject = ["cboService", "commonMessage", "$scope", "$rootScope", "baseService", "$routeParams", "$location", "$http", "$filter"];
function dailyBulletinManpowerController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    $rootScope.title = "Daily Bulletin Manpower";
    $scope.path = "IE/bulletin/";

    $scope.header = {
        TargetDate: null
    };
    // ------------------- Detail grid (list of rows) -------------------
    $scope.detailList = [];

    function newDetailRow() {
        return {
            Id: null,
            StyleNo: null,
            RequiredManPower: null,
            Operator: null,
            Helper: null,
            IRON: null,
            Achieve: null,
            YesterdayCommittedTarget: null,
            WorkingHour: null,
            TodayForecastTarget: null,
            FiveToSeven: null,
            Two: null
        };
    }

    function isEmpty(v) {
        return baseService.isUndefinedOrNull(v) || v === "";
    }

    $scope.addRow = function () {
        $scope.detailList.push(newDetailRow());
    };

    // ---------- ১) ট্যাব (Spare & Consumable পেজের মতো একই প্যাটার্ন) ----------
    $scope.tab = 1;
    $scope.setTab = function (newTab) {
        $scope.tab = newTab;
    };
    $scope.isSet = function (tabNum) {
        return $scope.tab === tabNum;
    };

    // ------------------- popup picker: double-click a row to add it to the grid -------------------
    $scope.popupList = [];
    $scope.getPopupList = function () {
        $http({
            method: "GET",
            url: "IE/bulletin/getstylenolist?date=" + $scope.header.TargetDate
        }).then(function successCallback(response) {
            $scope.popupList = response.data.Rows || response.data;
        });
        angular.element(document.querySelector('#styleNoPopUp')).modal('show');
    };
    
    // keeps the popup open so several rows can be added one after another
    $scope.setStyleNoData = function (obj) {
        $scope.$evalAsync(function () {
            var datarow = obj.data;
            var key = obj.data.StyleNo;
            var line = obj.data.Line;
            for (var i = 0; i < $scope.detailList.length; i++) {
                if ($scope.detailList[i].StyleNo === key && $scope.detailList[i].Line === line) {
                    ShowResult("Style No " + key + " and  "+ line+" is already added.", "failure");
                    return;
                }
            }
            var row = newDetailRow();

            row.StyleNo = key;
            row.ProducitonBulletinCalculationId = datarow.ProducitonBulletinCalculationId;
            row.MCRun = datarow.MCRun;
            row.SMV = datarow.SMV;
            row.OP = datarow.OP;
            row.HP = datarow.HP;
            row.RequiredManPower = datarow.RequiredManPower;
            row.Achieve = datarow.Achieve;
            row.Line = datarow.Line;
            $scope.detailList.push(row);
        });
    };
    // -------------------------------------------------------------------------------------------
    $scope.deleteIndex = -1;

    // Remove চাপলে শুধু পপআপ খুলবে
    $scope.confirmRemoveRow = function (index) {
        $scope.deleteIndex = index;
        $("#confirmDeletePopUp").modal("show");
    };
    $scope.message_delete_confirmation = "Are you sure you want to delete?"

    // পপআপে Yes চাপলে ডিলিট হবে
    $scope.removeRow = function () {
        var index = $scope.deleteIndex;
        var row = $scope.detailList[index];
        $("#confirmDeletePopUp").modal("hide");
        if (!row) return;

        if (!isEmpty(row.Id)) {
            $http({
                method: "POST",
                url: $scope.path + "DeleteBulletinManpower?id=" + row.Id,
                dataType: "JSON"
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, "failure");
                }
                else {
                    $scope.detailList.splice(index, 1);
                }
                $scope.deleteIndex = -1;
            }, function errorCallback() {
                ShowResult(commonMessage.NetworkError, "failure");
            });
        }
        else {
            $scope.detailList.splice(index, 1);
            $scope.deleteIndex = -1;
        }
    };

    function validRows() {
        for (var i = 0; i < $scope.detailList.length; i++) {
            var r = $scope.detailList[i];
            if (isEmpty(r.StyleNo)) { ShowResult("Row " + (i + 1) + ": Style No is required.", "failure"); return false; }
        }
        return true;
    }

    // header keys: they pick which rows are loaded and are stamped onto every saved row
   

    function headerValid() {
        if (isEmpty($scope.header.TargetDate)) { ShowResult("Target Date is required.", "failure"); return false; }
        return true;
    }

    function headerQuery() {
        return "?targetDate=" + encodeURIComponent(isEmpty($scope.header.TargetDate) ? "" : $scope.header.TargetDate);
    }

    $scope.GetDetailList = function () {
        if (!headerValid()) {
            return;
        }
        $http({
            method: "POST",
            url: $scope.path + "GetBulletinManpowerList",
            data: { targetDate: $scope.header.TargetDate },
            dataType: "JSON"
        }).then(function (response) {
            $scope.detailList = response.data;
        }, function () {
            ShowResult(commonMessage.NetworkError, "failure");
        });
    };

    $scope.Save = function () {
        $scope.$broadcast("show-errors-check-validity");
        if (!headerValid()) {
            return true;
        }
        if ($scope.detailList.length === 0) {
            ShowResult("Add at least one row before saving.", "failure");
            return true;
        }
        if (!validRows()) {
            return true;
        }
        $http({
            method: "POST",
            url: $scope.path + "SaveBulletinManpower" + headerQuery(),
            data: { data: $scope.detailList },
            dataType: "JSON"
        }).then(function successCallback(response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, "failure");
            }
            else {
                ShowResult(response.data.Message, "success");
                $scope.GetDetailList();
            }
        }, function errorCallback() {
            ShowResult(commonMessage.NetworkError, "failure");
        });
        return true;
    };

    $scope.Clear = function () {
        $scope.header = {
            TargetDate: null
        };
        $scope.detailList = [];
        return true;
    };
    // ------------------- end Detail grid -------------------
    $scope.ReportFormat = 'Excel';
    $scope.DailyBulletinManpowerReport = function () {
        try {
            if (angular.isUndefinedOrNull($scope.header.TargetDate))
                throw 'Please select report date.';
            var file_src = $scope.path + 'GetDailyBulletinManpowerReport?reportFormat=' + $scope.ReportFormat
                + '&reportDate=' + $scope.header.TargetDate;
            $rootScope.report(file_src);
        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    // ===== Controller: Operator + Helper => RequiredManPower =====
    function toNum(v) {
        if (v === null || v === undefined || v === '') return 0;
        var n = parseFloat(String(v).replace(/,/g, ''));
        return isNaN(n) ? 0 : n;
    }

    $scope.calcRequiredManPower = function (x) {
        if (!x) return;
        var op = parseFloat(String(x.Operator == null ? '' : x.Operator).replace(/,/g, '')) || 0;
        var hp = parseFloat(String(x.Helper == null ? '' : x.Helper).replace(/,/g, '')) || 0;
        x.RequiredManPower = op + hp;
    };

    // Edit mode: after $scope.detailList is loaded, recalc existing rows once
    // angular.forEach($scope.detailList, function (x) { $scope.calcRequiredManPower(x); });


   

    // ---------- ২) Efficiency ট্যাবের From / To Date ----------
    $scope.efficiency = { FromDate: null, ToDate: null };

    // ---------- ৩) Efficiency Download (আগের EfficiencyManpowerReport রিপ্লেস করো) ----------
    // $scope.path আগের মতোই থাকবে (যেমন 'Production/DailyBulletinManpower/')।
    // যদি তোমার কন্ট্রোলারে path নাম আলাদা হয়, নিচের URL এ সেটা বসিয়ে দিও।
    $scope.EfficiencyManpowerReport = function () {
        if (!$scope.efficiency.FromDate || !$scope.efficiency.ToDate) {
            alert("From Date and To Date are required.");
            return;
        }

        var file_src = $scope.path + 'GetEfficiencyManpowerReport?reportFormat=' + $scope.ReportFormat
            + '&fromDate=' + encodeURIComponent($scope.efficiency.FromDate)
            + '&toDate=' + encodeURIComponent($scope.efficiency.ToDate);
        $rootScope.report(file_src);
       // $window.open(url, '_blank');
    };

    // মাসের যেকোনো একটা তারিখ দিলেই হবে, রিপোর্ট পুরো মাসের হবে
    $scope.absenteeism = { Month: null, CuttingReqMp: 60, FinishingReqMp: 170 };

    $scope.MonthlyAbsenteeismReport = function () {
        if (!$scope.absenteeism.Month) {
            alert("Month is required.");
            return;
        }

        var url = $scope.path + 'MonthlyAbsenteeismReport'
            + '?month=' + encodeURIComponent($scope.absenteeism.Month);
            
        $rootScope.report(url);
    };

    
    // =====================================================================================
    //  DailyBulletinManpowerController.js -> কন্ট্রোলারের ভেতরে যোগ করো (ট্যাব ৪)
    //  কন্ট্রোলারের $inject এ "$http" না থাকলে যোগ করো।
    // =====================================================================================

    function newAbsTarget(targetDate) {
        return {
            Id: null,
            TargetDate: targetDate || null,
            CuttingTarget: null, CuttingAchieve: null, CuttingRequiredMP: null,
            FinishingTarget: null, FinishingAchieve: null, FinishingRequiredMP: null,
            SewingTarget: null, SewingAchieve: null, SewingRequiredMP: null
        };
    }
    $scope.absTarget = newAbsTarget();
    $scope.absTargetAction = "Save";

    // Get বাটন: তারিখ সিলেক্ট করে Get চাপলে ওই তারিখের ডাটা ফর্মে আসবে (থাকলে Update মোড, না থাকলে খালি ফর্ম)
    $scope.LoadAbsenteeismTargetAchieve = function () {
        var targetDate = $scope.absTarget.TargetDate;
        if (!targetDate) {
            ShowResult("Date is required.", "failure");
            return;
        }

        $http({
            method: "GET",
            url: $scope.path + "GetAbsenteeismTargetAchieve",
            params: { targetDate: targetDate }
        }).then(function (response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, "failure");
                return;
            }
            var list = response.data.Data || [];
            if (list.length > 0) {
                $scope.absTarget = angular.extend(newAbsTarget(targetDate), list[0]);
                $scope.absTarget.TargetDate = targetDate;
                $scope.absTargetAction = "Update";
            } else {
                $scope.absTarget = newAbsTarget(targetDate);
                $scope.absTargetAction = "Save";
                ShowResult("No data found for this date.", "failure");
            }
        }, function () {
            ShowResult(commonMessage.NetworkError, "failure");
        });
    };

    $scope.SaveAbsenteeismTargetAchieve = function () {
        if (!$scope.absTarget.TargetDate) {
            ShowResult("Date is required.", "failure");
            return;
        }
        $http({
            method: "POST",
            url: $scope.path + "SaveAbsenteeismTargetAchieve",
            data: { data: $scope.absTarget},
            dataType: "JSON"
        }).then(function (response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, "failure");
            } else {
                ShowResult(response.data.Message, "success");
                $scope.absTarget.Id = response.data.Data.Id;
                $scope.absTargetAction = "Update";
            }
        }, function () {
            ShowResult(commonMessage.NetworkError, "failure");
        });
    };

    // Delete: Get করে ডাটা আসার পর (Update মোডে) ওই তারিখের রো মুছে দেয়
    $scope.DeleteAbsenteeismTargetAchieve = function () {
        if (!$scope.absTarget.TargetDate || $scope.absTargetAction !== "Update") return;
        if (!confirm("Are you sure you want to delete data of " + $scope.absTarget.TargetDate + "?")) return;

        $http({
            method: "POST",
            url: $scope.path + "DeleteAbsenteeismTargetAchieve",
            params: { targetDate: $scope.absTarget.TargetDate }
        }).then(function (response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, "failure");
            } else {
                ShowResult(response.data.Message, "success");
                $scope.absTarget = newAbsTarget($scope.absTarget.TargetDate);
                $scope.absTargetAction = "Save";
            }
        }, function () {
            ShowResult(commonMessage.NetworkError, "failure");
        });
    };

    $scope.ClearAbsenteeismTargetAchieve = function () {
        $scope.absTarget = newAbsTarget();
        $scope.absTargetAction = "Save";
    };


    // =====================================================================================
    //  DailyBulletinManpowerController.js : Daily Wash ট্যাব (ট্যাব ৫)
    //  গতকালের DailyWashReport_controller.js এর পুরো কোড মুছে এটা বসাও।
    //  সব নাম আলাদা (washList, SaveWash ...), তাই Manpower ট্যাবের detailList / Save / Clear / setStyleNoData এ হাত পড়ে না।
    //  $http, $window, $scope লাগবে (আগে থেকেই আছে)।
    // =====================================================================================

    $scope.dailyWash = { TargetDate: null };
    $scope.washList = [];
    $scope.washPopupList = [];
    $scope.washPopup = { Search: "", All: false };

    $scope.washSumCols = ["PRQty",
        "SewingToday", "SewingTotal", "SewingWIP",
        "SendToday", "SendTotal", "SendWIP",
        "ReceivedToday", "ReceivedTotal", "ReceivedWIP"];

    function washKey(style, so) {
        return (String(style || "").trim() + "|" + String(so || "").trim()).toUpperCase();
    }

    // ---------- হিসাব ----------
    $scope.washNum = function (v) {
        return parseFloat(String(v == null ? "" : v).replace(/,/g, "")) || 0;
    };
    // Send / Received Total = অন্য সব তারিখে সেভ করা মোট + এই তারিখের এন্ট্রি
    $scope.washTotal = function (x, type) {
        return type === "Sewing" ? $scope.washNum(x.SewingTotal)
            : $scope.washNum(x[type + "Previous"]) + $scope.washNum(x[type + "Today"]);
    };
    // Send WIP     = Sewing Total - Send Total
    // Received WIP = Send Total - Received Total
    // Sewing WIP   = PR Qty (PlannedQty) - Sewing Total
    $scope.washWip = function (x, type) {
        if (type === "Sewing") return $scope.washNum(x.PRQty) - $scope.washTotal(x, "Sewing");
        return $scope.washTotal(x, type === "Received" ? "Send" : "Sewing") - $scope.washTotal(x, type);
    };
    $scope.washSum = function (col, styleNo) {
        var m = /^(Sewing|Send|Received)(Total|WIP)$/.exec(col), total = 0;
        angular.forEach($scope.washList, function (x) {
            if (styleNo !== undefined && x.StyleNo !== styleNo) return;
            total += !m ? $scope.washNum(x[col]) : m[2] === "WIP" ? $scope.washWip(x, m[1]) : $scope.washTotal(x, m[1]);
        });
        return total;
    };
    $scope.isFirstOfStyle = function (i) {
        var l = $scope.washList;
        return i === 0 || l[i - 1].StyleNo !== l[i].StyleNo;
    };
    $scope.isLastOfStyle = function (i) {
        var l = $scope.washList;
        return i === l.length - 1 || l[i + 1].StyleNo !== l[i].StyleNo;
    };
    $scope.styleRowCount = function (styleNo) {
        return $scope.washList.filter(function (x) { return x.StyleNo === styleNo; }).length;
    };

    // তারিখ বদলালে গ্রিড খালি হয়, যাতে এক তারিখের রো অন্য তারিখে সেভ না হয়
    $scope.$watch("dailyWash.TargetDate", function (n, o) {
        if (n !== o) { $scope.washList = []; $scope.washPopupList = []; }
    });

    function washFail() { ShowResult(commonMessage.NetworkError, "failure"); }

    // ---------- Load : সেভ করা ডাটা ----------
    $scope.GetWashDetailList = function (afterSave) {
        var date = $scope.dailyWash.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        $http({ method: "GET", url: $scope.path + "GetDailyWash", params: { date: date } }).then(function (response) {
            if (date !== $scope.dailyWash.TargetDate) return;
            if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return; }
            $scope.washList = response.data.Data || [];
            if (!$scope.washList.length && !afterSave) ShowResult("No data found for this date.", "failure");
        }, washFail);
    };

    // ---------- Select Style No : পপআপ ----------
    $scope.getWashStylePopupList = function () {
        var date = $scope.dailyWash.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        $http({ method: "GET", url: $scope.path + "GetWashStylePopup", params: { date: date } }).then(function (response) {
            if (date !== $scope.dailyWash.TargetDate) return;
            if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return; }
            $scope.washPopupList = response.data.Data || [];
            $scope.washPopup = { Search: "", All: false };
            angular.element("#washStylePopUp").modal("show");
        }, washFail);
    };
    $scope.closeWashPopup = function () {
        angular.element("#washStylePopUp").modal("hide");
    };

    // পপআপের সার্চ (Line, Style, So Description, Quantity)
    $scope.washPopupFilter = function (p) {
        var s = ($scope.washPopup.Search || "").toLowerCase();
        return !s || [p.FromWorkCenterMaster, p.BuyerOrder, p.Description, p.Quantity].some(function (v) {
            return String(v || "").toLowerCase().indexOf(s) >= 0;
        });
    };
    $scope.checkAllWash = function () {
        angular.forEach($scope.washPopupList, function (p) {
            if ($scope.washPopupFilter(p)) p.Checked = $scope.washPopup.All;
        });
    };
    $scope.washCheckedCount = function () {
        return $scope.washPopupList.filter(function (p) { return p.Checked; }).length;
    };

    // সিলেক্ট করা স্টাইলগুলোর (Style No = BuyerOrder) মোট সার্ভার থেকে এনে গ্রিডে অ্যাড করে।
    // একই Style + So Description একবারই অ্যাড হয়।
    function addWashStyles(list) {
        var date = $scope.dailyWash.TargetDate, seen = {}, keys = [], noStyle = 0;
        $scope.washList.forEach(function (x) { seen[washKey(x.StyleNo, x.SoDescription)] = true; });
        list.forEach(function (p) {
            var key = washKey(p.BuyerOrder, p.Description);
            if (!String(p.BuyerOrder || "").trim()) { noStyle++; return; }
            if (seen[key]) return;
            seen[key] = true;
            keys.push({ StyleNo: p.BuyerOrder, SoDescription: p.Description });
        });
        if (!keys.length) {
            ShowResult(noStyle ? "This row has no Style No." : "This style is already added.", "failure");
            return;
        }
        $http({
            method: "POST",
            url: $scope.path + "GetWashStyleTotals",
            params: { date: date },
            data: { data: keys }
        }).then(function (response) {
            if (date !== $scope.dailyWash.TargetDate) return;
            if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return; }
            angular.forEach(response.data.Data, function (row) {
                var key = washKey(row.StyleNo, row.SoDescription), at = $scope.washList.length;
                if ($scope.washList.some(function (x) { return washKey(x.StyleNo, x.SoDescription) === key; })) return;
                // একই স্টাইলের শেষ রো-এর ঠিক পরে বসে
                $scope.washList.forEach(function (x, i) { if (x.StyleNo === row.StyleNo) at = i + 1; });
                $scope.washList.splice(at, 0, row);
            });
            angular.forEach($scope.washPopupList, function (p) { p.Checked = false; });
            $scope.washPopup.All = false;
            $scope.closeWashPopup();
        }, washFail);
    }

    // ডাবল ক্লিক : একটা স্টাইল
    $scope.setWashStyle = function (p) { addWashStyles([p]); };
    // Add Selected : টিক দেওয়া সবগুলো
    $scope.addCheckedWash = function () {
        addWashStyles($scope.washPopupList.filter(function (p) { return p.Checked; }));
    };

    // ---------- Remove ----------
    $scope.removeWashRow = function (i) {
        var x = $scope.washList[i];
        if (!x.Id) { $scope.washList.splice(i, 1); return; }
        if (!confirm("This row is already saved. Delete it?")) return;
        $http({ method: "POST", url: $scope.path + "DeleteDailyWash", params: { id: x.Id } }).then(function (response) {
            if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return; }
            ShowResult(response.data.Message, "success");
            var at = $scope.washList.indexOf(x);
            if (at >= 0) $scope.washList.splice(at, 1);
        }, washFail);
    };

    // ---------- Save / Clear / Download ----------
    $scope.SaveWash = function () {
        var date = $scope.dailyWash.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        if (!$scope.washList.length) return;
        $http({
            method: "POST",
            url: $scope.path + "SaveDailyWash",
            params: { date: date },
            data: {
                data: $scope.washList.map(function (x) {
                    return { StyleNo: x.StyleNo, SoDescription: x.SoDescription, SendToday: x.SendToday, ReceivedToday: x.ReceivedToday };
                })
            }
        }).then(function (response) {
            if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return; }
            ShowResult(response.data.Message, "success");
            if (date === $scope.dailyWash.TargetDate) $scope.GetWashDetailList(true);
        }, washFail);
    };
    $scope.ClearWash = function () {
        $scope.dailyWash.TargetDate = null;
        $scope.washList = [];
    };
    $scope.DailyWashReport = function () {
        if (!$scope.dailyWash.TargetDate) { ShowResult("Target Date is required.", "failure"); return; }
        var url = $scope.path + "DailyWashReport?date=" + $scope.dailyWash.TargetDate;
        $rootScope.report(url);
    };


    // =====================================================================================
    //  DailyBulletinManpowerController.js : Daily Line Wise Input Plan ট্যাব (ট্যাব ৬)
    //  Daily Wash অংশের নিচে, কন্ট্রোলারের ভেতরে বসাও। আগের কোনো কোড বদলাতে হবে না।
    //  $http, $window, $scope লাগবে (আগে থেকেই আছে)।
    // =====================================================================================

    $scope.inputPlan = { TargetDate: null };
    $scope.planList = [];
    $scope.planPopupList = [];
    $scope.planPopup = { Search: "", All: false };

    function planFail() { ShowResult(commonMessage.NetworkError, "failure"); }
    function planError(response) {
        if (response.data.Error === true) { ShowResult(response.data.Message, "failure"); return true; }
        return false;
    }
    // একটা রো = TRN.ProductionSummary এর একটা Id (group by নেই)
    function planKey(x) { return String(x.Id); }

    // ---------- হিসাব (স্ক্রিনশটের D+E, F-G, H+I) ----------
    $scope.planNum = function (v) { return parseFloat(String(v == null ? "" : v).replace(/,/g, "")) || 0; };
    $scope.planWipToday = function (x) { return $scope.planNum(x.LineWip) + $scope.planNum(x.PreDayIssue); };
    $scope.planBalance = function (x) { return $scope.planWipToday(x) - $scope.planNum(x.TodayOutput); };
    $scope.planWipNext = function (x) { return $scope.planBalance(x) + $scope.planNum(x.DayPlan); };

    // তারিখ বদলালে গ্রিড খালি হয়, যাতে এক তারিখের রো অন্য তারিখে সেভ না হয়
    $scope.$watch("inputPlan.TargetDate", function (n, o) {
        if (n !== o) { $scope.planList = []; $scope.planPopupList = []; }
    });

    // ---------- Load ----------
    $scope.LoadInputPlan = function (afterSave) {
        var date = $scope.inputPlan.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        $http({ method: "GET", url: $scope.path + "GetInputPlan", params: { date: date } }).then(function (response) {
            if (date !== $scope.inputPlan.TargetDate || planError(response)) return;
            $scope.planList = response.data.Data || [];
            if (!$scope.planList.length && !afterSave) ShowResult("No data found for this date.", "failure");
        }, planFail);
    };

    // ---------- Select Style No : পপআপ (Daily Wash এর একই ফাংশন : GetWashStyleNolist) ----------
    $scope.openPlanPopup = function () {
        var date = $scope.inputPlan.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        $http({ method: "GET", url: $scope.path + "GetInputPlanPopup", params: { date: date } }).then(function (response) {
            if (date !== $scope.inputPlan.TargetDate || planError(response)) return;
            $scope.planPopupList = response.data.Data || [];
            $scope.planPopup = { Search: "", All: false };
            angular.element("#planStylePopUp").modal("show");
        }, planFail);
    };
    $scope.closePlanPopup = function () { angular.element("#planStylePopUp").modal("hide"); };
    $scope.planPopupFilter = function (p) {
        var s = ($scope.planPopup.Search || "").toLowerCase();
        return !s || [p.FromWorkCenterMaster, p.BuyerOrder, p.Description, p.Quantity].some(function (v) {
            return String(v == null ? "" : v).toLowerCase().indexOf(s) >= 0;
        });
    };
    $scope.checkAllPlan = function () {
        angular.forEach($scope.planPopupList, function (p) {
            if ($scope.planPopupFilter(p)) p.Checked = $scope.planPopup.All;
        });
    };
    $scope.planChecked = function () {
        return $scope.planPopupList.filter(function (p) { return p.Checked; });
    };

    // হুবহু সিলেক্ট করা লাইনগুলোই গ্রিডে বসে
    $scope.addPlanLines = function (list) {
        var date = $scope.inputPlan.TargetDate, seen = {}, keys = [];
        $scope.planList.forEach(function (x) { seen[planKey(x)] = true; });
        list.forEach(function (p) {
            if (seen[planKey(p)]) return;
            seen[planKey(p)] = true;
            keys.push({ Id: p.Id });
        });
        if (!keys.length) {
            ShowResult("This line is already added.", "failure");
            return;
        }
        $http({ method: "POST", url: $scope.path + "GetInputPlanRows", params: { date: date }, data: { data: keys } }).then(function (response) {
            if (date !== $scope.inputPlan.TargetDate || planError(response)) return;
            var have = {};
            $scope.planList.forEach(function (x) { have[planKey(x)] = true; });
            angular.forEach(response.data.Data, function (row) { if (!have[planKey(row)]) $scope.planList.push(row); });
            $scope.planList.sort(function (a, b) { return String(a.LineNo).localeCompare(String(b.LineNo)); });
            angular.forEach($scope.planPopupList, function (p) { p.Checked = false; });
            $scope.planPopup.All = false;
            $scope.closePlanPopup();
        }, planFail);
    };

    // ---------- Remove : সেভ করা রো হলে ProductionSummary তে এন্ট্রি দুটো খালি হয়, রো মোছে না ----------
    $scope.removePlanRow = function (x) {
        function drop() { var i = $scope.planList.indexOf(x); if (i >= 0) $scope.planList.splice(i, 1); }
        if (!x.Saved) { drop(); return; }
        if (!confirm("This plan is already saved. Remove it?")) return;
        $http({
            method: "POST", url: $scope.path + "RemoveInputPlan", params: { date: $scope.inputPlan.TargetDate },
            data: { data: { Id: x.Id, LineNo: x.LineNo, StyleNo: x.StyleNo } }
        }).then(function (response) {
            if (planError(response)) return;
            ShowResult(response.data.Message, "success");
            drop();
        }, planFail);
    };

    // ---------- Save / Clear / Download ----------
    $scope.SaveInputPlan = function () {
        var date = $scope.inputPlan.TargetDate;
        if (!date) { ShowResult("Target Date is required.", "failure"); return; }
        if (!$scope.planList.length) return;
        $http({
            method: "POST", url: $scope.path + "SaveInputPlan", params: { date: date },
            data: {
                data: $scope.planList.map(function (x) {
                    return {
                        Id: x.Id, LineNo: x.LineNo, StyleNo: x.StyleNo,
                        PreDayIssue: x.PreDayIssue, DayPlan: x.DayPlan
                    };
                })
            }
        }).then(function (response) {
            if (planError(response)) return;
            ShowResult(response.data.Message, "success");
            if (date === $scope.inputPlan.TargetDate) $scope.LoadInputPlan(true);
        }, planFail);
    };
    $scope.ClearInputPlan = function () {
        $scope.inputPlan.TargetDate = null;
        $scope.planList = [];
    };
    $scope.InputPlanReport = function () {
        if (!$scope.inputPlan.TargetDate) { ShowResult("Target Date is required.", "failure"); return; }
        $window.open($scope.path + "DailyInputPlanReport?date=" + encodeURIComponent($scope.inputPlan.TargetDate), "_blank");
    };

}