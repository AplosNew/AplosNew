'use strict';
MachineandEquipmentHelpDeskController.$inject = ["commonMessage", "$scope", "$rootScope", "baseService", "$routeParams", "$location", "$http", "$filter", "$window", "$controller"];
function MachineandEquipmentHelpDeskController(commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter, $window, $controller) {
    $rootScope.title = "Machine and Equipment HelpDesk";
    $scope.Action = 'Save';

    $scope.path = 'Machines/MachineandEquipmentHelpDesk/';
    $scope.saveUrl = $scope.path + 'CreateMachineandEquipmentHelpDesk';
    $scope.deleteUrl = $scope.path + 'Delete/';
    $controller('RPCategoryController', { $scope: $scope, $http: $http });

    $scope.tab = 1;
    $scope.setTab = function (newTab) {
        $scope.tab = newTab;
    };
    $scope.isSet = function (tabNum) {
        return $scope.tab === tabNum;
    };


    $scope.tab2 = 1;
    $scope.setTab2 = function (newTab) {
        $scope.tab2 = newTab;
    };
    $scope.isSet2 = function (tabNum) {
        return $scope.tab2 === tabNum;
    };


    $scope.searchDIBy = "Category"; $scope.searchDI = "";
    $scope.searchByDIList = [{ value: 'Id', name: "Id" }, { value: 'Category', name: "Category" }, { value: 'IssueType', name: "Issue" }, { value: 'CriticalityLevel', name: "CriticalityLevel" }, { value: 'ResponsiblePerson', name: "ResponsiblePerson" }, { value: 'Remarks', name: "Remarks" }];

    $scope.CriticalityLevelList = [{ Value: 'Critical', Text: "Critical" }, { Value: 'Normal', Text: "Normal" }];
    $scope.MachineandEquipmentHelpDesks = [];
    $scope.getData = function () {
        $http({
            method: 'POST',
            url: $scope.path + "GetMachineandEquipmentHelpDeskDataList",
            data: { column: $scope.searchDIBy, value: $scope.searchDI },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.MachineandEquipmentHelpDesks = response.data;
        });
    }
    $scope.getData();

    $scope.MachineandEquipmentHelpDesk = {
        Id: null,
        Category: null,
        ResolveTime: null,
        CriticalityLevel: null,
        IssueType: null,
        HandleTime: null,
        Remarks: null,
        MachineCategoryId: null,
        Active: true
    };
    $scope.MachineandEquipmentHelpDeskNew = Object.assign({}, $scope.MachineandEquipmentHelpDesk);



    $scope.MachineCategoryList = [];
    $scope.GetMachineCategoryCbo = function () {
        $scope.MachineCategoryList = [];
        $http.get('Machines/MachineCategory/GetMachineCategoryCbo')
            .then(function (response) {
                $scope.MachineCategoryList = response.data;
            });
    };
    $scope.GetMachineCategoryCbo();

    $scope.RPCategoryCboList = [];
    $scope.GetRPCategoryCbo = function () {
        $scope.RPCategoryCboList = [];
        $http.get('Machines/MachineandEquipmentHelpDesk/GetRPCategoryCbo')
            .then(function (response) {
                $scope.RPCategoryCboList = response.data;
            });
    };

    $scope.Get = function (data) {
        $scope.MachineandEquipmentHelpDeskNew = Object.assign({}, data.data);
        $scope.GetMEHDResPersonList();
        $scope.Action = 'Update';
        if (!$rootScope.isCollapsed) {
            $rootScope.toggle();
        }
    };

    $scope.Save = function () {
        $scope.$broadcast('show-errors-check-validity');
        if ($scope.ModelNewForm.$valid) {
            $http({
                method: 'POST',
                url: 'Machines/MachineandEquipmentHelpDesk/Create',
                data: { 'data': $scope.MachineandEquipmentHelpDeskNew },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    ClearFields();
                    $scope.getData();

                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            }

        }
    };
    $scope.Delete = function () {
        if (!baseService.isUndefinedOrNull($scope.MachineandEquipmentHelpDeskNew.Id)) {
            $http({
                method: 'POST',
                url: $scope.deleteUrl + $scope.MachineandEquipmentHelpDeskNew.Id,
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.getData();
                    ClearFields();
                }
                function errorCallBack(response) {
                    ShowResult(response.data.Message, 'failure');
                }
            });
        }
    };

    $scope.Clear = function () {
        ClearFields();
        return true;
    };

    function ClearFields() {
        $scope.Action = 'Save';
        $scope.MachineandEquipmentHelpDesk = {
            Id: null,
            Category: null,
            ResolveTime: null,
            CriticalityLevel: null,
            IssueType: null,
            HandleTime: null,
            Remarks: null,
            MachineCategoryId: null
        };
        $scope.MachineandEquipmentHelpDeskNew = Object.assign({}, $scope.MachineandEquipmentHelpDesk);
        $scope.MEHDResponsiblePersonList = [];
    }

    //#region RP

    $scope.searchBy = "EmployeeCode"; $scope.search = "";
    $scope.searchByList = [{ value: 'SystemId', name: "SystemId" }, { value: 'EmployeeCode', name: "Employee Code" }, { value: 'EmployeeName', name: "Employee Name" }, { value: 'Department', name: "Department" }, { value: 'LegalDesignation', name: "Designation" }];


    $scope.getPopUpData = function () {
        angular.element(document.querySelector('#employeeNewPopUp')).modal('show');
    }

    $scope.closeEmployeePopUp = function () {
        MakeRPData();
        angular.element(document.querySelector('#employeeNewPopUp')).modal('hide');
    }

    $scope.refreshTemplateRPemployee = function (args) {
        $("#headRPchk").ejCheckBox({ "change": CheckBoxSelectAllRPEmployeeWise });
    };

    function CheckBoxSelectAllRPEmployeeWise(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridRPE").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.ResponsiblePersonList.length; i++) {
                $scope.ResponsiblePersonList[i].Selected = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].CheckBoxSelect = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridRPE").data("ejGrid");
        gridObj.refreshContent();
    };

    $scope.MEHDResponsiblePersonList = [];
    function MakeRPData() {
        for (var i = 0; i < $scope.ResponsiblePersonList.length; i++) {
            if ($scope.ResponsiblePersonList[i].Selected == true) {
                if (checkExists($scope.MEHDResponsiblePersonList, $scope.ResponsiblePersonList[i].EmpSystemId) === false) {
                    var ob = {};
                    ob.Id = -(Math.floor(Math.random() * 1000000) + 1);
                    ob.MachineandEquipmentHelpDeskId = $scope.MachineandEquipmentHelpDeskNew.Id;
                    ob.EmpSystemId = $scope.ResponsiblePersonList[i].EmpSystemId;
                    ob.EmployeeCode = $scope.ResponsiblePersonList[i].EmployeeCode;
                    ob.EmployeeName = $scope.ResponsiblePersonList[i].EmployeeName;
                    ob.LegalDesignation = $scope.ResponsiblePersonList[i].LegalDesignation;
                    ob.Department = $scope.ResponsiblePersonList[i].Department;
                    ob.Company = $scope.ResponsiblePersonList[i].Company;
                    ob.Plant = $scope.ResponsiblePersonList[i].Plant;
                    ob.Section = $scope.ResponsiblePersonList[i].Section;
                    ob.SubSection = $scope.ResponsiblePersonList[i].SubSection;
                    ob.Line = $scope.ResponsiblePersonList[i].Line;

                    $scope.MEHDResponsiblePersonList.push(ob);
                    ob = {};
                }
                else {
                    ShowResult('Employee Code " ' + $scope.ResponsiblePersonList[i].EmployeeCode + '" already exists.');
                }
            }
        }
        $scope.SaveRPEmployee();
    }


    $scope.SaveRPEmployee = function () {
        try {
            if (baseService.arrayLength($scope.MEHDResponsiblePersonList) < 0) {
                throw "Select Employee.";
            }
            if (baseService.isUndefinedOrNull($scope.MachineandEquipmentHelpDeskNew.Id)) {
                throw "Select Header data first.";
            }

            $http({
                method: 'POST',
                url: 'Machines/MachineandEquipmentHelpDesk/CreateMEHDResPerson',
                data: { 'data': $scope.MEHDResponsiblePersonList, 'masterId': $scope.MachineandEquipmentHelpDeskNew.Id },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetMEHDResPersonList();
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };


    $scope.GetMEHDResPersonList = function () {
        $http({
            method: 'GET',
            url: 'Machines/MachineandEquipmentHelpDesk/GetMEHDResPersonList?masterId=' + $scope.MachineandEquipmentHelpDeskNew.Id
        }).then(function successCallback(response) {
            $scope.MEHDResponsiblePersonList = response.data;

        });
    };

    $scope.message_confirmation = "";
    $scope.removeRPEmp = function (data) {
        $scope.rprunobj = data.data;
        $scope.message_confirmation = 'Are you sure want to delete [ ' + $scope.rprunobj.EmployeeCode + ' ]';
        angular.element(document.querySelector('#confirmRunRPDelPopUp')).modal('show');
    };
    $scope.DeleteMEHDResPerson = function () {
        if (!baseService.isUndefinedOrNull($scope.rprunobj.Id)) {
            $http({
                method: 'POST',
                url: 'Machines/MachineandEquipmentHelpDesk/DeleteMEHDResPerson?id=' + $scope.rprunobj.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetMEHDResPersonList();
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }

    };

    // #endregion RP

    // #region RPSetting

    $scope.ResponsiblePersonList = [];
    $scope.popUpDataList = [];
    $scope.getEmpPopUpData = function () {
        try {
            $scope.popUpDataList = [];
            $http({
                method: 'GET',
                url: 'employees/authorizationconfig/getallemployeedata'

            }).then(function successCallback(response) {
                $scope.popUpDataList = response.data;
            });
            angular.element(document.querySelector('#popUp')).modal('show');
        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.refreshTemplateemployee = function (args) {
        $("#headchk").ejCheckBox({ "change": CheckBoxSelectAllEmolyeeWise });
    };

    function CheckBoxSelectAllEmolyeeWise(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridPopUp").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.popUpDataList.length; i++) {
                $scope.popUpDataList[i].Flag = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].CheckBoxSelect = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridPopUp").data("ejGrid");
        gridObj.refreshContent();
    };

    function MakeData() {
        for (var i = 0; i < $scope.popUpDataList.length; i++) {
            if ($scope.popUpDataList[i].Flag == true) {
                if (checkExists($scope.ResponsiblePersonList, $scope.popUpDataList[i].SystemId) === false) {
                    var ob = {};
                    ob.Id = -(Math.floor(Math.random() * 1000000) + 1);
                    ob.EmpSystemId = $scope.popUpDataList[i].SystemId;
                    ob.EmployeeCode = $scope.popUpDataList[i].EmployeeCode;
                    ob.EmployeeName = $scope.popUpDataList[i].EmployeeName;
                    ob.LegalDesignation = $scope.popUpDataList[i].LegalDesignation;
                    ob.Department = $scope.popUpDataList[i].Department;
                    ob.Company = $scope.popUpDataList[i].Company;
                    ob.Plant = $scope.popUpDataList[i].Plant;
                    ob.Section = $scope.popUpDataList[i].Section;
                    ob.SubSection = $scope.popUpDataList[i].SubSection;
                    ob.Line = $scope.popUpDataList[i].Line;

                    $scope.ResponsiblePersonList.push(ob);
                    ob = {};
                }
                else {
                    ShowResult('Employee Code " ' + $scope.popUpDataList[i].EmployeeCode + '" already exists.');
                }
            }
        }

    }

    function checkExists(list, id) {
        for (var i = 0; i < list.length; i++) {
            if (list[i].EmpSystemId === id) {
                return true;
            }
        }
        return false;
    }

    $scope.SaveEmployee = function () {
        try {
            if (baseService.arrayLength($scope.ResponsiblePersonList) < 0) {
                throw "Select Employee.";
            }
            $http({
                method: 'POST',
                url: 'Machines/MachineandEquipmentHelpDesk/CreateResPerson',
                data: { 'data': $scope.ResponsiblePersonList },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.getSavedEmpData();
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.closePopUp = function () {
        MakeData();
        $scope.SaveEmployee();
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    $scope.getSavedEmpData = function () {
        $http({
            method: 'GET',
            url: 'Machines/MachineandEquipmentHelpDesk/GetResPersonList'
        }).then(function successCallback(response) {
            $scope.ResponsiblePersonList = response.data;

        });
    };
    $scope.getSavedEmpData();

    $scope.message_confirmation = "";
    $scope.removeEmp = function (data) {
        $scope.runobj = data.data;
        $scope.message_confirmation = 'Are you sure want to delete [ ' + $scope.runobj.EmployeeCode + ' ]';
        angular.element(document.querySelector('#confirmRunDelPopUp')).modal('show');
    };
    $scope.DeleteEmployee = function () {
        if (!baseService.isUndefinedOrNull($scope.runobj.Id)) {
            $http({
                method: 'POST',
                url: 'Machines/MachineandEquipmentHelpDesk/DeleteResPerson?id=' + $scope.runobj.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.getSavedEmpData();
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }

    };

    $scope.SaveRow = function (data) {
        $http({
            method: 'POST',
            url: "Machines/MachineandEquipmentHelpDesk/UpdateResPerson",
            data: { 'data': data.data },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, 'failure');
            }
            else {
                ShowResult(response.data.Message, 'success');
                $scope.getSavedEmpData();

            }
        }), function errorCallBack(response) {
            ShowResult(response.data.Message, 'failure');
        }
    };
    // #endregion checkbox all

};

