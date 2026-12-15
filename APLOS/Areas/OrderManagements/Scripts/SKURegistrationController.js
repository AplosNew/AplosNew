'use strict';
SKURegistrationController.$inject = ['cboService', '$window', 'commonMessage', '$scope', '$rootScope', 'baseService', '$routeParams', '$location', '$http', '$filter', '$controller', '$timeout'];
function SKURegistrationController(cboService, $window, commonMessage, $scope, $rootScope, baseService, $routeParams, $location, $http, $filter, $controller, $timeout) {
    $rootScope.title = "Packing Definition";
    $scope.Action = 'Save';
    $scope.ModelList = [];
    $scope.path = 'OrderManagements/ProductionOrder/';
    $scope.getListUrl = $scope.path + 'GetPacketRegistrationMasterList';
    $scope.saveUrl = $scope.path + 'CreatePacketRegistrationMaster';
    $scope.deleteUrl = $scope.path + 'DeletePRM/';
    $scope.searchBy = "UserName"; $scope.search = "";
    $scope.searchByList = [{ value: 'Id', name: "Id" }, { value: 'UserName', name: "User Name" }, { value: 'Remarks', name: "Remarks" }];
    //  $controller('PackingCategoryController', { $scope: $scope, $http: $http });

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

    $scope.ModelList = [];
    $scope.getData = function () {
        $http({
            method: 'POST',
            url: $scope.getListUrl,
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
        EmployeeId: null,
        TargetClosingDays: 0,
        PlanPercentage: 0,
        LineItemReference: null,
        Remarks: null,
        StatusType: null,
        ProcessId: null,
        AddedBy: null,
        AddedDate: null,
        AddedFromIP: null,
        UpdatedBy: null,
        UpdatedDate: null,
        UpdatedFromIP: null

    };
    $scope.ModelNew = Object.assign({}, $scope.ModelTemp);

    $scope.ProcessList = [];
    $scope.GetProcessByCompany = function () {
        cboService.getCompanyProductionProcessCbo($window.companyId, function (response) {
            $scope.ProcessList = response;
        });
    }
    $scope.GetProcessByCompany();

    $scope.Get = function (args) {
        $scope.ModelNew = Object.assign({}, args.data);
        getSavedSalesOrderData($scope.ModelNew.Id);
        $scope.comboList = [];
        $scope.Action = 'Update';
        if (!$rootScope.isCollapsed) {
            $rootScope.toggle();
        }
    };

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

    $scope.selectdblClick = function (obj) {
        var ob = obj.data;
        $scope.ModelNew.EmployeeId = ob.SystemId;
        $scope.ModelNew.EmployeeName = ob.EmployeeName;
        $scope.ModelNew.EmployeeCode = ob.EmployeeCode;
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    $scope.closePopUp = function () {
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    $scope.Save = function () {
        try {
            if ($scope.ModelNew.TargetClosingDays == 0) {
                throw "Target Closing Days is required.";
            }
            if ($scope.ModelNew.PlanPercentage == 0) {
                throw "Plan Percentage is required.";
            }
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
                        $scope.ModelNew.Id = response.data.Data;
                        $scope.getData();

                    }
                }), function errorCallBack(response) {
                    ShowResult(response.data.Message, 'failure');
                }

            }
        } catch (e) {
            ShowResult(e, 'failure');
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
        $scope.recipeMaterialListSelected = [];
        $scope.packingCategoryList = [];
    }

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
            url: $scope.path + 'GetSRSalesOrderListSearch?column=' + $scope.recipeMaterialParameters.searchBy + '&value=' + $scope.recipeMaterialParameters.search + "&packetRegistrationMasterId=" + $scope.ModelNew.Id + "&ProcessId=" + $scope.ModelNew.ProcessId
        }).then(function successCallback(response) {

            for (var i = 0; i < response.data.length; i++) {
                for (var J = 0; J < $scope.recipeMaterialListSelected.length; J++) {
                    if (response.data[i].SalesOrderId == $scope.recipeMaterialListSelected[J].SalesOrderId)
                        response.data[i].Checked = true;
                }
            }
            $scope.MaterialID = "";//important for changing color
            $scope.recipeMaterialList = response.data;

        });
    }

    $scope.CloseRecipeMaterialPopUp = function () {
        angular.element(document.querySelector('#recipeMaterialPopUp')).modal('hide');
    };

    $scope.recipeMaterialListSelected = [];
    $scope.addRecipeMaterial = function () {

        try {
            var id = "";
            var productid = "";
            var groupid = "";
            for (var i = 0; i < $scope.recipeMaterialList.length; i++) {
                if ($scope.recipeMaterialList[i].Checked == true) {

                    if (baseService.isUndefinedOrNull($scope.recipeMaterialList[i].ArticleId)
                        || $scope.recipeMaterialList[i].ArticleId == "") {
                        throw "Sales order items without product are not allowed";
                    }

                    if (id == "")
                        id = $scope.recipeMaterialList[i].ArticleId;

                    if (productid == "")
                        productid = $scope.recipeMaterialList[i].ProductID;

                    if (groupid == "")
                        groupid = $scope.recipeMaterialList[i].ProductionGrouping;

                    if (!baseService.isUndefinedOrNull($scope.recipeMaterialList[i].ProductionGrouping)) {
                        if ($scope.recipeMaterialList[i].ProductionGrouping != groupid) {
                            throw "Selecting different group materials are not allowed";
                        }
                        else {
                            if ($scope.recipeMaterialList[i].ArticleId != id) {
                                $scope.message_DiffArticleconfirmation = 'You are going to add different articles. Are you sure?';
                                angular.element(document.querySelector('#confirmDiffArticlePopUp')).modal('show');
                            }
                        }

                    } else {
                        if ($scope.recipeMaterialList[i].ArticleId != id)
                            throw "Selecting different articles are not allowed";

                    }
                }
            }

            $scope.recipeMaterialListSelected = [];
            for (var i = 0; i < $scope.recipeMaterialList.length; i++) {
                if ($scope.recipeMaterialList[i].Checked == true) {
                    $scope.recipeMaterialList[i].ProcessId = $scope.ModelNew.ProcessId;
                    $scope.recipeMaterialListSelected.push($scope.recipeMaterialList[i]);
                }
            }
            $scope.SaveSalesOrder();
            if (baseService.isUndefinedOrNull($scope.message_DiffArticleconfirmation)) {
                $scope.CloseRecipeMaterialPopUp();
            }
        } catch (e) {
            ShowResult(e, 'failure', 'recipeMaterialPopUp');
        }
    };

    $scope.message_DiffArticleconfirmation = null;
    $scope.message_DiffArticle1confirmation = null;

    $scope.ConDiffArticle = function () {
        $scope.message_DiffArticle1confirmation = 'You are going to add different articles. Are you sure?';
        angular.element(document.querySelector('#confirmDiffArticle1PopUp')).modal('show');
    }

    $scope.OverConDiffArticle = function () {
        $scope.CloseRecipeMaterialPopUp();
    }

    $scope.checkSameRecipe = function (data, index, event) {
        $rootScope.genericPushInTempList(data, event, $scope.recipeMaterialListSelected, 'SalesOrderId', 'SalesOrderId');
    };

    $scope.SaveSalesOrder = function () {
        try {
            if (baseService.arrayLength($scope.recipeMaterialListSelected) == 0) {
                throw "Select Sales Order List.";
            }

            $http({
                method: 'POST',
                url: 'OrderManagements/ProductionOrder/SavePacketRegistrationDetail',
                data: { 'details': $scope.recipeMaterialListSelected, 'packetRegistrationMasterId': $scope.ModelNew.Id },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    getSavedSalesOrderData($scope.ModelNew.Id);
                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            };

        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    function getSavedSalesOrderData(masterId) {
        $http({
            method: 'GET',
            url: $scope.path + 'GetPacketRegistrationDetailList?masterId=' + masterId
        }).then(function successCallback(response) {
            $scope.recipeMaterialListSelected = response.data;
            $scope.GetPackingData();
        });
    }

    $scope.message_confirmation = null;
    $scope.removeSO = function (data) {
        $scope.SOobj = data.data;
        $scope.message_confirmation = 'Are you sure want to delete [ ' + $scope.SOobj.SalesOrderId + ' ]';
        angular.element(document.querySelector('#confirmSODelPopUp')).modal('show');
    };
    $scope.DeleteSO = function () {
        if (!baseService.isUndefinedOrNull($scope.SOobj.Id)) {
            $http({
                method: 'POST',
                url: 'OrderManagements/ProductionOrder/DeleteSO?id=' + $scope.SOobj.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    getSavedSalesOrderData($scope.ModelNew.Id);
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }

    };

    $scope.UpdateSOProcess = function (obj) {
        if (!baseService.isUndefinedOrNull(obj.data.ProcessId)) {
            $http({
                method: 'POST',
                url: 'OrderManagements/ProductionOrder/UpdateSOProcess',
                data: {
                    'id': obj.data.Id
                    , 'processId': obj.data.ProcessId
                }
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    var gridObj = $("#GridPackSOItemSelected").ejGrid("instance");
                    gridObj.refreshContent(true);
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });

        }
    };

    $scope.packingTypeList = [];
    $http({
        method: 'GET',
        url: 'OrderManagements/PackingType/GetCbo'
    }).then(function successCallback(response) {
        $scope.packingTypeList = response.data;
    });

    $scope.packingCategoryList = [];
    $scope.GetPackingData = function () {
        $http({
            method: 'GET',
            url: 'OrderManagements/ProductionOrder/GetPacketRegistrationTypeList?masterId=' + $scope.ModelNew.Id
        }).then(function successCallback(response) {
            $scope.packingCategoryList = response.data;
        });
    }

    $scope.GetPackingType = function (obj) {
        for (var i = 0; i < $scope.packingTypeList.length; i++) {
            if (obj.data.PackingTypeId == $scope.packingTypeList[i].Value) {
                obj.data.PackingType = $scope.packingTypeList[i].PackingType;
                break;
            }
        }
    }

    $scope.selectSinglePackingCategory = function (selectedItem) {
        try {
            if (selectedItem.Flag) {
                var alreadySelected = false;
                angular.forEach($scope.packingCategoryList, function (item) {
                    if (item !== selectedItem && item.Flag) {
                        alreadySelected = true;
                    }
                });

                if (alreadySelected) {
                    selectedItem.Flag = false; // revert the new click
                    throw "Please uncheck the previously selected Packing Category first.";
                }
            }
        } catch (e) {
            ShowResult(e, 'failure')
        }
    };

    $scope.SavePackingCategory = function () {
        try {
            if ($scope.packingCategoryList.length > 0) {
                var tempList = [];

                for (var i = 0; i < $scope.packingCategoryList.length; i++) {
                    if ($scope.packingCategoryList[i].Flag) {
                        if (baseService.isUndefinedOrNull($scope.packingCategoryList[i].PackingTypeId)) {
                            throw "Packing Type is required.";
                        }
                        else if (baseService.isUndefinedOrNull($scope.packingCategoryList[i].NoOfUnitPerPack)) {
                            throw "No Of Unit Per Pack is required.";
                        }
                        else if (baseService.isUndefinedOrNull($scope.packingCategoryList[i].LineItemReference)) {
                            throw "Line Item Reference is required.";
                        } else {
                            tempList.push($scope.packingCategoryList[i]);
                        }
                    }
                }
                $http({
                    method: 'POST',
                    url: "OrderManagements/ProductionOrder/SavePackingCategory",
                    data: { 'packCatlist': tempList, 'masterId': $scope.ModelNew.Id },
                    dataType: 'JSON'
                }).then(function successCallback(response) {
                    if (response.data.Error == true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        ShowResult(response.data.Message, 'success');
                        $scope.GetPackingData();
                    }
                }, function errorCallback(response) {
                    ShowResult(response.data.Message, 'failure');
                });

            }
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.sqlsoId = null;
    $scope.skuList = [];
    $scope.GetPackingSKUData = function (typemasterId) {
        $scope.idList = [];
        for (var di = 0; di < $scope.recipeMaterialListSelected.length; di++) {
            $scope.idList.push($scope.recipeMaterialListSelected[di]);
        }

        if ($scope.idList.length > 0) {
            var uniqueSalesOrderId = removeDuplicates($scope.idList, 'SalesOrderId');
            var wcsoId = "";
            if (uniqueSalesOrderId.length > 0) {
                wcsoId = "IN(";
                wcsoId += Array.prototype.map.call(uniqueSalesOrderId, function (item) { return "'" + item.SalesOrderId + "'"; }).join(",") + ")";
            }
            $scope.sqlsoId = wcsoId;
        }
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetComboPackingSKUData?soId=' + $scope.sqlsoId + '&packetRegistrationTypeId=' + typemasterId
        }).then(function successCallback(response) {
            $scope.skuList = response.data;
            for (var i = 0; i < $scope.skuList.length; i++) {
                if (baseService.isUndefinedOrNull($scope.skuList[i].ProcessId)) {
                    $scope.skuList[i].ProcessId = $scope.ModelNew.ProcessId;
                }
            }
        });
    }

    $scope.GetPackingResigtationSKUData = function (typemasterId) {
        $scope.idList = [];
        for (var di = 0; di < $scope.recipeMaterialListSelected.length; di++) {
            $scope.idList.push($scope.recipeMaterialListSelected[di]);
        }

        if ($scope.idList.length > 0) {
            var uniqueSalesOrderId = removeDuplicates($scope.idList, 'SalesOrderId');
            var wcsoId = "";
            if (uniqueSalesOrderId.length > 0) {
                wcsoId = "IN(";
                wcsoId += Array.prototype.map.call(uniqueSalesOrderId, function (item) { return "'" + item.SalesOrderId + "'"; }).join(",") + ")";
            }
            $scope.sqlsoId = wcsoId;
        }
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetPackingResigtationSKUData?soId=' + $scope.sqlsoId + '&packetRegistrationTypeId=' + typemasterId
        }).then(function successCallback(response) {
            $scope.skuList = response.data;
            for (var i = 0; i < $scope.skuList.length; i++) {
                if (baseService.isUndefinedOrNull($scope.skuList[i].ProcessId)) {
                    $scope.skuList[i].ProcessId = $scope.ModelNew.ProcessId;
                }
            }
        });
    }

    $scope.PRObj = {};
    $scope.GetPacketRegistrationPOP = function (data) {
        $scope.PRObj = data;
        if ($scope.PRObj.PackingType == "SolidSolid") {
            $scope.GetPackingResigtationSKUData($scope.PRObj.Id);
            angular.element(document.querySelector('#CartonPackPopUp')).modal('show');
        } else {
            $scope.GetPackingSKUData($scope.PRObj.Id);
            angular.element(document.querySelector('#PRPopUp')).modal('show');
        }
    }

    $scope.comboList = []
    $scope.GetComboData = function () {
        var typemasterId = null;
        for (var i = 0; i < $scope.packingCategoryList.length; i++) {
            if (!baseService.isUndefinedOrNull($scope.packingCategoryList[i].Id)) {
                typemasterId = $scope.packingCategoryList[i].Id;
                break;
            }
        }

        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetComboData?packetRegistrationTypeId=' + typemasterId
        }).then(function successCallback(response) {
            $scope.comboList = response.data;
        });
    }

    $scope.calculate = function (obj) {
        if (baseService.isUndefinedOrNull(obj.data.Id)) {
            obj.data.NoOfPack = Math.ceil(obj.data.NoOfUnit / obj.data.UnitPerPack);
        } else {
            obj.data.NoOfPack = Math.ceil(obj.data.NoOfUnit / obj.data.UnitPerPack);
            $http({
                method: 'POST',
                url: 'OrderManagements/ProductionOrder/DeleteCarton?id=' + obj.data.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }
    };

    $scope.calculateNoOfPack = function (row) {
        $http({
            method: 'Get',
            url: 'OrderManagements/ProductionOrder/GetComboRefNo?comboNo=' + row.ComboRefNo + '&packetRegistrationTypeId=' + row.PacketRegistrationTypeId
        }).then(function successCallback(response) {
            try {
                if (response.data.length > 0) {
                    ShowResult("Combo Ref No " + row.ComboRefNo + " is already exists.", 'failure');
                    return;
                }

                if (baseService.isUndefinedOrNull(row.ComboRefNo) || row.ComboRefNo === '') {
                    ShowResult("Combo Ref No is required.", 'failure');
                    return;
                }
                if (baseService.isUndefinedOrNull(row.UnitPerPack) || row.UnitPerPack <= 0) {
                    ShowResult("Unit Per Pack is required.", 'failure');
                    return;
                }
                if (row.BalanceToAllot < 0) {
                    ShowResult("Combo Ref No allow to enter if balance Qty is greater than 0", 'failure');
                    return;
                }

                row.NoOfPack = Math.ceil(row.BalanceToAllot / row.UnitPerPack);

                // Step 1: each row's own PlanPack, only for rows with valid values
                angular.forEach($scope.skuList, function (obj) {
                    var balanceToAllot = parseFloat(obj.BalanceToAllot);
                    var unitPerPack = parseFloat(obj.UnitPerPack);
                    obj.OwnPlanPack = (unitPerPack > 0 && !isNaN(balanceToAllot))
                        ? Math.ceil(balanceToAllot / unitPerPack)
                        : null;
                });

                // Step 2: minimum OwnPlanPack per ComboRefNo group
                var minPlanPackByCombo = {};
                angular.forEach($scope.skuList, function (obj) {
                    if (obj.ComboRefNo && obj.OwnPlanPack != null && !isNaN(obj.OwnPlanPack)) {
                        if (!minPlanPackByCombo.hasOwnProperty(obj.ComboRefNo) ||
                            obj.OwnPlanPack < minPlanPackByCombo[obj.ComboRefNo]) {
                            minPlanPackByCombo[obj.ComboRefNo] = obj.OwnPlanPack;
                        }
                    }
                });

                // Step 3: apply group minimum
                angular.forEach($scope.skuList, function (obj) {
                    if (obj.ComboRefNo && minPlanPackByCombo.hasOwnProperty(obj.ComboRefNo) && obj.UnitPerPack > 0) {
                        obj.PlanPack = minPlanPackByCombo[obj.ComboRefNo];
                    }
                });

                var gridObj = $("#GridPRSKU").data("ejGrid");
                gridObj.refreshContent(true);
                gridObj.refreshTemplate();
            } catch (e) {
                ShowResult(e, 'failure');
            }
        }, function errorCallback(response) {
            ShowResult("Failed to validate Combo Ref No. Please try again.", 'failure');
        });
    }

    $scope.getComboSummary = function (comboList) {
        if (!comboList || comboList.length === 0) return null;

        var summary = {
            Id: null,
            ComboRefNo: comboList[0].ComboRefNo,
            ProcessId: comboList[0].ProcessId,
            ComboQty: 0,
            NoOfPack: comboList[0].PlanPack,
            BarCode: comboList[0].BarCode,
            QRCode: comboList[0].QRCode,
            RFID: comboList[0].RFID,
            PackRefQty: 0,
            ColorSizeQtyParts: []
        };

        angular.forEach(comboList, function (row) {
            summary.ComboQty += row.UnitPerPack;
            summary.ColorSizeQtyParts.push(row.SKUColor + '-' + row.SKUSize + '-' + row.UnitPerPack); // use row's own value, not the running total
        });

        summary.PackRefQty = summary.ComboQty * summary.NoOfPack;
        summary.ColorSizeQty = summary.ColorSizeQtyParts.join(' / ');
        delete summary.ColorSizeQtyParts;

        return summary;
    };

    $scope.SaveComboPR = function () {
        try {
            if ($scope.skuList.length > 0) {
                var tempList = [];
                for (var i = 0; i < $scope.skuList.length; i++) {
                    if (!baseService.isUndefinedOrNull($scope.skuList[i].ComboRefNo)) {
                        tempList.push($scope.skuList[i]);
                    }
                }

                for (var i = 0; i < tempList.length; i++) {
                    if (baseService.isUndefinedOrNull(tempList[i].NoOfPack)) {
                        throw "Please check Combo Ref No.";
                    }
                    if (baseService.isUndefinedOrNull(tempList[i].PlanPack)) {
                        throw "Plan Pack is required.";
                    }
                }

                var obj = $scope.getComboSummary(tempList);

                $http({
                    method: 'POST',
                    url: "OrderManagements/ProductionOrder/SaveComboPacketRegistration",
                    data: { 'packrdata': obj, 'packregilist': tempList, 'masterId': $scope.PRObj.Id },
                    dataType: 'JSON'
                }).then(function successCallback(response) {
                    if (response.data.Error == true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        ShowResult(response.data.Message, 'success');
                        $scope.GetPackingSKUData($scope.PRObj.Id);
                    }
                }, function errorCallback(response) {
                    ShowResult(response.data.Message, 'failure');
                });

            }
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.SavePR = function () {
        try {
            if ($scope.skuList.length > 0) {

                $http({
                    method: 'POST',
                    url: "OrderManagements/ProductionOrder/SavePacketRegistration",
                    data: { 'packregilist': $scope.skuList, 'masterId': $scope.PRObj.Id },
                    dataType: 'JSON'
                }).then(function successCallback(response) {
                    if (response.data.Error == true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        ShowResult(response.data.Message, 'success');
                        $scope.GetPackingResigtationSKUData($scope.PRObj.Id);
                    }
                }, function errorCallback(response) {
                    ShowResult(response.data.Message, 'failure');
                });

            }
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }
    $scope.getColor = function (item) {
        var v = item;
        if (v === 1 || v === '1' || v === true) {
            return 'filled';
        } else {
            return 'empty';
        }
    };

    $scope.ClosePR = function () {
        angular.element(document.querySelector('#CartonPackPopUp')).modal('hide');
        angular.element(document.querySelector('#PRPopUp')).modal('hide');
    }

    function removeDuplicates(myArr, prop) {
        return myArr.filter((obj, pos, arr) => {
            return arr.map(mapObj => mapObj[prop]).indexOf(obj[prop]) === pos;
        });
    }

    $scope.barcode = "";

    $scope.barcodeKeyDown = function (event) {
        if (event.key === "Enter") {
            var barcode = $scope.barcode;
            if (barcode) {

                console.log("Barcode:", barcode);

                $scope.processBarcode(barcode);

                // Clear input
                $scope.barcode = "";
            }

            event.preventDefault();
        }
    };

    $scope.processBarcode = function (barcode) {

        alert("Barcode: " + barcode);

        // Call your API here
    };

    $scope.GenerateCarton = function (data) {
        try {
            var obj = {
                Id: null,
                PacketRegistrationId: data.data.Id,
                NoOfPcs: data.data.UnitPerPack,
                NoOfPack: data.data.NoOfPack,
                CartonNo: 0,
                AddedBy: null,
                AddedDate: null,
                AddedFromIP: null,
                UpdatedBy: null,
                UpdatedDate: null,
                UpdatedFromIP: null
            }
            $http({
                method: 'POST',
                url: "OrderManagements/ProductionOrder/GenerateCarton",
                data: { 'data': obj },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error == true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                }
            }, function errorCallback(response) {
                ShowResult(response.data.Message, 'failure');
            });

        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.GenerateComboCarton = function (data) {
        try {
            var obj = {
                Id: null,
                PackingComboReferenceId: data.data.Id,
                NoOfPcs: data.data.ComboQty,
                NoOfPack: data.data.NoOfPack,
                CartonNo: 0,
                AddedBy: null,
                AddedDate: null,
                AddedFromIP: null,
                UpdatedBy: null,
                UpdatedDate: null,
                UpdatedFromIP: null
            }
            $http({
                method: 'POST',
                url: "OrderManagements/ProductionOrder/GenerateComboCarton",
                data: { 'data': obj },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error == true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                }
            }, function errorCallback(response) {
                ShowResult(response.data.Message, 'failure');
            });

        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.CartonList = [];
    $scope.CartonMasterId = null;
    $scope.GetCartonList = function (data) {
        $scope.CartonMasterId = data.data.Id;
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetCartonList?masterId=' + data.data.Id
        }).then(function successCallback(response) {
            $scope.CartonList = response.data;
            angular.element(document.querySelector('#CartonPopUp')).modal('show');
        });
    }

    $scope.ComboCartonList = [];
    $scope.GetComboCartonList = function (data) {
        $scope.CartonMasterId = data.data.Id;
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetComboCartonList?masterId=' + data.data.Id
        }).then(function successCallback(response) {
            $scope.ComboCartonList = response.data;
            angular.element(document.querySelector('#ComboCartonPopUp')).modal('show');
        });
    }

    $scope.CloseCG = function () {
        angular.element(document.querySelector('#CartonPopUp')).modal('hide');
        angular.element(document.querySelector('#ComboCartonPopUp')).modal('hide');
    }

    $scope.removeCombo = function (data) {
        $scope.SOobj = data.data;
        $scope.message_confirmation = 'Are you sure want to delete ComboNo [ ' + $scope.SOobj.ComboRefNo + ' ]';
        angular.element(document.querySelector('#confirmComboDelPopUp')).modal('show');
    };
    $scope.DeleteCombo = function () {
        if (!baseService.isUndefinedOrNull($scope.SOobj.Id)) {
            $http({
                method: 'POST',
                url: 'OrderManagements/ProductionOrder/DeleteCombo?id=' + $scope.SOobj.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetComboData();
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }

    };

    $scope.downloadgriddataUrl = 'GridReports/Download';
    $scope.exportgriddataUrl = 'GridReports/ViewExcelExportUpd';
    $scope.exportcombogriddataUrl = 'GridReports/ExcelExportWithoutAddress';
    $scope.CartonReportExcel = function () {
        var dataListUnDisbursed = [];
        var gUnDisbursed = $("#GridC").data("ejGrid");
        dataListUnDisbursed = gUnDisbursed.getFilteredRecords();

        if (dataListUnDisbursed.length == 0) {
            dataListUnDisbursed = $scope.CartonList;
        }
        $scope.fileName = 'CartonList';
        $http({
            method: "POST",
            url: $scope.exportcombogriddataUrl,
            data: {
                'data': dataListUnDisbursed,
                'reportFileName': $scope.fileName
            },
            dataType: 'JSON',
        }).then(function successCallback(response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, 'failure');
            }
            else {
                $window.open($scope.downloadgriddataUrl + "?FileName=" + response.data.FileName);

            }
        }, function errorCallback(response) {
            ShowResult(response.data.Message, 'failure');
        });

    };

    $scope.exportcomboPackgriddataUrl = 'GridReports/ExcelExportComboWithoutAddress';

    $scope.AllCartonReportExcel = function () {
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetAllCartonList?masterId=' + $scope.PRObj.Id
        }).then(function successCallback(response) {
            if (baseService.arrayLength(response.data) >= 0) {
                $scope.fileName = 'CartonList';
                $http({
                    method: "POST",
                    url: $scope.exportcombogriddataUrl,
                    data: {
                        'data': response.data,
                        'reportFileName': $scope.fileName
                    },
                    dataType: 'JSON',
                }).then(function successCallback(response) {
                    if (response.data.Error === true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        $window.open($scope.downloadgriddataUrl + "?FileName=" + response.data.FileName);

                    }
                }, function errorCallback(response) {
                    ShowResult(response.data.Message, 'failure');
                });
            }

        });
    }

    $scope.ComboReportExcel = function () {
        var dataListUnDisbursed = [];
        var gUnDisbursed = $("#GridCC").data("ejGrid");
        dataListUnDisbursed = gUnDisbursed.getFilteredRecords();

        if (dataListUnDisbursed.length == 0) {
            dataListUnDisbursed = $scope.ComboCartonList;
        }
        $scope.fileName = 'ComboCartonList';
        $http({
            method: "POST",
            url: $scope.exportcomboPackgriddataUrl,
            data: {
                'data': dataListUnDisbursed,
                'reportFileName': $scope.fileName
            },
            dataType: 'JSON',
        }).then(function successCallback(response) {
            if (response.data.Error === true) {
                ShowResult(response.data.Message, 'failure');
            }
            else {
                $window.open($scope.downloadgriddataUrl + "?FileName=" + response.data.FileName);

            }
        }, function errorCallback(response) {
            ShowResult(response.data.Message, 'failure');
        });

    };

    $scope.AllComboReportExcel = function () {
        $http({
            method: 'POST',
            url: 'OrderManagements/ProductionOrder/GetAllComboCartonList?masterId=' + $scope.ModelNew.Id
        }).then(function successCallback(response) {
            if (baseService.arrayLength(response.data) >= 0) {
                $scope.fileName = 'ComboCartonList';
                $http({
                    method: "POST",
                    url: $scope.exportcomboPackgriddataUrl,
                    data: {
                        'data': response.data,
                        'reportFileName': $scope.fileName
                    },
                    dataType: 'JSON',
                }).then(function successCallback(response) {
                    if (response.data.Error === true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        $window.open($scope.downloadgriddataUrl + "?FileName=" + response.data.FileName);

                    }
                }, function errorCallback(response) {
                    ShowResult(response.data.Message, 'failure');
                });
            }

        });
    }

    $scope.pdfdownloadgriddataUrl = 'GridReports/DownloadPdf';
    $scope.FN = null;
    $scope.QRCodeGenerateModel = { LineItemReference: null, SKUColor: null, Qty: null };

    $scope.generateQRCode = function (obj) {
        try {
            $scope.QRCodeGenerateModel.LineItemReference = obj.data.LineItemReference;
            $scope.QRCodeGenerateModel.SKUColor = obj.data.SKUColor;
            $scope.QRCodeGenerateModel.SKUSize = obj.data.SKUSize;
            $scope.QRCodeGenerateModel.Qty = obj.data.Qty;
            $scope.QRCodeGenerateModel.PacketRegistrationId = obj.data.Id;
            $scope.QRCodeGenerateModel.IsQRPrinted = obj.data.IsQRPrinted;
            //$scope.fileName = "BarCode_" + $scope.QRCodeGenerateModel.PacketRegistrationId + ".pdf"; // was "QRCode.pptx" — fix extension too
            $scope.fileName = "QRCode_" + $scope.QRCodeGenerateModel.PacketRegistrationId + ".pdf"; // was "QRCode.pptx" — fix extension too
            $http({
                method: 'POST',
                url: $scope.path + "GenerateQRCode",
               // url: $scope.path + "GenerateBarCode",
                data: {
                    'data': $scope.QRCodeGenerateModel
                },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    //$scope.FN = $scope.downloadgriddataUrlPath + "?FullPath=" + response.data.FileName;
                    //$window.open($scope.FN + "&fileName=" + $scope.fileName);
                    //$rootScope.report($scope.pdfdownloadgriddataUrl + "?FileName=" + response.data.FileName);
                    //ShowResult(response.data.Message, 'success');
                    $window.open($scope.pdfdownloadgriddataUrl + "?FileName=" + $scope.fileName);
                    $scope.GetPackingResigtationSKUData($scope.PRObj.Id);
                }
            }, function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            });
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }

    $scope.generateComboQRCode = function (obj) {
        try {
            $scope.QRCodeGenerateModel = obj.data;
            //$scope.fileName = "BarCode_Combo_" + $scope.QRCodeGenerateModel.Id + ".pdf"; // was "QRCode.pptx" — fix extension too
            $scope.fileName = "QRCode_" + $scope.QRCodeGenerateModel.Id + ".pdf"; // was "QRCode.pptx" — fix extension too
            $http({
                method: 'POST',
                url: $scope.path + "GenerateComboQRCode",
                //url: $scope.path + "GenerateComboBarCode",
                data: {
                    'data': $scope.QRCodeGenerateModel
                },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    $window.open($scope.pdfdownloadgriddataUrl + "?FileName=" + $scope.fileName);
                    $scope.GetComboData();
                }
            }, function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            });
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }






}