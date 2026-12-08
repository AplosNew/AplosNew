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
            TodayForecastTarget: null
        };
    }

    function isEmpty(v) {
        return baseService.isUndefinedOrNull(v) || v === "";
    }

    $scope.addRow = function () {
        $scope.detailList.push(newDetailRow());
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
            row.Achieve = datarow.Achieve;
            row.Line = datarow.Line;
            $scope.detailList.push(row);
        });
    };
    // -------------------------------------------------------------------------------------------

    $scope.removeRow = function (index) {
        var row = $scope.detailList[index];
        if (row && !isEmpty(row.Id)) {
            $http({
                method: "POST",
                url: $scope.path + "deletedetail/" + row.Id,
                dataType: "JSON"
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, "failure");
                }
                else {
                    $scope.detailList.splice(index, 1);
                }
            }, function errorCallback() {
                ShowResult(commonMessage.NetworkError, "failure");
            });
        }
        else {
            $scope.detailList.splice(index, 1);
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
        x.RequiredManPower = toNum(x.Operator) + toNum(x.Helper);
    };

    // Edit mode: after $scope.detailList is loaded, recalc existing rows once
    // angular.forEach($scope.detailList, function (x) { $scope.calcRequiredManPower(x); });


    // ===== sumByKey filter (add only if your project doesn't already have it) =====
    // Replace "app" with your module variable/name.
    app.filter('sumByKey', function () {
        return function (list, key) {
            if (!angular.isArray(list)) return 0;
            var total = 0;
            for (var i = 0; i < list.length; i++) {
                var v = list[i][key];
                var n = parseFloat(String(v == null ? '' : v).replace(/,/g, ''));
                total += isNaN(n) ? 0 : n;
            }
            return total;
        };
    });

}