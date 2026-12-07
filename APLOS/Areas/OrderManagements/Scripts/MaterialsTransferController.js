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
            data: { 'parameters': $scope.parameters, 'materialTransferId': $scope.ModelNew.Id },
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


    $scope.loadMatrix_ = function (data) {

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

    $scope.loadMatrix = function (data) {

        // Reset previous data
        $scope.colors = [];
        $scope.sizes = [];
        $scope.matrix = [];

        var colorMap = {};
        var sizeMap = {};
        var recordMap = {};

        // Step 1: Get unique colors, sizes and records
        angular.forEach(data, function (item) {

            // Unique Color by SalesOrderId + ColorId
            var colorKey = item.SalesOrderId + "_" + item.ColorId;

            if (!colorMap[colorKey]) {

                colorMap[colorKey] = {
                    id: item.ColorId,
                    name: item.ColorName,
                    SalesOrderId: item.SalesOrderId
                };

                $scope.colors.push(colorMap[colorKey]);
            }

            // Unique Size
            if (!sizeMap[item.SizeId]) {

                sizeMap[item.SizeId] = {
                    id: item.SizeId,
                    name: item.SizeName
                };

                $scope.sizes.push(sizeMap[item.SizeId]);
            }

            // Record by SalesOrder + Color + Size
            var recordKey = item.SalesOrderId + "_" +
                item.ColorId + "_" +
                item.SizeId;

            recordMap[recordKey] = item;
        });

        // Step 2: Generate matrix rows
        angular.forEach($scope.colors, function (color) {

            var row = {
                colorId: color.id,
                colorName: color.name,
                SalesOrderId: color.SalesOrderId,
                cells: []
            };

            angular.forEach($scope.sizes, function (size) {

                var recordKey = color.SalesOrderId + "_" +
                    color.id + "_" +
                    size.id;

                var record = recordMap[recordKey];

                var cell = {
                    Id: record ? record.Id : null,

                    MaterialTransferId: record  ? record.MaterialTransferId : $scope.ModelNew.Id,

                    SalesOrderId: color.SalesOrderId,
                    sizeId: size.id,

                    qty: 0,

                    skuQty: 0,
                    otherTransferQty: 0,
                    availableQty: 0
                };

                if (record) {
                    cell.Id = record.Id;
                    cell.MaterialTransferId = record.MaterialTransferId;

                    //cell.qty = record.Qty != null
                    //    ? Number(record.Qty)
                    //    : 0;
                    cell.qty = record.Qty;
                    cell.skuQty = Number(record.SKUQty || 0);
                    cell.otherTransferQty = Number(record.OtherTransferQty || 0);
                    cell.availableQty = Number(record.AvailableQty || 0);
                }

                row.cells.push(cell);
            });

            $scope.matrix.push(row);
        });
    };

    $scope.getColor = function (item) {
        var v = item;
        if (v === 1 || v === '1' || v === true) {
            return 'filled';
        } else {
            return 'empty';
        }
    };


    $scope.validateQty = function (cell) {

        var qty = Number(cell.qty);

        if (cell.qty === null || cell.qty === '' || isNaN(qty)) {
            return;
        }

        var availableQty = Number(cell.availableQty || 0);

        if (qty < 0) {
            cell.qty = 0;
            ShowResult("Qty cannot be negative.", "failure");
            return;
        }

        if (qty > availableQty) {

            cell.qty = availableQty;

            ShowResult(
                "Maximum available Qty is " + availableQty,
                "failure"
            );

            return;
        }
    };

    $scope.saveColorSizeMatrix = function () {

        try {

            var data = [];
            var isValid = true;

            angular.forEach($scope.matrix, function (row) {

                angular.forEach(row.cells, function (cell) {

                    var qty = Number(cell.qty || 0);
                    var availableQty = Number(cell.availableQty || 0);

                    // Validate Qty
                    if (qty < 0 || qty > availableQty) {
                        isValid = false;
                    }

                    data.push({
                        Id: cell.Id || null,
                        MaterialTransferId: $scope.ModelNew.Id,
                        SalesOrderId: row.SalesOrderId,
                        ColorId: row.colorId,
                        SizeId: cell.sizeId,
                        Qty: qty
                    });

                });

            });

            // Stop if validation fails
            if (!isValid) {
                ShowResult(
                    "Input Qty cannot be greater than Available Qty.",
                    "failure"
                );
                return;
            }

            if (data.length === 0) {
                ShowResult("No data found to save.", "failure");
                return;
            }

            // Save data
            $http({
                method: 'POST',
                url: 'OrderManagements/MasterOrder/SaveColorSizeMatrix',
                data: {
                    data: data
                }
            }).then(function successCallback(response) {

                if (response.data.Error === true) {

                    ShowResult(response.data.Message, 'failure');

                } else {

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
            $scope.QRCodeGenerateModel.MaterialTransferId = obj.data.MaterialTransferId;
            $scope.QRCodeGenerateModel.NoOfCarton = obj.data.NoOfCarton;
            $scope.QRCodeGenerateModel.CartonRefNo = obj.data.CartonRefNo;
            $scope.QRCodeGenerateModel.PackedBy = obj.data.PackedBy;
            $scope.fileName = "QRCode_" + $scope.QRCodeGenerateModel.MaterialTransferId + ".pdf"; // was "QRCode.pptx" — fix extension too

            $http({
                method: 'POST',
                url: "OrderManagements/ProductionOrder/GenerateSKUQRCode",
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

    $scope.GenerateCarton = function (data) {
        try {
            var obj = {
                Id: null,
                ColorSizeMatrixCartonId: data.data.Id,
                MaterialTransferId: data.data.MaterialTransferId,
                NoOfPcs: 0,
                NoOfPack: data.data.NoOfCarton,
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
                url: "OrderManagements/MasterOrder/GenerateCarton",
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

    $scope.MatrixCartonList = [];
    $scope.GetCartonList = function (data) {
        $scope.CartonMasterId = data.data.Id;
        $http({
            method: 'POST',
            url: 'OrderManagements/MasterOrder/GetMatrixCartonList?masterId=' + data.data.Id
        }).then(function successCallback(response) {
            $scope.MatrixCartonList = response.data;
            $scope.columns = [];

            if ($scope.MatrixCartonList.length > 0) {
                angular.forEach(Object.keys($scope.MatrixCartonList[0]), function (key) {
                    $scope.columns.push({
                        field: key,
                        headerText: key,
                        width: 140
                    });
                });
            }


            angular.element(document.querySelector('#CartonPopUp')).modal('show');
        });
    }

    $scope.removeCombo = function (data) {
        $scope.SOobj = data.data;
        $scope.message_confirmation = 'Are you sure want to delete Carton Ref No [ ' + $scope.SOobj.CartonRefNo + ' ]';
        angular.element(document.querySelector('#confirmComboDelPopUp')).modal('show');
    };
    $scope.DeleteCombo = function () {
        if (!baseService.isUndefinedOrNull($scope.SOobj.Id)) {
            $http({
                method: 'POST',
                url: 'OrderManagements/MasterOrder/DeleteCombo?id=' + $scope.SOobj.Id
            }).then(function successCallback(response) {
                if (response.data.Error === true) {
                    ShowResult(response.data.Message, 'failure');
                }
                else {
                    ShowResult(response.data.Message, 'success');
                    $scope.GetColorSizeMatrixCarton();
                }
            }, function () {
                ShowResult(commonMessage.NetworkError, 'failure');
            }).finally(function () {
            });
        }

    };

    $scope.exportcombogriddataUrl = 'GridReports/ExcelExportWithoutAddress';
    $scope.downloadgriddataUrl = 'GridReports/Download';
    $scope.CartonReportExcel = function () {
        var dataListUnDisbursed = [];
        var gUnDisbursed = $("#GridC").data("ejGrid");
        dataListUnDisbursed = gUnDisbursed.getFilteredRecords();

        if (dataListUnDisbursed.length == 0) {
            dataListUnDisbursed = $scope.MatrixCartonList;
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

    $scope.CloseCG = function () {
        angular.element(document.querySelector('#CartonPopUp')).modal('hide');
    }
}
