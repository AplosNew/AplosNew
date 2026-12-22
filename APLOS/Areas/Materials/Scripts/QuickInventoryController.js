'use strict';
QuickInventoryController.$inject = ['cboService', 'commonMessage', '$scope', '$rootScope', 'baseService', '$routeParams', '$location', '$http', '$filter'];
function QuickInventoryController(cboService, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter) {
    $rootScope.title = 'Quick Inventory';
    $scope.Action = 'Save';
    $scope.ModelList = [];
    $scope.path = 'Materials/QuickInventory/';
    $scope.saveUrl = $scope.path + 'create';
    $scope.deleteUrl = $scope.path + 'delete/';
    $scope.searchBy = "Purpose"; $scope.search = "";
    $scope.searchByList = [{ value: 'Id', name: "Id" }, { value: 'Purpose', name: "Purpose" }, { value: 'Remarks', name: "Remarks" }];

    $scope.tab = 1;
    $scope.setTab = function (newTab) {
        $scope.tab = newTab;
    };
    $scope.isSet = function (tabNum) {
        return $scope.tab === tabNum;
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

    //#region BudgetCode

    $scope.name = null;
    $scope.popUpTitle = "Manpower Budget Information";
    $scope.valueData = '';
    $scope.budgetpopUpParameters = {
        limit: 10,
        offset: 0,
        order: 'asc',
        sort: 'Code',
        searchBy: "Code",
        pageSize: 10,
        total_count: 0,
        search: null,
        serverPagination: true
    };
    $scope.searchdata = [];
    $scope.BudgetCodeList = [];
    $scope.GetBudgetCode = function () {
        $scope.BudgetCodeList = [];
        $scope.popUpList = [];
        $scope.budgetpopUpParameters.sort = 'Code';
        $scope.budgetpopUpParameters.searchBy = 'Code';
        $scope.popUpUrl = 'employees/recruitment/getbudgetcodelist';
        if ($scope.searchdata.length == 0) {
            $scope.getPopUpData = function (pageno) {
                baseService.paginationBase($scope.popUpUrl, pageno, $scope.budgetpopUpParameters)
                    .then(function (result) {
                        $scope.searchdata = result.Rows;
                        $scope.budgetpopUpParameters.total_count = result.Total;
                        if (baseService.arrayLength($scope.popUpList) === 0) {
                            baseService.getDDLSearchColumn(result.Rows, $scope.popUpList);
                        }
                    }, function () {
                        ShowResult(commonMessage.NetworkError, 'failure', 'popUpId');
                    }).finally(function () {
                    });
            };
        }
        angular.element(document.querySelector('#popUpId')).modal('show');
        $scope.getPopUpData();
    };

    $scope.refreshTemplate = function (args) {
        $("#headchkGWS").ejCheckBox({ "change": CheckBoxSelectGWS });
    };
    function CheckBoxSelectGWS(e) {
        var ChkOrUnchk = false;
        if (e.model.checkState === "check") {
            ChkOrUnchk = true;
        }

        var filtered = $("#GridBCpopUpId").data("ejGrid").getFilteredRecords();
        if (angular.isUndefinedOrNull(filtered) || filtered.length == 0) {
            for (var i = 0; i < $scope.BudgetCodeList.length; i++) {
                $scope.searchdata[i].isSelected = ChkOrUnchk;
            }
        }
        else {
            for (var j = 0; j < filtered.length; j++) {
                filtered[j].isSelected = ChkOrUnchk;
            }
        }
        var gridObj = $("#GridBCpopUpId").data("ejGrid");
        gridObj.refreshContent();
    };

    $scope.selecteddata = function () {
        try {
            var ob = {};
            for (var i = 0; i < $scope.searchdata.length; i++) {
                if ($scope.searchdata[i].isSelected == true) {
                    if (checkDoubleGWS($scope.BudgetCodeList, $scope.searchdata[i].Id) === false) {
                        ob.Id = null;
                        ob.Activity = $scope.searchdata[i].Activity;
                        ob.QuickInventoryId = $scope.ModelNew.Id;
                        ob.ManpowerBudgetId = $scope.searchdata[i].Id;
                        ob.Code = $scope.searchdata[i].Code;
                        ob.Department = $scope.searchdata[i].Department;
                        ob.DepartmentId = $scope.searchdata[i].DepartmentId;
                        ob.Deployment = $scope.searchdata[i].Deployment;
                        ob.Designation = $scope.searchdata[i].Designation;
                        ob.DesignationId = $scope.searchdata[i].DesignationId;
                        ob.Division = $scope.searchdata[i].Division;
                        ob.DivisionId = $scope.searchdata[i].DivisionId;
                        ob.EmployeeType = $scope.searchdata[i].EmployeeType;
                        ob.EntityId = $scope.searchdata[i].EntityId;
                        ob.EntityCode = $scope.searchdata[i].EntityCode;
                        ob.EntityName = $scope.searchdata[i].EntityName;
                        ob.Flag = $scope.searchdata[i].Flag;
                        ob.IsDirect = $scope.searchdata[i].IsDirect;
                        ob.IsOTEntitled = $scope.searchdata[i].IsOTEntitled;
                        ob.Line = $scope.searchdata[i].Line;
                        ob.LineId = $scope.searchdata[i].LineId;
                        ob.PayrollGroupId = $scope.searchdata[i].PayrollGroupId;
                        ob.Plant = $scope.searchdata[i].Plant;
                        ob.PlantId = $scope.searchdata[i].PlantId;
                        ob.PositionCode = $scope.searchdata[i].PositionCode;
                        ob.PositionId = $scope.searchdata[i].PositionId;
                        ob.PositionName = $scope.searchdata[i].PositionName;
                        ob.Section = $scope.searchdata[i].Section;
                        ob.SectionId = $scope.searchdata[i].SectionId;
                        ob.ShiftDefination = $scope.searchdata[i].ShiftDefination;
                        ob.ShiftDefinationId = $scope.searchdata[i].ShiftDefinationId;
                        ob.SubDivision = $scope.searchdata[i].SubDivision;
                        ob.SubDivisionId = $scope.searchdata[i].SubDivisionId;
                        ob.SubSection = $scope.searchdata[i].SubSection;
                        ob.SubSectionId = $scope.searchdata[i].SubSectionId;
                        ob.Unit = $scope.searchdata[i].Unit;
                        ob.UnitId = $scope.searchdata[i].UnitId;
                        ob.DeployedManpower = $scope.searchdata[i].DeployedManpower;
                        ob.BudgetedManpower = $scope.searchdata[i].BudgetedManpower;
                        $scope.BudgetCodeList.push(ob);
                        ob = {};
                    }
                }
            }
            angular.element(document.querySelector('#popUpId')).modal('hide');
        } catch (e) {
            ShowResult(e, "failure");
        }
    };

    function checkDoubleGWS(list, Id) {
        for (var i = 0; i < list.length; i++) {
            if (list[i].BudgetId === Id) {
                return true;
            }
        }
        return false;
    }

    $scope.CloseBudgetCode = function () {
        try {
            $scope.selecteddata();
            $scope.SaveBudgetCode();
            angular.element(document.querySelector('#popUpId')).modal('hide');
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.SaveBudgetCode = function () {
        try {
            if (baseService.arrayLength($scope.BudgetCodeList) < 0) {
                throw "Select Budget Code.";
            }

            $http({
                method: 'POST',
                url: 'Materials/QuickInventory/CreateResPerson',
                data: { 'data': $scope.BudgetCodeList, 'masterId': $scope.ModelNew.Id },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    scope.GetSaveBudgetCode();

                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.GetSaveBudgetCode = function () {
        $http({
            method: 'GET',
            url: "Materials/QuickInventory/GetQRBudgetCode?masterId=" + $scope.ModelNew.Id,
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.BudgetCodeList = response.data;
        });
    }
  
    

    //#endregion BudgetCode

}