using Aplos.Controllers;
using Aplos.Helpers;
using Aplos.Properties;
using Library.Core;
using Library.Crosscutting.Security;
using Library.Data;
using Library.Data.Sql;
using Library.Model.Enums;
using Library.Model.IE;
using Library.Security.Core;
using Library.Service.Helpers;
using Library.Service.IEnumerable;
using Library.Service.Machines;
using Library.Service.Materials;
using Library.Service.Organizations;
using Library.Service.Processes;
using Syncfusion.XlsIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Aplos.Areas.IE.Controllers
{
    public class BulletinController : BaseController
    {
        #region Constructor

        private readonly IBulletinMasterService _bulletinemasterservice;
        private readonly IFGComponentService _fgcomponentservice;
        private readonly IFGZoneService _fgzoneservice;
        private readonly IMaterialMasterService _materialmasterservice;
        private readonly IOperationService _operationService;
        private readonly IDesignationGroupService _designationgroupservice;
        private readonly ICompanyGroupOperationActivityService _companygroupoperationactionservice;
        private readonly ISqlRepository _sqlRepository;

        public BulletinController(
            ICompanyGroupOperationActivityService companygroupoperationactionservice
            , IBulletinMasterService bulletinemasterservice
            , IDesignationGroupService designationgroupservice
            , IFGComponentService fgcomponentservice
            , IFGZoneService fgzoneservice
            , IMaterialMasterService materialmasterservice
            , IOperationService operationService,ISqlRepository R)
        {
            _fgcomponentservice = fgcomponentservice;
            _companygroupoperationactionservice = companygroupoperationactionservice;
            _fgzoneservice = fgzoneservice;
            _operationService = operationService;
            _bulletinemasterservice = bulletinemasterservice;
            _materialmasterservice = materialmasterservice;
            _designationgroupservice = designationgroupservice;
            _sqlRepository = R;
        }

        #endregion Constructor

        #region -- Pages

        [Authorize, HttpGet]
        public ActionResult Aplos()
        {
            return View();
        }

        [Authorize, HttpGet]
        public ActionResult DailyBulletinManpower()
        {
            return View();
        }

        #endregion -- Pages

        #region -- Operations

        [HttpGet, Authorize]
        public ActionResult GetList(GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_bulletinemasterservice.GetSearchData(parameters, identity.CompanyId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetBulletinProcessList(string masterid)
        {
            return Json(_bulletinemasterservice.GetBulletinProcessList(masterid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetBulletinDetailList(string masterId, string processId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_bulletinemasterservice.GetBulletinDetailList(identity.CompanyGroupId, masterId, processId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetBulletinMasterList(string masterid)
        {
            return Json(_bulletinemasterservice.GetBulletinMasterList(masterid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetBuyerList(GridParameter parameters)
        {
            return Json(_bulletinemasterservice.GetBuyerList(parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetMaterialMasterList()
        {
            return Json(JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetOperationList(GridParameter parameters, string processid, string fgcomponentid)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_operationService.GetSearchData(parameters, identity.CompanyGroupId, processid, fgcomponentid), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet, Authorize]
        public JsonResult GetZoneCbo()
        {
            return Json(_fgzoneservice.GetFGZoneCbo(), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetComponentCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_fgcomponentservice.GetFGComponentCbo(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetDesignatinGroupCbo()
        {
            return Json(_designationgroupservice.GetCboList(), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetOperationActionCbo()
        {
            return Json(_companygroupoperationactionservice.GetCbo(), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetManpowerTypeCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_operationService.GetCbo(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetMachineExecutionTypeCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_operationService.GetCbo(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ChaildAction(ParentActionName = "Create")]
        public JsonResult CreateMaster(BulletinMaster master)
        {
            var masterid = string.Empty;
            _bulletinemasterservice.InsertORUpdateMaster(master, out masterid);
            return Json(new { id = masterid, Message = AplosMessage.Insert });
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new CustomException(Resources.IdNotFound);
            _bulletinemasterservice.Archive(id);
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Delete))]
        public JsonResult DeleteMaster(string masterid)
        {
            _bulletinemasterservice.DeleteMasterDetail(masterid);
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost, ChaildAction(ParentActionName = "Create")]
        public JsonResult CreateProcess(string masterId, IEnumerable<BulletinProcess> processList)
        {
            _bulletinemasterservice.InsertProcess(masterId, processList);
            return Json(new { Message = AplosMessage.Insert });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Delete))]
        public JsonResult DeleteProcess(string id)
        {
            _bulletinemasterservice.DeleteProcess(id);
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost, ChaildAction(ParentActionName = "Create")]
        public JsonResult CreateDetail(BulletinDetail detail)
        {
            _bulletinemasterservice.InsertORUpdateDetail(detail);
            return Json(new { bulletindetail = detail, Message = AplosMessage.Insert });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Delete))]
        public JsonResult DeleteDetail(string detailid)
        {
            _bulletinemasterservice.DeleteDetail(detailid);
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost]
        public ActionResult GenerateExcel(string masterid)
        {
            var workbook = _bulletinemasterservice.GetWorkBook(out ExcelEngine excelEngine, masterid);
            return excelEngine.SaveAsActionResult(workbook, "output.xlsx", HttpContext.ApplicationInstance.Response, ExcelDownloadType.PromptDialog, ExcelHttpContentType.Excel2013);
        }

        #endregion -- Operations

        #region DailyBulletinManPower
        [HttpGet, Authorize]
        public ActionResult GetStyleNoList(string date)
        {
            return Json(new { Rows = _sqlRepository.GetDataCollection(@"
--select  MOI.BuyerReferenceNo StyleNo,PDC.Id ProducitonBulletinCalculationId
--,PDC.TotalManpower MCRun,PDC.TotalSPT SMV,PDC.MCtotalMP OP,PDC.NonMCtotalMP HP
--FROM trn.MasterOrderItem MOI 
--LEFT JOIN TRN.SalesOrder SO ON SO.MasterOrderItemId=MOI.Id
--LEFT JOIN TRN.ProductionOrderdetail POD ON POD.SalesOrderId=SO.Id
--LEFT JOIN trn.ProductionBulletinTemplate PBT ON PBT.ProductionOrderId=POD.ProductionOrderId
--LEFT JOIN TRN.ProductionBulletinTemplateMaster PBTM ON PBTM.ProductionBulletinTemplateId=PBT.Id
--LEFT JOIN DBO.ProducitonBulletinCalculation PDC ON PDC.ProductionBulletinTemplateMasterId=PBTM.Id
--WHERE PDC.Id<>'' ORDER BY MOI.BuyerReferenceNo

SELECT P.Id,P.ProductionOrderId,FORMAT(P.ProductionDate,'dd-MMM-yyyy') ProductionDate, P.Quantity Achieve
								 ,PD.BuyerOrder StyleNo,WCM.UserName Line,PD.ProducitonBulletinCalculationId
,PD.MCRun,PD.SMV,PD.OP,PD.HP
                                 FROM TRN.ProductionSummary P
                                 LEFT JOIN HKP.ProductionBookingPeriod PBP ON PBP.Id=P.ProductionBookingPeriodId
								 LEFT JOIN SCS.WorkCenterMaster WCM ON WCM.Id=P.WorkCenterMasterId
                                 LEFT JOIN TRN.ProductionOrder PO ON PO.Id=P.ProductionOrderId
	                             LEFT JOIN  (select distinct POD.ProductionOrderId
								    ,Buyer=  REPLACE(REPLACE(
										            STUFF((select distinct ','+XB.UserName from 
	                                                    trn.SalesOrder XSO 
		                                                    JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
		                                                    left outer join trn.MasterOrderItem XMOI on Xmoi.Id=Xso.MasterOrderItemId
		                                                    left outer join trn.MasterOrder XMO on Xmo.Id=Xmoi.MasterOrderId
		                                                    left outer join [HKP].Buyer XB on XB.Id=XMO.BuyerId
			                                                where pod.ProductionOrderId=Xpod.ProductionOrderId	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
										                            ,'&amp;','&'), 'amp;', '')	
								
                                ,BuyerOrder = REPLACE(REPLACE(
										 STUFF((select distinct ','+XMOI.BuyerReferenceNo from 
																			trn.MasterOrder XMOI 	 
								                                INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id	 
								                                INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id  
								                                INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id                                                
							                                where podx.ProductionOrderId=pod.ProductionOrderId	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
								                		,'&amp;','&'), 'amp;', '')
								,PDC.Id ProducitonBulletinCalculationId
								,PDC.TotalManpower MCRun,PDC.TotalSPT SMV,PDC.MCtotalMP OP,PDC.NonMCtotalMP HP
								FROM TRN.SalesOrder SO
							    LEFT JOIN  TRN.ProductionOrderDetail POD ON POD.SalesOrderId=SO.Id
								LEFT JOIN trn.ProductionBulletinTemplate PBT ON PBT.ProductionOrderId=POD.ProductionOrderId
								LEFT JOIN TRN.ProductionBulletinTemplateMaster PBTM ON PBTM.ProductionBulletinTemplateId=PBT.Id
								LEFT JOIN DBO.ProducitonBulletinCalculation PDC ON PDC.ProductionBulletinTemplateMasterId=PBTM.Id
								     ) PD ON PD.ProductionOrderId=PO.Id
                                 WHERE 
								  P.ProductionDate='"+ date + @"'  
								 Order BY ISNULL(WCM.UserName,'')", null) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetBulletinManpowerList(string targetDate)
        {
            string sql = @"SELECT DBM.*,PDC.MCtotalMP OP,PDC.NonMCtotalMP HP,PDC.TotalManpower [MCRun],PDC.TotalSPT SMV from [dbo].[DailyBulletinManpower] DBM 
LEFT JOIN DBO.ProducitonBulletinCalculation PDC ON PDC.Id = DBM.ProducitonBulletinCalculationId WHERE " + "DBM.[TargetDate]='" + SqlEsc(targetDate) + "'" + " ORDER BY DBM.Id";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        // Receives the grid rows as a list (JSON array) - see references/housekeeping_cs.txt (SaveDetail note).
        // A row with an Id that already exists is updated; a row without one is inserted with a new Id.
        [HttpPost]
        public JsonResult SaveBulletinManpower(List<Dictionary<string, object>> data, string targetDate)
        {
            try
            {
                if (data == null || data.Count == 0)
                    throw new Exception("No detail rows to save");

                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                DataSet dsDetail;
                con.OpenDataSetThroughAdapter("SELECT * FROM [dbo].[DailyBulletinManpower] WHERE " + "[TargetDate]='" + SqlEsc(targetDate) + "'", out dsDetail, false, "1");

                foreach (var item in data)
                {
                    item["TargetDate"] = targetDate;
                    string id = item.ContainsKey("Id") && item["Id"] != null ? item["Id"].ToString().Trim() : "";
                    DataRow[] found = id == "" ? new DataRow[0] : dsDetail.Tables[0].Select("Id='" + SqlEsc(id) + "'");

                    if (found.Length == 0)
                    {
                        string _Id = "";
                        bplib.clsGenID genid = new bplib.clsGenID();
                        genid.GenID("DailyBulletinManpower", out _Id);

                        item["Id"] = _Id;
                        AddNewRow(dsDetail.Tables[0], item);
                    }
                    else
                    {
                        EditRow(found[0], item);
                    }
                }

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsDetail);

                return Json(new { Error = false, Data = data, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult DeleteBulletinManpower(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [dbo].[DailyBulletinManpower] where Id='" + SqlEsc(id) + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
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

        // ============================================================================
        // Daily Bulletin Manpower Report  (Syncfusion XlsIO, ReportUtility style)
        // Controller-এ members হিসেবে বসান। আগের DailyTargetReport-এর মতোই:
        //   GetDailyBulletinManpowerReport -> DailyBulletinManpowerReport -> SQL
        // usings আগের কন্ট্রোলারের মতোই: Syncfusion.XlsIO, System.Data, System.Linq, System.Threading
        // ============================================================================

        [HttpGet, Authorize]
        public ActionResult GetDailyBulletinManpowerReport(ReportFormat reportFormat, DateTime reportDate)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                var workbook = DailyBulletinManpowerReport(out string reportFileName, identity.Name, reportDate);
                switch (reportFormat)
                {
                    case ReportFormat.Pdf:
                        return RenderReportAsPdf(workbook, reportFileName);

                    case ReportFormat.Excel:
                        return RenderReportAsExcel(workbook, reportFileName);

                    default:
                        return RenderReportAsExcel(workbook, reportFileName);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IWorkbook DailyBulletinManpowerReport(out string reportFileName, string userName, DateTime reportDate)
        {
            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "DailyBulletinManpowerReport_" + reportDate.ToString("dd-MMM-yyyy");

            var dt = GetDailyBulletinManpowerSQL(reportDate);

            var sheet = workbook.Worksheets[0];
            sheet.Name = "Manpower Summary";
            BuildDailyBulletinManpowerSheet(sheet, reportUtility, dt, reportDate, userName);

            return workbook;
        }

        private void BuildDailyBulletinManpowerSheet(IWorksheet sheet, ReportUtility reportUtility, DataTable dt, DateTime reportDate, string userName)
        {
            // ---- কলাম নম্বর ----
            const int cLine = 1, cStyle = 2, cDays = 3, cMc = 4, cSmv = 5;
            const int cBOp = 6, cBHp = 7, cReq = 8;
            const int cPOp = 9, cPHp = 10, cPTot = 11;
            const int cSOp = 12, cSHp = 13;
            const int cAch = 14, cYes = 15, cWh1 = 16, cToday = 17;
            const int cWh2 = 18, cAlloc = 19;
            const int colLast = cAlloc;

            const int hdr1 = 4, hdr2 = 5;
            int row = hdr2 + 1;

            // ---- হেডার ----
            Action<int, string, int> single = (col, text, width) =>
            {
                reportUtility.SetHeaderText(ref sheet, hdr1, col, text, width);
                sheet.Range[hdr1, col, hdr2, col].Merge();
            };
            Action<int, int, string, string[]> group = (fromCol, toCol, text, subs) =>
            {
                reportUtility.SetHeaderText(ref sheet, hdr1, fromCol, text, 8);
                sheet.Range[hdr1, fromCol, hdr1, toCol].Merge();
                for (int i = 0; i < subs.Length; i++)
                    reportUtility.SetHeaderText(ref sheet, hdr2, fromCol + i, subs[i], 8);
            };

            single(cLine, "Line", 6);
            single(cStyle, "Style", 15);
            single(cDays, "No Of Day", 7);
            single(cMc, "M/C Run", 7);
            single(cSmv, "SMV", 8);
            group(cBOp, cBHp, "Bulletin M/P", new[] { "Op", "Hp" });
            single(cReq, "Total rqd manpower", 10);
            group(cPOp, cPHp, "Present M/P", new[] { "Op", "Hp" });
            single(cPTot, "Total present", 9);
            group(cSOp, cSHp, "Short/Excess", new[] { "Op", "Hp" });
            reportUtility.SetHeaderText(ref sheet, hdr1, cAch, "Target & achievement", 9);
            sheet.Range[hdr1, cAch, hdr1, cToday].Merge();
            reportUtility.SetHeaderText(ref sheet, hdr2, cAch, "Achieve", 9);
            reportUtility.SetHeaderText(ref sheet, hdr2, cYes, "Yesterday committed tgt", 11);
            reportUtility.SetHeaderText(ref sheet, hdr2, cWh1, "Working hour", 8);
            reportUtility.SetHeaderText(ref sheet, hdr2, cToday, "Today focus target", 10);
            single(cWh2, "Working hour", 8);
            single(cAlloc, "Allocate (Excess)", 22);

            var hdrRange = sheet.Range[hdr1, 1, hdr2, colLast];
            hdrRange.CellStyle.Font.Bold = true;
            hdrRange.WrapText = true;
            hdrRange.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            hdrRange.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            hdrRange.BorderInside(ExcelLineStyle.Thin);
            hdrRange.BorderAround(ExcelLineStyle.Thin);
            sheet.Range[hdr2, 1].RowHeight = 28;

            // গ্র্যান্ড টোটালের কলাম (M/C Run ও SMV বাদে)
            int[] grandSumCols = { cBOp, cBHp, cReq, cPOp, cPHp, cPTot,
                           cSOp, cSHp, cAch, cYes, cToday };

            if (dt == null || dt.Rows.Count == 0)
            {
                reportUtility.SetText(ref sheet, row, 1, "No data found for " + reportDate.ToString("dd/MM/yyyy"));
                sheet.Range[row, 1, row, colLast].Merge();
                row++;
            }
            else
            {
                int first = row;
                foreach (DataRow r in dt.Rows)
                {
                    reportUtility.SetText(ref sheet, row, cLine, r["LineNo"].ToString());
                    reportUtility.SetText(ref sheet, row, cStyle, r["StyleNo"].ToString());
                    reportUtility.SetText(ref sheet, row, cDays, DbmToD(r["NoOfDays"]));
                    reportUtility.SetText(ref sheet, row, cMc, DbmToD(r["MCRun"]));
                    reportUtility.SetText(ref sheet, row, cSmv, DbmToD(r["SMV"]));
                    reportUtility.SetText(ref sheet, row, cBOp, DbmToD(r["Bulletin_OP"]));
                    reportUtility.SetText(ref sheet, row, cBHp, DbmToD(r["Bulletin_HP"]));
                    reportUtility.SetText(ref sheet, row, cReq, DbmToD(r["TotalRequired"]));
                    reportUtility.SetText(ref sheet, row, cPOp, DbmToD(r["Present_OP"]));
                    reportUtility.SetText(ref sheet, row, cPHp, DbmToD(r["Present_HP"]));
                    reportUtility.SetText(ref sheet, row, cPTot, DbmToD(r["TotalPresent"]));
                    reportUtility.SetText(ref sheet, row, cSOp, DbmToD(r["Short_Access_OP"]));
                    reportUtility.SetText(ref sheet, row, cSHp, DbmToD(r["Short_Access_HP"]));
                    reportUtility.SetText(ref sheet, row, cAch, DbmToD(r["Achieve"]));
                    reportUtility.SetText(ref sheet, row, cYes, DbmToD(r["YesterdayCommittedTarget"]));
                    reportUtility.SetText(ref sheet, row, cWh1, DbmToD(r["WorkingHour"]));
                    reportUtility.SetText(ref sheet, row, cToday, DbmToD(r["TodayForecastTarget"]));
                    reportUtility.SetText(ref sheet, row, cWh2, DbmToD(r["WorkingHour"]));
                    reportUtility.SetText(ref sheet, row, cAlloc, r["Allocate_Excess"].ToString());

                    sheet.Range[row, 1, row, colLast].BorderInside(ExcelLineStyle.Hair);
                    sheet.Range[row, 1, row, colLast].BorderAround(ExcelLineStyle.Hair);
                    row++;
                }
                int last = row - 1;

                // গ্র্যান্ড টোটাল
                reportUtility.SetText(ref sheet, row, 1, "Total");
                foreach (int c in grandSumCols)
                    sheet.Range[row, c].FormulaR1C1 = "=SUM(R" + first + "C" + c + ":R" + last + "C" + c + ")";
                DbmStyleTotalRow(sheet, row, colLast);
                sheet.Range[row, 1, row, colLast].CellStyle.Font.Size = 11;
                row++;
            }

            // ---- নম্বর ফরম্যাট ----
            int dataEnd = row - 1;
            Action<int, string> fmt = (c, f) => sheet.Range[hdr2 + 1, c, dataEnd, c].NumberFormat = f;
            fmt(cDays, "0");
            fmt(cMc, "0.0");
            fmt(cSmv, "0.00");
            fmt(cBOp, "0.0"); fmt(cReq, "0.0"); fmt(cPOp, "0.0"); fmt(cPTot, "0.0"); fmt(cSOp, "0.0");
            fmt(cBHp, "General"); fmt(cPHp, "General"); fmt(cSHp, "General");
            fmt(cAch, "0"); fmt(cYes, "0"); fmt(cToday, "0");
            sheet.Range[hdr2 + 1, cDays, dataEnd, cWh2].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[hdr2 + 1, cLine, dataEnd, cStyle].CellStyle.Font.Bold = true;

            sheet.UsedRange.CellStyle.Font.Size = 9;

            // ---- টাইটেল ----
            string lastCol = reportUtility.GetColumnNameForXls(colLast);
            sheet.Range["A1"].RowHeight = 22;
            sheet.Range["A1:" + lastCol + "1"].Merge();
            sheet.Range["A1:" + lastCol + "1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["A1:" + lastCol + "1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].CellStyle.Font.Size = 14;
            sheet.Range["A1"].Text = "Manpower Summary";

            sheet.Range["A2"].RowHeight = 18;
            sheet.Range["A2:" + lastCol + "2"].Merge();
            sheet.Range["A2:" + lastCol + "2"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;
            sheet.Range["A2:" + lastCol + "2"].CellStyle.Font.Bold = true;
            sheet.Range["A2"].CellStyle.Font.Size = 12;
            sheet.Range["A2"].Text = "Date:" + reportDate.ToString("dd/MM/yyyy");

            reportUtility.PageSetup(ref sheet, colLast, ExcelPageOrientation.Landscape);
        }
        private void DbmStyleTotalRow(IWorksheet sheet, int row, int colLast)
        {
            var rng = sheet.Range[row, 1, row, colLast];
            rng.CellStyle.Font.Bold = true;
            rng.CellStyle.Font.Color = ExcelKnownColors.Red;
            rng.BorderInside(ExcelLineStyle.Hair);
            rng.BorderAround(ExcelLineStyle.Thin);
            sheet.Range[row, 4, row, colLast].NumberFormat = "0.0";
        }

        private double DbmToD(object v)
        {
            double d;
            if (v == null || v == DBNull.Value || !double.TryParse(v.ToString(), out d)) return 0;
            return d;
        }

        private DataTable GetDailyBulletinManpowerSQL(DateTime reportDate)
        {
            // ASSUMED নাম (যাচাই করুন): DBM.WorkCenterMasterId, WC.UserName (লাইন), WC.FloorId + HKP.Floor,
            //                          PDC.HelperTotalMP, PDC.IronTotalMP
            var cmdText = @"DECLARE @ReportDate DATE = '" + reportDate.ToString("yyyy-MM-dd") + @"';
SELECT
     [LineNo]         =DBM.Line
    ,FloorNo          = NULL --ISNULL(FL.UserName, '')
    ,NoOfDays         = ISNULL(DBM.NoOfDays, 0)
    ,MCRun            = ISNULL(DBM.Operator, 0)
    ,SMV              = ISNULL(PDC.TotalSPT, 0)
    ,Bulletin_OP      = ISNULL(PDC.MCtotalMP, 0)
    ,Bulletin_HP      = ISNULL(PDC.NonMCtotalMP, 0)
    ,TotalRequired    = ISNULL(DBM.RequiredManPower, 0)
    ,Present_OP       = ISNULL(DBM.Operator, 0)
    ,Present_HP       = ISNULL(DBM.Helper, 0)
    ,TotalPresent     = ISNULL(DBM.Operator, 0) + ISNULL(DBM.Helper, 0) 
    ,Short_Access_OP   = ISNULL(DBM.Operator, 0) - ISNULL(PDC.MCtotalMP, 0)
    ,Short_Access_HP   = ISNULL(PDC.NonMCtotalMP, 0)   - ISNULL(DBM.Helper, 0)
    ,Achieve                  = ISNULL(DBM.Achieve, 0)
    ,YesterdayCommittedTarget = ISNULL(DBM.YesterdayCommittedTarget, 0)
    ,WorkingHour              = ISNULL(DBM.WorkingHour, 0)
    ,TodayForecastTarget      = ISNULL(DBM.TodayForecastTarget, 0)
    ,Allocate_Excess          = ''
    ,DBM.TargetDate
    ,DBM.StyleNo
FROM [dbo].[DailyBulletinManpower] DBM
LEFT JOIN dbo.ProducitonBulletinCalculation PDC ON PDC.Id = DBM.ProducitonBulletinCalculationId

WHERE CAST(DBM.TargetDate AS DATE) = @ReportDate
--ORDER BY FL.UserName, TRY_CONVERT(INT, WC.UserName), WC.UserName
";

            return _sqlRepository.GetDataTable(cmdText);
        }
        #endregion
    }
}