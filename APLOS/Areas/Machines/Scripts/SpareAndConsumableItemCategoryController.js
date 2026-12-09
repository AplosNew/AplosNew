'use strict';
SpareAndConsumableItemCategoryController.$inject = ['cboService', 'commonMessage', '$scope', '$rootScope', 'baseService', '$routeParams', '$location', '$http', '$filter'];
function SpareAndConsumableItemCategoryController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    
    $scope.CatAction = 'Save';
    $scope.CatModelList = [];
    $scope.path = 'Machines/SpareAndConsumableItemManagement/';
    $scope.saveUrl = $scope.path + 'CreateCategory';
    $scope.deleteUrl = $scope.path + 'DeleteCategory/';

    $scope.searchByRP = "UserName"; $scope.search = "";
    $scope.searchByRList = [{ value: 'Id', name: "Id" }, { value: 'Category', name: "Category" }, { value: 'SubCategory', name: "SubCategory" }, { value: 'ItemStandardName', name: "Item Standard Name" }, { value: 'UserName', name: "User Name" }, { value: 'Remarks', name: "Remarks" }];


    $scope.getRPData = function () {
        $http({
            method: 'POST',
            url: $scope.path + "GetCategoryList",
            data: { column: $scope.searchByRP, value: $scope.searchRP },
            dataType: 'JSON'
        }).then(function successCallback(response) {          
            $scope.CatModelList = response.data;
        });
    }
    $scope.getRPData();

    $scope.ModelTemp = {
        Id: null,
        Sequence: 0,
        Code: null,
        ShortName: null,
        StandardName: null,
        UserName: null,
        Description: null,
        Remarks: null,
        Active: true
    };
    $scope.RPCategoryNew = Object.assign({}, $scope.ModelTemp);

    $scope.MachineCategoryList = [];
    $scope.GetMachineCategoryCbo = function () {
        $scope.MachineCategoryList = [];
        $http.get('Machines/MachineCategory/GetMachineCategoryCbo')
            .then(function (response) {
                $scope.MachineCategoryList = response.data;
            });
    };
    $scope.GetMachineCategoryCbo();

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

    $scope.selectEmployee = function (obj) {
        $scope.RPCategoryNew.ResponsiblePersonId = obj.data.SystemId;
        $scope.RPCategoryNew.ResponsiblePerson = obj.data.EmployeeName;
        
        angular.element(document.querySelector('#popUp')).modal('hide');
    };


    $scope.closePopUp = function () {
        angular.element(document.querySelector('#popUp')).modal('hide');
    };


    $scope.GetCategory = function (args) {
        $scope.RPCategoryNew = Object.assign({}, args.data);
        $scope.CatAction = 'Update';
        if (!$rootScope.isCollapsed) {
            $rootScope.toggle();
        }
    };

    $scope.SaveCategory = function () {
        $scope.$broadcast('show-errors-check-validity');
        if ($scope.RPCategoryNewForm.$valid) {
            $http({
                method: 'POST',
                url: $scope.saveUrl,
                data: { 'data': $scope.RPCategoryNew },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    RPClearFields();
                    $scope.getRPData();

                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            }

        }
    };

    $scope.DeleteCategory = function () {
        if (!baseService.isUndefinedOrNull($scope.RPCategoryNew.Id)) {
            $http({
                method: 'POST',
                url: $scope.deleteUrl + $scope.RPCategoryNew.Id,
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    RPClearFields();
                    $scope.getRPData();
                }
                function errorCallBack(response) {
                    ShowResult(response.data.Message, 'failure');
                }
            });
        }
    };

    $scope.ClearRPCat = function () {
        RPClearFields();
        return true;
    };

    function RPClearFields() {
        $scope.CatAction = 'Save';
        $scope.RPCategoryNew = Object.assign({}, $scope.ModelTemp);
    }
}