"use strict";
GatePassReasonMasterController.$inject = ["cboService", "commonMessage", "$scope", "$rootScope", "baseService", "$routeParams", "$location", "$http", "$filter"];
function GatePassReasonMasterController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    $rootScope.title = "Gate Pass Reason";
    $scope.Action = "Save";
    $scope.index = -1;
    $scope.gatePassReasonMasters = [];
    $scope.path = "Products/gatepassregister/";
    $scope.saveUrl = $scope.path + "create";
    $scope.updateUrl = $scope.path + "create"; // Create action inserts when the Id is new, updates otherwise
    $scope.deleteUrl = $scope.path + "delete/";
    $scope.getListUrl = $scope.path + "getdatalist";
    $scope.employeeUrl = "Accounts/BudgetMaster/GetAllEmployee";

    $scope.plantList = [];
    cboService.getCboPlantByCompanyGroup(null, function (result) {
        $scope.plantList = result;
    });

    $scope.CatList = [{ Value: 'Personal', Text: 'Personal' }, { Value: 'Official', Text: 'Official' }, { Value: 'Both', Text: 'Both' }];

    $scope.searchByList = [
        { value: "Sequence", name: "Sequence" },
        { value: "Code", name: "Code" },
        { value: "ShortName", name: "Short Name" },
        { value: "StandardName", name: "Standard Name" },
        { value: "UserName", name: "User Name" },
        { value: "Category", name: "Category" },
        { value: "SubCategory", name: "Sub Category" },
        { value: "ResponsiblePersonId", name: "Responsible Person Id" }
    ];
    $rootScope.parameters = { searchBy: "Sequence", search: "" };

    $scope.getData = function () {
        $http({
            method: "POST",
            url: $scope.getListUrl,
            data: { column: $rootScope.parameters.searchBy, value: $rootScope.parameters.search },
            dataType: "JSON"
        }).then(function (response) {
            $scope.gatePassReasonMasters = response.data;
        }, function () {
            ShowResult(commonMessage.NetworkError, "failure");
        });
    };
    $scope.getData();

    function newItem() {
        return {
            Id: null,
            Sequence: 0,
            Code: null,
            ShortName: null,
            StandardName: null,
            UserName: null,
            Category: null,
            SubCategory: null,
            PlantId: null,
            ResponsiblePersonId: null
        };
    }
    $scope.gatePassReasonMaster = newItem();

    $scope.GetSequence = function () {
        cboService.getSequence($scope.path + "getautosequence", function (result) {
            $scope.gatePassReasonMaster.Sequence = result;
        });
    };
    $scope.GetSequence();

    $scope.Get = function (id, index) {
        $scope.index = index;
        $scope.gatePassReasonMaster = angular.copy($scope.gatePassReasonMasters[index]);
        $scope.gatePassReasonMaster.AddedDate = $filter("dateFilter")($scope.gatePassReasonMaster.AddedDate);
        $scope.gatePassReasonMaster.UpdatedDate = $filter("dateFilter")($scope.gatePassReasonMaster.UpdatedDate);
        $scope.Action = "Update";
        if (!$rootScope.isCollapsed) {
            $rootScope.toggle();
        }
    };

    $scope.Save = function () {
        $scope.$broadcast("show-errors-check-validity");
        if ($scope.gatePassReasonMasterForm.$valid) {
            var url = $scope.Action === "Save" ? $scope.saveUrl : $scope.updateUrl;
            $http({
                method: "POST",
                url: url,
                data: {
                    'data': $scope.gatePassReasonMaster
                },
                dataType: "JSON"
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, "failure");
                }
                else {
                    ShowResult(response.data.Message, "success");
                    $scope.getData();
                    ClearFields(response.data.Sequence);
                }
            }, function errorCallback() {
                ShowResult(commonMessage.NetworkError, "failure");
            });
        }
        return true;
    };

    $scope.Delete = function () {
        if (!baseService.isUndefinedOrNull($scope.gatePassReasonMaster.Id)) {
            $http({
                method: "POST",
                url: $scope.deleteUrl + $scope.gatePassReasonMaster.Id,
                dataType: "JSON"
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, "failure");
                }
                else {
                    ShowResult(response.data.Message, "success");
                    $scope.getData();
                    ClearFields(response.data.Sequence);
                    $scope.GetSequence();
                }
            }, function errorCallback() {
                ShowResult(commonMessage.NetworkError, "failure");
            });
        }
        else {
            ShowResult(commonMessage.primaryKeyNullMessage, "failure");
        }
        return true;
    };

    $scope.Clear = function () {
        ClearFields();
        $scope.GetSequence();
        return true;
    };

    function ClearFields(seq) {
        $scope.Action = "Save";
        $scope.index = -1;
        $scope.gatePassReasonMaster = newItem();
        if (seq !== undefined && seq !== null) {
            $scope.gatePassReasonMaster.Sequence = seq;
        }
    }

    $scope.employeeList = [];
    $scope.employeeIndex = -1;
    $scope.selectedEmployee = null;
    $scope.searchEmployeeByList = [
        {
            "name": "Employee Code",
            "value": "EmployeeCode"
        },
        {
            "name": "First Name",
            "value": "FirstName"
        },
        {
            "name": "MiddleName",
            "value": "MiddleName"
        },
        {
            "name": "LastName",
            "value": "LastName"
        },
        {
            "name": "Employee Name",
            "value": "EmployeeName"
        }
    ];

    $scope.employeeParameters = {
        limit: 10,
        offset: 0,
        order: "asc",
        sort: "EmployeeCode, FirstName, MiddleName, LastName ",
        searchBy: "EmployeeCode",
        pageSize: 10,
        total_count: 0,
        search: null,
        serverPagination: true
    };

    $scope.showEmployeeListPopUp = function () {
        if (baseService.isUndefinedOrNull($scope.gatePassReasonMaster.PlantId)) {
            ShowResult("Please select plant.", "failure");
            return;
        }
        $scope.getEmployeeData = function (pageno) {
            $scope.employeeParameters.PlantId = $scope.gatePassReasonMaster.PlantId;
            baseService.paginationBase($scope.employeeUrl, pageno, $scope.employeeParameters)
                .then(function (result) {
                    $scope.employeeList = result.Rows;
                    $scope.employeeParameters.total_count = result.Total;
                }, function () {
                    ShowResult(commonMessage.NetworkError, "failure");
                }).finally(function () {
                });
        };
        angular.element(document.querySelector("#employeePopUp")).modal("show");
        $scope.getEmployeeData();
    };

    $scope.selectEmployeePopUp = function (index, id) {
        $scope.employeeIndex = index;
        $scope.selectedEmployee = id;
    };

    $scope.hidePartyPopUp = function () {
        angular.element(document.querySelector("#employeePopUp")).modal("hide");
        $scope.employeeIndex = -1;
        $scope.selectedEmployee = null;
    };

    $scope.closeEmployeePopUp = function () {
        if ($scope.employeeIndex !== -1) {
            var employee = $scope.employeeList[$scope.employeeIndex];
            $scope.gatePassReasonMaster.EmployeeName = employee.EmployeeCode + " - " + employee.EmployeeName;
            $scope.gatePassReasonMaster.ResponsiblePersonId = employee.SystemId;
        }
        $scope.hidePartyPopUp();
    };
}
