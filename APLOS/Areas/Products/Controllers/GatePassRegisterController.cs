using Library.Crosscutting.Security;
using Library.Service.Helpers;
using Syncfusion.XlsIO;
using System;
using System.Data;
using System.Threading;
using System.Web.Mvc;
using Syncfusion.ExcelToPdfConverter;
using Syncfusion.Pdf;
using Library.MaterialManagement.InventoryManagements;
using Library.Data.Sql;
using System.Collections.Generic;
using Aplos.Properties;
using Library.Security.Core;
using System.Linq;
using System.Drawing;
using System.IO;

namespace Aplos.Areas.Products.Controllers
{
    public class GatePassRegisterController : Controller
	{
		#region Constructor
		GatePassService gps = new GatePassService();
        private readonly ISqlRepository _sqlRepository;

        public GatePassRegisterController(ISqlRepository R
            )
		{
            _sqlRepository = R;
        }

		#endregion Constructor

		#region Aplos

		public ActionResult Aplos()
		{
			return View();
		}
        public ActionResult GatePassReasonMaster()
        {
            return View();
        }


        #endregion Aplos


        [HttpGet, Authorize]
		public ActionResult getGatePassRegister()
        {
			return Json(gps.getGatePassRegister(), JsonRequestBehavior.AllowGet);
        }

		[Authorize, HttpGet]
		public ActionResult GatePassReportExcel()
		{
			var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
			try
			{
				

				ExcelEngine excelEngine = new ExcelEngine();

				IWorkbook workbook = getAllData();

				string strFileName = "Gate Pass Register.xlsx";
				workbook.SaveAs(strFileName, ExcelSaveType.SaveAsXLS, System.Web.HttpContext.Current.Response, ExcelDownloadType.PromptDialog);
				workbook.Close();
			}
			catch (Exception ex)
			{
				return Json(ex.Message, JsonRequestBehavior.AllowGet);

			}
			return null;
		}

		[HttpGet, Authorize]
		public ActionResult GatePassReportPdf()

		{
			var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
			try
			{

				ExcelEngine excelEngine = new ExcelEngine();

				IWorkbook workbook = getAllData();

				string strFileName = "Gate Pass Register.pdf";
				ExcelToPdfConverter convert = new ExcelToPdfConverter(workbook);
				PdfDocument pdfDoc = convert.Convert();
				workbook.Close();
				pdfDoc.Save(strFileName, System.Web.HttpContext.Current.Response, HttpReadType.Save);

			}
			catch (Exception ex)
			{
				return Json(ex.Message, JsonRequestBehavior.AllowGet);

			}
			return null;
		}


        private IWorkbook getAllData()
        {
            var excelEngine = new ExcelEngine();
            var report = new ReportUtility();
            var workbook = report.GetWorkbook(ref excelEngine, 3);
            workbook.Version = ExcelVersion.Excel2016;

            var sheet = workbook.Worksheets[0];
            sheet.Name = "Gate Pass Register Report";



            int ROW = 6;
            int endCol = 1;
            int COL = 1;

            DataTable dt = gps.getGatePassRegisterReport();

            #region Grid Headers

            report.SetHeaderText(ref sheet, ROW, COL, "GatePassDetailId", 13, ExcelHAlign.HAlignCenter);
            int ColGPDId = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GatePassMasterId", 13, ExcelHAlign.HAlignCenter);
            int ColGPMId = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "CompanyGroup", 13, ExcelHAlign.HAlignCenter);
            int ColCompanyGroup = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Plant", 13, ExcelHAlign.HAlignCenter);
            int ColPlant = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GatePassType", 13, ExcelHAlign.HAlignCenter);
            int ColGatePassType = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GatePassStatus", 13, ExcelHAlign.HAlignCenter);
            int ColGatePassStatus = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPMReturnableDate", 13, ExcelHAlign.HAlignCenter);
            int ColRetDate = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GatePassEntryDate", 13, ExcelHAlign.HAlignCenter);
            int ColEntryDate = COL;
            COL++; 
            report.SetHeaderText(ref sheet, ROW, COL, "Material", 13, ExcelHAlign.HAlignCenter);
            int ColMaterial = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Article", 13, ExcelHAlign.HAlignCenter);
            int ColArt = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "FirstCharacteristics", 13, ExcelHAlign.HAlignCenter);
            int ColFC = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "FirstCharacteristicsValue", 13, ExcelHAlign.HAlignCenter);
            int ColFCV = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "SecondCharacteristics", 13, ExcelHAlign.HAlignCenter);
            int ColSC = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "SecondCharacteristicsValue", 13, ExcelHAlign.HAlignCenter);
            int ColSCV = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ThirdCharacteristics", 13, ExcelHAlign.HAlignCenter);
            int ColTC = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ThirdCharacteristicsValue", 13, ExcelHAlign.HAlignCenter);
            int ColTCV = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "MaterialDetail", 13, ExcelHAlign.HAlignCenter);
            int ColmaterialDetail = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "TransactionQty", 13, ExcelHAlign.HAlignCenter);
            int ColTrnQty = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "UOM", 13, ExcelHAlign.HAlignCenter);
            int ColUom = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Remarks", 13, ExcelHAlign.HAlignCenter);
            int ColRem = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "IsReturnable", 13, ExcelHAlign.HAlignCenter);
            int ColRet = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPDReturnableDate", 13, ExcelHAlign.HAlignCenter);
            int ColRtDate = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "IsMutilated", 13, ExcelHAlign.HAlignCenter);
            int ColMul = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Rate", 13, ExcelHAlign.HAlignCenter);
            int ColRate = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ChallanNo", 13, ExcelHAlign.HAlignCenter);
            int ColChlNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ChallanNoDetailId", 13, ExcelHAlign.HAlignCenter);
            int ColChlDetail = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "PurposeofGatePass", 13, ExcelHAlign.HAlignCenter);
            int ColPGP = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ConsignmentNo", 13, ExcelHAlign.HAlignCenter);
            int ColConsigNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPDDriverName", 13, ExcelHAlign.HAlignCenter);
            int ColDriverN = COL;
            COL++;

           

            report.SetHeaderText(ref sheet, ROW, COL, "FromEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColFrEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Through", 13, ExcelHAlign.HAlignCenter);
            int Colthrough = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "CourierName", 13, ExcelHAlign.HAlignCenter);
            int ColCourierName = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "RunnerEmployeeId", 13, ExcelHAlign.HAlignCenter);
            int ColRunner = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToType", 13, ExcelHAlign.HAlignCenter);
            int ColTType = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToParty", 13, ExcelHAlign.HAlignCenter);
            int ColTParty = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToBuyer", 13, ExcelHAlign.HAlignCenter);
            int ColTBuyer = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToPlant", 13, ExcelHAlign.HAlignCenter);
            int ColTPlant = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToUnit", 13, ExcelHAlign.HAlignCenter);
            int ColTUnit = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToDivision", 13, ExcelHAlign.HAlignCenter);
            int ColTDiv = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ToDepartment", 13, ExcelHAlign.HAlignCenter);
            int ColTDep = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "DepartmentEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColDepEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "OtherCompanyName", 13, ExcelHAlign.HAlignCenter);
            int ColOtherCmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "MobileNo", 13, ExcelHAlign.HAlignCenter);
            int ColMobNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "Address", 13, ExcelHAlign.HAlignCenter);
            int ColAdd = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPMRemarks", 13, ExcelHAlign.HAlignCenter);
            int ColRemarks = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "CheckedByEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColChkEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "CheckedByStatus", 13, ExcelHAlign.HAlignCenter);
            int ColChkSt = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "CheckedHoldRejectReason", 13, ExcelHAlign.HAlignCenter);
            int ColChkRej = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ApprovedByEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColAppEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ApprovedHoldRejectReason", 13, ExcelHAlign.HAlignCenter);
            int ColAppRej = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "SenderSecurityEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColSecEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "SenderSecurityApprovedStatus", 13, ExcelHAlign.HAlignCenter);
            int ColSecSt = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ReceiverSecurityEmployee", 13, ExcelHAlign.HAlignCenter);
            int ColRecEmp = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ReceiverSecurityApprovedStatus", 13, ExcelHAlign.HAlignCenter);
            int ColRecSt = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "VendorBuyerOtherCompanyReceivedStatus", 13, ExcelHAlign.HAlignCenter);
            int ColVendor = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPMChallanNo", 13, ExcelHAlign.HAlignCenter);
            int ColChalanNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "TransportAgentMobileNo", 13, ExcelHAlign.HAlignCenter);
            int ColTrpMob = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "TransportAgentName", 13, ExcelHAlign.HAlignCenter);
            int ColTrpName = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "VehicleNo", 13, ExcelHAlign.HAlignCenter);
            int ColVehNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GateOutStatus", 13, ExcelHAlign.HAlignCenter);
            int ColOutSt = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GateRegisterType", 13, ExcelHAlign.HAlignCenter);
            int ColRegType = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "ReceivedChallanNo", 13, ExcelHAlign.HAlignCenter);
            int ColRecChlNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "InvoiceNo", 13, ExcelHAlign.HAlignCenter);
            int ColInvNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "PurposeofGatePass", 13, ExcelHAlign.HAlignCenter);
            int ColPurGatePass = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "GPMConsignmentNo", 13, ExcelHAlign.HAlignCenter);
            int ColConsignNo = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "DriverName", 13, ExcelHAlign.HAlignCenter);
            int ColDriverName = COL;
            COL++;

            report.SetHeaderText(ref sheet, ROW, COL, "NoOfPackages", 13, ExcelHAlign.HAlignCenter);
            int ColPackages = COL;
            COL++;


            ROW++;
            endCol = COL;
            #endregion Headers


            var startRow = 0;
            var endRow = 0;
            int RowIndex = ROW;
            startRow = ROW;

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                sheet[ROW, ColGPDId].Text = dt.Rows[i]["GatePassDetailId"].ToString();
                sheet[ROW, ColGPMId].Text = dt.Rows[i]["GatePassMasterId"].ToString();
                sheet[ROW, ColCompanyGroup].Text = dt.Rows[i]["CompanyGroup"].ToString();
                sheet[ROW, ColPlant].Text = dt.Rows[i]["Plant"].ToString();
                sheet[ROW, ColGatePassType].Text = dt.Rows[i]["GatePassType"].ToString();
                sheet[ROW, ColGatePassStatus].Text = dt.Rows[i]["GatePassStatus"].ToString();
                sheet[ROW, ColRetDate].Text = dt.Rows[i]["GPMReturnableDate"].ToString();
                sheet[ROW, ColEntryDate].Text = dt.Rows[i]["GatePassEntryDate"].ToString();
                sheet[ROW, ColMaterial].Text = dt.Rows[i]["Material"].ToString();
                sheet[ROW, ColArt].Text = dt.Rows[i]["Article"].ToString();
                sheet[ROW, ColFC].Text = dt.Rows[i]["FirstCharacteristics"].ToString();
                sheet[ROW, ColFCV].Text = dt.Rows[i]["FirstCharacteristicsValue"].ToString();
                sheet[ROW, ColSC].Text = dt.Rows[i]["SecondCharacteristics"].ToString();
                sheet[ROW, ColSCV].Text = dt.Rows[i]["SecondCharacteristicsValue"].ToString();
                sheet[ROW, ColTC].Text = dt.Rows[i]["ThirdCharacteristics"].ToString();
                sheet[ROW, ColTCV].Text = dt.Rows[i]["ThirdCharacteristicsValue"].ToString();
                sheet[ROW, ColmaterialDetail].Text = dt.Rows[i]["MaterialDetail"].ToString();



                sheet[ROW, ColTrnQty].Text = dt.Rows[i]["TransactionQty"].ToString();
                sheet[ROW, ColUom].Text = dt.Rows[i]["UOM"].ToString();
                sheet[ROW, ColRem].Text = dt.Rows[i]["Remarks"].ToString();
                sheet[ROW, ColRet].Text = dt.Rows[i]["IsReturnable"].ToString();
                sheet[ROW, ColRtDate].Text = dt.Rows[i]["GPDReturnableDate"].ToString();
                sheet[ROW, ColMul].Text = dt.Rows[i]["IsMutilated"].ToString();
                sheet[ROW, ColRate].Text = dt.Rows[i]["Rate"].ToString();
                sheet[ROW, ColChlNo].Text = dt.Rows[i]["ChallanNo"].ToString();
                sheet[ROW, ColChlDetail].Text = dt.Rows[i]["ChallanNoDetailId"].ToString();
                sheet[ROW, ColPGP].Text = dt.Rows[i]["PurposeofGatePass"].ToString();

                sheet[ROW, ColConsigNo].Text = dt.Rows[i]["ConsignmentNo"].ToString();
                sheet[ROW, ColDriverN].Text = dt.Rows[i]["GPDDriverName"].ToString();
                
                sheet[ROW, ColFrEmp].Text = dt.Rows[i]["FromEmployee"].ToString();
                sheet[ROW, Colthrough].Text = dt.Rows[i]["Through"].ToString();

                sheet[ROW, ColCourierName].Text = dt.Rows[i]["CourierName"].ToString();
                sheet[ROW, ColRunner].Text = dt.Rows[i]["RunnerEmployeeId"].ToString();
                sheet[ROW, ColTType].Text = dt.Rows[i]["ToType"].ToString();
                sheet[ROW, ColTParty].Text = dt.Rows[i]["ToParty"].ToString();
                sheet[ROW, ColTBuyer].Text = dt.Rows[i]["ToBuyer"].ToString();
                sheet[ROW, ColTPlant].Text = dt.Rows[i]["ToPlant"].ToString();
                sheet[ROW, ColTUnit].Text = dt.Rows[i]["ToUnit"].ToString();
                sheet[ROW, ColTDiv].Text = dt.Rows[i]["ToDivision"].ToString();
                sheet[ROW, ColTDep].Text = dt.Rows[i]["ToDepartment"].ToString();
                sheet[ROW, ColDepEmp].Text = dt.Rows[i]["ToDepartment"].ToString();



                sheet[ROW, ColOtherCmp].Text = dt.Rows[i]["OtherCompanyName"].ToString();
                sheet[ROW, ColMobNo].Text = dt.Rows[i]["MobileNo"].ToString();
                sheet[ROW, ColAdd].Text = dt.Rows[i]["Address"].ToString();
                sheet[ROW, ColRemarks].Text = dt.Rows[i]["GPMRemarks"].ToString();
                sheet[ROW, ColChkEmp].Text = dt.Rows[i]["CheckedByEmployee"].ToString();
                sheet[ROW, ColChkSt].Text = dt.Rows[i]["CheckedByStatus"].ToString();
                sheet[ROW, ColChkRej].Text = dt.Rows[i]["CheckedHoldRejectReason"].ToString();
                sheet[ROW, ColAppEmp].Text = dt.Rows[i]["ApprovedByEmployee"].ToString();
                sheet[ROW, ColAppRej].Text = dt.Rows[i]["ApprovedHoldRejectReason"].ToString();
                sheet[ROW, ColSecEmp].Text = dt.Rows[i]["SenderSecurityEmployee"].ToString();



                sheet[ROW, ColSecSt].Text = dt.Rows[i]["SenderSecurityApprovedStatus"].ToString();
                sheet[ROW, ColRecEmp].Text = dt.Rows[i]["ReceiverSecurityEmployee"].ToString();
                sheet[ROW, ColRecSt].Text = dt.Rows[i]["ReceiverSecurityApprovedStatus"].ToString();
                sheet[ROW, ColVendor].Text = dt.Rows[i]["VendorBuyerOtherCompanyReceivedStatus"].ToString();
                sheet[ROW, ColChalanNo].Text = dt.Rows[i]["GPMChallanNo"].ToString();
                sheet[ROW, ColTrpMob].Text = dt.Rows[i]["TransportAgentMobileNo"].ToString();
                sheet[ROW, ColTrpName].Text = dt.Rows[i]["TransportAgentName"].ToString();
                sheet[ROW, ColVehNo].Text = dt.Rows[i]["VehicleNo"].ToString();
                sheet[ROW, ColOutSt].Text = dt.Rows[i]["GateOutStatus"].ToString();
                sheet[ROW, ColRegType].Text = dt.Rows[i]["GateRegisterType"].ToString();

                sheet[ROW, ColRecChlNo].Text = dt.Rows[i]["ReceivedChallanNo"].ToString();
                sheet[ROW, ColInvNo].Text = dt.Rows[i]["InvoiceNo"].ToString();
                sheet[ROW, ColPurGatePass].Text = dt.Rows[i]["PurposeofGatePass"].ToString();
                sheet[ROW, ColConsignNo].Text = dt.Rows[i]["GPMConsignmentNo"].ToString();
                sheet[ROW, ColDriverName].Text = dt.Rows[i]["DriverName"].ToString();
                sheet[ROW, ColPackages].Text = dt.Rows[i]["NoOfPackages"].ToString();






            sheet.Range[ROW, 1, ROW, endCol].BorderInside(ExcelLineStyle.Hair);
                sheet.Range[ROW, 1, ROW, endCol].BorderAround(ExcelLineStyle.Hair);

                ROW++;

            }

            ROW++;
           
            
            endRow = ROW - 1;
            endRow = ROW - 1;

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            sheet.UsedRange.WrapText = true;
            sheet.UsedRange.CellStyle.Font.Size = 8;
            ReportUtility reportUtility = new ReportUtility();
            reportUtility.PlantHeader(ref sheet, endCol, "Gate Pass Register Report", identity.PlantId);
            reportUtility.PageSetup(ref sheet, 6, ExcelPageOrientation.Landscape);
            return workbook;
        }

        #region Gate Pass Reason Master
         
        [Authorize, HttpGet]
        public JsonResult GetCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,StandardName AS Text FROM [HKP].[GatePassReasonMaster]"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetDataList(string column, string value)
        {
            string strkey = "1=1";
            // column comes from the browser, so only known column names are allowed into the SQL text
            string[] allowedColumns = new string[] { "Id", "Sequence", "Code", "ShortName", "StandardName", "UserName", "Category", "SubCategory", "ResponsiblePersonId" };
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false && Array.IndexOf(allowedColumns, column) >= 0)
                strkey = column + " like '%" + SqlEsc(value) + "%'";

            string sql = @"select top 100 * from (SELECT TT.* FROM [HKP].[GatePassReasonMaster] TT) AS TEMP WHERE " + strkey + " order by sequence";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetAutoSequence()
        {
            return Json(GetSequence(), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Create(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from [HKP].[GatePassReasonMaster] where Code='" + SqlEsc(data["Code"]) + "' AND  Id<>'" + SqlEsc(data["Id"]) + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same Code already exists!!!");

                con.OpenDataSetThroughAdapter("select * from [HKP].[GatePassReasonMaster] where Id='" + SqlEsc(data["Id"]) + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID("GatePassReasonMaster", out _Id);

                    data["Id"] = _Id;
                    AddNewRow(dsMaster.Tables[0], data);
                    smg = AplosMessage.Insert;
                }
                else
                {
                    _Id = data["Id"].ToString();
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                    smg = AplosMessage.Updated;
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                return Json(new { Error = false, Data = data, Sequence = GetSequence(), Message = smg });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [HKP].[GatePassReasonMaster] where Id='" + SqlEsc(id) + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted, Sequence = GetSequence() }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private double GetSequence()
        {
            DataTable dt = _sqlRepository.GetDataTable(@"SELECT  isnull(Max(Sequence),0) AS Sequence FROM [HKP].[GatePassReasonMaster]");
            if (dt.Rows.Count > 0)
                return clsStaticInfo.dbl(dt.Rows[0]["Sequence"].ToString()) + 1;

            return 1;
        }

        private static string SqlEsc(object value)
        {
            return Convert.ToString(value).Replace("'", "''");
        }

        private void AddNewRow(DataTable dt, Dictionary<string, object> sourceData)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            DataRow dr = dt.NewRow();

            foreach (var item in sourceData.Keys)
            {
                try
                {
                    dr[item] = sourceData[item];
                }
                catch (Exception)
                {
                }
            }

            dr["AddedBy"] = identity.Name;
            dr["AddedDate"] = System.DateTime.Now.ToString();
            dr["AddedFromIP"] = identity.IPAddress;
            dt.Rows.Add(dr);
        }

        private void EditRow(DataRow dr, Dictionary<string, object> sourceData)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            dr.BeginEdit();

            foreach (var item in sourceData.Keys)
            {
                try
                {
                    dr[item] = sourceData[item];
                }
                catch (Exception)
                {
                }
            }

            dr["UpdatedBy"] = identity.Name;
            dr["UpdatedDate"] = System.DateTime.Now.ToString();
            dr["UpdatedFromIP"] = identity.IPAddress;

            dr.EndEdit();
        }

        #endregion

        #region Gate Pass Dashboard
        // =====================================================================================
        //  কন্ট্রোলার: এই পুরো region টা বসাও (Grievance যেখানে আছে সেই কন্ট্রোলারেই দেওয়া যাবে)।
        //  তারপর 3_Controller_ExcelReport.cs এর region টাও একই কন্ট্রোলারে বসাও।
        //  using: System, System.IO, System.Web.Mvc, Syncfusion.XlsIO
        // =====================================================================================

        // পেজ খোলা
        [HttpGet, Authorize]
        public ActionResult GatePassDashboard()
        {
            return View();
        }

        // From Date - To Date অনুযায়ী ড্যাশবোর্ডের সব ডাটা।
        // Auto Refresh আগের version পাঠায়; ডাটা না বদলালে শুধু Changed = false ফেরত যায়।
        [HttpGet, Authorize]
        public JsonResult GetGatePassDashboard(string fromDate, string toDate, string version = null)
        {
            try
            {
                DateTime from = ParseGatePassDate(fromDate, "From Date");
                DateTime to = ParseGatePassDate(toDate, "To Date");
                if (from > to) throw new Exception("From Date cannot be after To Date.");

                // version আগে নেওয়া হয়, যাতে মাঝখানে এন্ট্রি হলে পরের বার ধরা পড়ে
                string current = gps.GetGatePassVersion(from, to);
                if (!string.IsNullOrEmpty(version) && version == current)
                    return Json(new { Error = false, Changed = false }, JsonRequestBehavior.AllowGet);

                var result = Json(new
                {
                    Error = false,
                    Changed = true,
                    Version = current,
                    GatePasses = gps.GetGatePassList(from, to)
                }, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Excel ডাউনলোড : স্ক্রিনের তারিখ ও ফিল্টার অনুযায়ী
        // report = overall (সব শিট) / reason / date / employee / hours / outside / list
        [HttpGet, Authorize]
        public ActionResult GatePassExcelReport(string fromDate, string toDate, string filters, string report = "overall")
        {
            try
            {
                DateTime from = ParseGatePassDate(fromDate, "From Date");
                DateTime to = ParseGatePassDate(toDate, "To Date");
                if (from > to) throw new Exception("From Date cannot be after To Date.");

                string reportFileName;
                IWorkbook workbook = BuildGatePassWorkbook(out reportFileName, from, to, filters, report,
                    gps.GetGatePassList(from, to));
                using (var ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);
                    workbook.Close();
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", reportFileName + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

        private static DateTime ParseGatePassDate(string value, string name)
        {
            string[] formats = { "dd-MMM-yyyy", "d-MMM-yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
            DateTime d;
            if (!DateTime.TryParseExact((value ?? "").Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.None, out d))
                throw new Exception(name + " is required.");
            return d.Date;
        }
        #endregion

        #region Gate Pass Dashboard : Excel Report
        // =====================================================================================
        //  2_Controller.cs এর region এর ঠিক নিচে, একই কন্ট্রোলারে বসাও।
        //  Overall রিপোর্টে ৫টা শিট; আলাদা রিপোর্ট চাইলে শুধু সেই শিটটা।
        //  হিসাব স্ক্রিনের মতোই। ReportUtility অন্য রিপোর্টের মতোই ব্যবহার হয়েছে।
        //  using: System, System.Linq, System.Collections.Generic, System.Drawing, Syncfusion.XlsIO
        // =====================================================================================
        private IWorkbook BuildGatePassWorkbook(out string reportFileName, DateTime from, DateTime to, string filters, string report,
            List<Dictionary<string, object>> rows)
        {
            // report কী : শিটের নাম
            var names = new Dictionary<string, string>
            {
                { "summary", "Summary" }, { "reason", "Reason Summary" }, { "date", "Datewise Summary" },
                { "employee", "Employeewise Summary" }, { "minutes", "Employeewise Minutes" },
                { "outside", "Not Returned" }, { "list", "Gate Pass List" }
            };
            bool overall = string.IsNullOrWhiteSpace(report) || report == "overall";
            if (!overall && !names.ContainsKey(report)) throw new Exception("Report is not valid.");
            string[] sheets = overall ? new[] { "summary", "employee", "minutes", "outside", "list" } : new[] { report };

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            reportFileName = "GatePass_" + (overall ? "Overall" : names[report].Replace(" ", "")) + "_"
                           + from.ToString("dd-MMM-yyyy", inv) + "_to_" + to.ToString("dd-MMM-yyyy", inv);
            string filterText;
            List<Dictionary<string, object>> allRows;      // Period ছাড়া, Datewise অংশের জন্য (স্ক্রিনের মতো)
            rows = FilterGatePass(rows, filters, out filterText, out allRows);
            string period = "Date: " + from.ToString("dd-MMM-yyyy", inv) + " to " + to.ToString("dd-MMM-yyyy", inv) + "     Filter: " + filterText;

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, sheets.Length);
            workbook.Version = ExcelVersion.Excel2013;

            for (int i = 0; i < sheets.Length; i++)
            {
                var sheet = workbook.Worksheets[i];
                sheet.Name = names[sheets[i]];
                int lastCol;
                switch (sheets[i])
                {
                    case "summary": lastCol = GpSummarySheet(sheet, rows, allRows); break;
                    case "reason": GpWidths(sheet, 34, 16, 12); GpReasonTable(sheet, 4, rows); lastCol = 3; break;
                    case "date": GpWidths(sheet, 34, 16); GpDateTable(sheet, 4, allRows); lastCol = 2; break;
                    case "employee": lastCol = GpEmployeeSheet(sheet, rows); break;
                    case "minutes": lastCol = GpMinutesSheet(sheet, rows); break;
                    case "outside": lastCol = GpListSheet(sheet, rows.Where(r => GpText(r, "GatepassStatus") == "Outside")); break;
                    default: lastCol = GpListSheet(sheet, rows); break;
                }
                GpTitle(sheet, 1, sheets[i] == "summary" ? "GatePass Dashboard" : "GatePass - " + names[sheets[i]], 14);
                sheet.Range[2, 1].Text = period;
                reportUtility.PageSetup(ref sheet, lastCol, ExcelPageOrientation.Landscape);
            }
            workbook.Worksheets[0].Activate();
            return workbook;
        }

        // filters = {"Reason":["..."],"GatepassDate":["2026-12-28"]}; তারিখ শুরুর অংশ দিয়ে মেলে (বছর / মাস / দিন)
        private static List<Dictionary<string, object>> FilterGatePass(List<Dictionary<string, object>> rows, string filters, out string filterText,
            out List<Dictionary<string, object>> allRows)
        {
            string[] allowed = { "AddedBy", "Approvedby", "EmployeeDesignation", "GatepassStatus", "Reason", "EmployeeId", "GatepassDate" };
            filterText = "All";
            allRows = rows;
            if (string.IsNullOrWhiteSpace(filters)) return rows;

            var texts = new List<string>();
            List<string> periodDates = null;      // Period = [শুরু, শেষ], যেমন ["2026-12-29","2026-12-29"]
            foreach (var f in new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string, List<string>>>(filters))
            {
                if (f.Key == "Period" && f.Value != null && f.Value.Count == 2) periodDates = f.Value;
                if (!allowed.Contains(f.Key) || f.Value == null || f.Value.Count == 0) continue;
                string key = f.Key;
                List<string> values = f.Value;
                rows = rows.Where(r => key == "GatepassDate"
                    ? values.Any(v => GpText(r, key).StartsWith(v, StringComparison.Ordinal))
                    : values.Contains(GpName(r, key))).ToList();
                texts.Add(key == "EmployeeId" ? "Employee = " + (rows.Count > 0 ? GpText(rows[0], "EmployeeName") : "")
                                              : key + " = " + string.Join(", ", values));
            }
            allRows = rows;
            if (periodDates != null)
            {
                rows = rows.Where(r => string.CompareOrdinal(GpDay(r), periodDates[0]) >= 0 && string.CompareOrdinal(GpDay(r), periodDates[1]) <= 0).ToList();
                texts.Insert(0, "Period = " + periodDates[0] + (periodDates[0] == periodDates[1] ? "" : " to " + periodDates[1]));
            }
            if (texts.Count > 0) filterText = string.Join("; ", texts);
            return rows;
        }

        // ---------- Summary : কার্ড, Top Reasons, Datewise ----------
        private static int GpSummarySheet(IWorksheet sheet, List<Dictionary<string, object>> rows, List<Dictionary<string, object>> allRows)
        {
            GpWidths(sheet, 34, 26, 22, 28);
            int row = GpHeader(sheet, 4, "Total Gatepass", "Avg Outside Duration(Min)", "Total Planned Min", "Total Actual Outside Min");
            sheet.Range[row, 1].Number = rows.Count;
            var outside = rows.Where(r => GpNumber(r, "OutsideMinutes").HasValue).Select(r => GpNumber(r, "OutsideMinutes").Value).ToList();
            if (outside.Count > 0) sheet.Range[row, 2].Number = outside.Average();
            sheet.Range[row, 2].NumberFormat = "0.00";
            sheet.Range[row, 3].Number = GpSum(rows, "PlannedMinutes");
            sheet.Range[row, 4].Number = GpSum(rows, "OutsideMinutes");
            sheet.Range[row, 1, row, 4].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[row, 1, row, 4].CellStyle.Font.Bold = true;
            GpBorder(sheet, 4, row, 4);

            GpTitle(sheet, row += 2, "Top Reasons", 12);
            row = GpReasonTable(sheet, row + 1, rows);
            GpTitle(sheet, ++row, "Datewise Gatepass Summary", 12);
            GpDateTable(sheet, row + 1, allRows);
            return 4;
        }

        private static int GpReasonTable(IWorksheet sheet, int first, List<Dictionary<string, object>> rows)
        {
            int row = GpHeader(sheet, first, "Reason", "Total Gatepass", "%");
            foreach (var g in GpByCount(rows, "Reason"))
            {
                sheet.Range[row, 1].Text = g.Key;
                sheet.Range[row, 2].Number = g.Count();
                sheet.Range[row, 3].Number = g.Count() / (double)rows.Count;
                sheet.Range[row++, 3].NumberFormat = "0.0%";
            }
            return GpTotal(sheet, first, row, 3, 2, rows.Count);
        }

        private static int GpDateTable(IWorksheet sheet, int first, List<Dictionary<string, object>> rows)
        {
            int row = GpHeader(sheet, first, "Date", "Total Gatepass");
            foreach (var g in rows.GroupBy(r => GpDay(r)).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                GpDate(sheet, row, 1, g.Key, "dd-MMM-yyyy");
                sheet.Range[row++, 2].Number = g.Count();
            }
            return GpTotal(sheet, first, row, 2, 2, rows.Count);
        }

        // ---------- Employeewise Summary : Approvedby > কর্মী, কলামে তারিখ (৩১ দিনের বেশি হলে মাস) ----------
        private static int GpEmployeeSheet(IWorksheet sheet, List<Dictionary<string, object>> rows)
        {
            var keys = rows.Select(r => GpDay(r)).Distinct().OrderBy(k => k, StringComparer.Ordinal).ToList();
            int len = keys.Count > 31 ? 7 : 10;
            if (len == 7) keys = keys.Select(k => k.Substring(0, 7)).Distinct().ToList();
            int lastCol = 4 + keys.Count;

            GpWidths(sheet, new double[] { 28, 16, 30 }.Concat(keys.Select(k => 10.0)).Concat(new[] { 10.0 }).ToArray());
            int row = GpHeader(sheet, 4, new[] { "Approvedby", "EmployeeCode", "EmployeeName" }
                .Concat(keys.Select(k => GpKeyLabel(k))).Concat(new[] { "Total" }).ToArray());
            foreach (var a in GpByCount(rows, "Approvedby"))
            {
                int first = row;
                foreach (var e in GpByCount(a, "EmployeeId").OrderByDescending(g => g.Count()).ThenBy(g => GpText(g.First(), "EmployeeName"), StringComparer.OrdinalIgnoreCase))
                {
                    sheet.Range[row, 2].Text = GpText(e.First(), "EmployeeCode");
                    sheet.Range[row, 3].Text = GpText(e.First(), "EmployeeName");
                    for (int c = 0; c < keys.Count; c++)
                    {
                        int n = e.Count(r => GpDay(r).Substring(0, len) == keys[c]);
                        if (n > 0) sheet.Range[row, 4 + c].Number = n;
                    }
                    sheet.Range[row++, lastCol].Number = e.Count();
                }
                GpMerge(sheet, first, row - 1, a.Key);
            }
            for (int c = 0; c < keys.Count; c++)
                sheet.Range[row, 4 + c].Number = rows.Count(r => GpDay(r).Substring(0, len) == keys[c]);
            GpTotal(sheet, 4, row, lastCol, lastCol, rows.Count);
            sheet.Range[5, 4].FreezePanes();
            return lastCol;
        }

        // ---------- Employeewise Minutes : Approvedby > কর্মী ----------
        private static int GpMinutesSheet(IWorksheet sheet, List<Dictionary<string, object>> rows)
        {
            GpWidths(sheet, 28, 16, 30, 20, 26, 18);
            int row = GpHeader(sheet, 4, "Approvedby", "EmployeeCode", "EmployeeName", "Total Planned Min", "Total Actual Outside Min", "Excess Minutes");
            foreach (var a in rows.GroupBy(r => GpName(r, "Approvedby")).OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase))
            {
                int first = row;
                foreach (var e in a.GroupBy(r => GpText(r, "EmployeeId")).OrderBy(g => GpText(g.First(), "EmployeeName"), StringComparer.OrdinalIgnoreCase).ThenBy(g => g.Key, StringComparer.Ordinal))
                {
                    sheet.Range[row, 2].Text = GpText(e.First(), "EmployeeCode");
                    sheet.Range[row, 3].Text = GpText(e.First(), "EmployeeName");
                    GpMinuteCells(sheet, row++, e);
                }
                GpMerge(sheet, first, row - 1, a.Key);
            }
            GpMinuteCells(sheet, row, rows);
            GpTotal(sheet, 4, row, 6, 0, 0);
            sheet.Range[5, 1].FreezePanes();
            return 6;
        }

        // Excess = আসল সময় - নির্ধারিত সময় (Power BI-এর মতো: না ফিরলে আসল সময় ০ ধরা হয়)
        private static void GpMinuteCells(IWorksheet sheet, int row, IEnumerable<Dictionary<string, object>> rows)
        {
            bool planned = rows.Any(r => GpNumber(r, "PlannedMinutes").HasValue), actual = rows.Any(r => GpNumber(r, "OutsideMinutes").HasValue);
            if (planned) sheet.Range[row, 4].Number = GpSum(rows, "PlannedMinutes");
            if (actual) sheet.Range[row, 5].Number = GpSum(rows, "OutsideMinutes");
            if (!planned && !actual) return;
            double excess = GpSum(rows, "OutsideMinutes") - GpSum(rows, "PlannedMinutes");
            sheet.Range[row, 6].Number = excess;
            sheet.Range[row, 6].NumberFormat = "0.00";
            if (excess > 0) sheet.Range[row, 6].CellStyle.Color = Color.Red;
        }

        // ---------- Not Returned / Gate Pass List ----------
        private static int GpListSheet(IWorksheet sheet, IEnumerable<Dictionary<string, object>> rows)
        {
            string[] cols = { "Id", "GatepassDate", "EmployeeCode", "EmployeeName", "EmployeeDesignation", "Reason", "FromTime", "ToTime", "ActualOutTime",
                              "ActualInTime", "PlannedMinutes", "OutsideMinutes", "GatepassStatus", "Approvedby", "WorkAffected", "Remark", "SecurityRemark" };
            GpWidths(sheet, 9, 19, 16, 28, 20, 24, 10, 10, 19, 19, 16, 16, 16, 28, 14, 34, 28);
            int row = GpHeader(sheet, 4, cols);
            foreach (var r in rows)
            {
                for (int c = 0; c < cols.Length; c++)
                {
                    string value = GpText(r, cols[c]);
                    if (value == "") continue;
                    if (cols[c] == "GatepassDate" || cols[c].StartsWith("Actual")) GpDate(sheet, row, c + 1, value, "dd-MMM-yyyy hh:mm");
                    else if (cols[c] == "Id" || cols[c].EndsWith("Minutes")) sheet.Range[row, c + 1].Number = GpNumber(r, cols[c]).Value;
                    else sheet.Range[row, c + 1].Text = value;
                }
                row++;
            }
            GpBorder(sheet, 4, row - 1, cols.Length);
            sheet.AutoFilters.FilterRange = sheet.Range[4, 1, Math.Max(row - 1, 4), cols.Length];
            sheet.Range[5, 1].FreezePanes();
            return cols.Length;
        }

        // ---------- ছোট হেল্পার ----------
        private static string GpText(Dictionary<string, object> row, string key)
        {
            object v;
            return row.TryGetValue(key, out v) && v != null
                ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture).Trim() : "";
        }

        private static string GpName(Dictionary<string, object> row, string key)
        {
            string v = GpText(row, key);
            return v == "" ? "(Blank)" : v;
        }

        private static string GpDay(Dictionary<string, object> row)
        {
            return GpText(row, "GatepassDate").Split(' ')[0];
        }

        private static double? GpNumber(Dictionary<string, object> row, string key)
        {
            return GpText(row, key) == "" ? (double?)null : Convert.ToDouble(row[key]);
        }

        private static double GpSum(IEnumerable<Dictionary<string, object>> rows, string key)
        {
            return rows.Sum(r => GpNumber(r, key) ?? 0);
        }

        // বড় থেকে ছোট; সমান হলে নাম অনুযায়ী
        private static List<IGrouping<string, Dictionary<string, object>>> GpByCount(IEnumerable<Dictionary<string, object>> rows, string field)
        {
            return rows.GroupBy(r => GpName(r, field)).OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string GpKeyLabel(string key)
        {
            DateTime d = DateTime.ParseExact(key.Length == 7 ? key + "-01" : key, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            return d.ToString(key.Length == 7 ? "MMM-yyyy" : "dd-MMM", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static void GpDate(IWorksheet sheet, int row, int col, string value, string format)
        {
            DateTime d;
            if (DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d))
            {
                sheet.Range[row, col].DateTime = d;
                sheet.Range[row, col].NumberFormat = format;
                sheet.Range[row, col].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;
            }
            else sheet.Range[row, col].Text = value;
        }

        private static void GpMerge(IWorksheet sheet, int first, int last, string text)
        {
            sheet.Range[first, 1].Text = text;
            if (last > first) sheet.Range[first, 1, last, 1].Merge();
        }

        private static void GpTitle(IWorksheet sheet, int row, string text, int size)
        {
            sheet.Range[row, 1].Text = text;
            sheet.Range[row, 1].CellStyle.Font.Bold = true;
            sheet.Range[row, 1].CellStyle.Font.Size = size;
        }

        // হেডার বসিয়ে পরের রো নম্বর ফেরত দেয়
        private static int GpHeader(IWorksheet sheet, int row, params string[] heads)
        {
            for (int c = 0; c < heads.Length; c++) sheet.Range[row, c + 1].Text = heads[c];
            var range = sheet.Range[row, 1, row, heads.Length];
            range.CellStyle.Font.Bold = true;
            range.CellStyle.Color = Color.LightGray;
            range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            return row + 1;
        }

        // Total রো ও বর্ডার; পরের রো নম্বর ফেরত দেয়। totalCol = 0 হলে সংখ্যা আগেই বসানো আছে
        private static int GpTotal(IWorksheet sheet, int first, int row, int lastCol, int totalCol, int total)
        {
            sheet.Range[row, 1].Text = "Total";
            if (totalCol > 0) sheet.Range[row, totalCol].Number = total;
            sheet.Range[row, 1, row, lastCol].CellStyle.Font.Bold = true;
            GpBorder(sheet, first, row, lastCol);
            return row + 1;
        }

        private static void GpBorder(IWorksheet sheet, int first, int last, int lastCol)
        {
            var range = sheet.Range[first, 1, last, lastCol];
            range.BorderInside(ExcelLineStyle.Thin);
            range.BorderAround(ExcelLineStyle.Thin);
            range.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            range.WrapText = true;
        }

        private static void GpWidths(IWorksheet sheet, params double[] widths)
        {
            for (int c = 0; c < widths.Length; c++) sheet.SetColumnWidth(c + 1, widths[c]);
        }
        #endregion


    }

}


                       

