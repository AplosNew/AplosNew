'use strict';
OrderUserTaskManagementController.$inject = ['cboService', 'commonMessage', '$scope', '$rootScope', 'baseService', '$routeParams', '$location', '$http', '$filter'];
function OrderUserTaskManagementController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    $rootScope.title = 'Order User Task Management';
    $scope.ModelList = [];
    $scope.Action = 'Save';
    $scope.path = 'TaskManagement/OrderUserTaskManagement/';
    $scope.getListUrl = $scope.path + 'getlist';
    $scope.saveUrl = $scope.path + 'create';
    $scope.deleteUrl = $scope.path + 'delete/';
    $scope.searchBy = "UserName"; $scope.search = "";
    $scope.searchByList = [{ value: 'Id', name: "Id" }, { value: 'UserName', name: "User Name" }, { value: 'Remarks', name: "Remarks" }];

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

    $scope.getData = function () {
        $http({
            method: 'POST',
            url: $scope.path + "GetList",
            data: { column: $scope.searchBy, value: $scope.search },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.ModelList = response.data;
        });
    }
    $scope.getData();

    $scope.ModelTemp = {
        Id: null,
        UserName: null,
        StartDate: null,
        ClosingDate: null,
        ResponsiblePersonId: null,
        Remarks: null,
        Active: true
    };
    $scope.ModelNew = Object.assign({}, $scope.ModelTemp);

    //#region Emp Select 
    $scope.popUpDataList = [];
    $scope.getEmpPopUpData = function () {
        try {

            if ($scope.popUpDataList.length == 0) {
                $http({
                    method: 'GET',
                    url: 'employees/authorizationconfig/getallemployeedata'

                }).then(function successCallback(response) {
                    $scope.popUpDataList = response.data;
                });
            }
            angular.element(document.querySelector('#popUp')).modal('show');
        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.selectEmployee = function (obj) {
        $scope.ModelNew.ResponsiblePersonId = obj.data.SystemId;
        $scope.ModelNew.ResponsiblePerson = obj.data.EmployeeName;
        angular.element(document.querySelector('#popUp')).modal('hide');
    };


    $scope.closePopUp = function () {
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    //#endregion 

    $scope.Get = function (args) {
        $scope.ModelNew = Object.assign({}, args.data);
        $scope.GetOrderUserSelectedTaskMaster();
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
                url: $scope.saveUrl,
                data: { 'data': $scope.ModelNew },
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
        if (!baseService.isUndefinedOrNull($scope.ModelNew.Id)) {
            $http({
                method: 'POST',
                url: $scope.deleteUrl + $scope.ModelNew.Id,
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

    function ClearFields(seq) {
        $scope.Action = 'Save';
        $scope.ModelNew = Object.assign({}, $scope.ModelTemp);
    }



    //#region OrderUserTask

    $scope.SelectedTaskMasterList = [];
    $scope.GetSavedOrderUserTaskMaster = function () {
        $http({
            method: 'Get',
            url: $scope.path + "GetSavedOrderUserTaskMaster",
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.SelectedTaskMasterList = response.data;
        });
    }
    $scope.GetSavedOrderUserTaskMaster();

    $scope.TaskDataList = [];
    $scope.GetOrderUserTaskMaster = function () {
        $http({
            method: 'Get',
            url: $scope.path + "GetOrderUserTaskMaster",
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.TaskDataList = response.data;
        });
        angular.element(document.querySelector('#taskpopUp')).modal('show');
    }


    $scope.closeTaskPopUp = function () {
        MakeData();
        angular.element(document.querySelector('#taskpopUp')).modal('hide');
    }

    $scope.refreshTemplateTask = function (args) {
        $("#headchk").ejCheckBox({ "change": CheckBoxSelectAllTask });
    };

    function CheckBoxSelectAllTask(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridTask").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.TaskDataList.length; i++) {
                $scope.TaskDataList[i].Selected = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].CheckBoxSelect = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridTask").data("ejGrid");
        gridObj.refreshContent();
    };

    function MakeData() {
        for (var i = 0; i < $scope.TaskDataList.length; i++) {
            if ($scope.TaskDataList[i].Selected == true) {
                if (checkExists($scope.SelectedTaskMasterList, $scope.TaskDataList[i].Id) === false) {
                    var ob = {};
                    ob.Id = -(Math.floor(Math.random() * 1000000) + 1);
                    ob.TaskType = $scope.TaskDataList[i].TaskType;
                    ob.TaskDescription = $scope.TaskDataList[i].TaskDescription;
                    ob.TaskPriority = $scope.TaskDataList[i].TaskPriority;
                    ob.TaskCategory = $scope.TaskDataList[i].TaskCategory;
                    ob.TaskDetailDescription = $scope.TaskDataList[i].TaskDetailDescription;
                    ob.TaskManagerMasterId = $scope.TaskDataList[i].Id;
                    $scope.SelectedTaskMasterList.push(ob);
                    ob = {};
                }

            }
        }
        $scope.SaveTask();
    }

    function checkExists(list, id) {
        for (var i = 0; i < list.length; i++) {
            if (list[i].TaskManagerMasterId === id) {
                return true;
            }
        }
        return false;
    }

    $scope.SaveTask = function () {
        try {
            $http({
                method: 'POST',
                url: $scope.path + 'CreateOrderUserTaskMaster',
                data: { 'data': $scope.SelectedTaskMasterList },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetSavedOrderUserTaskMaster();
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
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


    $scope.MEHDResponsiblePersonList = [];
    // #endregion RP

    //#region User Task
    $scope.GetOrderUserSelectedTaskMasterPopUp = function () {
        angular.element(document.querySelector('#usertaskpopUp')).modal('show');
    }

    $scope.UserSelectedTaskMasterList = [];
    $scope.GetOrderUserSelectedTaskMaster = function () {
        $http({
            method: 'Get',
            url: $scope.path + "GetOrderUserSelectedTaskMaster?masterId=" + $scope.ModelNew.Id,
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.UserSelectedTaskMasterList = response.data;
            $scope.GetSalesOrderUserTask();
        });
    }


    $scope.closeUserTaskPopUp = function () {
        MakeUserData();
        angular.element(document.querySelector('#usertaskpopUp')).modal('hide');
    }

    $scope.refreshTemplateUserTask = function (args) {
        $("#headuserchk").ejCheckBox({ "change": CheckBoxSelectAllUserTask });
    };

    function CheckBoxSelectAllUserTask(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridUserTask").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.SelectedTaskMasterList.length; i++) {
                $scope.SelectedTaskMasterList[i].Selected = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].CheckBoxSelect = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridUserTask").data("ejGrid");
        gridObj.refreshContent();
    };
    $scope.UserSelectedTaskMasterList = [];
    function MakeUserData() {
        for (var i = 0; i < $scope.SelectedTaskMasterList.length; i++) {
            if ($scope.SelectedTaskMasterList[i].Selected == true) {
                if (checkExists($scope.UserSelectedTaskMasterList, $scope.SelectedTaskMasterList[i].TaskManagerMasterId) === false) {
                    var ob = {};
                    ob.Id = -(Math.floor(Math.random() * 1000000) + 1);
                    ob.OrderUserTaskManagementMasterId = $scope.ModelNew.Id;
                    ob.TaskType = $scope.SelectedTaskMasterList[i].TaskType;
                    ob.TaskDescription = $scope.SelectedTaskMasterList[i].TaskDescription;
                    ob.TaskPriority = $scope.SelectedTaskMasterList[i].TaskPriority;
                    ob.TaskCategory = $scope.SelectedTaskMasterList[i].TaskCategory;
                    ob.TaskDetailDescription = $scope.SelectedTaskMasterList[i].TaskDetailDescription;
                    ob.TaskManagerMasterId = $scope.SelectedTaskMasterList[i].TaskManagerMasterId;
                    $scope.UserSelectedTaskMasterList.push(ob);
                    ob = {};
                }

            }
        }
        $scope.SaveUserTask();
    }

    $scope.SaveUserTask = function () {
        try {
            $http({
                method: 'POST',
                url: $scope.path + 'CreateOrderTaskMaster',
                data: { 'data': $scope.UserSelectedTaskMasterList, 'masterId': $scope.ModelNew.Id },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetOrderUserSelectedTaskMaster();
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };
    //#endregion User Task





    $scope.SelectedSalesOrderList = [];
    $scope.SalesOrderList = [];
    $scope.getSalesOrderByProdOrderList = function () {
        try {
            $http({
                method: 'GET',
                url: $scope.path + 'GetSalesOrderList'
            }).then(function successCallback(response) {
                $scope.SalesOrderList = response.data;
                angular.element(document.querySelector('#SOPopUp')).modal('show');
            });
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.refreshTemplateSO = function (args) {
        $("#soheadchk").ejCheckBox({ "change": CheckBoxSelectAllSO });
    };

    function CheckBoxSelectAllSO(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridSOItems").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.SalesOrderList.length; i++) {
                $scope.SalesOrderList[i].SOFlag = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].CheckBoxSelect = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridSOItems").data("ejGrid");
        gridObj.refreshContent();
    };

    $scope.selectedSalesOrderList = [];
    $scope.closeSOPopup = function () {
        try {
            for (var i = 0; i < $scope.SalesOrderList.length; i++) {
                var getRow = $filter("filter")($scope.selectedSalesOrderList, { "selectedSalesOrderList": $scope.SalesOrderList[i].SalesOrderId, "FirstCharacteristicsValueId": $scope.SalesOrderList[i].FirstCharacteristicsValueId });
                if (getRow.length == 0) {
                    if ($scope.SalesOrderList[i].SOFlag == true) {
                        var ob = {};
                        ob.SalesOrderId = $scope.SalesOrderList[i].SalesOrderId;
                        ob.FirstCharacteristicsValueId = $scope.SalesOrderList[i].FirstCharacteristicsValueId;

                        if (checkExistSOList($scope.selectedSalesOrderList, ob.SalesOrderId) === false) {
                            ob.Id = $scope.SalesOrderList[i].Id == null ? Math.floor(Math.random() * 9) - 10 : $scope.SalesOrderList[i].Id;
                            ob.SalesOrderId = $scope.SalesOrderList[i].SalesOrderId;
                            ob.FirstCharacteristicsValueId = $scope.SalesOrderList[i].FirstCharacteristicsValueId;
                            ob.Remarks = $scope.SalesOrderList[i].Remarks;
                            ob.OrderUserTaskManagementMasterId = $scope.ModelNew.Id;
                            $scope.selectedSalesOrderList.push(ob);
                        }
                    }
                }
            }
            $scope.SaveSOMap();
            angular.element(document.querySelector('#SOPopUp')).modal('hide');
        } catch (e) {
            ShowResult(e, 'failure', 'SOPopUp');
        }
    }


    function checkExistSOList(list, SalesOrderId) {
        for (var i = 0; i < list.length; i++) {
            if (list[i].SalesOrderId === SalesOrderId) {
                return true;
            }
        }
        return false;
    }


    $scope.SaveSOMap = function () {
        try {

            if (baseService.arrayLength($scope.selectedSalesOrderList) == 0) {
                throw "Select Sales Order.";
            }

            $http({
                method: 'POST',
                url: $scope.path +'CreateSOMap',
                data: { 'datalist': $scope.selectedSalesOrderList, 'masterId': $scope.ModelNew.Id },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetSalesOrderUserTask();
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.selectedSalesOrderList = [];
    $scope.GetSalesOrderUserTask = function () {
        $http({
            method: 'Get',
            url: $scope.path + "GetSalesOrderUserTaskList?masterId=" + $scope.ModelNew.Id,
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.selectedSalesOrderList = response.data;
        });
    }


}