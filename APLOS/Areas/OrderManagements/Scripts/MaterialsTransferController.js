'use strict';
MaterialsTransferController.$inject = ['commonMessage', '$scope', '$rootScope', 'baseService', '$http', '$window'];
function MaterialsTransferController(commonMessage, $scope, $rootScope, baseService, $http, $window) {
    $rootScope.title = "Material Transfer";
    $scope.ModelList = [];
    $scope.searchBy = "Purpose"; $scope.search = "";
    $scope.searchByList = [{ value: 'Id', name: "Id" }, { value: 'Purpose', name: "Purpose" }, { value: 'Grade', name: "Grade" }, { value: 'Remarks', name: "Remarks" }];

    $scope.getData = function () {
        $http({
            method: 'POST',
            url: "OrderManagements/MasterOrder/GetMatTransferList",
            data: { column: $scope.searchBy, value: $scope.search },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.ModelList = response.data;
        });
    }
    $scope.getData();

    $scope.Model = {
        Id: null,
        Purpose: null,
        FromLocationId: null,
        ToLocationId: null,
        ByWhomId: null,
        ToWhomId: null,
        Remark: '',
        Grade: null
    };
    $scope.ModelNew = angular.copy($scope.Model);

    $scope.CModel = {
        Id: null,
        MaterialTransferId: null,
        NoOfCarton: null,
        CartonRefNo: null,
        PackedById: null,
        Remarks: null
    };
    $scope.CModelNew = angular.copy($scope.CModel);

    $scope.Get = function (args) {
        $scope.ModelNew = Object.assign({}, args.data);
        $scope.GetMaterialTransferSKUMatrix();
        $scope.Action = 'Update';
        if (!$rootScope.isCollapsed) {
            $rootScope.toggle();
        }
    };


    $scope.purposeList = [];
    $http({
        method: 'GET',
        url: "Productions/MovementMaterialMaster/getPurposeCbo",
        dataType: 'JSON'
    }).then(function successCallback(response) {
        $scope.purposeList = response.data;
    });

    $scope.getLocation = function () {
        if (!baseService.isUndefinedOrNull($scope.ModelNew.PurposeId)) {
            var paymentTerm = $.grep($scope.purposeList, function (item) { return item.Value === $scope.ModelNew.PurposeId; })[0];
            $scope.ModelNew.Location = paymentTerm.FromToLocation;
            $scope.ModelNew.MaterialMovementMasterId = paymentTerm.MaterialMovementMasterId;
            $scope.ModelNew.ProcessId = paymentTerm.ProcessId;

        }
    };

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
        if ($scope.name == 'By') {
            $scope.ModelNew.ByWhomId = obj.data.SystemId;
            $scope.ModelNew.ByWhom = obj.data.EmployeeName;
        }
        else if ($scope.name == 'To') {
            $scope.ModelNew.ToWhomId = obj.data.SystemId;
            $scope.ModelNew.ToWhom = obj.data.EmployeeName;
        }
        else {
            $scope.CModelNew.PackedById = obj.data.SystemId;
            $scope.CModelNew.PackedBy = obj.data.EmployeeName;
        }
        angular.element(document.querySelector('#popUp')).modal('hide');
    };


    $scope.closePopUp = function () {
        angular.element(document.querySelector('#popUp')).modal('hide');
    };

    $scope.Save = function () {
        $scope.$broadcast('show-errors-check-validity');
        if ($scope.GeneralForm.$valid) {
            $http({
                method: 'POST',
                url: "OrderManagements/MasterOrder/CreateMatTransfer",
                data: { 'data': $scope.ModelNew },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.ModelNew.Id = response.data.Data.Id;
                    $scope.getData();

                }
            }), function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            }

        }
    };

    $scope.Delete = function () {
        if (!baseService.isUndefinedOrNull($scope.modalNew.Id)) {
            $http({
                method: 'POST',
                url: $scope.deleteUrl + $scope.modalNew.Id,
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.Clear();
                    $scope.getData();
                }
                function errorCallBack(response) {
                    ShowResult(response.data.Message, 'failure');
                }
            });
        }
    };

    $scope.Clear = function () {
        $scope.Model = {
            Id: null,
            Purpose: null,
            FromLocationId: null,
            ToLocationId: null,
            ByWhomId: null,
            ToWhomId: null,
            Remark: '',
            Grade: null
        };
        $scope.ModelNew = angular.copy($scope.Model);
        $scope.colors = [];
        $scope.sizes = [];
        $scope.matrix = [];
        $scope.skuList = [];
        $scope.CartonList = [];
    };


    $scope.filters = [];
    $scope.SalesOrderStatusloadfilters = function () {
        $http({
            method: 'GET',
            url: 'OrderManagements/MasterOrder/GetSalesOrderFilterData',
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.filters = response.data;
            var columnList = [
                { field: 'SOStatus', width: 20, headerText: "SOStatus", type: "string" },
                { field: 'Customer', width: 20, headerText: "Customer", type: "string" },
                { field: 'BuyerItemRefNo', width: 20, headerText: "BuyerItemRefNo", type: "string" },
                { field: 'Description', width: 20, headerText: "Description", type: "string" },
                { field: 'SONo', width: 20, headerText: "SONo", type: "string" },
                { field: 'LineItemReference', width: 20, headerText: "LineItemReference", type: "string" }

            ];
            $("#filters").ejGrid({
                dataSource: $scope.filters,
                minWidth: 450, minHeight: 400,
                allowFiltering: true, allowPaging: true, enableTouch: true, responsive: true, allowTextWrap: true, allowScrolling: true,
                filterSettings: { filterType: "excel" },
                columns: columnList
            });

            var gridObj = $("#filters").data("ejGrid");
            gridObj.refreshContent(true);
            gridObj.refreshTemplate();
            $("#filters").children('.e-pager.e-js.e-pager').hide();
            $("#filters").children('.e-gridcontent.e-droppable.e-js').hide();
            $("#filters").children('.e-gridcontent').hide();
        });
    }
    $scope.SalesOrderStatusloadfilters();

    $scope.parameters = [];
    $scope.filterComplete = function () {

        var g = $("#filters").data("ejGrid");
        var fl = g.getFilteredRecords();
        if (fl.length == 0) {
            fl = $scope.filters;
        }

        var parameters = [];

        parameters.push({ "Key": "SONo", "Value": getString(fl, "SONo") });
        parameters.push({ "Key": "SOStatus", "Value": getString(fl, "SOStatus") });

        $scope.parameters = parameters;
    }

    var getString = function (data, column) {
        var string = "''";
        var collection = [];

        for (var i = 0; i < data.length; i++) {
            if (collection.includes(data[i][column]) == false) {
                string += ",'" + data[i][column] + "'";
                collection.push(data[i][column]);
            }
        }
        return string;
    }


    //Destroy The Grid Before ReBuilding And Clearing of the Filters
    $scope.clearFilters = function () {

        var gridObj = $("#filters").data("ejGrid");
        gridObj.clearFiltering();
    }


    $scope.colors = [];
    $scope.sizes = [];
    $scope.matrix = [];
    $scope.skuList = [];

    $scope.GetSKUData = function () {
        $scope.filterComplete();
        $scope.colors = [];
        $scope.sizes = [];
        $scope.matrix = [];
        $scope.skuList = [];
        $http({
            method: 'POST',
            url: "OrderManagements/MasterOrder/GetSKUMatrix",
            data: { 'parameters': $scope.parameters },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.skuList = response.data;
            $scope.loadMatrix($scope.skuList);
        });
    }

    $scope.GetMaterialTransferSKUMatrix = function () {
        $scope.filterComplete();
        $scope.colors = [];
        $scope.sizes = [];
        $scope.matrix = [];
        $scope.skuList = [];
        $http({
            method: 'POST',
            url: "OrderManagements/MasterOrder/GetMaterialTransferSKUMatrix",
            data: { 'materialTransferId': $scope.ModelNew.Id },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.skuList = response.data;
            $scope.loadMatrix($scope.skuList);
            $scope.GetColorSizeMatrixCarton();
        });
    }


    $scope.loadMatrix = function (data) {

        var colorMap = {};
        var sizeMap = {};

        // Get unique colors and sizes
        angular.forEach(data, function (item) {

            if (!colorMap[item.ColorId]) {
                colorMap[item.ColorId] = {
                    id: item.ColorId,
                    name: item.ColorName,
                    SalesOrderId: item.SalesOrderId
                };

                $scope.colors.push(colorMap[item.ColorId]);
            }

            if (!sizeMap[item.SizeId]) {
                sizeMap[item.SizeId] = {
                    id: item.SizeId,
                    name: item.SizeName
                };

                $scope.sizes.push(sizeMap[item.SizeId]);
            }
        });

        // Generate matrix rows
        angular.forEach($scope.colors, function (color) {

            var row = {
                colorId: color.id,
                colorName: color.name,
                SalesOrderId: color.SalesOrderId,
                cells: []
            };

            angular.forEach($scope.sizes, function (size) {

                var cell = {
                    sizeId: size.id,
                    secondCharacteristicsId: null,
                    SalesOrderId: null,
                    qty: 0
                };

                var record = data.find(function (x) {
                    return x.ColorId == color.id &&
                        x.SizeId == size.id;
                });

                if (record) {
                    cell.Id = record.Id;
                    cell.MaterialTransferId = record.MaterialTransferId;
                    cell.SalesOrderId = record.SalesOrderId;
                    cell.secondCharacteristicsId = record.SecondCharacteristicsId;
                    cell.qty = record.Qty;
                }

                row.cells.push(cell);
            });

            $scope.matrix.push(row);
        });
    };

    $scope.saveColorSizeMatrix = function () {
        try {

            var data = [];

            angular.forEach($scope.matrix, function (row) {

                angular.forEach(row.cells, function (cell) {

                    data.push({
                        Id: cell.Id ? cell.Id : null,
                        MaterialTransferId: $scope.ModelNew.Id,
                        SalesOrderId: row.SalesOrderId,
                        ColorId: row.colorId,
                        SizeId: cell.sizeId,
                        Qty: cell.qty || 0
                    });

                });

            });

            if (baseService.arrayLength(data) > 0) {

                $http({
                    method: 'POST',
                    url: 'OrderManagements/MasterOrder/SaveColorSizeMatrix',
                    data: {
                        data: data
                    }
                }).then(function successCallback(response) {

                    if (response.data.Error === true) {
                        ShowResult(response.data.Message, 'failure');
                    }
                    else {
                        ShowResult(response.data.Message, 'success');
                        $scope.GetMaterialTransferSKUMatrix();
                    }

                }, function errorCallback(response) {

                    ShowResult(
                        response.data && response.data.Message
                            ? response.data.Message
                            : 'Error saving Color Size Matrix',
                        'failure'
                    );

                });
            }

        } catch (e) {
            ShowResult(e.message || e, 'failure');
        }
    };

    $scope.CartonList = [];
    $scope.GetColorSizeMatrixCarton = function () {
        $http({
            method: 'POST',
            url: "OrderManagements/MasterOrder/GetColorSizeMatrixCarton",
            data: { 'materialTransferId': $scope.ModelNew.Id },
            dataType: 'JSON'
        }).then(function successCallback(response) {
            $scope.CartonList = response.data;
        });
    }

    //$scope.AddCartonRow = function () {
    //    $scope.CartonList.push({
    //        Id: -(Math.floor(Math.random() * 1000000) + 1),
    //        NoOfCarton: 1,
    //        CartonRefNo: '',
    //        PackedById: null,
    //        Remark: '',
    //        QRQty: 1
    //    });
    //};
    //$scope.AddCartonRow();

    //$scope.RemoveCartonRow = function (index) {
    //    $scope.CartonList.splice(index, 1);
    //};

    $scope.SaveChild = function () {
        try {
            if (baseService.isUndefinedOrNull($scope.ModelNew.Id)) throw "Save the transfer first.";
            if (baseService.isUndefinedOrNull($scope.CModelNew.NoOfCarton)) throw "Enter No Of Carton.";
            if (baseService.isUndefinedOrNull($scope.CModelNew.PackedById)) throw "Enter PackedBy.";
            if (baseService.isUndefinedOrNull($scope.CModelNew.CartonRefNo)) throw "Enter Carton Ref No.";
            $scope.CModelNew.MaterialTransferId = $scope.ModelNew.Id;

            $http({
                method: 'POST',
                url: 'OrderManagements/MasterOrder/SaveCarton',
                data: { 'data': $scope.CModelNew },
                dataType: 'JSON'
            }).then(function (response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                } else {

                    ShowResult(response.data.Message, 'success');
                    $scope.GetColorSizeMatrixCarton();
                    $scope.ClearChild();
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            });
        } catch (e) {
            ShowResult(e, 'failure');
        }
    };

    $scope.ClearChild = function () {
        $scope.CModel = {
            Id: null,
            MaterialTransferId: null,
            NoOfCarton: null,
            CartonRefNo: null,
            PackedById: null,
            Remarks: null
        };
        $scope.CModelNew = angular.copy($scope.CModel);
    }

    $scope.pdfdownloadgriddataUrl = 'GridReports/DownloadPdf';
    $scope.QRCodeGenerateModel = {};
    $scope.generateQRCode = function (obj) {
        try {
            $scope.QRCodeGenerateModel.LineItemReference = obj.data.LineItemReference;
            $scope.QRCodeGenerateModel.SKUColor = obj.data.SKUColor;
            $scope.QRCodeGenerateModel.SKUSize = obj.data.SKUSize;
            $scope.QRCodeGenerateModel.Qty = obj.data.Qty;
            $scope.QRCodeGenerateModel.PacketRegistrationId = obj.data.CartonId;
            $scope.QRCodeGenerateModel.ComboRefNo = obj.data.ComboRefNo;
            $scope.fileName = "QRCode_" + $scope.QRCodeGenerateModel.PacketRegistrationId + ".pdf"; // was "QRCode.pptx" — fix extension too

            $http({
                method: 'POST',
                url: "OrderManagements/MasterOrder/GenerateActualQRCode",
                data: { 'data': $scope.QRCodeGenerateModel },
                dataType: 'JSON'
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    $window.open($scope.pdfdownloadgriddataUrl + "?FileName=" + $scope.fileName);
                }
            }, function errorCallBack(response) {
                ShowResult(response.data.Message, 'failure');
            });
        } catch (e) {
            ShowResult(e, 'failure');
        }
    }
}
