'use strict';
SpareAndConsumableTransationController.$inject = ['cboService', 'commonMessage', '$scope', '$rootScope', 'baseService', '$routeParams', '$location', '$http', '$filter'];
function SpareAndConsumableTransationController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    $rootScope.title = 'Spare & Consumable Transation';
    $scope.Action = 'Save';
    $scope.ModelList = [];
    $scope.path = 'Materials/SpareAndConsumableItemManagement/';
    $scope.getListUrl = $scope.path + 'GetTransationList';
    $scope.saveUrl = $scope.path + 'createTransation';
    $scope.deleteUrl = $scope.path + 'deleteTransation/';
    baseService.init($scope.getListUrl);
    $scope.searchBy = "Purpose"; $scope.search = "";
    $scope.searchByList = [{ value: 'Id', name: "Id" }, { value: 'Purpose', name: "Purpose" }, { value: 'Remarks', name: "Remarks" }];


    $scope.getData = function () {
        $http({
            method: 'POST',
            url: $scope.path + "GetTransationList",
            data: { column: $scope.searchBy, value: $scope.search },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.ModelList = response.data;
        });
    }
   // $scope.getData();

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
    $scope.ModelNew = Object.assign({}, $scope.ModelTemp);

    $scope.PurposeList = [{ Value: 'Receive', Text: 'Receive' }, { Value: 'Issue', Text: 'Issue' }, { Value: 'Return', Text: 'Return' }, { Value: 'Reject', Text: 'Reject' }]
    $scope.UOMList = [];
    cboService.getUoMCbo(function (response) {
        $scope.UOMList = response;
    });

    //#region SO search

    $scope.recipeMaterialFilterList = [
        { 'name': 'Master Order No', 'value': 'MasterOrderNo' },
        { 'name': 'Buyer Order#', 'value': 'BuyerOrderNo' },
        { 'name': 'Own Order#', 'value': 'OwnOrderNo' },
        { 'name': 'Buyer Item#', 'value': 'BuyerReferenceNo' },
        { 'name': 'Own Item#', 'value': 'OwnReferenceNo' },
        {
            'name': 'Material',
            'value': 'MaterialMasterName'
        },
        {
            'name': 'Product Name',
            'value': 'ProductName'
        },
        {
            'name': 'Buyer',
            'value': 'Buyer'
        },
        {
            'name': 'Article',
            'value': 'Article'
        },
        {
            'name': 'Customer',
            'value': 'Customer'
        },
        {
            'name': 'Commitment Date',
            'value': 'CommitmentDate'
        },
        {
            'name': 'Destination',
            'value': 'DestinationName'
        },
        {
            'name': 'Shipment Mode',
            'value': 'ShipmentModeName'
        },
        {
            'name': 'PO Number',
            'value': 'PONumber'
        }
    ];

    $scope.recipeMaterialParameters = {
        limit: 10
        , offset: 0
        , order: 'asc'
        , sort: 'MaterialMasterName, ArticleName'
        , searchBy: 'MaterialMasterName'
        , pageSize: 10
        , total_count: 0
        , search: null
        , serverPagination: true
    };
    $scope.recipeMaterialList = [];
    $scope.recipeMaterialParameters.searchBy = "MaterialMasterName";
    $scope.recipeMaterialParameters.search = "";
    $scope.recipeMaterialPopUp = function () {
        angular.element(document.querySelector('#recipeMaterialPopUp')).modal('show');
        $scope.serachSoMaterial();

    };

    $scope.summaryRows = [{
        title: "Total Qty", summaryColumns: [{ summaryType: ej.Grid.SummaryType.Sum, displayColumn: "Qty", dataMember: "Qty", format: "{0:N0}" }],
        showCaptionSummary: true

    }];
    $scope.serachSoMaterial = function serachSoMaterial() {
        $http({
            method: 'GET',
            url: 'Materials/QuickInventory/GetSalesOrder'
        }).then(function successCallback(response) {
            $scope.recipeMaterialList = response.data;

        });
    }

    $scope.addRecipeMaterial = function (obj) {
        $scope.ModelNew.SalesOrderId = obj.data.SalesOrderId;
        angular.element(document.querySelector('#recipeMaterialPopUp')).modal('hide');
    };

    $scope.CloseRecipeMaterialPopUp = function () {
        angular.element(document.querySelector('#recipeMaterialPopUp')).modal('hide');
    };

    //#endregion

    //#region Emp Select 
    $scope.name = null;
    $scope.popUpDataList = [];
    $scope.getEmpPopUpData = function (name) {
        try {
            $scope.name = name;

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
        if ($scope.name == 'ReciveBy') {
            $scope.ModelNew.ReciveById = obj.data.SystemId;
            $scope.ModelNew.ReciveBy = obj.data.EmployeeName;
        }
        else if ($scope.name == 'IssueBy') {
            $scope.ModelNew.IssueById = obj.data.SystemId;
            $scope.ModelNew.IssueBy = obj.data.EmployeeName;
        }
        else if ($scope.name == 'IssueTo') {
            $scope.ModelNew.IssueToId = obj.data.SystemId;
            $scope.ModelNew.IssueTo = obj.data.EmployeeName;
        }
        else {
            $scope.ModelNew.ReturnById = obj.data.SystemId;
            $scope.ModelNew.ReturnBy = obj.data.EmployeeName;
        }
        angular.element(document.querySelector('#popUp')).modal('hide');
    };


    $scope.closePopUp = function () {
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    //#endregion 

    //#region CostingItem Select

    $scope.CostingItemList = [];
    $scope.GetCostingItem = function () {
        try {
            $scope.CostingItemList = [];
            $http({
                method: 'GET',
                url: 'Materials/QuickInventory/GetCostingItem'

            }).then(function successCallback(response) {
                $scope.CostingItemList = response.data;
            });
            angular.element(document.querySelector('#CostingItempopUp')).modal('show');
        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.selectCostingItem = function (obj) {
        $scope.ModelNew.CostingItemId = obj.data.Id;
        $scope.ModelNew.CostingItem = obj.data.UserName;
        angular.element(document.querySelector('#CostingItempopUp')).modal('hide');
    };


    $scope.closeCIPopUp = function () {
        angular.element(document.querySelector('#CostingItempopUp')).modal('hide');
    };

    //#endregion 

    $scope.Get = function (args) {
        $scope.ModelNew = Object.assign({}, args.data);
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

    function ClearFields() {
        $scope.Action = 'Save';
        $scope.ModelNew = Object.assign({}, $scope.ModelTemp);
    }
}