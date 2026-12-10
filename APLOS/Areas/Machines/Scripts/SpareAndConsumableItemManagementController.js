'use strict';
SpareAndConsumableItemManagementController.$inject = ["cboService","commonMessage", "$scope", "$rootScope", "baseService", "$routeParams", "$location", "$http", "$filter", "$window", "$controller"];
function SpareAndConsumableItemManagementController(cboService,commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter, $window, $controller) {
    $rootScope.title = "Spare & Consumable Item Master";
    $scope.Action = 'Save';

    $scope.path = 'Machines/SpareAndConsumableItemManagement/';
    $scope.saveUrl = $scope.path + 'CreateSpareAndConsumableItemManagement';
    $scope.deleteUrl = $scope.path + 'Delete/';
    $controller('SpareAndConsumableItemCategoryController', { $scope: $scope, $http: $http });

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
    $scope.SpareAndConsumableItemManagements = [];
    $scope.getData = function () {
        $http({
            method: 'POST',
            url: $scope.path + "GetSpareAndConsumableItemManagementDataList",
            data: { column: $scope.searchDIBy, value: $scope.searchDI },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.SpareAndConsumableItemManagements = response.data;
        });
    }
   $scope.getData();

    $scope.Model = {
        Id: null,
        PlantId: null,
        EntityId: null,
        CategoryId: null,
        Item: null,
        ItemCode: null,
        ItemDetail: null,
        UOMId: null,
        MinInventoryLevel: null,
        MonthlyConsumption: null,
        LeadTime: null,
        RateUnit: null,
        IsMCApplicable: false,
        Remarks: null
    };
    $scope.ModelNew = Object.assign({}, $scope.Model);

    $scope.plantList = [];
    $scope.getPlantCbo = function () {
        cboService.getCboPlantByCompany($window.CompanyId, function (response) {
            $scope.plantList = response;
        });
    };
    $scope.getPlantCbo();

    $scope.entityList = [];
    $scope.getEntityCbo = function () {
        cboService.getCboProductionEntitiesByPlant($scope.ModelNew.PlantId, function (result) {
            $scope.entityList = result;
        });
    };

    $scope.UOMList = [];
    cboService.getUoMCbo(function (response) {
        $scope.UOMList = response;
    });

    $scope.CategoryList = [];
    $scope.GetCategoryCbo = function () {
        $scope.MachineCategoryList = [];
        $http.get('Machines/SpareAndConsumableItemManagement/GetCategoryCbo')
            .then(function (response) {
                $scope.CategoryList = response.data;
            });
    };
    $scope.GetCategoryCbo();

    $scope.Get = function (data) {
        $scope.ModelNew = Object.assign({}, data.data);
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
                url: 'Machines/SpareAndConsumableItemManagement/Create',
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
        $scope.Model = {
            Id: null,
            PlantId: null,
            EntityId: null,
            CategoryId: null,
            Item: null,
            ItemCode: null,
            ItemDetail: null,
            UOMId: null,
            MinInventoryLevel: null,
            MonthlyConsumption: null,
            LeadTime: null,
            RateUnit: null,
            IsMCApplicable: false,
            Remarks: null
        };
        $scope.ModelNew = Object.assign({}, $scope.Model);
    }


};

