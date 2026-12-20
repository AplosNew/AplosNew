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


}