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
using Library.Service.HumanResources;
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
using System.Drawing;
using System.IO;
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
SELECT P.Id,P.ProductionOrderId,FORMAT(P.ProductionDate,'dd-MMM-yyyy') ProductionDate, P.Quantity Achieve
								 ,PD.BuyerOrder StyleNo,WCM.UserName Line,PD.ProducitonBulletinCalculationId
,PD.MCRun,PD.SMV,PD.OP,PD.HP,RequiredManPower=ISNULL(PD.OP,0)+ISNULL(PD.HP,0)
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
								  P.ProductionDate='" + date + @"'  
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
                var workbook = DailyBulletinManpowerReport(out string reportFileName, identity.Name, reportDate, identity.PlantId);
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
        // =====================================================================================
        //  Daily Bulletin Manpower Report  (Manpower Summary + নিচের সামারি অংশ)
        //  - উপরের অংশ (হেডার, লাইন ডাটা, Total) আগের মতোই আছে, শুধু totalRow ধরে রাখা হয়েছে।
        //  - নতুন: BuildDailyBulletinManpowerSummary(...)  -> Total এর নিচে পুরো সামারি অংশ।
        //  - নতুন: GetDailyBulletinFinishingCuttingSQL(...) -> Finishing / Cutting present সংখ্যা।
        //  - নতুন: GetDailyBulletinManpowerSummaryData(...) -> সব placeholder ভ্যালু এক জায়গায়।
        //  - আপডেট (০৮-ডিসেম্বর): Quality ও Payroll present (OP/HP/Ironer) এখন SQL থেকে আসে।
        //  - আপডেট (০৯-ডিসেম্বর): দ্বিতীয় Working hour কলাম বাদ; Short/Excess Hp = Present - Bulletin।
        //  - আপডেট (১০-ডিসেম্বর): Total ও G.Total রোতে M/C Run এর যোগফল।
        //  এই মেম্বারগুলো আগের ক্লাসের ভেতরে বসবে (আগের ৫টা মেথড রিপ্লেস + নতুনগুলো যোগ)।
        // =====================================================================================

        // CHANGED: শেষে plantId প্যারামিটার যোগ হয়েছে (Finishing/Cutting SQL এর জন্য)
        public IWorkbook DailyBulletinManpowerReport(out string reportFileName, string userName, DateTime reportDate, string plantId)
        {
            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "DailyBulletinManpowerReport_" + reportDate.ToString("dd-MMM-yyyy");

            var dt = GetDailyBulletinManpowerSQL(reportDate);
            var summary = GetDailyBulletinManpowerSummaryData(reportDate, plantId);   // NEW

            var sheet = workbook.Worksheets[0];
            sheet.Name = "Manpower Summary";
            BuildDailyBulletinManpowerSheet(sheet, reportUtility, dt, reportDate, userName, summary);

            return workbook;
        }

        // CHANGED: শেষে DbmSummaryData summary প্যারামিটার যোগ হয়েছে
        private void BuildDailyBulletinManpowerSheet(IWorksheet sheet, ReportUtility reportUtility, DataTable dt, DateTime reportDate, string userName, DbmSummaryData summary)
        {
            // ---- কলাম নম্বর ----
            const int cLine = 1, cStyle = 2, cDays = 3, cMc = 4, cSmv = 5;
            const int cBOp = 6, cBHp = 7, cReq = 8;
            const int cPOp = 9, cPHp = 10, cPTot = 11;
            const int cSOp = 12, cSHp = 13;
            // CHANGED (১৯-ডিসেম্বর): Target & achievement -> Yesterday (Achieve, Comited Tgt, WH, 5-7, 2) + Today (Focus Target, WH)
            const int cAch = 14, cYes = 15, cWh1 = 16, c57 = 17, c2 = 18;   // Yesterday
            const int cToday = 19, cWh2 = 20;                                // Today
            const int cAlloc = 21;
            const int colLast = cAlloc;

            const int hdr1 = 4, hdr2 = 5;
            int row = hdr2 + 1;
            int totalRow = -1;   // NEW: মেইন Total রো কোথায় আছে (G.Total এর জন্য)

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
            // CHANGED (১৯-ডিসেম্বর): Yesterday ও Today দুটো আলাদা গ্রুপ
            group(cAch, c2, "Yesterday", new[] { "Achieve", "Comited Tgt.", "WH", "5-7", "2" });
            group(cToday, cWh2, "Today", new[] { "Focus Target", "WH" });
            sheet.SetColumnWidth(cAch, 9);
            sheet.SetColumnWidth(cYes, 9);
            sheet.SetColumnWidth(cToday, 9);
            single(cAlloc, "Allocate (Excess)", 22);

            var hdrRange = sheet.Range[hdr1, 1, hdr2, colLast];
            hdrRange.CellStyle.Font.Bold = true;
            hdrRange.WrapText = true;
            hdrRange.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            hdrRange.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            hdrRange.BorderInside(ExcelLineStyle.Thin);
            hdrRange.BorderAround(ExcelLineStyle.Thin);
            sheet.Range[hdr2, 1].RowHeight = 28;

            // গ্র্যান্ড টোটালের কলাম (SMV বাদে)  -- CHANGED (১০-ডিসেম্বর): M/C Run এর টোটাল যোগ
            int[] grandSumCols = { cMc, cBOp, cBHp, cReq, cPOp, cPHp, cPTot,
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
                    reportUtility.SetText(ref sheet, row, c57, DbmToD(r["Yesterday_5_7"]));      // NEW: DBM.[5To7]
                    reportUtility.SetText(ref sheet, row, c2, DbmToD(r["Yesterday_2"]));         // NEW: DBM.[2]
                    reportUtility.SetText(ref sheet, row, cToday, DbmToD(r["TodayForecastTarget"]));
                    reportUtility.SetText(ref sheet, row, cWh2, DbmToD(r["TodayWorkingHour"])); // NEW: Today WH
                    reportUtility.SetText(ref sheet, row, cAlloc, r["Allocate_Excess"].ToString());

                    sheet.Range[row, 1, row, colLast].BorderInside(ExcelLineStyle.Hair);
                    sheet.Range[row, 1, row, colLast].BorderAround(ExcelLineStyle.Hair);
                    row++;
                }
                int last = row - 1;

                // গ্র্যান্ড টোটাল
                totalRow = row;   // NEW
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
            fmt(c57, "0"); fmt(c2, "0");                        // NEW
            sheet.Range[hdr2 + 1, cDays, dataEnd, cWh2].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[hdr2 + 1, cLine, dataEnd, cStyle].CellStyle.Font.Bold = true;

            sheet.UsedRange.CellStyle.Font.Size = 9;

            // ---- NEW: নিচের সামারি অংশ (স্ক্রিনশট ২) ----
            row = BuildDailyBulletinManpowerSummary(sheet, row, totalRow, colLast, grandSumCols, summary);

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

        // =================================================================================
        //  NEW: নিচের সামারি অংশ
        //  ১) Sewing work in Finishing / Hp Overlapping / WPC / CPU  (মেইন টেবিলের কলামেই)
        //  ২) G.Total  = মেইন Total + উপরের ৪টা রো
        //  ৩) বামে: Payroll present ব্লক + Section/Allocation/Production টেবিল
        //     ডানে: Finishing/Cutting/Quality বক্স + Sewing Mp Total Summery
        //  ৪) IE / PM সিগনেচার
        //  রিটার্ন: পরের ফাঁকা রো নম্বর
        // =================================================================================
        private int BuildDailyBulletinManpowerSummary(IWorksheet sheet, int row, int totalRow, int colLast, int[] grandSumCols, DbmSummaryData s)
        {
            // মেইন টেবিলের একই কলাম নম্বর
            const int cBOp = 6, cBHp = 7, cReq = 8, cPOp = 9, cPHp = 10, cPTot = 11;
            const int cSOp = 12, cSHp = 13, cAch = 14, cYes = 15, cToday = 19;   // CHANGED (১৯-ডিসেম্বর): cToday 17 -> 19

            int sectionStart = row;

            // ---------- ছোট হেল্পার ----------
            Func<int, int, string> A = (r, c) => sheet.Range[r, c].AddressLocal;   // যেমন "F25"
            Action<int, int, int, string> txt = (r, c1, c2, text) =>
            {
                if (c2 > c1) sheet.Range[r, c1, r, c2].Merge();
                sheet.Range[r, c1].Text = text;
            };
            Action<int, int, int, double> num = (r, c1, c2, v) =>
            {
                if (c2 > c1) sheet.Range[r, c1, r, c2].Merge();
                sheet.Range[r, c1].Number = v;
            };
            Action<int, int, int, string> fx = (r, c1, c2, formula) =>
            {
                if (c2 > c1) sheet.Range[r, c1, r, c2].Merge();
                sheet.Range[r, c1].Formula = formula;
            };
            Action<int, int, int, int> box = (r1, c1, r2, c2) =>
            {
                var rg = sheet.Range[r1, c1, r2, c2];
                rg.BorderInside(ExcelLineStyle.Thin);
                rg.BorderAround(ExcelLineStyle.Thin);
            };
            Action<int, int, int, int> center = (r1, c1, r2, c2) =>
            {
                sheet.Range[r1, c1, r2, c2].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range[r1, c1, r2, c2].CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            };
            Action<int, int, int, int> bold = (r1, c1, r2, c2) => sheet.Range[r1, c1, r2, c2].CellStyle.Font.Bold = true;

            // =====================================================================
            // ১) অতিরিক্ত ৪টা রো
            // =====================================================================
            row++;   // একটা ফাঁকা রো
            var extraRows = new List<int>();
            var extras = new[]
            {
                new KeyValuePair<string, DbmExtraRow>("Sewing work in Finishing", s.SewingWorkInFinishing),
                new KeyValuePair<string, DbmExtraRow>("Hp Overlapping",           s.HpOverlapping),
                new KeyValuePair<string, DbmExtraRow>("WPC",                      s.Wpc),
                new KeyValuePair<string, DbmExtraRow>("CPU",                      s.Cpu),
            };
            int wpcRow = 0, cpuRow = 0;
            foreach (var kv in extras)
            {
                var e = kv.Value ?? new DbmExtraRow();
                txt(row, 1, 5, kv.Key);
                num(row, cBOp, cBOp, e.BulletinOp);
                num(row, cBHp, cBHp, e.BulletinHp);
                fx(row, cReq, cReq, "=" + A(row, cBOp) + "+" + A(row, cBHp));
                num(row, cPOp, cPOp, e.PresentOp);
                num(row, cPHp, cPHp, e.PresentHp);
                fx(row, cPTot, cPTot, "=" + A(row, cPOp) + "+" + A(row, cPHp));
                // Short/Excess = Present - Bulletin (Op ও Hp দুটোতেই)
                fx(row, cSOp, cSOp, "=" + A(row, cPOp) + "-" + A(row, cBOp));
                fx(row, cSHp, cSHp, "=" + A(row, cPHp) + "-" + A(row, cBHp));
                num(row, cAch, cAch, e.Achieve);
                num(row, cYes, cYes, e.YesterdayCommittedTarget);
                num(row, cToday, cToday, e.TodayFocusTarget);

                box(row, 1, row, colLast);
                bold(row, 1, row, 5);
                center(row, 1, row, colLast);
                if (kv.Key == "WPC") wpcRow = row;
                if (kv.Key == "CPU") cpuRow = row;
                extraRows.Add(row);
                row++;
            }

            // =====================================================================
            // ২) G.Total = মেইন Total + ৪টা রো
            // =====================================================================
            row++;   // ফাঁকা রো
            int gTotalRow = row;
            txt(row, 1, 5, "G.Total");
            foreach (int c in grandSumCols)
            {
                var parts = new List<string>();
                if (totalRow > 0) parts.Add(A(totalRow, c));
                foreach (int er in extraRows) parts.Add(A(er, c));
                fx(row, c, c, "=" + string.Join("+", parts));
            }
            box(row, 1, row, colLast);
            bold(row, 1, row, colLast);
            center(row, 1, row, colLast);
            sheet.Range[row, 1, row, colLast].CellStyle.Font.Size = 10;
            sheet.Range[row, 1].CellStyle.Font.Size = 12;
            sheet.Range[row, 1].RowHeight = 20;
            row++;

            // মেইন টেবিলের মতো নম্বর ফরম্যাট
            sheet.Range[gTotalRow, 4, gTotalRow, 4].NumberFormat = "0.0";   // M/C Run
            sheet.Range[extraRows[0], cBOp, gTotalRow, cSOp].NumberFormat = "0.0";
            sheet.Range[extraRows[0], cBHp, gTotalRow, cBHp].NumberFormat = "General";
            sheet.Range[extraRows[0], cPHp, gTotalRow, cPHp].NumberFormat = "General";
            sheet.Range[extraRows[0], cSHp, gTotalRow, cSHp].NumberFormat = "General";
            sheet.Range[extraRows[0], cAch, gTotalRow, cToday].NumberFormat = "0";

            row++;   // ফাঁকা রো

            // =====================================================================
            // ৩-ক) বামে Payroll present ব্লক
            //   কলাম: লেবেল 1-4 | OP 6-7 | HP 8-9 | Ironer 10 | TOTAL 11
            // =====================================================================
            const int pLbl1 = 1, pLbl2 = 4, pOp1 = 6, pOp2 = 7, pHp1 = 8, pHp2 = 9, pIr = 10, pTot = 11;
            int r0 = row;

            // হেডার + Payroll present
            sheet.Range[r0, pLbl1, r0 + 1, pLbl2].Merge();
            sheet.Range[r0, pLbl1].Text = "Payroll present";
            txt(r0, pOp1, pOp2, "OP");
            txt(r0, pHp1, pHp2, "HP");
            txt(r0, pIr, pIr, "Ironer");
            txt(r0, pTot, pTot, "TOTAL");
            bold(r0, pLbl1, r0, pTot);

            int rPayroll = r0 + 1, rCpu = r0 + 2, rHpOv = r0 + 3, rGrand = r0 + 4, rShort = r0 + 5, rPad = r0 + 6;

            num(rPayroll, pOp1, pOp2, s.PayrollOp);
            num(rPayroll, pHp1, pHp2, s.PayrollHp);
            num(rPayroll, pIr, pIr, s.PayrollIroner);

            txt(rCpu, pLbl1, pLbl2, "CPU");
            num(rCpu, pOp1, pOp2, s.CpuOp);
            num(rCpu, pHp1, pHp2, s.CpuHp);
            num(rCpu, pIr, pIr, s.CpuIroner);

            txt(rHpOv, pLbl1, pLbl2, "HP overlapping");
            num(rHpOv, pOp1, pOp2, s.HpOverlappingOp);
            num(rHpOv, pHp1, pHp2, s.HpOverlappingHp);
            num(rHpOv, pIr, pIr, s.HpOverlappingIroner);

            // Grand total ও Short / Excess Workers আপাতত ফাঁকা থাকবে (শুধু লেবেল + মার্জ করা ঘর)
            txt(rGrand, pLbl1, pLbl2, "Grand total");
            sheet.Range[rGrand, pOp1, rGrand, pOp2].Merge();
            sheet.Range[rGrand, pHp1, rGrand, pHp2].Merge();

            // TOTAL কলাম = OP + HP + Ironer (শুধু Payroll present রো)
            fx(rPayroll, pTot, pTot, "=" + A(rPayroll, pOp1) + "+" + A(rPayroll, pHp1) + "+" + A(rPayroll, pIr));

            txt(rShort, pLbl1, pLbl2, "Short / Excess  Workers");
            sheet.Range[rShort, pOp1, rShort, pOp2].Merge();
            sheet.Range[rShort, pHp1, rShort, pHp2].Merge();
            sheet.Range[rShort, pTot].CellStyle.ColorIndex = ExcelKnownColors.Grey_25_percent;   // ধূসর ঘর

            txt(rPad, pLbl1, pLbl2, "PAD");
            num(rPad, pOp1, pOp2, s.PadOp);
            num(rPad, pHp1, pHp2, s.PadHp);
            num(rPad, pIr, pIr, s.PadIroner);
            fx(rPad, pTot, pTot, "=" + A(rPad, pOp1) + "+" + A(rPad, pHp1) + "+" + A(rPad, pIr));

            box(r0, pLbl1, rPad, pLbl2);
            box(r0, pOp1, rPad, pTot);
            bold(r0, pLbl1, rPad, pLbl2);
            bold(rPayroll, pOp1, rPayroll, pTot);
            bold(rGrand, pOp1, rGrand, pTot);
            center(r0, pLbl1, rPad, pTot);
            sheet.Range[rPayroll, pOp1, rPad, pTot].NumberFormat = "0.0";

            // =====================================================================
            // ৩-খ) বামে Section / Allocation / Production টেবিল
            //   কলাম: Section 1-5 | Allocation 6-7 | Production 8-11
            // =====================================================================
            int rSecHdr = rPad + 1;
            txt(rSecHdr, 1, 5, "Section");
            txt(rSecHdr, 6, 7, "Allocation");
            txt(rSecHdr, 8, 11, "PRODUCTION");
            bold(rSecHdr, 1, rSecHdr, 11);

            var allocRowOf = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);   // নাম -> রো (সামারির ফর্মুলার জন্য)
            int rAlloc = rSecHdr + 1;
            foreach (var a in s.Allocations)
            {
                txt(rAlloc, 1, 5, a.Section);
                num(rAlloc, 6, 7, a.Allocation);
                if (a.Production.HasValue) num(rAlloc, 8, 11, a.Production.Value);
                else sheet.Range[rAlloc, 8, rAlloc, 11].Merge();
                allocRowOf[a.Key] = rAlloc;   // একই নাম ২ বার থাকলে শেষেরটা নেবে
                rAlloc++;
            }
            int rAllocLast = rAlloc - 1;
            box(rSecHdr, 1, rAllocLast, 11);
            center(rSecHdr, 1, rAllocLast, 11);
            sheet.Range[rSecHdr + 1, 6, rAllocLast, 7].NumberFormat = "0";
            sheet.Range[rSecHdr + 1, 8, rAllocLast, 11].NumberFormat = "#,##0";

            // =====================================================================
            // ৩-গ) ডানে Finishing / Cutting / Quality বক্স
            //   কলাম: Finishing 13-14 | Cutting 15-16 | Quality 17-18
            // =====================================================================
            txt(r0, 13, 14, "Finishing");
            txt(r0, 15, 16, "Cutting");
            txt(r0, 17, 18, "Quality");
            num(r0 + 1, 13, 14, s.Finishing);   // SQL থেকে
            num(r0 + 1, 15, 16, s.Cutting);     // SQL থেকে
            num(r0 + 1, 17, 18, s.Quality);     // SQL থেকে (GetDailyBulletinQualitySQL)
            box(r0, 13, r0 + 1, 18);
            bold(r0, 13, r0 + 1, 18);
            center(r0, 13, r0 + 1, 18);
            sheet.Range[r0 + 1, 13, r0 + 1, 18].NumberFormat = "0";

            // =====================================================================
            // ৩-ঘ) ডানে Sewing Mp Total Summery
            //   কলাম: লেবেল 13-15 | ভ্যালু 16-17
            // =====================================================================
            const int sL1 = 13, sL2 = 15, sV1 = 16, sV2 = 17;
            int rSumHdr = r0 + 3;
            txt(rSumHdr, sL1, sV2, "Sewing Mp Total Summery");
            bold(rSumHdr, sL1, rSumHdr, sV2);
            center(rSumHdr, sL1, rSumHdr, sV2);

            Func<string, string> allocRef = key => allocRowOf.ContainsKey(key) ? "=" + A(allocRowOf[key], 6) : null;

            // ভ্যালু: ফর্মুলা থাকলে ফর্মুলা, না থাকলে placeholder সংখ্যা
            var sumItems = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("Sewing",             totalRow > 0 ? (object)("=" + A(totalRow, cPTot)) : 0d),
                new KeyValuePair<string, object>("Cutting",            s.SummaryCutting),
                new KeyValuePair<string, object>("PAD",                (object)allocRef("Pad") ?? s.SummaryPad),
                new KeyValuePair<string, object>("CPU",                "=" + A(cpuRow, cPTot)),
                new KeyValuePair<string, object>("Medical",            s.SummaryMedical),
                new KeyValuePair<string, object>("Alter Repr",         s.SummaryAlterRepair),
                new KeyValuePair<string, object>("Sewing to Finishing",(object)allocRef("SewingToFinishing") ?? 0d),
                new KeyValuePair<string, object>("sewing to quality",  (object)allocRef("SewingToQuality") ?? 0d),
                new KeyValuePair<string, object>("leave",              s.SummaryLeave),
                new KeyValuePair<string, object>("IE room",            (object)allocRef("IeRoom") ?? 0d),
                new KeyValuePair<string, object>("Wpc",                "=" + A(wpcRow, cPTot)),
                new KeyValuePair<string, object>("Hr",                 s.SummaryHr),
            };

            int rs = rSumHdr + 1;
            foreach (var it in sumItems)
            {
                txt(rs, sL1, sL2, it.Key);
                if (it.Value is string) fx(rs, sV1, sV2, (string)it.Value);
                else num(rs, sV1, sV2, Convert.ToDouble(it.Value));
                rs++;
            }
            txt(rs, sL1, sL2, "Total");
            fx(rs, sV1, sV2, "=SUM(" + A(rSumHdr + 1, sV1) + ":" + A(rs - 1, sV1) + ")");
            bold(rSumHdr + 1, sL1, rs, sL2);
            bold(rs, sV1, rs, sV2);
            box(rSumHdr, sL1, rs, sV2);
            sheet.Range[rSumHdr + 1, sV1, rs, sV2].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[rSumHdr + 1, sV1, rs, sV2].NumberFormat = "0";

            // =====================================================================
            // ৪) IE / PM সিগনেচার
            // =====================================================================
            row = Math.Max(rAllocLast, rs) + 4;
            sheet.Range[row, 2, row, 3].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[row, 5, row, 7].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            txt(row, 2, 3, "IE");
            txt(row, 5, 7, "PM");
            bold(row, 1, row, 7);
            center(row, 1, row, 7);
            row++;

            // পুরো সামারি অংশ ফন্ট ৯ (G.Total বাদে)
            sheet.Range[sectionStart, 1, row, colLast].CellStyle.Font.Size = 9;
            sheet.Range[gTotalRow, 2, gTotalRow, colLast].CellStyle.Font.Size = 10;
            sheet.Range[gTotalRow, 1].CellStyle.Font.Size = 12;

            return row;
        }

        // =================================================================================
        //  সামারির সব ভ্যালু এক জায়গায়।
        //  SQL থেকে আসে: Finishing, Cutting, Quality, Payroll present (OP / HP / Ironer)
        //  বাকি সব এখনো 0 / ফাঁকা (placeholder)।
        // =================================================================================
        private DbmSummaryData GetDailyBulletinManpowerSummaryData(DateTime reportDate, string plantId)
        {
            var s = new DbmSummaryData();

            // ---- Finishing / Cutting ----
            var dtFc = GetDailyBulletinFinishingCuttingSQL(reportDate, plantId);
            if (dtFc != null)
            {
                foreach (DataRow r in dtFc.Rows)
                {
                    string grp = (r["UserDefineGroup2"] ?? "").ToString().Trim();
                    double v = DbmToD(r["TotalPresentEmployee"]);
                    if (grp.Equals("Finishing", StringComparison.OrdinalIgnoreCase)) s.Finishing = v;
                    else if (grp.Equals("Cutting", StringComparison.OrdinalIgnoreCase)) s.Cutting = v;
                }
            }

            // ---- NEW: Quality (Worker + 'Quality & Audit') ----
            var dtQ = GetDailyBulletinQualitySQL(reportDate, plantId);
            if (dtQ != null)
            {
                foreach (DataRow r in dtQ.Rows)
                    s.Quality += DbmToD(r["TotalPresentEmployee"]);
            }

            // ---- Payroll present -> OP / HP / Ironer (UserDefineReportDesignation অনুযায়ী) ----
            // কোয়েরির ভ্যালু: "Sewing Operator" -> OP, "Helper" -> HP, "Ironer" -> Ironer
            // প্রতি Unit এর জন্য আলাদা রো আসে, তাই যোগ (+=) করা হচ্ছে।
            var dtP = GetDailyBulletinPayrollPresentSQL(reportDate, plantId);
            if (dtP != null && dtP.Columns.Contains("UserDefineReportDesignation") && dtP.Columns.Contains("TotalPresentEmployee"))
            {
                foreach (DataRow r in dtP.Rows)
                {
                    string desig = r["UserDefineReportDesignation"] == DBNull.Value
                                   ? "" : Convert.ToString(r["UserDefineReportDesignation"]).Trim().ToUpperInvariant();
                    double v = DbmToD(r["TotalPresentEmployee"]);

                    if (desig == "SEWING OPERATOR" || desig == "OPERATOR")
                        s.PayrollOp += v;
                    else if (desig == "HELPER" || desig == "SEWING HELPER")
                        s.PayrollHp += v;
                    else if (desig == "IRONER" || desig == "IRON")
                        s.PayrollIroner += v;
                    // অন্য কোনো ডেজিগনেশন হলে কোনো কলামে যোগ হবে না
                }
            }

            // TODO: CPU, HP overlapping, PAD, Allocation, Production,
            //       Medical, Alter Repair, Leave, Hr, ৪টা অতিরিক্ত রো -> ভ্যালু পেলে এখানে সেট করুন।
            return s;
        }

        // =================================================================================
        //  NEW: Quality present (EmployeeCategory = 'Worker', UserDefineGroup1 = 'Quality & Audit')
        // =================================================================================
        private DataTable GetDailyBulletinQualitySQL(DateTime reportDate, string plantId)
        {
            string safePlantId = (plantId ?? "").Replace("'", "''");

            var cmdText = @"DECLARE @date DATETIME = '" + reportDate.ToString("yyyy-MM-dd") + @"'
       ,@plantId VARCHAR(10) = '" + safePlantId + @"';
SELECT EmployeeCategoryId,EmployeeCategory,UserDefineGroup1
      ,SUM(OnRoleEmployee) OnRoleEmployee
      ,SUM(TotalPresentEmployee) TotalPresentEmployee
FROM
(
    SELECT
         FORMAT(MAIN.Date,'dd-MMM-yyyy') Date,PL.UserName Plant,P.Id PositionId,P.Code PositionCode,EmpC.Id EmployeeCategoryId,EmpC.UserName EmployeeCategory,GDes.Id StandardDeignationId,GDes.UserName StandardDeignation
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName LegalDesignation, LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee
    FROM
    (
        SELECT
             @date AS [Date],ONROLL.PositionId,ONROLL.LegalDesignationId
            ,ISNULL(ONROLL.TotalEmployee,0) OnRoleEmployee
            ,ISNULL(PRESENT.TotalPresentEmployee,0) TotalPresentEmployee
            ,ISNULL(TABSENT.TotalAbsentEmployee,0) TotalAbsentEmployee
            ,ONROLL.PlantId
        FROM
        (
            SELECT COUNT(E.SystemId) TotalEmployee,P.Id PositionId,E.LegalDesignationId,E.PlantId
            FROM EmployeeInformation E
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE PlantId = @plantId
              AND (E.EmployeeStatus != 'Separated' OR ISNULL(E.DOS,'') = '' OR ISNULL(E.DOS,'') > CONVERT(DATE, @date))
              AND CONVERT(DATE,E.DOJ) <= CONVERT(DATE,@date)
            GROUP BY P.Id,E.LegalDesignationId,E.PlantId
        ) ONROLL
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalPresentEmployee,P.Id PositionId,E.LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Present' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,E.LegalDesignationId
        ) PRESENT ON ONROLL.PositionId = PRESENT.PositionId AND ONROLL.LegalDesignationId = PRESENT.LegalDesignationId
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalAbsentEmployee,P.Id PositionId,LD.Id LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Absent' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = E.LegalDesignationId
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,LD.Id
        ) TABSENT ON ONROLL.PositionId = TABSENT.PositionId AND ONROLL.LegalDesignationId = TABSENT.LegalDesignationId
    ) MAIN
    LEFT JOIN ORG.Position P ON P.Id = MAIN.PositionId
    LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMasterLegalDesignation LDM ON LDM.LegalDesignationId = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMaster DesM ON DesM.Id = LDM.DesignationMasterId
    LEFT JOIN [HKP].EmployeeCategory EmpC ON EmpC.Id = DesM.EmployeeCategoryId
    LEFT JOIN [HKP].Designation GDes ON GDes.Id = DesM.DesignationId
    LEFT JOIN ORG.Plant PL ON PL.Id = MAIN.PlantId
    WHERE EmpC.UserName = 'Worker' AND P.UserDefineGroup1 = 'Quality & Audit'
    GROUP BY MAIN.PositionId,MAIN.Date,PL.UserName,EmpC.Id,EmpC.UserName,GDes.Id,GDes.UserName
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName,LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,MAIN.TotalAbsentEmployee
        ,P.Id,P.Code
) dd
GROUP BY EmployeeCategoryId,EmployeeCategory,UserDefineGroup1;";

            return _sqlRepository.GetDataTable(cmdText);
        }

        // =================================================================================
        //  NEW: Payroll present (Sewing, Present + Late), UserDefineReportDesignation অনুযায়ী
        // =================================================================================
        private DataTable GetDailyBulletinPayrollPresentSQL(DateTime reportDate, string plantId)
        {
            string safePlantId = (plantId ?? "").Replace("'", "''");

            var cmdText = @"DECLARE @date DATETIME = '" + reportDate.ToString("yyyy-MM-dd") + @"'
       ,@plantId VARCHAR(10) = '" + safePlantId + @"';
SELECT EmployeeCategoryId,EmployeeCategory,UserDefineGroup1,UserDefineGroup2,UserDefineGroup3,UserDefineReportDesignation
      ,SUM(TotalPresentEmployee) TotalPresentEmployee
FROM
(
    SELECT
         FORMAT(MAIN.Date,'dd-MMM-yyyy') Date,PL.UserName Plant,P.Id PositionId,P.Code PositionCode,EmpC.Id EmployeeCategoryId,EmpC.UserName EmployeeCategory,GDes.Id StandardDeignationId,GDes.UserName StandardDeignation
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName LegalDesignation, LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee
    FROM
    (
        SELECT
             @date AS [Date],ONROLL.PositionId,ONROLL.LegalDesignationId
            ,ISNULL(ONROLL.TotalEmployee,0) OnRoleEmployee
            ,ISNULL(PRESENT.TotalPresentEmployee,0) + ISNULL(LATE.TotalLateEmployee,0) TotalPresentEmployee
            ,ONROLL.PlantId
        FROM
        (
            SELECT COUNT(E.SystemId) TotalEmployee,P.Id PositionId,E.LegalDesignationId,E.PlantId
            FROM EmployeeInformation E
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE PlantId = @plantId
              AND (E.EmployeeStatus != 'Separated' OR ISNULL(E.DOS,'') = '' OR ISNULL(E.DOS,'') > CONVERT(DATE, @date))
              AND CONVERT(DATE,E.DOJ) <= CONVERT(DATE,@date)
            GROUP BY P.Id,E.LegalDesignationId,E.PlantId
        ) ONROLL
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalPresentEmployee,P.Id PositionId,E.LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Present' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,E.LegalDesignationId
        ) PRESENT ON ONROLL.PositionId = PRESENT.PositionId AND ONROLL.LegalDesignationId = PRESENT.LegalDesignationId
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalLateEmployee,P.Id PositionId,LD.Id LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Late' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = E.LegalDesignationId
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,LD.Id
        ) LATE ON ONROLL.PositionId = LATE.PositionId AND ONROLL.LegalDesignationId = LATE.LegalDesignationId
        -- (মূল কোয়েরির Absent ও Leave জয়েন এই সংখ্যায় কাজে লাগে না, তাই বাদ — ফলাফল একই)
    ) MAIN
    LEFT JOIN ORG.Position P ON P.Id = MAIN.PositionId
    LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMasterLegalDesignation LDM ON LDM.LegalDesignationId = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMaster DesM ON DesM.Id = LDM.DesignationMasterId
    LEFT JOIN [HKP].EmployeeCategory EmpC ON EmpC.Id = DesM.EmployeeCategoryId
    LEFT JOIN [HKP].Designation GDes ON GDes.Id = DesM.DesignationId
    LEFT JOIN ORG.Plant PL ON PL.Id = MAIN.PlantId
    WHERE ISNULL(UserDefineGroup4,'') <> '' AND UserDefineGroup2 = 'Sewing'
    GROUP BY MAIN.PositionId,MAIN.Date,PL.UserName,EmpC.Id,EmpC.UserName,GDes.Id,GDes.UserName
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName,LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,P.Id,P.Code
) dd
GROUP BY EmployeeCategoryId,EmployeeCategory,UserDefineGroup1,UserDefineGroup2,UserDefineGroup3,UserDefineReportDesignation
ORDER BY UserDefineReportDesignation;";

            return _sqlRepository.GetDataTable(cmdText);
        }

        // =================================================================================
        //  NEW: Finishing / Cutting present (Present + Late), UserDefineGroup2 অনুযায়ী
        // =================================================================================
        private DataTable GetDailyBulletinFinishingCuttingSQL(DateTime reportDate, string plantId)
        {
            // _sqlRepository.GetDataTable শুধু string নেয়, তাই ' এস্কেপ করে বসানো হলো
            string safePlantId = (plantId ?? "").Replace("'", "''");

            var cmdText = @"DECLARE @date DATETIME = '" + reportDate.ToString("yyyy-MM-dd") + @"'
       ,@plantId VARCHAR(10) = '" + safePlantId + @"';
SELECT UserDefineGroup2
      ,SUM(TotalPresentEmployee) + SUM(TotalLateEmployee) TotalPresentEmployee
FROM
(
    SELECT
         FORMAT(MAIN.Date,'dd-MMM-yyyy') Date,PL.UserName Plant,P.Id PositionId,P.Code PositionCode,EmpC.Id EmployeeCategoryId,EmpC.UserName EmployeeCategory,GDes.Id StandardDeignationId,GDes.UserName StandardDeignation
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName LegalDesignation, LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,MAIN.TotalLateEmployee
    FROM
    (
        SELECT
             @date AS [Date],ONROLL.PositionId,ONROLL.LegalDesignationId
            ,ISNULL(ONROLL.TotalEmployee,0) OnRoleEmployee
            ,ISNULL(PRESENT.TotalPresentEmployee,0) TotalPresentEmployee
            ,ISNULL(LATE.TotalLateEmployee,0) TotalLateEmployee,ONROLL.PlantId
        FROM
        (
            SELECT COUNT(E.SystemId) TotalEmployee,P.Id PositionId,E.LegalDesignationId,E.PlantId
            FROM EmployeeInformation E
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE PlantId = @plantId
              AND (E.EmployeeStatus != 'Separated' OR ISNULL(E.DOS,'') = '' OR ISNULL(E.DOS,'') > CONVERT(DATE, @date))
              AND CONVERT(DATE,E.DOJ) <= CONVERT(DATE,@date)
            GROUP BY P.Id,E.LegalDesignationId,E.PlantId
        ) ONROLL
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalPresentEmployee,P.Id PositionId,E.LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Present' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,E.LegalDesignationId
        ) PRESENT ON ONROLL.PositionId = PRESENT.PositionId AND ONROLL.LegalDesignationId = PRESENT.LegalDesignationId
        LEFT JOIN
        (
            SELECT COUNT(E.SystemId) TotalLateEmployee,P.Id PositionId,LD.Id LegalDesignationId
            FROM ORG.CompanyGroup CG
            LEFT OUTER JOIN ORG.Company C ON CG.Id = C.CompanyGroupId
            LEFT OUTER JOIN
            (
                SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId
                FROM AttdnProcessData APD
                LEFT JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
                LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
                WHERE DT.Category = 'Late' AND CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
            ) E ON E.GroupID = CG.Id AND C.Id = E.CompanyId
            LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
            LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = E.LegalDesignationId
            INNER JOIN ORG.Position P ON P.Id = MB.PositionId
            WHERE E.PlantId = @plantId
            GROUP BY P.Id,LD.Id
        ) LATE ON ONROLL.PositionId = LATE.PositionId AND ONROLL.LegalDesignationId = LATE.LegalDesignationId
        -- (মূল কোয়েরির Weekoff ও Maternity জয়েন এই সংখ্যায় কাজে লাগে না, তাই বাদ দেওয়া হলো — ফলাফল একই)
    ) MAIN
    LEFT JOIN ORG.Position P ON P.Id = MAIN.PositionId
    LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMasterLegalDesignation LDM ON LDM.LegalDesignationId = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMaster DesM ON DesM.Id = LDM.DesignationMasterId
    LEFT JOIN [HKP].EmployeeCategory EmpC ON EmpC.Id = DesM.EmployeeCategoryId
    LEFT JOIN [HKP].Designation GDes ON GDes.Id = DesM.DesignationId
    LEFT JOIN ORG.Plant PL ON PL.Id = MAIN.PlantId
    WHERE ISNULL(UserDefineGroup4,'') <> '' AND P.UserDefineGroup2 IN ('Finishing','Cutting')
    GROUP BY MAIN.PositionId,MAIN.Date,PL.UserName,EmpC.Id,EmpC.UserName,GDes.Id,GDes.UserName
        ,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName,LD.UserDefineReportDesignation
        ,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,MAIN.TotalLateEmployee,P.Id,P.Code
) dd
GROUP BY UserDefineGroup2;";

            return _sqlRepository.GetDataTable(cmdText);
        }

        // ---------------- আগের মতোই (কোনো পরিবর্তন নেই) ----------------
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
    ,Short_Access_HP   = ISNULL(DBM.Helper, 0)   - ISNULL(PDC.NonMCtotalMP, 0)   -- CHANGED: Present - Bulletin
    ,Achieve                  = ISNULL(DBM.Achieve, 0)
    ,YesterdayCommittedTarget = ISNULL(DBM.YesterdayCommittedTarget, 0)
    ,WorkingHour              = ISNULL(DBM.WorkingHour, 0)
    ,Yesterday_5_7            = ISNULL(DBM.[FiveToSeven], 0)         -- NEW
    ,Yesterday_2              = ISNULL(DBM.[Two], 0)            -- NEW
    ,TodayForecastTarget      = ISNULL(DBM.TodayForecastTarget, 0)
    ,TodayWorkingHour         = ISNULL(DBM.WorkingHour, 0)    -- NEW: Today WH (আলাদা কলাম নেই, তাই একই WorkingHour)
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

        // =================================================================================
        //  NEW: সামারির ডাটা ক্লাস (একই ক্লাসের ভেতরে nested রাখা হয়েছে)
        // =================================================================================
        private class DbmExtraRow
        {
            public double BulletinOp, BulletinHp, PresentOp, PresentHp;
            public double Achieve, YesterdayCommittedTarget, TodayFocusTarget;
        }

        private class DbmAllocation
        {
            public string Key;          // ফর্মুলায় খোঁজার জন্য
            public string Section;      // রিপোর্টে যা দেখাবে
            public double Allocation;
            public double? Production;  // null হলে ফাঁকা
            public DbmAllocation(string key, string section) { Key = key; Section = section; }
        }

        private class DbmSummaryData
        {
            // ৪টা অতিরিক্ত রো
            public DbmExtraRow SewingWorkInFinishing = new DbmExtraRow();
            public DbmExtraRow HpOverlapping = new DbmExtraRow();
            public DbmExtraRow Wpc = new DbmExtraRow();
            public DbmExtraRow Cpu = new DbmExtraRow();

            // Payroll present ব্লক
            public double PayrollOp, PayrollHp, PayrollIroner;
            public double CpuOp, CpuHp, CpuIroner;
            public double HpOverlappingOp, HpOverlappingHp, HpOverlappingIroner;
            public double PadOp, PadHp, PadIroner;
            public double BulletinIroner;   // Short/Excess (Ironer) এর জন্য; মেইন টেবিলে Iron কলাম নেই

            // Finishing / Cutting / Quality বক্স
            public double Finishing, Cutting, Quality;

            // Section / Allocation / Production
            public List<DbmAllocation> Allocations = new List<DbmAllocation>
            {
                new DbmAllocation("SewingToFinishing1", "sewing to Finishing"),
                new DbmAllocation("SewingToCutting",    "sewing to Cutting"),
                new DbmAllocation("SewingToFinishing",  "sewing to Finishing"),
                new DbmAllocation("SewingToQuality",    "sewing to quality"),
                new DbmAllocation("CuttingToFinishing", "Cutting to finishing"),
                new DbmAllocation("IeRoom",             "IE room"),
                new DbmAllocation("Pad",                "Pad"),
            };

            // Sewing Mp Total Summery (যেগুলো ফর্মুলা দিয়ে আসে না)
            public double SummaryCutting, SummaryPad, SummaryMedical, SummaryAlterRepair, SummaryLeave, SummaryHr;
        }

        // =====================================================================================
        //  DailyBulletinManpower MVC কন্ট্রোলারে এই অ্যাকশনটা যোগ করো
        //  JS থেকে: GET  {path}EfficiencyManpowerReport?fromDate=..&toDate=..
        //  রিপোর্ট মেথড: SummaryEfficiencyReport(...)  (SummaryEfficiencyReport.cs)
        // =====================================================================================


        [HttpGet, Authorize]
        public ActionResult GetEfficiencyManpowerReport(ReportFormat reportFormat,string fromDate, string toDate)
        {
            DateTime dFrom, dTo;
            if (!TryParseReportDate(fromDate, out dFrom) || !TryParseReportDate(toDate, out dTo))
                return Content("Invalid From Date / To Date.");

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var names = GetReportCompanyName(identity.PlantId);

            // _report = যে ক্লাসে SummaryEfficiencyReport বসিয়েছ (DailyBulletinManpowerReport যেখানে আছে)
            IWorkbook workbook = SummaryEfficiencyReport(out string reportFileName, names.CompanyName, names.PlantName, dFrom, dTo);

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

        // datepicker সাধারণত dd/MM/yyyy দেয়; অন্য ফরম্যাট এলেও যেন চলে
        private static bool TryParseReportDate(string value, out DateTime date)
        {
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "dd-MMM-yyyy", "yyyy-MM-dd", "MM/dd/yyyy", "yyyy-MM-ddTHH:mm:ss.fffZ" };
            return DateTime.TryParseExact((value ?? "").Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                       System.Globalization.DateTimeStyles.None, out date)
                || DateTime.TryParse(value, out date);
        }

        // ASSUMED (যাচাই করো): প্লান্ট/কোম্পানির নাম HKP.Plant.UserName থেকে।
        // তোমার কাছে কোম্পানির নাম পাওয়ার অন্য কোনো মেথড থাকলে সেটা ব্যবহার করো।

        private (string CompanyName, string PlantName) GetReportCompanyName(string plantId)
        {
            var dt = _sqlRepository.GetDataTable(@"SELECT TOP 1 C.UserName CompanyName, P.UserName PlantName
        FROM ORG.Plant P LEFT JOIN ORG.Company C ON C.Id = P.CompanyId
        WHERE P.Id = '" + (plantId ?? "").Replace("'", "''") + "'");

            if (dt == null || dt.Rows.Count == 0) return ("", "");
            return (dt.Rows[0]["CompanyName"].ToString(), dt.Rows[0]["PlantName"].ToString());
        }


        // =====================================================================================
        //  Daily Efficiency Report  (Syncfusion XlsIO)   -- আপডেট ১৪-ডিসেম্বর: লাইন-ওয়াইজ ব্লক লেআউট
        //
        //  - Sheet 1  "Summary"    : fromDate..toDate এর পুরো সামারি (Output এর পরে No of Day = শুধু To Date এর ভ্যালু)
        //                            (আপডেট ১৫-ডিসেম্বর: নতুন কলাম ক্রম + On Stand Efficiency ফর্মুলা)
        //                            (আপডেট ২২-ডিসেম্বর: W/H এর পরে "5-7" আর "2" কলাম; Available min লাইভ ফর্মুলা)
        //  - Sheet 2+ "dd-MM-yyyy" : প্রতিটা তারিখের আলাদা শিট, No of Day কলাম ছাড়া (যে তারিখে ডাটা নেই সেটা বাদ)
        //  - হেডার : কোম্পানির নাম (লাল, বোল্ড, বড়) / Industrial Engineering Department / Daily Efficiency Report
        //            বামে Plant :- ... আর Date: ...
        //  - প্রতিটা লাইন একটা ব্লক, লাইন নম্বর সিকোয়েন্স অনুযায়ী (1, 2, 3 ...)
        //      * লাইনের ভেতরে যতগুলো স্টাইল ততগুলো রো : Style, SMV, Target, Output (+ Summary তে No of Day)
        //      * বাকি কলাম লাইনের জন্য একটাই মার্জ করা সেল : MO, Cadre, Produced Minute, W/H,
        //        Available Min, MC Breakdown, Lost Time, Lost Value, Efficiency, Remarks
        //      * Overall Efficiency (লাইভ)  = Produced Minute ÷ Available Min          (আপডেট ২১-ডিসেম্বর)
        //      * On Stand Efficiency (লাইভ) = Produced Minute ÷ (Available Min − Lost Time)
        //      * Overall কলামের লাল/হলুদ রং Conditional Formatting দিয়ে, তাই ভ্যালু বদলালে রংও বদলায়
        //  - Buyer : পাশাপাশি রো তে একই বায়ার হলে মার্জ করে একবার দেখায়
        //  - Total রো : যোগফল লাইভ SUM; Overall টোটাল (লাইভ) = মোট Produced Minute / মোট Available Min
        //               On Stand টোটাল (লাইভ) = মোট Produced / (মোট Available − মোট Lost Time)
        //  - Lost Time (লাইনের) : আগের ফর্মুলাই, লাইনের সব স্টাইলের যোগফলে
        //        =IF(MC=60, SUMPRODUCT((Target-Output)*SMV)/1, SUMPRODUCT((Target-Output)*SMV)/60 - MC)
        //    Lost Value = LostTime * 2.7
        //  এই মেম্বারগুলো রিপোর্ট ক্লাসের ভেতরে বসবে (_sqlRepository আগের মতোই)। using System.Linq লাগবে।
        // =====================================================================================

        // ---- কলাম নম্বর (আপডেট ১৫-ডিসেম্বর) ----
        //   NEW LINE, Buyer, Style, SMV, Target, Output, [No of Day : শুধু Summary শিটে], MO, cadre, produced minute,
        //   W/H, 5-7, 2, Available min, mc breakdown, Lost Time, Lost Value, Overall Eff, On Stand Eff, Remarks
        private class SerCols
        {
            public int Line = 1, Buyer = 2, Style = 3, SMV, TargetQty, Output, NoOfDay, StyleLast, MO, Cadre, ProduceMinute,
                       WorkingHour, FiveToSeven, Two, AvailableMinute, McBreakdown, LostTime, LostValue, OverAllEff, StandardEff, Remarks, LastCol;
            public bool ShowNoOfDay;

            public SerCols(bool showNoOfDay)
            {
                ShowNoOfDay = showNoOfDay;
                int c = 4;
                SMV = c++; TargetQty = c++; Output = c++;
                NoOfDay = showNoOfDay ? c++ : -1;
                StyleLast = c - 1;            // স্টাইল-লেভেল কলামের শেষ (Style..StyleLast)
                MO = c++; Cadre = c++; ProduceMinute = c++;
                WorkingHour = c++; FiveToSeven = c++; Two = c++; AvailableMinute = c++; McBreakdown = c++; LostTime = c++; LostValue = c++;
                OverAllEff = c++; StandardEff = c++; Remarks = c++;
                LastCol = Remarks;
            }
        }
        private const int SerHeaderRow1 = 6, SerHeaderRow2 = 7;
        private const double SerLostValueRate = 2.7;
        private const double SerEffTarget = 0.85;   // এর নিচে Overall Efficiency লাল, সমান বা বেশি হলে হলুদ

        // SQL এর এক রো = এক তারিখ + এক লাইন + এক স্টাইল + এক PO
        private class SerRow
        {
            public DateTime TargetDate;
            public string Line, Buyer, Style;
            public double NoOfDay, Output, SMV, TargetQty, MO, Cadre, WorkingMinute, ProduceMinute, AvailableMinute, FiveToSeven, Two;
        }

        public IWorkbook SummaryEfficiencyReport(out string reportFileName, string companyName, string plantName, DateTime fromDate, DateTime toDate)
        {
            if (toDate < fromDate) { var t = fromDate; fromDate = toDate; toDate = t; }

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "DailyEfficiencyReport_" + fromDate.ToString("dd-MMM-yyyy") + "_To_" + toDate.ToString("dd-MMM-yyyy");

            // একবারই কোয়েরি, তারপর C# এ তারিখ অনুযায়ী ভাগ
            List<SerRow> all = GetSummaryEfficiencyRows(fromDate, toDate);

            // ---- Sheet 1 : Summary ----
            var summarySheet = workbook.Worksheets[0];
            summarySheet.Name = "Summary";
            string summaryDate = fromDate.Date == toDate.Date
                ? fromDate.ToString("dd-MMM-yyyy")
                : fromDate.ToString("dd-MMM-yyyy") + " To " + toDate.ToString("dd-MMM-yyyy");
            BuildEfficiencySheet(summarySheet, all, companyName, plantName, summaryDate, true, toDate.Date);

            // ---- Sheet 2+ : প্রতিটা তারিখের জন্য একটা শিট ----
            foreach (var d in all.Select(x => x.TargetDate.Date).Distinct().OrderBy(x => x))
            {
                var dayRows = all.Where(x => x.TargetDate.Date == d).ToList();
                var daySheet = workbook.Worksheets.Create(d.ToString("dd-MM-yyyy"));
                BuildEfficiencySheet(daySheet, dayRows, companyName, plantName, d.ToString("dd-MMM-yyyy"), false, d);
            }

            workbook.ActiveSheetIndex = 0;
            return workbook;
        }

        private void BuildEfficiencySheet(IWorksheet sheet, List<SerRow> rows, string companyName, string plantName, string dateText,
                                          bool showNoOfDay, DateTime noOfDayDate)
        {
            var c = new SerCols(showNoOfDay);
            string lastColName = GetSerColumnName(c.LastCol);

            // ================= টাইটেল =================
            sheet.Range["A1:" + lastColName + "1"].Merge();
            sheet.Range["A1"].Text = (companyName ?? "").ToUpper();
            sheet.Range["A1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].CellStyle.Font.Size = 20;
            sheet.Range["A1"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["A1"].RowHeight = 30;

            sheet.Range["A2:" + lastColName + "2"].Merge();
            sheet.Range["A2"].Text = "Industrial Engineering Department";
            sheet.Range["A2"].CellStyle.Font.Bold = true;
            sheet.Range["A2"].CellStyle.Font.Size = 14;

            sheet.Range["A3:" + lastColName + "3"].Merge();
            sheet.Range["A3"].Text = "Daily Efficiency Report";
            sheet.Range["A3"].CellStyle.Font.Bold = true;
            sheet.Range["A3"].CellStyle.Font.Size = 14;
            sheet.Range["A1:" + lastColName + "3"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            sheet.Range["A4:F4"].Merge();
            sheet.Range["A4"].Text = "Plant :-  " + plantName;
            sheet.Range["A5:F5"].Merge();
            sheet.Range["A5"].Text = "Date: " + dateText;
            sheet.Range["A4:A5"].CellStyle.Font.Bold = true;
            sheet.Range["A4:A5"].CellStyle.Font.Size = 14;
            sheet.Range["A4:" + lastColName + "5"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;

            // ================= হেডার (২ রো) =================
            Action<int, string, double> single = (col, text, width) =>
            {
                sheet.Range[SerHeaderRow1, col, SerHeaderRow2, col].Merge();
                sheet.Range[SerHeaderRow1, col].Text = text;
                sheet.Range[SerHeaderRow1, col].ColumnWidth = width;
            };
            single(c.Line, "NEW LINE", 9);
            single(c.Buyer, "Buyer", 14);
            single(c.Style, "Style", 16);
            single(c.SMV, "SMV", 9);
            single(c.TargetQty, "Target", 14);
            single(c.Output, "Output", 12);
            if (c.ShowNoOfDay) single(c.NoOfDay, "No of Day", 8);
            single(c.MO, "MO", 13);
            single(c.Cadre, "cadre", 13);
            single(c.ProduceMinute, "produced minute", 16);
            single(c.WorkingHour, "W/H", 11);
            single(c.FiveToSeven, "5-7", 9);
            single(c.Two, "2", 9);
            single(c.AvailableMinute, "Available min", 16);
            single(c.McBreakdown, "mc breakdown", 10);
            single(c.LostTime, "Lost Time", 10);
            single(c.LostValue, "Lost Value", 10);
            sheet.Range[SerHeaderRow1, c.OverAllEff].Text = "Overall";
            sheet.Range[SerHeaderRow2, c.OverAllEff].Text = "Efficiency %";
            sheet.Range[SerHeaderRow1, c.OverAllEff].ColumnWidth = 12;
            sheet.Range[SerHeaderRow1, c.StandardEff].Text = "On Stand";
            sheet.Range[SerHeaderRow2, c.StandardEff].Text = "Efficiency %";
            sheet.Range[SerHeaderRow1, c.StandardEff].ColumnWidth = 12;
            single(c.Remarks, "Remarks", 14);

            var hdr = sheet.Range[SerHeaderRow1, 1, SerHeaderRow2, c.LastCol];
            hdr.CellStyle.Font.Bold = true;
            hdr.CellStyle.Font.Size = 9;
            hdr.WrapText = true;
            hdr.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            hdr.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            hdr.BorderAround(ExcelLineStyle.Thin);
            hdr.BorderInside(ExcelLineStyle.Thin);
            sheet.Range[SerHeaderRow1, c.Style].CellStyle.Font.Size = 11;
            sheet.Range[SerHeaderRow1, c.ProduceMinute].CellStyle.Color = System.Drawing.Color.Yellow;
            sheet.Range[SerHeaderRow1, c.AvailableMinute].CellStyle.Color = System.Drawing.Color.Yellow;

            int row = SerHeaderRow2 + 1;
            int firstData = row;

            if (rows == null || rows.Count == 0)
            {
                sheet.Range[row, 1, row, c.LastCol].Merge();
                sheet.Range[row, 1].Text = "No data found";
                return;
            }

            // ================= লাইন-ওয়াইজ ব্লক =================
            var lines = rows.GroupBy(x => x.Line)
                            .OrderBy(g => SerLineSortKey(g.Key))
                            .ThenBy(g => g.Key);

            foreach (var line in lines)
            {
                // স্টাইল-ওয়াইজ (তারিখ/PO যোগ করে)
                var styles = line.GroupBy(x => x.Style)
                                 .Select(g => new
                                 {
                                     Style = g.Key,
                                     Buyer = g.Select(x => x.Buyer).FirstOrDefault(b => !string.IsNullOrEmpty(b)) ?? "",
                                     // No of Day : শুধু To Date এর দিনের ভ্যালু (যোগ নয়); ঐ দিনে না থাকলে ফাঁকা
                                     NoOfDay = g.Where(x => x.TargetDate.Date == noOfDayDate).Select(x => (double?)x.NoOfDay).Max(),
                                     Output = g.Sum(x => x.Output),
                                     SMV = g.Max(x => x.SMV),
                                     TargetQty = g.Sum(x => x.TargetQty),
                                     Produce = g.Sum(x => x.ProduceMinute),
                                     Available = g.Sum(x => x.AvailableMinute)
                                 })
                                 .OrderBy(s => s.Style)
                                 .ToList();

                // লাইনের MO / Cadre / W/H : একই দিনে একাধিক স্টাইল হলে ঐ দিনের সর্বোচ্চটা, তারপর সব দিনের যোগ
                var byDay = line.GroupBy(x => x.TargetDate.Date).ToList();
                double lineMO = byDay.Sum(g => g.Max(x => x.MO));
                double lineCadre = byDay.Sum(g => g.Max(x => x.Cadre));
                double lineWH = byDay.Sum(g => g.Max(x => x.WorkingMinute));
                double lineProduce = styles.Sum(s => s.Produce);
                double lineAvailable = styles.Sum(s => s.Available);
                double lineFts = line.Sum(x => x.FiveToSeven);   // 5-7 (সব রো এর যোগ, SQL এর Available এর সাথে মিল রেখে)
                double lineTwo = line.Sum(x => x.Two);           // 2

                int r1 = row;
                foreach (var s in styles)
                {
                    sheet.Range[row, c.Buyer].Text = s.Buyer;
                    sheet.Range[row, c.Style].Text = s.Style;
                    if (c.ShowNoOfDay && s.NoOfDay.HasValue) sheet.Range[row, c.NoOfDay].Number = s.NoOfDay.Value;
                    sheet.Range[row, c.Output].Number = s.Output;
                    sheet.Range[row, c.SMV].Number = s.SMV;
                    sheet.Range[row, c.TargetQty].Number = s.TargetQty;
                    row++;
                }
                int r2 = row - 1;

                // লাইন-লেভেল সেল (r1..r2 মার্জ)
                foreach (int col in new[] { c.Line, c.MO, c.Cadre, c.ProduceMinute, c.WorkingHour, c.FiveToSeven, c.Two, c.AvailableMinute,
                                          c.McBreakdown, c.LostTime, c.LostValue, c.OverAllEff, c.StandardEff, c.Remarks })
                {
                    if (r2 > r1) sheet.Range[r1, col, r2, col].Merge();
                }

                double lineNo;
                if (double.TryParse(line.Key, out lineNo)) sheet.Range[r1, c.Line].Number = lineNo;
                else sheet.Range[r1, c.Line].Text = line.Key;

                sheet.Range[r1, c.MO].Number = lineMO;
                sheet.Range[r1, c.Cadre].Number = lineCadre;
                sheet.Range[r1, c.ProduceMinute].Number = lineProduce;
                sheet.Range[r1, c.WorkingHour].Number = lineWH;
                if (lineFts != 0) sheet.Range[r1, c.FiveToSeven].Number = lineFts;
                if (lineTwo != 0) sheet.Range[r1, c.Two].Number = lineTwo;

                // Available min (লাইভ ফর্মুলা, আপডেট ২২-ডিসেম্বর) = cadre × W/H + (5-7 × 2 × 60) + (2 × 2 × 60)
                //   SQL এর হিসাবের সাথে হুবহু মিল রেখে; ভ্যালু আগের মতোই থাকবে।
                //   Summary শিটে কয়েক দিনের যোগ হলে (মোট cadre × মোট W/H) আর (প্রতিদিনের cadre × W/H এর যোগ)
                //   এক হয় না, তখন cadre × W/H অংশটা সংখ্যা হিসেবে বসে, বাকি অংশ ফর্মুলায় থাকে।
                {
                    double baseMin = lineAvailable - lineFts * 120 - lineTwo * 120;
                    string ca = "$" + GetSerColumnName(c.Cadre) + r1, whc = "$" + GetSerColumnName(c.WorkingHour) + r1;
                    string fts = "$" + GetSerColumnName(c.FiveToSeven) + r1, two = "$" + GetSerColumnName(c.Two) + r1;
                    string basePart = Math.Abs(baseMin - lineCadre * lineWH) < 0.01
                        ? ca + "*" + whc
                        : Math.Round(baseMin, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    sheet.Range[r1, c.AvailableMinute].Formula =
                        "=" + basePart + "+(" + fts + "*2*60)+(" + two + "*2*60)";
                }
                // mc breakdown আর Remarks : ইউজার নিজে দিবে
                sheet.Range[r1, c.McBreakdown].CellStyle.Locked = false;
                sheet.Range[r1, c.Remarks].CellStyle.Locked = false;

                // Lost Time / Lost Value : লাইভ ফর্মুলা (লাইনের সব স্টাইল মিলিয়ে)
                string cT = "$" + GetSerColumnName(c.TargetQty), cO = "$" + GetSerColumnName(c.Output), cS = "$" + GetSerColumnName(c.SMV);
                string cMc = "$" + GetSerColumnName(c.McBreakdown), cLt = "$" + GetSerColumnName(c.LostTime);
                string tgt = cT + r1 + ":" + cT + r2, outp = cO + r1 + ":" + cO + r2, smv = cS + r1 + ":" + cS + r2;
                string lost = "SUMPRODUCT((" + tgt + "-" + outp + ")*" + smv + ")";
                sheet.Range[r1, c.LostTime].Formula =
                    "=IF(" + cMc + r1 + "=60," + lost + "/1," + lost + "/60-" + cMc + r1 + ")";
                sheet.Range[r1, c.LostValue].Formula =
                    "=" + cLt + r1 + "*" + SerLostValueRate.ToString(System.Globalization.CultureInfo.InvariantCulture);

                // ---- Efficiency (আপডেট ২১-ডিসেম্বর): দুটোই লাইভ ফর্মুলা, সেলে ক্লিক করলে দেখা যাবে ----
                //   Overall  = Produced Minute ÷ Available Min
                //   On Stand = Produced Minute ÷ (Available Min − Lost Time)
                //   (আগে স্টাইল-ওয়াইজ efficiency এর গড় ছিল; সেটা Line-08 / Line-12 এ ভুল ফল দিচ্ছিল)
                //   IFERROR নেই (আগে #N/A দিত), IF দিয়ে 0 ভাগ আটকানো।
                {
                    string pm = "$" + GetSerColumnName(c.ProduceMinute) + r1;
                    string av = "$" + GetSerColumnName(c.AvailableMinute) + r1;
                    string lt = cLt + r1;
                    sheet.Range[r1, c.OverAllEff].Formula =
                        "=IF(" + av + "=0,0,ROUND(" + pm + "/" + av + ",4))";
                    sheet.Range[r1, c.StandardEff].Formula =
                        "=IF((" + av + "-" + lt + ")=0,0,ROUND(" + pm + "/(" + av + "-" + lt + "),4))";
                }

                // লাইন-লেভেল সেলগুলো বড় ফন্ট, মাঝখানে
                var lineCells = sheet.Range[r1, c.MO, r2, c.LastCol];
                lineCells.CellStyle.Font.Size = 14;
                lineCells.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                lineCells.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
                var lineNoCell = sheet.Range[r1, c.Line, r2, c.Line];
                lineNoCell.CellStyle.Font.Size = 16;
                lineNoCell.CellStyle.Font.Bold = true;
                lineNoCell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                lineNoCell.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

                // স্টাইল রো
                var styleCells = sheet.Range[r1, c.Style, r2, c.StyleLast];
                styleCells.CellStyle.Font.Size = 12;
                styleCells.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

                // বর্ডার : ব্লকের চারপাশে মোটা, ভেতরে পাতলা
                var block = sheet.Range[r1, 1, r2, c.LastCol];
                block.BorderInside(ExcelLineStyle.Thin);
                block.BorderAround(ExcelLineStyle.Medium);
                if (r2 > r1) styleCells.BorderInside(ExcelLineStyle.Hair);
            }
            int lastData = row - 1;

            // ================= Buyer : একই বায়ার পাশাপাশি হলে মার্জ =================
            int bStart = firstData;
            for (int r = firstData + 1; r <= lastData + 1; r++)
            {
                string prev = sheet.Range[bStart, c.Buyer].Text ?? "";
                string cur = r <= lastData ? (sheet.Range[r, c.Buyer].Text ?? "") : null;
                if (cur == prev) { sheet.Range[r, c.Buyer].Text = ""; continue; }
                if (r - 1 > bStart) sheet.Range[bStart, c.Buyer, r - 1, c.Buyer].Merge();
                bStart = r;
            }
            var buyerCol = sheet.Range[firstData, c.Buyer, lastData, c.Buyer];
            buyerCol.WrapText = true;
            buyerCol.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            buyerCol.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            buyerCol.CellStyle.Font.Size = 10;
            buyerCol.BorderAround(ExcelLineStyle.Medium);

            // ================= Total রো =================
            int totalRow = row;
            sheet.Range[totalRow, 1, totalRow, c.Style].Merge();
            sheet.Range[totalRow, 1].Text = "Total";
            foreach (int col in new[] { c.Output, c.TargetQty, c.MO, c.Cadre, c.ProduceMinute, c.WorkingHour, c.FiveToSeven, c.Two,
                                      c.AvailableMinute, c.McBreakdown, c.LostTime, c.LostValue })
            {
                string cn = GetSerColumnName(col);
                sheet.Range[totalRow, col].Formula = "=SUM(" + cn + firstData + ":" + cn + lastData + ")";
            }
            // Overall টোটাল (লাইভ) = মোট Produced ÷ মোট Available
            {
                string pmT = "$" + GetSerColumnName(c.ProduceMinute) + totalRow;
                string avT = "$" + GetSerColumnName(c.AvailableMinute) + totalRow;
                sheet.Range[totalRow, c.OverAllEff].Formula = "=IF(" + avT + "=0,0,ROUND(" + pmT + "/" + avT + ",4))";
            }

            // On Stand টোটাল (লাইভ) = মোট Produced / (মোট Available − মোট Lost Time)
            {
                Func<int, string> tc = col => "$" + GetSerColumnName(col) + totalRow;
                string den = "(" + tc(c.AvailableMinute) + "-" + tc(c.LostTime) + ")";
                sheet.Range[totalRow, c.StandardEff].Formula =
                    "=IF(" + den + "=0,0,ROUND(" + tc(c.ProduceMinute) + "/" + den + ",4))";
            }

            var tot = sheet.Range[totalRow, 1, totalRow, c.LastCol];
            tot.CellStyle.Font.Bold = true;
            tot.CellStyle.Font.Size = 12;
            tot.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            tot.CellStyle.ColorIndex = ExcelKnownColors.Grey_25_percent;
            tot.BorderAround(ExcelLineStyle.Medium);
            tot.BorderInside(ExcelLineStyle.Thin);

            // ================= নম্বর ফরম্যাট =================
            if (c.ShowNoOfDay) sheet.Range[firstData, c.NoOfDay, totalRow, c.NoOfDay].NumberFormat = "0";
            sheet.Range[firstData, c.Output, totalRow, c.Output].NumberFormat = "0";
            sheet.Range[firstData, c.SMV, totalRow, c.SMV].NumberFormat = "0.00";
            sheet.Range[firstData, c.TargetQty, totalRow, c.TargetQty].NumberFormat = "0.00";
            sheet.Range[firstData, c.MO, totalRow, c.MO].NumberFormat = "0.00";
            sheet.Range[firstData, c.Cadre, totalRow, c.ProduceMinute].NumberFormat = "0.00";
            sheet.Range[firstData, c.WorkingHour, totalRow, c.AvailableMinute].NumberFormat = "0.00";
            sheet.Range[firstData, c.McBreakdown, totalRow, c.LostValue].NumberFormat = "0.00";
            sheet.Range[firstData, c.OverAllEff, totalRow, c.StandardEff].NumberFormat = "0.00%";

            // Overall কলামের রং এখন Conditional Formatting দিয়ে (ভ্যালু বদলালে রংও বদলাবে)
            //   85% এর নিচে লাল, 85% বা বেশি হলে হলুদ (SerEffTarget)
            {
                var effRange = sheet.Range[firstData, c.OverAllEff, lastData, c.OverAllEff];
                string target = SerEffTarget.ToString(System.Globalization.CultureInfo.InvariantCulture);

                IConditionalFormat cfRed = effRange.ConditionalFormats.AddCondition();
                cfRed.FormatType = ExcelCFType.CellValue;
                cfRed.Operator = ExcelComparisonOperator.Less;
                cfRed.FirstFormula = target;
                cfRed.BackColor = ExcelKnownColors.Red;

                IConditionalFormat cfYellow = effRange.ConditionalFormats.AddCondition();
                cfYellow.FormatType = ExcelCFType.CellValue;
                cfYellow.Operator = ExcelComparisonOperator.GreaterOrEqual;
                cfYellow.FirstFormula = target;
                cfYellow.BackColor = ExcelKnownColors.Yellow;
            }

            sheet.IsGridLinesVisible = false;
            sheet.Range[SerHeaderRow2 + 1, c.Buyer].FreezePanes();

            var ru = new ReportUtility();
            ru.PageSetup(ref sheet, c.LastCol, ExcelPageOrientation.Landscape);
        }

        // লাইন নম্বর সংখ্যা হলে সংখ্যা হিসেবে সাজাবে (1, 2, ... 10), "Line-05" হলে ভেতরের সংখ্যা ধরে
        private static double SerLineSortKey(string line)
        {
            double n;
            if (double.TryParse(line, out n)) return n;
            var digits = new string((line ?? "").Where(char.IsDigit).ToArray());
            return double.TryParse(digits, out n) ? n : double.MaxValue;
        }

        private static string GetSerColumnName(int col)
        {
            string name = "";
            while (col > 0) { int m = (col - 1) % 26; name = (char)('A' + m) + name; col = (col - 1) / 26; }
            return name;
        }

        private static double SerD(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            double d;
            return double.TryParse(v.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out d) ? d : 0;
        }

        private List<SerRow> GetSummaryEfficiencyRows(DateTime fromDate, DateTime toDate)
        {
            var dt = GetSummaryEfficiencySQL(fromDate, toDate);
            var list = new List<SerRow>();
            if (dt == null) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new SerRow
                {
                    TargetDate = Convert.ToDateTime(r["TargetDate"]),
                    Line = r["WorkCenterName"].ToString(),
                    Buyer = r["Buyer"].ToString(),
                    Style = r["Style"].ToString(),
                    NoOfDay = SerD(r["NoOfDay"]),
                    Output = SerD(r["Output"]),
                    SMV = SerD(r["SMV"]),
                    TargetQty = SerD(r["TargetQty"]),
                    MO = SerD(r["MO"]),
                    Cadre = SerD(r["Carder"]),
                    WorkingMinute = SerD(r["WorkingHour"]),
                    ProduceMinute = SerD(r["ProduceMinute"]),
                    AvailableMinute = SerD(r["AvailableMinute"]),
                    FiveToSeven = SerD(r["FiveToSeven"]),
                    Two = SerD(r["Two"])
                });
            }
            return list;
        }

        // =================================================================================
        //  SQL : তোমার পাঠানো নতুন কোয়েরি (১৪-ডিসেম্বর), শুধু ২টা জিনিস যোগ:
        //   - TargetDate কলাম আর GROUP BY তে CAST(DT.TargetDate AS DATE)
        //     -> প্রতি তারিখের আলাদা রো আসে, তাই তারিখের শিট বানানো যায় আর
        //        Summary তে No of Day শুধু To Date এর রো থেকে নেওয়া যায়।
        //        Summary এর যোগফল C# এ লাইন+স্টাইল ধরে হয়, তাই NoOfDays আলাদা হলেও রো ভাঙবে না / ডাবল হবে না।
        //   - ISNULL দিয়ে NULL = 0
        //  আপডেট ১৫-ডিসেম্বর: তোমার পাঠানো কোয়েরি হুবহু।
        //  MO = Operator, Carder = Operator + Helper, AvailableMinute = (Operator + Helper) * WorkingHour * 60
        // =================================================================================
        private DataTable GetSummaryEfficiencySQL(DateTime fromDate, DateTime toDate)
        {
            var cmdText = @"DECLARE @fromDate DATE = '" + fromDate.ToString("yyyy-MM-dd") + @"', @toDate DATE = '" + toDate.ToString("yyyy-MM-dd") + @"';
SELECT
     Buyer = ISNULL(NULLIF(X.PartyName, ''), ISNULL(X.StylePartyName, ''))
    ,X.*
FROM (
    SELECT
        TargetDate = CAST(DT.TargetDate AS DATE),
        DT.StyleNo Style, pb.ProductionOrderId PO,
        WorkCenterName = ISNULL(CAST(DT.Line AS VARCHAR(50)), ''),
        NoOfDay = CAST(ISNULL(DT.NoOfDays,0) AS DECIMAL(18,2)),
        ISNULL(DT.Operator,0) MO, ISNULL(DT.Operator,0)+ISNULL(DT.Helper,0) Carder,
        SUM(ISNULL(DT.Achieve,0)) [Output],
        MAX(ISNULL(PBC.TotalSPT,0)) SMV,
        SUM(ISNULL(DT.Achieve,0)*ISNULL(PBC.TotalSPT,0)) ProduceMinute,
        SUM(ISNULL(DT.WorkingHour,0)*60) WorkingHour,
        FiveToSeven = ISNULL(DT.FiveToSeven,0),
        Two = ISNULL(DT.Two,0),
        SUM(ISNULL(DT.YesterdayCommittedTarget,0)) TargetQty,
        SUM(ISNULL((ISNULL(DT.Operator,0)+ISNULL(DT.Helper,0))*(DT.WorkingHour*60),0))+(ISNULL(DT.FiveToSeven,0)*2*60)+(ISNULL(DT.Two,0)*2*60) AvailableMinute,
        PartyName = REPLACE(REPLACE(STUFF((SELECT DISTINCT ','+P.UserName FROM hkp.Party P
                        LEFT JOIN  trn.MasterOrder XMOI ON P.Id=XMOI.PartyId
                        INNER JOIN trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                        INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id
                        INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                        WHERE podx.ProductionOrderId=PO.Id FOR XML PATH(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                    ,'&amp;','&'), 'amp;', '')
       ,StylePartyName = REPLACE(REPLACE(STUFF((SELECT DISTINCT ','+P.UserName FROM HKP.Party P
                        LEFT JOIN  trn.MasterOrder XMOI ON P.Id=XMOI.PartyId
                        INNER JOIN trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                        WHERE MOI.BuyerReferenceNo=DT.StyleNo FOR XML PATH(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                    ,'&amp;','&'), 'amp;', '')
    FROM [dbo].[DailyBulletinManpower] DT
    LEFT JOIN dbo.ProducitonBulletinCalculation PBC ON PBC.Id=DT.ProducitonBulletinCalculationId
    LEFT JOIN trn.ProductionBulletinTemplateMaster pbm ON PBC.ProductionBulletinTemplateMasterId = pbm.Id
    LEFT JOIN trn.ProductionBulletinTemplate pb ON pbm.ProductionBulletinTemplateId = pb.Id
    LEFT JOIN trn.ProductionOrder PO ON PO.Id=pb.ProductionOrderId
    WHERE CAST(DT.TargetDate AS DATE) BETWEEN @fromDate AND @toDate
    GROUP BY CAST(DT.TargetDate AS DATE), DT.StyleNo, ISNULL(DT.NoOfDays,0), PO.Id, pb.ProductionOrderId, DT.Line, ISNULL(DT.Operator,0), ISNULL(DT.Helper,0),ISNULL(DT.FiveToSeven,0),ISNULL(DT.Two,0)
) X
ORDER BY X.TargetDate, X.WorkCenterName, X.Style;";

            return _sqlRepository.GetDataTable(cmdText);
        }

        #endregion

        #region Daily Manpower Absenteeism

        // =====================================================================================
        //  DailyBulletinManpower MVC কন্ট্রোলারে এই অ্যাকশনটা যোগ করো
        //  JS থেকে: GET {path}MonthlyAbsenteeismReport?month=..   (আপডেট ২০-ডিসেম্বর: cuttingReqMp/finishingReqMp আর লাগে না)
        //  রিপোর্ট মেথড: MonthlyAbsenteeismReport(...)  (MonthlyAbsenteeismReport.cs)
        //  TryParseReportDate ও GetReportCompanyAndPlantName আগের Efficiency অ্যাকশনের সাথেই আছে।
        // =====================================================================================

        [HttpGet]
        public ActionResult MonthlyAbsenteeismReport(string month)
        {
            DateTime dMonth;
            if (!TryParseReportDate(month, out dMonth))
                return Content("Invalid Month.");

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string companyName, plantName;
            var names = GetReportCompanyName(identity.PlantId);
            string reportFileName;
            // companyGroupId / companyId : GetDailyCustomizedGroupWiseSummarySql এর SQL এ এখন ব্যবহার হয় না।
            // R-1/R-2 রিপোর্টে যেটা পাঠাও, এখানেও সেটাই পাঠাতে পারো।
            string companyGroupId = "", companyId = "";
            // Required MP (Cutting / Sewing / Finishing) এখন dbo.DailyAbsenteeismTargetAchieve থেকে আসে
            IWorkbook workbook = MonthlyAbsenteeismReport(out reportFileName, names.CompanyName, companyGroupId, companyId, identity.PlantId, dMonth);

            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                workbook.Close();
                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    reportFileName + ".xlsx");
            }
        }

        // =====================================================================================
        //  Daily Manpower Absenteeism % & Production Status  (মাসিক রিপোর্ট, Syncfusion XlsIO)
        //  আপডেট ১৭-ডিসেম্বর: TTL Fty. On Roll = সব ক্যাটাগরি; Cutting/Sewing/Finishing = শুধু Worker (SQL এ CASE দিয়ে)
        //
        //  - এক শিট, মাসের প্রতিটা দিন একটা রো (রো ৭ = ১ তারিখ)
        //  - ডাটা আসে GetDailyCustomizedGroupWiseSummarySql এর একই লজিক থেকে, কিন্তু পুরো মাস একবারে
        //    (৩১ বার কোয়েরি না চালিয়ে একটা set-based কোয়েরি) -> GetMonthlyAbsenteeismSQL
        //
        //  কলাম ম্যাপিং:
        //    C  TTL Fty On Roll      = ঐ দিনের সব রোর OnRoleEmployee এর যোগ (R-1 এর Grand Total OnRoll)
        //    Cutting / Sewing / Finishing = Category 'Worker' + UserDefineGroup1 'Production'
        //                                   + UserDefineGroup2 (Section) = Cutting / Sewing / Finishing
        //                                   (Staff / Sub-Staff বাদ, এই ফিল্টার SQL এই করা)
        //    D/J/R Required MP       = dbo.DailyAbsenteeismTargetAchieve (Cutting/Sewing/FinishingRequiredMP), না থাকলে 0
        //    E/K/S On Roll           = SUM(OnRoleEmployee)
        //    F/L/T Absent            = SUM(TotalAbsentEmployee)
        //    G/U Leave+Maternity     = SUM(TotalLeaveEmployee) + SUM(totalMaternithyEmployee)
        //    M  Sewing Leave         = SUM(TotalLeaveEmployee)
        //    N  Sewing Maternity     = SUM(totalMaternithyEmployee)
        //    H = E-F-G,  O = K-L-M-N,  V = S-T-U        (Present Manpower, লাইভ ফর্মুলা)
        //    I = F/E,    P = L/K,      W = T/S          (Absent %, লাইভ ফর্মুলা)
        //    Q  From Required +/-    = O-J
        //    X  Average Fty Absent % = (I+P+W)/3
        //    Y..AG Production Target / Achi. = dbo.DailyAbsenteeismTargetAchieve (TargetDate ধরে), না থাকলে 0, +/- = Target - Achi (লাইভ)
        //
        //  যে দিনে ফ্যাক্টরিতে কোনো Present/Late নেই (ছুটির দিন / অ্যাটেনডেন্স প্রসেস হয়নি / ভবিষ্যতের দিন),
        //  সেই রোর ডাটা কলাম ফাঁকা থাকে। শুক্রবার Day কলাম লাল।
        //
        //  এই মেম্বারগুলো রিপোর্ট ক্লাসের ভেতরে বসবে (_sqlRepository আগের মতোই)। using System.Linq লাগবে।
        // =====================================================================================

        // ---- কলাম নম্বর ----
        // =====================================================================================
        //  Daily Manpower Absenteeism % & Production Status  (মাসিক রিপোর্ট, Syncfusion XlsIO)
        //  আপডেট ১৭-ডিসেম্বর (২): ডাটা এখন সরাসরি R-1 / R-2 এর একই মেথড থেকে আসে:
        //      GetDailyCustomizedGroupWiseSummarySql(workDate, companyGroupId, companyId, plantId, isDesignation)
        //      মাসের প্রতিটা দিনের জন্য একবার false (R-1) আর একবার true (R-2) কল হয়।
        //
        //  - এক শিট, মাসের প্রতিটা দিন একটা রো (রো ৭ = ১ তারিখ)
        //
        //  কলাম ম্যাপিং:
        //    C  TTL Fty On Roll      = R-1 (isDesignation=false) এর সব রোর OnRoleEmployee যোগ = R-1 Grand Total OnRoll
        //    বাকি সব = R-2 (isDesignation=true) থেকে, শুধু EmployeeCategory = 'Worker' + UserDefineGroup1 = 'Production'
        //              + UserDefineGroup2 (Section) = Cutting / Sewing / Finishing  -> R-2 এর সেকশন Subtotal
        //              R-2 এর মতোই:  Leave = TotalLeaveEmployee - totalMaternithyEmployee
        //                            Total Present = TotalPresentEmployee + TotalLateEmployee
        //    D/J/R Required MP       = dbo.DailyAbsenteeismTargetAchieve (Cutting/Sewing/FinishingRequiredMP), না থাকলে 0
        //    E/K/S On Roll           = R-2 OnRoll
        //    F/L/T Absent            = R-2 Absent
        //    G/U Leave+Maternity     = R-2 Leave + R-2 Maternity
        //    M  Sewing Leave         = R-2 Leave
        //    N  Sewing Maternity     = R-2 Maternity
        //    H/O/V Present Manpower  = R-2 Total Present (Present + Late)
        //    I = F/E,    P = L/K,      W = T/S          (Absent %, লাইভ ফর্মুলা)
        //    Q  From Required +/-    = O-J
        //    X  Average Fty Absent % = (I+P+W)/3
        //    Y..AG Production Target / Achi. = dbo.DailyAbsenteeismTargetAchieve (TargetDate ধরে), না থাকলে 0, +/- = Target - Achi (লাইভ)
        //
        //  যে দিনে ফ্যাক্টরিতে কোনো Present/Late নেই (ছুটির দিন / অ্যাটেনডেন্স প্রসেস হয়নি / ভবিষ্যতের দিন),
        //  সেই রোর ডাটা কলাম ফাঁকা থাকে। শুক্রবার Day কলাম লাল।
        //
        //  এই মেম্বারগুলো সেই ক্লাসেই বসাও যেখানে GetDailyCustomizedGroupWiseSummarySql আছে
        //  (না হলে ঐ মেথডটা যে অবজেক্টে আছে সেটা দিয়ে কল করো)। using System.Linq লাগবে।
        // =====================================================================================

        // ---- কলাম নম্বর ----
        private const int MarDate = 1, MarDay = 2, MarTtlOnRoll = 3;
        private const int MarCutReq = 4, MarCutOnRoll = 5, MarCutAbsent = 6, MarCutLeaveMat = 7, MarCutPresent = 8, MarCutAbsPct = 9;
        private const int MarSewReq = 10, MarSewOnRoll = 11, MarSewAbsent = 12, MarSewLeave = 13, MarSewMat = 14, MarSewPresent = 15, MarSewAbsPct = 16, MarSewReqDiff = 17;
        private const int MarFinReq = 18, MarFinOnRoll = 19, MarFinAbsent = 20, MarFinLeaveMat = 21, MarFinPresent = 22, MarFinAbsPct = 23;
        private const int MarAvgAbsPct = 24;
        private const int MarProdCutTarget = 25, MarProdCutAchi = 26, MarProdCutDiff = 27;
        private const int MarProdSewTarget = 28, MarProdSewAchi = 29, MarProdSewDiff = 30;
        private const int MarProdFinTarget = 31, MarProdFinAchi = 32, MarProdFinDiff = 33;
        private const int MarLastCol = 33;
        private const int MarFirstDataRow = 7;

        // ফিল্টারের নাম ('Worker', 'Production', 'Cutting', 'Sewing', 'Finishing') SQL এর শেষ SELECT এ আছে।

        private class MarSection
        {
            public double OnRoll, Absent, Leave, Maternity, TotalPresent;   // Leave = R-2 Leave (Maternity বাদে)
        }

        private class MarDayData
        {
            public double TtlOnRoll, TtlPresentLate;
            public MarSection Cutting = new MarSection(), Sewing = new MarSection(), Finishing = new MarSection();
            // Production Target / Achieve (dbo.DailyAbsenteeismTargetAchieve)
            public double? CutTarget, CutAchieve, SewTarget, SewAchieve, FinTarget, FinAchieve;
            // Required MP (dbo.DailyAbsenteeismTargetAchieve) - আপডেট ২০-ডিসেম্বর
            public double? CutRequired, SewRequired, FinRequired;
        }

        public IWorkbook MonthlyAbsenteeismReport(out string reportFileName, string companyName, string companyGroupId, string companyId, string plantId, DateTime anyDateOfMonth)
        {
            var fromDate = new DateTime(anyDateOfMonth.Year, anyDateOfMonth.Month, 1);
            var toDate = fromDate.AddMonths(1).AddDays(-1);

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "ManpowerAbsenteeism_" + fromDate.ToString("MMMM-yyyy");

            // ভবিষ্যতের দিনের জন্য কোয়েরি চালানোর দরকার নেই
            var dataTo = toDate > DateTime.Today ? DateTime.Today : toDate;
            var days = dataTo >= fromDate ? GetMonthlyAbsenteeismData(fromDate, dataTo, companyGroupId, companyId, plantId) : new Dictionary<DateTime, MarDayData>();

            // Required MP + Target / Achieve : dbo.DailyAbsenteeismTargetAchieve, পুরো মাস (ভবিষ্যতের দিনে এন্ট্রি থাকলেও আসবে)
            LoadMonthlyTargetAchieve(days, fromDate, toDate);

            var sheet = workbook.Worksheets[0];
            sheet.Name = fromDate.ToString("MMM-yyyy");
            BuildMonthlyAbsenteeismSheet(sheet, days, companyName, fromDate, toDate);

            workbook.ActiveSheetIndex = 0;
            return workbook;
        }

        private void BuildMonthlyAbsenteeismSheet(IWorksheet sheet, Dictionary<DateTime, MarDayData> days, string companyName,
                                                  DateTime fromDate, DateTime toDate)
        {
            Func<int, string> col = MarColName;
            Func<int, int, string> A = (r, c) => col(c) + r;

            var lightBlue = System.Drawing.Color.FromArgb(197, 217, 241);
            var lightOrange = System.Drawing.Color.FromArgb(252, 228, 214);
            var lightPurple = System.Drawing.Color.FromArgb(204, 192, 218);
            var lightGreen = System.Drawing.Color.FromArgb(216, 228, 188);
            var peach = System.Drawing.Color.FromArgb(248, 203, 173);
            var pink = System.Drawing.Color.FromArgb(255, 199, 206);
            var yellow = System.Drawing.Color.Yellow;

            // ================= টাইটেল (রো ১-৩) =================
            Action<int, string, int, System.Drawing.Color> title = (r, text, size, color) =>
            {
                var rg = sheet.Range[r, MarTtlOnRoll, r, MarSewReqDiff];
                rg.Merge();
                sheet.Range[r, MarTtlOnRoll].Text = text;
                rg.CellStyle.Font.Bold = true;
                rg.CellStyle.Font.Size = size;
                rg.CellStyle.Font.RGBColor = color;
                rg.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            };
            title(1, companyName ?? "", 12, System.Drawing.Color.FromArgb(68, 84, 106));
            title(2, "Daily Manpower Absenteeism %", 11, System.Drawing.Color.FromArgb(237, 125, 49));
            title(3, "& Production Status", 11, System.Drawing.Color.FromArgb(237, 125, 49));

            var monthBox = sheet.Range[1, MarFinReq, 3, MarFinPresent];
            monthBox.Merge();
            sheet.Range[1, MarFinReq].Text = fromDate.ToString("MMMM-yyyy");
            monthBox.CellStyle.Color = yellow;
            monthBox.CellStyle.Font.Bold = true;
            monthBox.CellStyle.Font.Size = 16;
            monthBox.CellStyle.Font.RGBColor = System.Drawing.Color.FromArgb(0, 176, 80);
            monthBox.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            monthBox.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            monthBox.BorderAround(ExcelLineStyle.Thin);

            // ================= হেডার (রো ৪-৬) =================
            Action<int, int, int, int, string> hdr = (r1, c1, r2, c2, text) =>
            {
                var rg = sheet.Range[r1, c1, r2, c2];
                if (r1 != r2 || c1 != c2) rg.Merge();
                sheet.Range[r1, c1].Text = text;
            };
            Action<int, string, double> single = (c, text, width) =>
            {
                hdr(5, c, 6, c, text);
                sheet.Range[5, c].ColumnWidth = width;
            };

            hdr(4, MarDate, 6, MarDate, "Date"); sheet.Range[4, MarDate].ColumnWidth = 7;
            hdr(4, MarDay, 6, MarDay, "Day"); sheet.Range[4, MarDay].ColumnWidth = 5;
            hdr(4, MarTtlOnRoll, 6, MarTtlOnRoll, "TTL Fty. On Roll"); sheet.Range[4, MarTtlOnRoll].ColumnWidth = 14;
            sheet.Range[4, MarTtlOnRoll, 6, MarTtlOnRoll].CellStyle.Color = yellow;

            hdr(4, MarCutReq, 4, MarCutAbsPct, "Cutting");
            sheet.Range[4, MarCutReq, 4, MarCutAbsPct].CellStyle.Color = lightBlue;
            single(MarCutReq, "Required MP", 9);
            single(MarCutOnRoll, "On Roll Manpower", 9);
            single(MarCutAbsent, "Absent", 8);
            single(MarCutLeaveMat, "Leave+Maternity", 9);
            single(MarCutPresent, "Present Manpower", 9);
            single(MarCutAbsPct, "Absent %", 8);

            hdr(4, MarSewReq, 4, MarSewReqDiff, "Sewing");
            sheet.Range[4, MarSewReq, 4, MarSewReqDiff].CellStyle.Color = lightOrange;
            single(MarSewReq, "Required MP", 8);
            single(MarSewOnRoll, "On Roll Manpower", 8);
            single(MarSewAbsent, "Absent", 8);
            single(MarSewLeave, "Leave", 7);
            single(MarSewMat, "Maternity", 8);
            single(MarSewPresent, "Present Manpower", 9);
            single(MarSewAbsPct, "Absent %", 8);
            single(MarSewReqDiff, "From Required +/-", 9);

            hdr(4, MarFinReq, 4, MarFinAbsPct, "Finishing");
            sheet.Range[4, MarFinReq, 4, MarFinAbsPct].CellStyle.Color = lightPurple;
            single(MarFinReq, "Required MP", 8);
            single(MarFinOnRoll, "On Roll Manpower", 9);
            single(MarFinAbsent, "Absent", 8);
            single(MarFinLeaveMat, "Leave+Maternity", 9);
            single(MarFinPresent, "Present Manpower", 9);
            single(MarFinAbsPct, "Absent %", 8);

            hdr(4, MarAvgAbsPct, 6, MarAvgAbsPct, "Average Fty Absent %");
            sheet.Range[4, MarAvgAbsPct].ColumnWidth = 10;
            sheet.Range[4, MarAvgAbsPct, 6, MarAvgAbsPct].CellStyle.Color = peach;

            // Production অংশ
            hdr(4, MarProdCutTarget, 4, MarProdFinDiff, "");
            sheet.Range[4, MarProdCutTarget, 4, MarProdFinDiff].CellStyle.Color = System.Drawing.Color.Black;
            Action<int, string> prodGroup = (c1, text) =>
            {
                hdr(5, c1, 5, c1 + 2, text);
                sheet.Range[6, c1].Text = "Target";
                sheet.Range[6, c1 + 1].Text = "Achi.";
                sheet.Range[6, c1 + 2].Text = "+/-";
                sheet.Range[6, c1, 6, c1 + 2].ColumnWidth = 9;
            };
            prodGroup(MarProdCutTarget, "Cutting");
            prodGroup(MarProdSewTarget, "Sewing");
            prodGroup(MarProdFinTarget, "Finishing Getup");

            // হেডার কলামের রং (স্ক্রিনশটের মতো)
            foreach (var c in new[] { MarCutOnRoll, MarCutAbsent, MarSewAbsent, MarFinOnRoll, MarFinAbsent })
                sheet.Range[5, c, 6, c].CellStyle.Color = lightGreen;
            foreach (var c in new[] { MarCutLeaveMat, MarSewLeave, MarSewMat, MarFinLeaveMat })
                sheet.Range[5, c, 6, c].CellStyle.Color = yellow;
            foreach (var c in new[] { MarCutAbsPct, MarSewAbsPct, MarSewReqDiff })
                sheet.Range[5, c, 6, c].CellStyle.Color = lightBlue;
            sheet.Range[5, MarFinAbsPct, 6, MarFinAbsPct].CellStyle.Color = lightPurple;
            foreach (var c in new[] { MarCutAbsPct, MarSewOnRoll, MarSewLeave, MarSewMat, MarSewAbsPct, MarSewReqDiff, MarFinLeaveMat, MarFinAbsPct, MarAvgAbsPct })
                sheet.Range[5, c].CellStyle.Font.Color = ExcelKnownColors.Red;

            var head = sheet.Range[4, 1, 6, MarLastCol];
            head.CellStyle.Font.Bold = true;
            head.CellStyle.Font.Size = 9;
            head.WrapText = true;
            head.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            head.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            head.BorderAround(ExcelLineStyle.Thin);
            head.BorderInside(ExcelLineStyle.Thin);
            sheet.Range[6, MarProdCutTarget, 6, MarProdFinDiff].RowHeight = 15;
            sheet.Range[5, 1].RowHeight = 24;
            sheet.Range[6, 1].RowHeight = 24;

            // ================= দিন-ওয়াইজ রো =================
            int row = MarFirstDataRow;
            for (var d = fromDate; d <= toDate; d = d.AddDays(1), row++)
            {
                sheet.Range[row, MarDate].DateTime = d;
                sheet.Range[row, MarDate].NumberFormat = "d-mmm";
                sheet.Range[row, MarDay].Text = d.ToString("ddd");
                if (d.DayOfWeek == DayOfWeek.Friday)
                {
                    sheet.Range[row, MarDay].CellStyle.Color = pink;
                    sheet.Range[row, MarDay].CellStyle.Font.Color = ExcelKnownColors.Red;
                }

                MarDayData day;
                days.TryGetValue(d.Date, out day);
                bool hasData = day != null && day.TtlPresentLate > 0;

                // Required MP : dbo.DailyAbsenteeismTargetAchieve থেকে, না থাকলে 0
                sheet.Range[row, MarCutReq].Number = day != null && day.CutRequired.HasValue ? day.CutRequired.Value : 0;
                sheet.Range[row, MarSewReq].Number = day != null && day.SewRequired.HasValue ? day.SewRequired.Value : 0;
                sheet.Range[row, MarFinReq].Number = day != null && day.FinRequired.HasValue ? day.FinRequired.Value : 0;

                if (hasData)
                {
                    sheet.Range[row, MarTtlOnRoll].Number = day.TtlOnRoll;

                    sheet.Range[row, MarCutOnRoll].Number = day.Cutting.OnRoll;
                    sheet.Range[row, MarCutAbsent].Number = day.Cutting.Absent;
                    sheet.Range[row, MarCutLeaveMat].Number = day.Cutting.Leave + day.Cutting.Maternity;

                    sheet.Range[row, MarSewOnRoll].Number = day.Sewing.OnRoll;
                    sheet.Range[row, MarSewAbsent].Number = day.Sewing.Absent;
                    sheet.Range[row, MarSewLeave].Number = day.Sewing.Leave;
                    sheet.Range[row, MarSewMat].Number = day.Sewing.Maternity;

                    sheet.Range[row, MarFinOnRoll].Number = day.Finishing.OnRoll;
                    sheet.Range[row, MarFinAbsent].Number = day.Finishing.Absent;
                    sheet.Range[row, MarFinLeaveMat].Number = day.Finishing.Leave + day.Finishing.Maternity;

                    // Present Manpower = R-2 এর Total Present (Present + Late)
                    sheet.Range[row, MarCutPresent].Number = day.Cutting.TotalPresent;
                    sheet.Range[row, MarSewPresent].Number = day.Sewing.TotalPresent;
                    sheet.Range[row, MarFinPresent].Number = day.Finishing.TotalPresent;
                }

                // ---- লাইভ ফর্মুলা (Absent %, +/-) ----
                // Present = R-2 Total Present, উপরে hasData ব্লকে বসানো হয়েছে
                sheet.Range[row, MarCutAbsPct].Formula = "=IF(N(" + A(row, MarCutOnRoll) + ")=0,\"\"," + A(row, MarCutAbsent) + "/" + A(row, MarCutOnRoll) + ")";

                // Present = R-2 Total Present, উপরে hasData ব্লকে বসানো হয়েছে
                sheet.Range[row, MarSewAbsPct].Formula = "=IF(N(" + A(row, MarSewOnRoll) + ")=0,\"\"," + A(row, MarSewAbsent) + "/" + A(row, MarSewOnRoll) + ")";
                sheet.Range[row, MarSewReqDiff].Formula = "=IF(OR(" + A(row, MarSewPresent) + "=\"\"," + A(row, MarSewReq) + "=\"\"),\"\"," + A(row, MarSewPresent) + "-" + A(row, MarSewReq) + ")";

                // Present = R-2 Total Present, উপরে hasData ব্লকে বসানো হয়েছে
                sheet.Range[row, MarFinAbsPct].Formula = "=IF(N(" + A(row, MarFinOnRoll) + ")=0,\"\"," + A(row, MarFinAbsent) + "/" + A(row, MarFinOnRoll) + ")";

                sheet.Range[row, MarAvgAbsPct].Formula = "=IFERROR((" + A(row, MarCutAbsPct) + "+" + A(row, MarSewAbsPct) + "+" + A(row, MarFinAbsPct) + ")/3,\"\")";

                // ---- Production Target / Achi. : dbo.DailyAbsenteeismTargetAchieve (TargetDate ধরে) ----
                //      ভ্যালু না থাকলে 0
                Action<int, double?> setNum = (c, v) => sheet.Range[row, c].Number = v.HasValue ? v.Value : 0;
                setNum(MarProdCutTarget, day != null ? day.CutTarget : null); setNum(MarProdCutAchi, day != null ? day.CutAchieve : null);
                setNum(MarProdSewTarget, day != null ? day.SewTarget : null); setNum(MarProdSewAchi, day != null ? day.SewAchieve : null);
                setNum(MarProdFinTarget, day != null ? day.FinTarget : null); setNum(MarProdFinAchi, day != null ? day.FinAchieve : null);

                // Production +/- = Target - Achi (দুটোই থাকলে, লাইভ ফর্মুলা)
                foreach (var t in new[] { MarProdCutTarget, MarProdSewTarget, MarProdFinTarget })
                    sheet.Range[row, t + 2].Formula = "=IF(OR(" + A(row, t) + "=\"\"," + A(row, t + 1) + "=\"\"),\"\"," + A(row, t) + "-" + A(row, t + 1) + ")";
            }
            int lastDataRow = row - 1;

            // ================= Average রো (মাসের গড়, শুধু যেসব দিনে ডাটা আছে) =================
            int avgRow = row;
            sheet.Range[avgRow, MarDate, avgRow, MarDay].Merge();
            sheet.Range[avgRow, MarDate].Text = "Average";
            for (int c = MarTtlOnRoll; c <= MarLastCol; c++)
            {
                string rg = A(MarFirstDataRow, c) + ":" + A(lastDataRow, c);
                bool isProd = c >= MarProdCutTarget;
                sheet.Range[avgRow, c].Formula = isProd
                    ? "=IF(COUNT(" + rg + ")=0,\"\",SUM(" + rg + "))"         // Production : মাসের মোট
                    : "=IF(COUNT(" + rg + ")=0,\"\",AVERAGE(" + rg + "))";    // Manpower : মাসের গড়
            }
            var avg = sheet.Range[avgRow, 1, avgRow, MarLastCol];
            avg.CellStyle.Font.Bold = true;
            foreach (var c in new[] { MarCutAbsent, MarSewAbsent, MarSewLeave, MarFinAbsent })
                sheet.Range[avgRow, c].CellStyle.Color = lightGreen;
            foreach (var c in new[] { MarCutLeaveMat, MarSewMat, MarFinLeaveMat })
                sheet.Range[avgRow, c].CellStyle.Color = yellow;
            foreach (var c in new[] { MarSewAbsPct, MarSewReqDiff })
                sheet.Range[avgRow, c].CellStyle.Color = lightBlue;
            sheet.Range[avgRow, MarFinAbsPct].CellStyle.Color = lightPurple;
            sheet.Range[avgRow, MarAvgAbsPct].CellStyle.Color = peach;
            foreach (var t in new[] { MarProdCutTarget, MarProdSewTarget, MarProdFinTarget })
            {
                sheet.Range[avgRow, t].CellStyle.Color = lightBlue;
                sheet.Range[avgRow, t + 1].CellStyle.Color = yellow;
                sheet.Range[avgRow, t + 2].CellStyle.Color = System.Drawing.Color.Red;
            }

            // ================= ফরম্যাট =================
            var body = sheet.Range[MarFirstDataRow, 1, avgRow, MarLastCol];
            body.CellStyle.Font.Size = 9;
            body.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            body.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            body.BorderAround(ExcelLineStyle.Thin);
            body.BorderInside(ExcelLineStyle.Thin);

            sheet.Range[MarFirstDataRow, MarTtlOnRoll, avgRow, MarLastCol].NumberFormat = "#,##0;(#,##0)";
            sheet.Range[MarFirstDataRow, MarDate, lastDataRow, MarDate].NumberFormat = "d-mmm";
            foreach (var c in new[] { MarCutAbsPct, MarSewAbsPct, MarFinAbsPct, MarAvgAbsPct })
            {
                var rg = sheet.Range[MarFirstDataRow, c, avgRow, c];
                rg.NumberFormat = "0.0%";
                rg.CellStyle.Font.Bold = true;
                rg.CellStyle.Font.Color = ExcelKnownColors.Red;
            }
            foreach (var c in new[] { MarSewReqDiff, MarCutPresent })
                sheet.Range[MarFirstDataRow, c, avgRow, c].CellStyle.Font.Bold = true;
            sheet.Range[MarFirstDataRow, MarTtlOnRoll, lastDataRow, MarTtlOnRoll].CellStyle.Color = yellow;

            // ================= পেজ সেটআপ =================
            sheet.Range[MarFirstDataRow, MarCutReq].FreezePanes();
            sheet.PageSetup.Orientation = ExcelPageOrientation.Landscape;
            sheet.PageSetup.PaperSize = ExcelPaperSize.PaperA4;
            sheet.PageSetup.FitToPagesWide = 1;
            sheet.PageSetup.FitToPagesTall = 1;
            sheet.PageSetup.TopMargin = 0.3; sheet.PageSetup.BottomMargin = 0.3;
            sheet.PageSetup.LeftMargin = 0.2; sheet.PageSetup.RightMargin = 0.2;
        }

        private static string MarColName(int col)
        {
            string name = "";
            while (col > 0)
            {
                int m = (col - 1) % 26;
                name = (char)('A' + m) + name;
                col = (col - m - 1) / 26;
            }
            return name;
        }

        // =================================================================================
        //  ডাটা : দিন-ওয়াইজ সেকশন টোটাল
        // =================================================================================
        private Dictionary<DateTime, MarDayData> GetMonthlyAbsenteeismData(DateTime fromDate, DateTime toDate,
                                                                          string companyGroupId, string companyId, string plantId)
        {
            var result = new Dictionary<DateTime, MarDayData>();
            Func<object, double> D = v => v == null || v == DBNull.Value ? 0 : Convert.ToDouble(v);
            Func<object, string> S = v => v == null || v == DBNull.Value ? "" : v.ToString().Trim();
            Func<string, string, bool> eq = (x, y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase);

            for (var d = fromDate.Date; d <= toDate.Date; d = d.AddDays(1))
            {
                // yyyyMMdd : SQL এর DATETIME এ সব ল্যাঙ্গুয়েজ সেটিংসে ঠিকভাবে পড়ে
                string workDate = d.ToString("yyyyMMdd");
                var day = new MarDayData();

                // ---- R-1 (isDesignation = false) : TTL Fty. On Roll = Grand Total (সব ক্যাটাগরি) ----
                var dtR1 = GetDailyCustomizedGroupWiseSummarySql(workDate, companyGroupId, companyId, plantId, false);
                foreach (DataRow r in dtR1.Rows)
                {
                    day.TtlOnRoll += D(r["OnRoleEmployee"]);
                    day.TtlPresentLate += D(r["TotalPresentEmployee"]) + D(r["TotalLateEmployee"]);
                }

                // ---- R-2 (isDesignation = true) : শুধু Worker -> Production -> Section Subtotal ----
                var dtR2 = GetDailyCustomizedGroupWiseSummarySql(workDate, companyGroupId, companyId, plantId, true);
                foreach (DataRow r in dtR2.Rows)
                {
                    if (!eq(S(r["EmployeeCategory"]), "Worker")) continue;        // Staff / Sub-Staff বাদ
                    if (!eq(S(r["UserDefineGroup1"]), "Production")) continue;

                    string section = S(r["UserDefineGroup2"]);
                    MarSection s = eq(section, "Cutting") ? day.Cutting
                                 : eq(section, "Sewing") ? day.Sewing
                                 : eq(section, "Finishing") ? day.Finishing
                                 : null;
                    if (s == null) continue;

                    double maternity = D(r["totalMaternithyEmployee"]);
                    s.OnRoll += D(r["OnRoleEmployee"]);
                    s.Absent += D(r["TotalAbsentEmployee"]);
                    s.Leave += D(r["TotalLeaveEmployee"]) - maternity;                     // R-2 এর Leave কলামের মতো
                    s.Maternity += maternity;
                    s.TotalPresent += D(r["TotalPresentEmployee"]) + D(r["TotalLateEmployee"]);  // R-2 এর Total Present
                }

                result[d] = day;
            }

            return result;
        }





        // dbo.DailyAbsenteeismTargetAchieve -> Required MP + Target / Achieve, TargetDate অনুযায়ী সেই দিনে বসে
        private void LoadMonthlyTargetAchieve(Dictionary<DateTime, MarDayData> days, DateTime fromDate, DateTime toDate)
        {
            Func<object, double?> N = v => v == null || v == DBNull.Value ? (double?)null : Convert.ToDouble(v);
            var dtProd = GetMonthlyTargetAchieveSQL(fromDate, toDate);
            foreach (DataRow r in dtProd.Rows)
            {
                var date = Convert.ToDateTime(r["TargetDate"]).Date;
                MarDayData day;
                if (!days.TryGetValue(date, out day)) { day = new MarDayData(); days[date] = day; }
                day.CutRequired = N(r["CuttingRequiredMP"]);
                day.SewRequired = N(r["SewingRequiredMP"]);
                day.FinRequired = N(r["FinishingRequiredMP"]);
                day.CutTarget = N(r["CuttingTarget"]); day.CutAchieve = N(r["CuttingAchieve"]);
                day.SewTarget = N(r["SewingTarget"]); day.SewAchieve = N(r["SewingAchieve"]);
                day.FinTarget = N(r["FinishingTarget"]); day.FinAchieve = N(r["FinishingAchieve"]);
            }
        }

        // মাসের Required MP + Production Target / Achieve (একই তারিখে একাধিক রো থাকলে যোগ হবে)
        private DataTable GetMonthlyTargetAchieveSQL(DateTime fromDate, DateTime toDate)
        {
            var cmdText = @"DECLARE @fromDate DATE = '" + fromDate.ToString("yyyyMMdd") + @"'
       ,@toDate   DATE = '" + toDate.ToString("yyyyMMdd") + @"';
SELECT TargetDate       = CAST(T.TargetDate AS DATE)
      ,CuttingRequiredMP   = SUM(T.CuttingRequiredMP)
      ,SewingRequiredMP    = SUM(T.SewingRequiredMP)
      ,FinishingRequiredMP = SUM(T.FinishingRequiredMP)
      ,CuttingTarget    = SUM(T.CuttingTarget)
      ,CuttingAchieve   = SUM(T.CuttingAchieve)
      ,SewingTarget     = SUM(T.SewingTarget)
      ,SewingAchieve    = SUM(T.SewingAchieve)
      ,FinishingTarget  = SUM(T.FinishingTarget)
      ,FinishingAchieve = SUM(T.FinishingAchieve)
FROM [dbo].[DailyAbsenteeismTargetAchieve] T
WHERE CAST(T.TargetDate AS DATE) BETWEEN @fromDate AND @toDate
GROUP BY CAST(T.TargetDate AS DATE);";
            return _sqlRepository.GetDataTable(cmdText);
        }

        // GetDailyCustomizedGroupWiseSummarySql এর একই লজিক, কিন্তু @date এর বদলে পুরো মাসের প্রতিটা দিন একবারে।
        // আউটপুট: দিন-ওয়াইজ এক রো -> TtlOnRoll (সব ক্যাটাগরি) + Cut_/Sew_/Fin_ (শুধু Worker)।
        private DataTable GetMonthlyAbsenteeismSQL(DateTime fromDate, DateTime toDate, string plantId)
        {
            string safePlantId = (plantId ?? "").Replace("'", "''");
            var cmdText = @"SET NOCOUNT ON;
DECLARE @fromDate DATE = '" + fromDate.ToString("yyyy-MM-dd") + @"'
       ,@toDate   DATE = '" + toDate.ToString("yyyy-MM-dd") + @"'
       ,@plantId  VARCHAR(10) = '" + safePlantId + @"';

IF OBJECT_ID('tempdb..#Dates')   IS NOT NULL DROP TABLE #Dates;
IF OBJECT_ID('tempdb..#OnRoll')  IS NOT NULL DROP TABLE #OnRoll;
IF OBJECT_ID('tempdb..#Attn')    IS NOT NULL DROP TABLE #Attn;
IF OBJECT_ID('tempdb..#AttnSum') IS NOT NULL DROP TABLE #AttnSum;

;WITH Dts AS (SELECT @fromDate AS D UNION ALL SELECT DATEADD(DAY, 1, D) FROM Dts WHERE D < @toDate)
SELECT D INTO #Dates FROM Dts OPTION (MAXRECURSION 400);

-------- ONROLL (প্রতিটা দিনের জন্য) --------
SELECT [Date] = DT.D, P.Id PositionId, E.LegalDesignationId, E.PlantId, COUNT(E.SystemId) TotalEmployee
INTO #OnRoll
FROM #Dates DT
INNER JOIN EmployeeInformation E
        ON E.PlantId = @plantId
       AND (E.EmployeeStatus != 'Separated' OR ISNULL(E.DOS,'') = '' OR ISNULL(E.DOS,'') > CONVERT(DATE, DT.D))
       AND CONVERT(DATE, E.DOJ) <= DT.D
LEFT JOIN MST.ManpowerBudget MB ON MB.Id = E.BudgetCode
INNER JOIN ORG.Position P ON P.Id = MB.PositionId
GROUP BY DT.D, P.Id, E.LegalDesignationId, E.PlantId;

-------- অ্যাটেনডেন্স (মাসের সব দিন একবারে) --------
SELECT [Date] = CONVERT(DATE, APD.WorkDate), E.SystemId, E.BudgetCode, E.LegalDesignationId
      ,DayCategory = DTY.Category, LeaveType = LET.LeaveType
INTO #Attn
FROM AttdnProcessData APD
INNER JOIN EmployeeInformation E ON E.SystemId = APD.EmpSystemID
INNER JOIN ORG.Company C ON C.Id = E.CompanyId
INNER JOIN ORG.CompanyGroup CG ON CG.Id = C.CompanyGroupId AND CG.Id = E.GroupID
LEFT JOIN DayType DTY ON APD.DayStatus = DTY.DayType
LEFT JOIN [dbo].[LeaveType] LET ON LET.Id = APD.LTSystemId
WHERE CONVERT(DATE, APD.WorkDate) BETWEEN @fromDate AND @toDate
  AND E.PlantId = @plantId;

SELECT A.[Date], P.Id PositionId, A.LegalDesignationId
      ,TotalPresentEmployee    = SUM(CASE WHEN A.DayCategory = 'Present' THEN 1 ELSE 0 END)
      ,TotalAbsentEmployee     = SUM(CASE WHEN A.DayCategory = 'Absent'  THEN 1 ELSE 0 END)
      ,TotalLateEmployee       = SUM(CASE WHEN A.DayCategory = 'Late'    THEN 1 ELSE 0 END)
      ,TotalLeaveEmployee      = SUM(CASE WHEN A.DayCategory = 'Leave'   THEN 1 ELSE 0 END)
      ,TotalWeekoffEmployee    = SUM(CASE WHEN A.DayCategory IN ('Holiday','Weekend') THEN 1 ELSE 0 END)
      ,TotalMaternithyEmployee = SUM(CASE WHEN A.LeaveType = 'Maternity' THEN 1 ELSE 0 END)
INTO #AttnSum
FROM #Attn A
LEFT JOIN MST.ManpowerBudget MB ON MB.Id = A.BudgetCode
INNER JOIN ORG.Position P ON P.Id = MB.PositionId
GROUP BY A.[Date], P.Id, A.LegalDesignationId;

-------- MAIN (আগের কোয়েরির মতো একই GROUP BY), তারপর দিন-ওয়াইজ এক রো --------
--   TtlOnRoll           = সব রো (Staff + Sub-Staff + Worker)  -> TTL Fty. On Roll
--   Cut_/Sew_/Fin_ ...  = শুধু EmployeeCategory = 'Worker' + Department 'Production' + Section অনুযায়ী
SELECT [Date]
      ,TtlOnRoll      = SUM(OnRoleEmployee)
      ,TtlPresentLate = SUM(TotalPresentEmployee + TotalLateEmployee)

      ,Cut_OnRoll    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Cutting'   THEN OnRoleEmployee          ELSE 0 END)
      ,Cut_Absent    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Cutting'   THEN TotalAbsentEmployee     ELSE 0 END)
      ,Cut_Leave     = SUM(CASE WHEN IsWorker = 1 AND Section = 'Cutting'   THEN TotalLeaveEmployee      ELSE 0 END)
      ,Cut_Maternity = SUM(CASE WHEN IsWorker = 1 AND Section = 'Cutting'   THEN TotalMaternithyEmployee ELSE 0 END)

      ,Sew_OnRoll    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Sewing'    THEN OnRoleEmployee          ELSE 0 END)
      ,Sew_Absent    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Sewing'    THEN TotalAbsentEmployee     ELSE 0 END)
      ,Sew_Leave     = SUM(CASE WHEN IsWorker = 1 AND Section = 'Sewing'    THEN TotalLeaveEmployee      ELSE 0 END)
      ,Sew_Maternity = SUM(CASE WHEN IsWorker = 1 AND Section = 'Sewing'    THEN TotalMaternithyEmployee ELSE 0 END)

      ,Fin_OnRoll    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Finishing' THEN OnRoleEmployee          ELSE 0 END)
      ,Fin_Absent    = SUM(CASE WHEN IsWorker = 1 AND Section = 'Finishing' THEN TotalAbsentEmployee     ELSE 0 END)
      ,Fin_Leave     = SUM(CASE WHEN IsWorker = 1 AND Section = 'Finishing' THEN TotalLeaveEmployee      ELSE 0 END)
      ,Fin_Maternity = SUM(CASE WHEN IsWorker = 1 AND Section = 'Finishing' THEN TotalMaternithyEmployee ELSE 0 END)
FROM
(
  SELECT dd.*
        ,IsWorker = CASE WHEN LTRIM(RTRIM(ISNULL(dd.EmployeeCategory,''))) = 'Worker'
                          AND LTRIM(RTRIM(ISNULL(dd.UserDefineGroup1,''))) = 'Production' THEN 1 ELSE 0 END
        ,Section  = LTRIM(RTRIM(ISNULL(dd.UserDefineGroup2,'')))
  FROM
(
    SELECT MAIN.[Date], EmpC.UserName EmployeeCategory
          ,P.UserDefineGroup1, P.UserDefineGroup2, P.UserDefineGroup3, P.UserDefineGroup4
          ,MAIN.OnRoleEmployee, MAIN.TotalPresentEmployee, MAIN.TotalAbsentEmployee, MAIN.TotalLateEmployee
          ,MAIN.TotalLeaveEmployee, MAIN.TotalWeekoffEmployee, MAIN.TotalMaternithyEmployee
    FROM
    (
        SELECT O.[Date], O.PositionId, O.LegalDesignationId, O.PlantId
              ,OnRoleEmployee          = ISNULL(O.TotalEmployee, 0)
              ,TotalPresentEmployee    = ISNULL(A.TotalPresentEmployee, 0)
              ,TotalAbsentEmployee     = ISNULL(A.TotalAbsentEmployee, 0)
              ,TotalLateEmployee       = ISNULL(A.TotalLateEmployee, 0)
              ,TotalLeaveEmployee      = ISNULL(A.TotalLeaveEmployee, 0)
              ,TotalWeekoffEmployee    = ISNULL(A.TotalWeekoffEmployee, 0)
              ,TotalMaternithyEmployee = ISNULL(A.TotalMaternithyEmployee, 0)
        FROM #OnRoll O
        LEFT JOIN #AttnSum A ON A.[Date] = O.[Date] AND A.PositionId = O.PositionId AND A.LegalDesignationId = O.LegalDesignationId
    ) MAIN
    LEFT JOIN ORG.Position P ON P.Id = MAIN.PositionId
    LEFT JOIN [HKP].[LegalDesignation] AS LD ON LD.Id = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMasterLegalDesignation LDM ON LDM.LegalDesignationId = MAIN.LegalDesignationId
    LEFT JOIN [MST].DesignationMaster DesM ON DesM.Id = LDM.DesignationMasterId
    LEFT JOIN [HKP].EmployeeCategory EmpC ON EmpC.Id = DesM.EmployeeCategoryId
    LEFT JOIN [HKP].Designation GDes ON GDes.Id = DesM.DesignationId
    LEFT JOIN ORG.Plant PL ON PL.Id = MAIN.PlantId
    GROUP BY MAIN.[Date], MAIN.PositionId, PL.UserName, EmpC.Id, EmpC.UserName, GDes.Id, GDes.UserName
            ,P.UserDefineGroup1, P.UserDefineGroup2, P.UserDefineGroup3, P.UserDefineGroup4, LD.UserName, LD.UserDefineReportDesignation
            ,MAIN.OnRoleEmployee, MAIN.TotalPresentEmployee, MAIN.TotalAbsentEmployee
            ,MAIN.TotalLateEmployee, MAIN.TotalLeaveEmployee, MAIN.TotalWeekoffEmployee, MAIN.TotalMaternithyEmployee, P.Id, P.Code
  ) dd
) X
GROUP BY [Date]
ORDER BY [Date];

DROP TABLE #Dates; DROP TABLE #OnRoll; DROP TABLE #Attn; DROP TABLE #AttnSum;";

            return _sqlRepository.GetDataTable(cmdText);
        }
        public DataTable GetDailyCustomizedGroupWiseSummarySql(string WorkDate, string companyGroupId, string companyId, string plantId, bool isDesignation)
        {
            string strSql = "";
            string wc = "";
            string select = "";
            string grpBy = "";

            try
            {
                if (isDesignation == true)
                {
                    select = @"  SELECT EmployeeCategoryId,EmployeeCategory,UserDefineGroup1,UserDefineGroup2,UserDefineGroup3,UserDefineReportDesignation
						  ,SUM(OnRoleEmployee) OnRoleEmployee
						  ,SUM(TotalPresentEmployee) TotalPresentEmployee
						  ,SUM(TotalAbsentEmployee) TotalAbsentEmployee
						  ,SUM(TotalLateEmployee) TotalLateEmployee
						  ,SUM(TotalLeaveEmployee) TotalLeaveEmployee
						  ,SUM(TotalWeekoffEmployee) TotalWeekoffEmployee
						  ,SUM(totalMaternithyEmployee) totalMaternithyEmployee
                          FROM
                            (";
                    wc = @"WHERE ISNULL(UserDefineGroup4,'') <> ''";
                    grpBy = @") 
				                dd
				        Group by  EmployeeCategoryId,EmployeeCategory,UserDefineGroup1,UserDefineGroup2,UserDefineGroup3,UserDefineReportDesignation";
                }
                else
                {
                    select = @"  SELECT EmployeeCategoryId,EmployeeCategory,UserDefineGroup1
						  ,SUM(OnRoleEmployee) OnRoleEmployee
						  ,SUM(TotalPresentEmployee) TotalPresentEmployee
						  ,SUM(TotalAbsentEmployee) TotalAbsentEmployee
						  ,SUM(TotalLateEmployee) TotalLateEmployee
						  ,SUM(TotalLeaveEmployee) TotalLeaveEmployee
						  ,SUM(TotalWeekoffEmployee) TotalWeekoffEmployee
						  ,SUM(totalMaternithyEmployee) totalMaternithyEmployee
                          FROM
                            (";
                    grpBy = @") 
				                dd
				        Group by  EmployeeCategoryId,EmployeeCategory,UserDefineGroup1";

                }

                strSql = @"DECLARE @date DATETIME='" + WorkDate + @"'
                          ,@plantId varchar(10)='" + plantId + @"'
                        " + select + @"
						
				SELECT 
				 FORMAT(MAIN.Date,'dd-MMM-yyyy') Date,PL.UserName Plant,P.Id PositionId,P.Code PositionCode,EmpC.Id EmployeeCategoryId,EmpC.UserName EmployeeCategory,GDes.Id StandardDeignationId,GDes.UserName StandardDeignation
				,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName LegalDesignation, LD.UserDefineReportDesignation
				,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,MAIN.TotalAbsentEmployee,MAIN.TotalLateEmployee,MAIN.TotalLeaveEmployee,MAIN.TotalWeekoffEmployee,MAIN.TotalMaternithyEmployee
				FROM	
				(SELECT 
						        @date as [Date],ONROLL.PositionId,ONROLL.LegalDesignationId
						        ,ISNULL(ONROLL.TotalEmployee,0) OnRoleEmployee
								,ISNULL(PRESENT.TotalPresentEmployee,0) TotalPresentEmployee
								,ISNULL(TABSENT.TotalAbsentEmployee,0) TotalAbsentEmployee
								,ISNULL(LATE.TotalLateEmployee,0) TotalLateEmployee
								,ISNULL(LEAVE.TotalLeaveEmployee,0) TotalLeaveEmployee
								,ISNULL(WeekOff.TotalWeekoffEmployee,0)TotalWeekoffEmployee		
                                ,isnull (MATERNITY.TotalMaternithyEmployee,0)totalMaternithyEmployee,ONROLL.PlantId
						 FROM 
				  (
					SELECT COUNT(E.SystemId) TotalEmployee,P.Id PositionId,E.LegalDesignationId,E.PlantId
						    	FROM   EmployeeInformation E
                                LEFT JOIN MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
								INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE
								PlantId = @plantId AND (E.EmployeeStatus != 'Separated' OR ISNULL(E.DOS,'') = '' OR ISNULL(E.DOS,'')>CONVERT(DATE, @date ))
                                AND CONVERT(DATE,E.DOJ) <= CONVERT(DATE,@date)   
								GROUP BY P.Id,E.LegalDesignationId,E.PlantId
			   ) ONROLL  

			  LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalPresentEmployee
                                ,P.Id PositionId,E.LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
								WHERE DT.Category = 'Present' AND  CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId GROUP BY P.Id,E.LegalDesignationId
						) PRESENT ON ONROLL.PositionId=PRESENT.PositionId AND ONROLL.LegalDesignationId=PRESENT.LegalDesignationId

		 LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalAbsentEmployee
                                ,P.Id PositionId,LD.Id LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
								WHERE DT.Category = 'Absent' AND  CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                left join [HKP].[LegalDesignation] as Ld on Ld.Id=E.LegalDesignationId
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId GROUP BY P.Id,LD.Id
						) TABSENT ON ONROLL.PositionId=TABSENT.PositionId AND ONROLL.LegalDesignationId=TABSENT.LegalDesignationId
		
		LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalLateEmployee
                                ,P.Id PositionId,LD.Id LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
								WHERE DT.Category = 'Late' AND  CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                left join [HKP].[LegalDesignation] as Ld on Ld.Id=E.LegalDesignationId
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId GROUP BY P.Id,LD.Id
						) LATE ON ONROLL.PositionId=LATE.PositionId AND ONROLL.LegalDesignationId=LATE.LegalDesignationId

         LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalLeaveEmployee
                                ,P.Id PositionId,LD.Id LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
								WHERE DT.Category = 'Leave' AND  CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                left join [HKP].[LegalDesignation] as Ld on Ld.Id=E.LegalDesignationId
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId GROUP BY P.Id,LD.Id
						) LEAVE ON ONROLL.PositionId=LEAVE.PositionId AND ONROLL.LegalDesignationId=LEAVE.LegalDesignationId

		 LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalWeekoffEmployee
                                ,P.Id PositionId,LD.Id LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								LEFT JOIN DayType DT ON APD.DayStatus = DT.DayType
								WHERE DT.Category IN('Holiday', 'Weekend') AND  CONVERT(DATE,WorkDate) = CONVERT(DATE,@date)
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                left join [HKP].[LegalDesignation] as Ld on Ld.Id=E.LegalDesignationId
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId GROUP BY P.Id,LD.Id
						) Weekoff ON ONROLL.PositionId=Weekoff.PositionId AND ONROLL.LegalDesignationId=Weekoff.LegalDesignationId

		  LEFT JOIN (
								SELECT COUNT(E.SystemId) TotalMaternithyEmployee
                                ,P.Id PositionId,LD.Id LegalDesignationId
									FROM  ORG.CompanyGroup CG
									LEFT OUTER JOIN ORG.Company C ON CG.Id = c.CompanyGroupId
									LEFT OUTER JOIN
							(
								SELECT E.SystemId,E.GroupID,E.CompanyId,E.BudgetCode,E.LegalDesignationId,E.PlantId,lET.LeaveType,apd.WorkDate FROM AttdnProcessData  APD  
								LEFT JOIN  EmployeeInformation E ON E.SystemId=APD.EmpSystemID
								left join (select * from [dbo].[LeaveTransaction]
								where  (@date Between FromDate and ToDate ))LT on LT.EmpSystemID=e.SystemId and APD.LTSystemID=LT.LTSystemID 
								left join [dbo].[LeaveType] lET on  lET.Id = APD.LTSystemId 
							)

								E ON e.GroupID = CG.Id and c.Id = E.CompanyId
                                Left join MST.ManpowerBudget MB ON mb.Id = E.BudgetCode
                                left join [HKP].[LegalDesignation] as Ld on Ld.Id=E.LegalDesignationId
                                INNER JOIN ORG.Position P ON P.Id=MB.PositionId
								WHERE E.PlantId = @plantId and E.LeaveType='Maternity' and E.WorkDate=@date GROUP BY P.Id,LD.Id
						) MATERNITY ON ONROLL.PositionId=MATERNITY.PositionId AND ONROLL.LegalDesignationId=MATERNITY.LegalDesignationId
			) MAIN
			LEFT JOIN  ORG.Position P ON P.Id=MAIN.PositionId
			LEFT JOIN [HKP].[LegalDesignation] as Ld on Ld.Id=MAIN.LegalDesignationId
			LEFT JOIN [MST].DesignationMasterLegalDesignation LDM ON LDM.LegalDesignationId=MAIN.LegalDesignationId
			LEFT JOIN [MST].DesignationMaster DesM ON DesM.Id = LDM.DesignationMasterId
            LEFT JOIN [HKP].EmployeeCategory EmpC ON EmpC.Id = DesM.EmployeeCategoryId
			LEFT JOIN [HKP].Designation GDes ON GDes.Id = DesM.DesignationId
			LEFT JOIN ORG.Plant PL ON PL.Id=MAIN.PlantId
            " + wc + @"
		    GROUP BY MAIN.PositionId,MAIN.Date,PL.UserName ,EmpC.Id,EmpC.UserName,GDes.Id,GDes.UserName
				,P.UserDefineGroup1,P.UserDefineGroup2,P.UserDefineGroup3,P.UserDefineGroup4,LD.UserName, LD.UserDefineReportDesignation
				,MAIN.OnRoleEmployee,MAIN.TotalPresentEmployee,MAIN.TotalAbsentEmployee
                ,MAIN.TotalLateEmployee,MAIN.TotalLeaveEmployee,MAIN.TotalWeekoffEmployee,MAIN.TotalMaternithyEmployee,P.Id,P.Code " + grpBy + @"";

                return _sqlRepository.GetDataTable(strSql);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {

            }

        }//End Function


        #endregion

        #region DailyAbsenteeismTargetAchieve
        // =====================================================================================
        //  DailyBulletinManpower MVC কন্ট্রোলারে আগের পুরো region টা এটা দিয়ে রিপ্লেস করো
        //  JS থেকে:
        //    GET  {path}GetAbsenteeismTargetAchieve?targetDate=15-Dec-2026     -> ওই তারিখের রো (না থাকলে খালি লিস্ট)
        //    POST {path}SaveAbsenteeismTargetAchieve  (Dictionary)            -> তারিখ থাকলে Update, না থাকলে Insert
        //    POST {path}DeleteAbsenteeismTargetAchieve?targetDate=15-Dec-2026  -> ওই তারিখের রো Delete
        //  TryParseReportDate, AddNewRow, EditRow আগে থেকেই কন্ট্রোলারে আছে।
        //  Id = BIGINT IDENTITY, তাই clsGenID ব্যবহার করা হয়নি।
        // =====================================================================================

        private static readonly string[] _absTargetColumns =
        {
            "CuttingTarget", "CuttingAchieve", "CuttingRequiredMP",
            "FinishingTarget", "FinishingAchieve", "FinishingRequiredMP",
            "SewingTarget", "SewingAchieve", "SewingRequiredMP"
        };

        [HttpGet, Authorize]
        public JsonResult GetAbsenteeismTargetAchieve(string targetDate)
        {
            DateTime dDate;
            if (!TryParseReportDate(targetDate, out dDate))
                return Json(new { Error = true, Message = "Invalid Date." }, JsonRequestBehavior.AllowGet);

            string sql = @"SELECT Id, CONVERT(varchar(11), TargetDate, 106) TargetDate,
                                  CuttingTarget, CuttingAchieve, CuttingRequiredMP,
                                  FinishingTarget, FinishingAchieve, FinishingRequiredMP,
                                  SewingTarget, SewingAchieve, SewingRequiredMP
                           FROM dbo.DailyAbsenteeismTargetAchieve
                           WHERE TargetDate = '" + dDate.ToString("yyyy-MM-dd") + "'";

            return Json(new { Error = false, Data = _sqlRepository.GetDataCollection(sql, null) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult SaveAbsenteeismTargetAchieve(Dictionary<string, object> data)
        {
            try
            {
                if (data == null || !data.ContainsKey("TargetDate") || data["TargetDate"] == null)
                    throw new Exception("Date is required.");

                DateTime dDate;
                if (!TryParseReportDate(data["TargetDate"].ToString(), out dDate))
                    throw new Exception("Invalid Date.");

                // শুধু দরকারি কলামগুলো রাখি, ফাঁকা ঘর হলে NULL
                var row = new Dictionary<string, object>();
                row["TargetDate"] = dDate.Date;
                foreach (string col in _absTargetColumns)
                {
                    object v = data.ContainsKey(col) ? data[col] : null;
                    decimal d;
                    if (v == null || string.IsNullOrWhiteSpace(v.ToString()))
                        row[col] = DBNull.Value;
                    else if (decimal.TryParse(v.ToString(), out d))
                        row[col] = d;
                    else
                        throw new Exception(col + " must be a number.");
                }

                string smg;
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                // Id দিয়ে না, তারিখ দিয়ে খুঁজি -> একটা তারিখে সবসময় একটাই রো
                con.OpenDataSetThroughAdapter("SELECT * FROM dbo.DailyAbsenteeismTargetAchieve WHERE TargetDate='" + dDate.ToString("yyyy-MM-dd") + "'",
                                              out dsMaster, false, "1");

                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    // Id = BIGINT IDENTITY, তাই Id সেট করি না, ডাটাবেজ নিজেই দেবে
                    AddNewRow(dsMaster.Tables[0], row);
                    smg = AplosMessage.Insert;
                }
                else
                {
                    EditRow(dsMaster.Tables[0].Rows[0], row);
                    smg = AplosMessage.Updated;
                }

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                // সেভের পর নতুন/পুরনো Id টা ফেরত পাঠাই
                DataSet dsId;
                con.OpenDataSetThroughAdapter("SELECT Id FROM dbo.DailyAbsenteeismTargetAchieve WHERE TargetDate='" + dDate.ToString("yyyy-MM-dd") + "'",
                                              out dsId, false, "1");
                row["Id"] = dsId.Tables[0].Rows.Count > 0 ? (object)Convert.ToInt64(dsId.Tables[0].Rows[0]["Id"]) : null;
                row["TargetDate"] = dDate.ToString("dd-MMM-yyyy");
                foreach (string col in _absTargetColumns)
                    if (row[col] == DBNull.Value) row[col] = null;

                return Json(new { Error = false, Data = row, Message = smg });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public JsonResult DeleteAbsenteeismTargetAchieve(string targetDate)
        {
            try
            {
                DateTime dDate;
                if (!TryParseReportDate(targetDate, out dDate))
                    throw new Exception("Invalid Date.");

                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("SELECT * FROM dbo.DailyAbsenteeismTargetAchieve WHERE TargetDate='" + dDate.ToString("yyyy-MM-dd") + "'",
                                              out dsMaster, false, "1");

                if (dsMaster.Tables[0].Rows.Count == 0)
                    throw new Exception("No data found for this date.");

                foreach (DataRow dr in dsMaster.Tables[0].Rows)
                    dr.Delete();

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                return Json(new { Error = false, Message = AplosMessage.Deleted });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        #endregion

        #region Daily Wash
        // =====================================================================================
        //  রিজিয়ন ১ : পুরনো "Daily Wash" রিজিয়ন পুরো মুছে এটা বসাও (GetWashStyleNolist এখানেই আছে)
        //  আগে থেকে লাগবে: _sqlRepository, TryParseReportDate, AddNewRow, EditRow
        // =====================================================================================

        // Select Style No : ঐ তারিখের পপআপ লিস্ট (শুধু প্রোডাকশনের ডাটা)
        [HttpGet, Authorize]
        public JsonResult GetWashStylePopup(string date)
        {
            try
            {
                DateTime d = ParseWashDate(date);
                var result = Json(new
                {
                    Error = false,
                    Data = GetWashStyleNolist(d.ToString("yyyy-MM-dd"))
                }, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // পপআপ থেকে সিলেক্ট করার সময় : ঐ Style No + So Description গুলোর PlannedQty, Sewing আর DailyWashControl এর মোট
        [HttpPost, Authorize]
        public JsonResult GetWashStyleTotals(List<Dictionary<string, object>> data, string date)
        {
            try
            {
                DateTime d = ParseWashDate(date);
                if (data == null || data.Count == 0)
                    throw new Exception("No style selected.");

                var styles = data.Select(x => new KeyValuePair<string, string>(WashText(x, "StyleNo"), WashText(x, "SoDescription"))).ToList();
                return Json(new { Error = false, Data = GetDailyWashList(d, styles) });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // Load : ঐ তারিখে সেভ করা রো
        [HttpGet, Authorize]
        public JsonResult GetDailyWash(string date)
        {
            try
            {
                return Json(new { Error = false, Data = GetDailyWashList(ParseWashDate(date), null) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Save : তারিখ + Style No + So Description থাকলে Update, না থাকলে Insert
        [HttpPost, Authorize]
        public JsonResult SaveDailyWash(List<Dictionary<string, object>> data, string date)
        {
            try
            {
                DateTime d = ParseWashDate(date);
                if (data == null || data.Count == 0)
                    throw new Exception("No data found to save.");

                DataSet ds;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("SELECT * FROM dbo.DailyWashControl WHERE WashDate='" + d.ToString("yyyy-MM-dd") + "'", out ds, false, "1");
                DataTable dt = ds.Tables[0];

                foreach (var item in data)
                {
                    string style = WashText(item, "StyleNo"), so = WashText(item, "SoDescription");
                    if (style == "") throw new Exception("Style No is required.");
                    if (style.Length > 50) throw new Exception("Style No is longer than 50 characters: " + style);
                    if (so.Length > 50) throw new Exception("So Description is longer than 50 characters: " + so);

                    var row = new Dictionary<string, object>();
                    row["IssueQty"] = WashQty(item, "SendToday", style);
                    row["ReceiveQty"] = WashQty(item, "ReceivedToday", style);

                    DataRow old = null;
                    foreach (DataRow r in dt.Rows)
                        if (string.Equals(r["StyleNo"].ToString().Trim(), style, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(r["SoDescription"].ToString().Trim(), so, StringComparison.OrdinalIgnoreCase))
                        { old = r; break; }

                    if (old != null)
                        EditRow(old, row);
                    else
                    {
                        row["WashDate"] = d.Date;          // Id = IDENTITY, ডাটাবেজ নিজেই দেবে
                        row["StyleNo"] = style;
                        row["SoDescription"] = so;
                        AddNewRow(dt, row);
                    }
                }

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(ds);
                return Json(new { Error = false, Message = AplosMessage.Success });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // সেভ করা একটা রো মুছে ফেলা (গ্রিডের Remove বাটন)
        [HttpPost, Authorize]
        public JsonResult DeleteDailyWash(int id)
        {
            try
            {
                DataSet ds;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("SELECT * FROM dbo.DailyWashControl WHERE Id=" + id, out ds, false, "1");
                foreach (DataRow r in ds.Tables[0].Rows) r.Delete();

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(ds);
                return Json(new { Error = false, Message = AplosMessage.Deleted });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // Download : Excel রিপোর্ট
        [HttpGet, Authorize]
        public ActionResult DailyWashReport(string date)
        {
            DateTime d;
            if (!TryParseReportDate(date, out d)) return Content("Invalid Date.");

            string reportFileName;
            IWorkbook workbook = BuildDailyWashWorkbook(out reportFileName, d);
            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                workbook.Close();
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", reportFileName + ".xlsx");
            }
        }

        private static DateTime ParseWashDate(string date)
        {
            DateTime d;
            if (!TryParseReportDate(date, out d)) throw new Exception("Target Date is required.");
            return d.Date;
        }

        private static string WashText(Dictionary<string, object> item, string key)
        {
            object v;
            return item.TryGetValue(key, out v) && v != null
                ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture).Trim() : "";
        }

        // ফাঁকা = 0; কমা থাকলেও চলে (1,000); মাইনাস হলে এরর
        private static decimal WashQty(Dictionary<string, object> item, string key, string style)
        {
            string s = WashText(item, key);
            if (s == "") return 0m;
            decimal q;
            if (!decimal.TryParse(s, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out q)
                || q < 0)
                throw new Exception("Wash quantity is not valid for style " + style + ": " + s);
            return Math.Round(q, 2);
        }

        // ঐ তারিখের প্রোডাকশন লিস্ট + প্রোডাকশন অর্ডারের কোয়ান্টিটি (দুইটা কোয়েরি মার্জ করা)
        //   PlannedQty         = প্রোডাকশন অর্ডার কোয়ান্টিটি (শিডিউলের Qty; সেটা 0 বা না থাকলে ProductionOrder.PlannedQty)
        //   TotalProductionQty = ঐ অর্ডারে ToProcessId প্রসেসের মোট প্রোডাকশন (PS.ProcessId = P.ToProcessId)
        //   RemainingQty       = PlannedQty - TotalProductionQty
        private IEnumerable<object> GetWashStyleNolist(string date)
        {
            string wc = string.Empty;
            string _sql = @"SELECT P.Id,P.ProductionOrderId,FORMAT(P.ProductionDate,'dd-MMM-yyyy') ProductionDate, P.ProductionGrade, P.Quantity, PBP.UserName ProductionBookingPeriod
                ,P.ResponsiblePersonId,R.EmployeeName ResponsiblePersonName,P.MentorId, M.EmployeeName MentorName, P.CheckedBy,C.EmployeeName CheckedByName
                ,FORMAT (P.InTime, 'dd-MMM-yyyy hh:mm:tt') InTime, FORMAT (P.OutTime, 'dd-MMM-yyyy hh:mm:tt') OutTime,P.ConsumeHour,P.ManPower
                ,P.ToWorkCenterMasterId,P.FromSFGInventoryId,P.ToSFGInventoryId,P.ToProcessId,P.Remarks,P.WorkCenterMasterId,P.LotNumber
                ,PD.BuyerOrder,PD.OwnOrder,PD.BuyerItem,PD.OwnItem,WCM.UserName FromWorkCenterMaster,TWCM.UserName ToWorkCenterMaster,ISNULL(FP.UserName,FSFG.UserName) [From], ISNULL(TP.UserName,TSFG.UserName) [To],p.SalesOrderId,P.ToEntityId,PD.Description
                ,PQ.PlannedQty
                ,TotalProductionQty = ISNULL(CEILING(PRS.TotalProductionQty), 0)
                ,RemainingQty = ISNULL(CEILING(PQ.PlannedQty - ISNULL(CEILING(PRS.TotalProductionQty), 0)), 0)
                FROM TRN.ProductionSummary P
                LEFT JOIN HKP.ProductionBookingPeriod PBP ON PBP.Id=P.ProductionBookingPeriodId
                LEFT JOIN EmployeeInformation R ON P.ResponsiblePersonId=R.SystemId
                LEFT JOIN EmployeeInformation M ON P.MentorId=M.SystemId
                LEFT JOIN EmployeeInformation C ON P.CheckedBy=C.SystemId
                LEFT JOIN SCS.WorkCenterMaster WCM ON WCM.Id=P.WorkCenterMasterId
                LEFT JOIN SCS.WorkCenterMaster TWCM ON TWCM.Id=P.ToWorkCenterMasterId
                LEFT JOIN HKP.Process FP ON FP.Id=P.ProcessId
                LEFT JOIN HKP.Process TP ON TP.Id=P.ToProcessId
                LEFT JOIN HKP.SFGInventory FSFG ON FSFG.Id=FromSFGInventoryId
                LEFT JOIN HKP.SFGInventory TSFG ON TSFG.Id=ToSFGInventoryId
                LEFT JOIN TRN.ProductionOrder PO ON PO.Id=P.ProductionOrderId
                LEFT JOIN (SELECT ProductionOrderId, Qty = MAX(Qty)
                           FROM productionOrderSchedulingParametersType1
                           GROUP BY ProductionOrderId) S ON S.ProductionOrderId=P.ProductionOrderId
                OUTER APPLY (SELECT PlannedQty = ISNULL(NULLIF(S.Qty, 0), CEILING(PO.PlannedQty))) PQ
                LEFT JOIN (SELECT PS.ProductionOrderId, PS.ProcessId, TotalProductionQty = SUM(PS.Quantity)
                           FROM TRN.ProductionSummary PS
                           WHERE PS.ProductionOrderId IN (SELECT X.ProductionOrderId FROM TRN.ProductionSummary X WHERE X.ProductionDate='" + date + @"')
                           GROUP BY PS.ProductionOrderId, PS.ProcessId) PRS ON PRS.ProductionOrderId=P.ProductionOrderId AND PRS.ProcessId=P.ToProcessId
                LEFT JOIN
                (select distinct POD.ProductionOrderId
                    ,Buyer=  REPLACE(REPLACE(
                        STUFF((select distinct ','+XB.UserName from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            left outer join trn.MasterOrderItem XMOI on Xmoi.Id=Xso.MasterOrderItemId
                            left outer join trn.MasterOrder XMO on Xmo.Id=Xmoi.MasterOrderId
                            left outer join [HKP].Buyer XB on XB.Id=XMO.BuyerId
                            where pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,Customer= REPLACE(REPLACE(
                        STUFF((select distinct ','+XP.UserName from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            left outer join trn.MasterOrderItem XMOI on Xmoi.Id=Xso.MasterOrderItemId
                            left outer join trn.MasterOrder XMO on Xmo.Id=Xmoi.MasterOrderId
                            left outer join [HKP].[Party] Xp on XP.Id=XMO.PartyId
                            where pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,BuyerOrder = REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.BuyerReferenceNo from
                            trn.MasterOrder XMOI
                            INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,OwnOrder =REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.OwnReferenceNo from
                            trn.MasterOrder XMOI
                            INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,BuyerItem=REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.BuyerReferenceNo from
                            TRN.MasterOrderItem XMOI
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=XMOI.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,OwnItem=REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.OwnReferenceNo from
                            trn.MasterOrderItem XMOI
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=XMOI.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,PONumber=REPLACE(REPLACE(
                        STUFF((select distinct ','+CPO.PONumber from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            LEFT JOIN [TRN].[CustomerPO] CPO ON CPO.Id = XSO.CustomerPOId
                            WHERE pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    , Description=REPLACE(REPLACE(
                        STUFF((select distinct ','+XSO.Description from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            WHERE pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    FROM TRN.SalesOrder SO
                    LEFT JOIN  TRN.ProductionOrderDetail POD ON POD.SalesOrderId=SO.Id
                ) PD ON PD.ProductionOrderId=PO.Id
                WHERE P.ProductionDate='" + date + @"'  " + wc + " Order BY ISNULL(WCM.UserName,TWCM.UserName)";
            return _sqlRepository.GetDataCollection(_sql, null);
        }
        #endregion





        #region Daily Wash : Data + Excel Report
        // =====================================================================================
        //  রিজিয়ন ২ : পুরনো "Daily Wash : Data + Excel Report" রিজিয়ন পুরো মুছে এটা বসাও (একই কন্ট্রোলারে)
        //  using: System.Data, System.Linq, System.IO, System.Collections.Generic, System.Drawing, Syncfusion.XlsIO
        // =====================================================================================

        // যে প্রসেসের আউটপুটকে "Sewing Output" ধরা হবে (HKP.Process.UserName এর সাথে LIKE)। নাম আলাদা হলে শুধু এটা বদলাও।
        private const string WashSewingProcess = "%sew%";

        // Sewing Total : true = এখন পর্যন্ত সব দিনের মোট, false = শুধু সিলেক্ট করা তারিখ পর্যন্ত
        private static readonly bool WashSewingAllDates = true;

        // গ্রিড আর রিপোর্ট দুই জায়গায় একই কোয়েরি চলে, তাই সংখ্যা সবসময় মিলবে।
        //   styles = null : ঐ তারিখে সেভ করা রো (Load ও রিপোর্ট)
        //   styles দিলে   : শুধু ঐ Style No + So Description গুলো (পপআপ থেকে সিলেক্ট করার সময়)
        //   SendPrevious / ReceivedPrevious = অন্য সব তারিখে সেভ করা মোট। এই তারিখেরটা SendToday / ReceivedToday তে আসে, তাই ডবল গোনা হয় না।
        private string GetDailyWashSql(DateTime date, List<KeyValuePair<string, string>> styles)
        {
            Func<string, string> esc = v => (v ?? "").Trim().Replace("'", "''");
            string keySql = styles == null
                ? "SELECT StyleNo = CAST(StyleNo AS VARCHAR(MAX)), SoDescription = CAST(ISNULL(SoDescription, '') AS VARCHAR(MAX)) FROM dbo.DailyWashControl WHERE WashDate = @d"
                : string.Join(" UNION ", styles.Select(k =>
                    "SELECT StyleNo = CAST(N'" + esc(k.Key) + "' AS VARCHAR(MAX)), SoDescription = CAST(N'" + esc(k.Value) + "' AS VARCHAR(MAX))"));

            return @"SET NOCOUNT ON;
DECLARE @d DATE = '" + date.ToString("yyyy-MM-dd") + @"', @sewTo DATE = '" + (WashSewingAllDates ? "9999-12-30" : date.ToString("yyyy-MM-dd")) + @"';

-- ০) যে Style No + So Description গুলোর হিসাব লাগবে
SELECT * INTO #WashKey FROM (" + keySql + @") Q;

-- ১) স্টাইলগুলোর রেফারেন্স
SELECT DISTINCT MO.BuyerReferenceNo
INTO #WashRef
FROM TRN.MasterOrder MO
WHERE ISNULL(MO.BuyerReferenceNo, '') <> ''
  AND EXISTS (SELECT 1 FROM #WashKey W WHERE CHARINDEX(',' + MO.BuyerReferenceNo + ',', ',' + W.StyleNo + ',') > 0);

-- ২) ঐ স্টাইলগুলোর সব প্রোডাকশন অর্ডার, পপআপের মতো একই নিয়মে StyleNo / SoDescription
SELECT PO.ProductionOrderId
      ,StyleNo = ISNULL(LTRIM(RTRIM(STUFF((SELECT DISTINCT ',' + X.BuyerReferenceNo
                    FROM TRN.MasterOrder X
                    JOIN TRN.MasterOrderItem I ON I.MasterOrderId = X.Id
                    JOIN TRN.SalesOrder S ON S.MasterOrderItemId = I.Id
                    JOIN TRN.ProductionOrderDetail D ON D.SalesOrderId = S.Id
                    WHERE D.ProductionOrderId = PO.ProductionOrderId
                    FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, ''))), '')
      ,SoDescription = ISNULL(LTRIM(RTRIM(STUFF((SELECT DISTINCT ',' + S.Description
                    FROM TRN.SalesOrder S
                    JOIN TRN.ProductionOrderDetail D ON D.SalesOrderId = S.Id
                    WHERE D.ProductionOrderId = PO.ProductionOrderId
                    FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, ''))), '')
INTO #WashPO
FROM (SELECT DISTINCT POD.ProductionOrderId
      FROM #WashRef R
      JOIN TRN.MasterOrder MO ON MO.BuyerReferenceNo = R.BuyerReferenceNo
      JOIN TRN.MasterOrderItem MOI ON MOI.MasterOrderId = MO.Id
      JOIN TRN.SalesOrder SO ON SO.MasterOrderItemId = MOI.Id
      JOIN TRN.ProductionOrderDetail POD ON POD.SalesOrderId = SO.Id) PO;

-- ৩) Sewing Output : ঐ দিনের আর মোট
SELECT K.StyleNo, K.SoDescription
      ,SewingToday = SUM(CASE WHEN CAST(P.ProductionDate AS DATE) = @d THEN ISNULL(P.Quantity, 0) ELSE 0 END)
      ,SewingTotal = SUM(ISNULL(P.Quantity, 0))
INTO #WashSew
FROM #WashPO K
JOIN TRN.ProductionSummary P ON P.ProductionOrderId = K.ProductionOrderId
JOIN HKP.Process FP ON FP.Id = P.ProcessId
WHERE P.ProductionDate < DATEADD(DAY, 1, @sewTo) AND FP.UserName LIKE '" + WashSewingProcess + @"'
GROUP BY K.StyleNo, K.SoDescription;

-- ৪) PR Qty : প্রোডাকশন অর্ডারের PlannedQty (পপআপের Production Order Qty এর মতো একই নিয়ম)
SELECT K.StyleNo, K.SoDescription, PRQty = SUM(ISNULL(NULLIF(S.Qty, 0), CEILING(PO.PlannedQty)))
INTO #WashPR
FROM #WashPO K
JOIN TRN.ProductionOrder PO ON PO.Id = K.ProductionOrderId
LEFT JOIN (SELECT ProductionOrderId, Qty = MAX(Qty)
           FROM productionOrderSchedulingParametersType1
           GROUP BY ProductionOrderId) S ON S.ProductionOrderId = K.ProductionOrderId
GROUP BY K.StyleNo, K.SoDescription;

-- ৫) ফাইনাল
SELECT Id = W.Id
      ,T.StyleNo, T.SoDescription
      ,PRQty            = ISNULL(R.PRQty, 0)            -- PlannedQty, শুধু দেখানোর জন্য, সেভ হয় না
      ,SewingToday      = ISNULL(S.SewingToday, 0)
      ,SewingTotal      = ISNULL(S.SewingTotal, 0)
      ,SendToday        = W.IssueQty
      ,SendPrevious     = ISNULL(O.SendPrevious, 0)
      ,ReceivedToday    = W.ReceiveQty
      ,ReceivedPrevious = ISNULL(O.ReceivedPrevious, 0)
FROM #WashKey T
LEFT JOIN dbo.DailyWashControl W ON W.WashDate = @d AND W.StyleNo = T.StyleNo AND ISNULL(W.SoDescription, '') = T.SoDescription
LEFT JOIN #WashSew S ON S.StyleNo = T.StyleNo AND S.SoDescription = T.SoDescription
LEFT JOIN #WashPR R ON R.StyleNo = T.StyleNo AND R.SoDescription = T.SoDescription
OUTER APPLY (SELECT SendPrevious = SUM(X.IssueQty), ReceivedPrevious = SUM(X.ReceiveQty)
             FROM dbo.DailyWashControl X
             WHERE X.WashDate <> @d AND X.StyleNo = T.StyleNo AND ISNULL(X.SoDescription, '') = T.SoDescription) O
ORDER BY T.StyleNo, T.SoDescription;

DROP TABLE #WashPR; DROP TABLE #WashSew; DROP TABLE #WashPO; DROP TABLE #WashRef; DROP TABLE #WashKey;";
        }

        private IEnumerable<object> GetDailyWashList(DateTime date, List<KeyValuePair<string, string>> styles)
        {
            return _sqlRepository.GetDataCollection(GetDailyWashSql(date, styles), null);
        }

        private IWorkbook BuildDailyWashWorkbook(out string reportFileName, DateTime date)
        {
            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;
            reportFileName = "DailyWashReport_" + date.ToString("dd-MMM-yyyy");

            var sheet = workbook.Worksheets[0];
            sheet.Name = "Daily Wash Report";
            BuildDailyWashSheet(sheet, _sqlRepository.GetDataTable(GetDailyWashSql(date, null)), date);
            reportUtility.PageSetup(ref sheet, 12, ExcelPageOrientation.Landscape);
            return workbook;
        }

        private static void BuildDailyWashSheet(IWorksheet sheet, DataTable dt, DateTime date)
        {
            // A Style | B So Desc | C PR Qty | D,E,F Sewing | G,H,I Send | J,K,L Received   (Today, Total, WIP)
            const int lastCol = 12;
            Func<object, double> num = v => v == null || v == DBNull.Value ? 0 : Convert.ToDouble(v);
            Action<int, int, int, int, string> head = (r1, c1, r2, c2, text) =>
            {
                sheet.Range[r1, c1].Text = text;
                if (r1 != r2 || c1 != c2) sheet.Range[r1, c1, r2, c2].Merge();
            };

            // ---- টাইটেল, তারিখ, হেডার ----
            head(1, 1, 1, lastCol, "Daily Wash Report");
            head(2, 5, 2, 6, "Report filter date:");
            head(2, 7, 2, 8, date.ToString("dd-MMM-yyyy"));
            head(2, 9, 2, 10, "Production date:");
            head(2, 11, 2, 12, date.ToString("dd-MMM-yyyy"));
            head(3, 1, 4, 1, "Style No");
            head(3, 2, 4, 2, "So Description");
            head(3, 3, 4, 3, "PR Qty");
            head(3, 4, 3, 6, "Sewing Output (Pcs)");
            head(3, 7, 3, 9, "Send Wash (Pcs)");
            head(3, 10, 3, 12, "Received Wash (Pcs)");
            for (int c = 4; c <= lastCol; c += 3)
            {
                sheet.Range[4, c].Text = "Today";
                sheet.Range[4, c + 1].Text = "Total";
                sheet.Range[4, c + 2].Text = "WIP";
            }
            sheet.Range[4, 7].CellStyle.Font.RGBColor = Color.Red;
            sheet.Range[4, 10].CellStyle.Font.RGBColor = Color.Red;

            int row = 5;
            bool hasFraction = false;      // কোনো Qty তে দশমিক থাকলে পুরো রিপোর্টে ২ ঘর দশমিক দেখাবে

            if (dt == null || dt.Rows.Count == 0)
            {
                head(row, 1, row, lastCol, "No data found for " + date.ToString("dd-MMM-yyyy"));
                row++;
            }
            else
            {
                foreach (var style in dt.AsEnumerable().GroupBy(r => r["StyleNo"].ToString(), StringComparer.OrdinalIgnoreCase))
                {
                    int first = row;
                    foreach (DataRow r in style)
                    {
                        double sendToday = num(r["SendToday"]), recToday = num(r["ReceivedToday"]);
                        foreach (string q in new[] { "PRQty", "SewingToday", "SewingTotal", "SendToday", "SendPrevious", "ReceivedToday", "ReceivedPrevious" })
                            if (num(r[q]) % 1 != 0) hasFraction = true;
                        sheet.Range[row, 2].Text = r["SoDescription"].ToString();
                        sheet.Range[row, 3].Number = num(r["PRQty"]);
                        sheet.Range[row, 4].Number = num(r["SewingToday"]);
                        sheet.Range[row, 5].Number = num(r["SewingTotal"]);
                        sheet.Range[row, 7].Number = sendToday;
                        sheet.Range[row, 8].Number = num(r["SendPrevious"]) + sendToday;
                        sheet.Range[row, 10].Number = recToday;
                        sheet.Range[row, 11].Number = num(r["ReceivedPrevious"]) + recToday;
                        // WIP (লাইভ ফর্মুলা) : Sewing = PR Qty - Sewing Total, Send = Sewing Total - Send Total, Received = Send Total - Received Total
                        sheet.Range[row, 6].Formula = "=C" + row + "-E" + row;
                        sheet.Range[row, 9].Formula = "=E" + row + "-H" + row;
                        sheet.Range[row, 12].Formula = "=H" + row + "-K" + row;
                        foreach (int c in new[] { 7, 10 })
                        {
                            sheet.Range[row, c].CellStyle.Color = Color.Yellow;
                            sheet.Range[row, c].CellStyle.Font.RGBColor = Color.Red;
                        }
                        row++;
                    }
                    head(first, 1, row - 1, 1, style.Key);
                    sheet.Range[first, 1].CellStyle.Font.Bold = true;

                    // Sub-Total
                    head(row, 1, row, 2, "Sub-Total");
                    for (int c = 3; c <= lastCol; c++)
                    {
                        string col = ((char)('A' + c - 1)).ToString();
                        sheet.Range[row, c].Formula = "=SUM(" + col + first + ":" + col + (row - 1) + ")";
                    }
                    sheet.Range[row, 1, row, lastCol].CellStyle.Color = Color.Yellow;
                    sheet.Range[row, 1, row, lastCol].CellStyle.Font.Bold = true;
                    row++;
                }

                // Grand Total : SUM এ ডাটা রো আর Sub-Total দুটোই আছে, তাই ÷ 2
                int lastSub = row - 1;
                row++;                                     // স্ক্রিনশটের মতো একটা ফাঁকা রো
                head(row, 1, row, 2, "Grand Total");
                for (int c = 3; c <= lastCol; c++)
                {
                    string col = ((char)('A' + c - 1)).ToString();
                    sheet.Range[row, c].Formula = "=SUM(" + col + "5:" + col + lastSub + ")/2";
                }
                sheet.Range[row, 1, row, lastCol].CellStyle.Font.Bold = true;
                row++;
            }

            // ---- ফরম্যাট ----
            int last = row - 1;
            var all = sheet.Range[1, 1, last, lastCol];
            all.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            all.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            all.WrapText = true;
            all.BorderInside(ExcelLineStyle.Thin);
            all.BorderAround(ExcelLineStyle.Medium);
            sheet.Range[1, 1, 4, lastCol].CellStyle.Font.Bold = true;
            sheet.Range[1, 1].CellStyle.Font.Size = 14;
            sheet.Range[5, 3, last, lastCol].NumberFormat = hasFraction ? "#,##0.00" : "#,##0";
            for (int r = 1; r <= last; r++) sheet.SetRowHeight(r, 20);
            sheet.SetColumnWidth(1, 18);
            sheet.SetColumnWidth(2, 24);
            for (int c = 3; c <= lastCol; c++) sheet.SetColumnWidth(c, 11);
        }
        #endregion

        #region Daily Line Wise Input Plan
        // =====================================================================================
        //  DailyBulletinManpower MVC কন্ট্রোলারে, "Daily Wash" রিজিয়ন দুটোর নিচে এটা বসাও।
        //  আগে 0_ProductionSummary_add_columns.sql রান করতে হবে (PreDayIssue, DayPlan কলাম)।
        //  আগে থেকে লাগবে: _sqlRepository, TryParseReportDate, EditRow
        //  Daily Wash রিজিয়ন থেকে লাগবে: ParseWashDate, WashText, WashQty
        //  পপআপ: নিজের আলাদা ফাংশন GetInputPlanStyleList। Daily Wash এর GetWashStyleNolist এ হাত পড়ে না।
        // =====================================================================================

        // Select Style No : এই ট্যাবের নিজস্ব পপআপ, লাইন ওয়াইজ, Line WIP সহ
        [HttpGet, Authorize]
        public JsonResult GetInputPlanPopup(string date)
        {
            try
            {
                var result = Json(new
                {
                    Error = false,
                    Data = GetInputPlanStyleList(ParseWashDate(date).ToString("yyyy-MM-dd"))
                }, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // পপআপে সিলেক্ট করা ProductionSummary রো গুলো (group by নেই, প্রতিটা Id = একটা রো)
        [HttpPost, Authorize]
        public JsonResult GetInputPlanRows(List<Dictionary<string, object>> data, string date)
        {
            try
            {
                DateTime d = ParseWashDate(date);
                if (data == null || data.Count == 0) throw new Exception("No line selected.");
                return Json(new { Error = false, Data = _sqlRepository.GetDataCollection(GetInputPlanSql(d, data.Select(InputPlanId).ToList()), null) });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // Load : ঐ তারিখে সেভ করা প্ল্যান
        [HttpGet, Authorize]
        public JsonResult GetInputPlan(string date)
        {
            try
            {
                return Json(new { Error = false, Data = _sqlRepository.GetDataCollection(GetInputPlanSql(ParseWashDate(date), null), null) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Save : TRN.ProductionSummary এর ঐ Id এর রো-তে শুধু PreDayIssue আর DayPlan আপডেট হয়
        [HttpPost, Authorize]
        public JsonResult SaveInputPlan(List<Dictionary<string, object>> data, string date)
        {
            try
            {
                if (data == null || data.Count == 0) throw new Exception("No data found to save.");
                UpdateInputPlan(ParseWashDate(date), data, false);
                return Json(new { Error = false, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // Remove : ProductionSummary এর রো মোছে না, শুধু এন্ট্রি কলাম দুটো খালি (NULL) করে
        [HttpPost, Authorize]
        public JsonResult RemoveInputPlan(Dictionary<string, object> data, string date)
        {
            try
            {
                if (data == null) throw new Exception("No line selected.");
                UpdateInputPlan(ParseWashDate(date), new List<Dictionary<string, object>> { data }, true);
                return Json(new { Error = false, Message = AplosMessage.Deleted });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        private void UpdateInputPlan(DateTime d, List<Dictionary<string, object>> data, bool clear)
        {
            DataSet ds;
            ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
            con.OpenDataSetThroughAdapter("SELECT * FROM TRN.ProductionSummary WHERE ProductionDate='" + d.ToString("yyyy-MM-dd")
                + "' AND Id IN ('" + string.Join("','", data.Select(InputPlanId)) + "')", out ds, false, "1");

            foreach (var item in data)
            {
                string id = InputPlanId(item), label = WashText(item, "LineNo") + " / " + WashText(item, "StyleNo");
                DataRow target = ds.Tables[0].Rows.Cast<DataRow>().FirstOrDefault(r => r["Id"].ToString().Trim() == id);
                if (target == null)
                    throw new Exception("Nothing saved. Production entry not found on " + d.ToString("dd-MMM-yyyy") + ": " + label);

                var row = new Dictionary<string, object>();
                row["PreDayIssue"] = clear ? (object)DBNull.Value : WashQty(item, "PreDayIssue", label);
                row["DayPlan"] = clear ? (object)DBNull.Value : WashQty(item, "DayPlan", label);
                EditRow(target, row);
            }
            clsStaticInfo _info = new clsStaticInfo();
            _info.SaveDataSets(ds);
        }

        // Id শুধু অক্ষর / সংখ্যা / - হতে পারে, তাই SQL এ বসানো নিরাপদ
        private static string InputPlanId(Dictionary<string, object> item)
        {
            string v = WashText(item, "Id");
            if (!System.Text.RegularExpressions.Regex.IsMatch(v, @"\A[A-Za-z0-9\-]{1,50}\z"))
                throw new Exception("Production entry Id is missing for the selected line.");
            return v;
        }

        // গ্রিড আর রিপোর্ট দুই জায়গায় একই কোয়েরি।
        //   ids = null : ঐ তারিখে সেভ করা প্ল্যান (Load ও রিপোর্ট),  ids দিলে : পপআপে সিলেক্ট করা রো
        //   Line WIP     = WIP Report এর Sewing WIP, পপআপের মতো একই GetLineWipSql থেকে (একই তারিখের "As on" রিপোর্ট)
        //   Today Output = DailyBulletinManpower.TodayForecastTarget (একই তারিখ + লাইন + স্টাইল)
        private string GetInputPlanSql(DateTime date, List<string> ids)
        {
            string filter = ids == null
                ? "(P.PreDayIssue IS NOT NULL OR P.DayPlan IS NOT NULL)"
                : "P.Id IN ('" + string.Join("','", ids) + "')";

            return @"SET NOCOUNT ON;
DECLARE @d DATE = '" + date.ToString("yyyy-MM-dd") + @"';

SELECT P.Id
      ,[LineNo] = WC.UserName
      ,StyleNo = ISNULL(ST.StyleNo, ''), SoDescription = ISNULL(SD.SoDescription, '')
      ,LineWip = ISNULL(LW.LineWip, 0)
      ,TodayOutput = ISNULL(B.TodayForecastTarget, 0)
      ,P.PreDayIssue, P.DayPlan
      ,Saved = CASE WHEN P.PreDayIssue IS NULL AND P.DayPlan IS NULL THEN 0 ELSE 1 END
FROM TRN.ProductionSummary P
LEFT JOIN SCS.WorkCenterMaster WC ON WC.Id = ISNULL(P.WorkCenterMasterId, P.ToWorkCenterMasterId)
OUTER APPLY (SELECT StyleNo = LTRIM(RTRIM(STUFF((SELECT DISTINCT ',' + MO.BuyerReferenceNo
                FROM TRN.ProductionOrderDetail D
                JOIN TRN.SalesOrder S ON S.Id = D.SalesOrderId
                JOIN TRN.MasterOrderItem MI ON MI.Id = S.MasterOrderItemId
                JOIN TRN.MasterOrder MO ON MO.Id = MI.MasterOrderId
                WHERE D.ProductionOrderId = P.ProductionOrderId
                FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')))) ST
OUTER APPLY (SELECT SoDescription = LTRIM(RTRIM(STUFF((SELECT DISTINCT ',' + S.Description
                FROM TRN.ProductionOrderDetail D
                JOIN TRN.SalesOrder S ON S.Id = D.SalesOrderId
                WHERE D.ProductionOrderId = P.ProductionOrderId
                FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')))) SD
LEFT JOIN (" + GetLineWipSql(date.ToString("yyyy-MM-dd")) + @") LW ON LW.ProductionOrderId = P.ProductionOrderId AND LW.WorkCenterMasterId = WC.Id
OUTER APPLY (SELECT TodayForecastTarget = SUM(M.TodayForecastTarget) FROM dbo.DailyBulletinManpower M
             WHERE CAST(M.TargetDate AS DATE) = @d AND LTRIM(RTRIM(M.StyleNo)) = ST.StyleNo
               AND (CAST(M.Line AS VARCHAR(100)) = WC.UserName
                    OR TRY_CAST(REPLACE(REPLACE(CAST(M.Line AS VARCHAR(100)), 'Line', ''), '-', '') AS INT)
                     = TRY_CAST(REPLACE(REPLACE(WC.UserName, 'Line', ''), '-', '') AS INT))) B
WHERE P.ProductionDate = @d AND " + filter + @"
ORDER BY WC.UserName, StyleNo, SoDescription, P.Id;";
        }

        // পপআপের লিস্ট : ঐ তারিখের প্রতিটা প্রোডাকশন এন্ট্রি আলাদা রো (group by নেই)
        //   LineWip = WIP Report এর হলুদ Sewing WIP কলাম (একই অর্ডার + একই লাইন), GetLineWipSql দেখো
        private IEnumerable<object> GetInputPlanStyleList(string date)
        {
            string wc = string.Empty;
            string _sql = @"SELECT P.Id,P.ProductionOrderId,FORMAT(P.ProductionDate,'dd-MMM-yyyy') ProductionDate, P.ProductionGrade, P.Quantity, PBP.UserName ProductionBookingPeriod
                ,P.ResponsiblePersonId,R.EmployeeName ResponsiblePersonName,P.MentorId, M.EmployeeName MentorName, P.CheckedBy,C.EmployeeName CheckedByName
                ,FORMAT (P.InTime, 'dd-MMM-yyyy hh:mm:tt') InTime, FORMAT (P.OutTime, 'dd-MMM-yyyy hh:mm:tt') OutTime,P.ConsumeHour,P.ManPower
                ,P.ToWorkCenterMasterId,P.FromSFGInventoryId,P.ToSFGInventoryId,P.ToProcessId,P.Remarks,P.WorkCenterMasterId,P.LotNumber
                ,PD.BuyerOrder,PD.OwnOrder,PD.BuyerItem,PD.OwnItem,WCM.UserName FromWorkCenterMaster,TWCM.UserName ToWorkCenterMaster,ISNULL(FP.UserName,FSFG.UserName) [From], ISNULL(TP.UserName,TSFG.UserName) [To],p.SalesOrderId,P.ToEntityId,PD.Description
                ,PQ.PlannedQty
                ,TotalProductionQty = ISNULL(CEILING(PRS.TotalProductionQty), 0)
                ,RemainingQty = ISNULL(CEILING(PQ.PlannedQty - ISNULL(CEILING(PRS.TotalProductionQty), 0)), 0)
                ,LineWip = ISNULL(LW.LineWip, 0)
                FROM TRN.ProductionSummary P
                LEFT JOIN HKP.ProductionBookingPeriod PBP ON PBP.Id=P.ProductionBookingPeriodId
                LEFT JOIN EmployeeInformation R ON P.ResponsiblePersonId=R.SystemId
                LEFT JOIN EmployeeInformation M ON P.MentorId=M.SystemId
                LEFT JOIN EmployeeInformation C ON P.CheckedBy=C.SystemId
                LEFT JOIN SCS.WorkCenterMaster WCM ON WCM.Id=P.WorkCenterMasterId
                LEFT JOIN SCS.WorkCenterMaster TWCM ON TWCM.Id=P.ToWorkCenterMasterId
                LEFT JOIN HKP.Process FP ON FP.Id=P.ProcessId
                LEFT JOIN HKP.Process TP ON TP.Id=P.ToProcessId
                LEFT JOIN HKP.SFGInventory FSFG ON FSFG.Id=FromSFGInventoryId
                LEFT JOIN HKP.SFGInventory TSFG ON TSFG.Id=ToSFGInventoryId
                LEFT JOIN TRN.ProductionOrder PO ON PO.Id=P.ProductionOrderId
                LEFT JOIN (SELECT ProductionOrderId, Qty = MAX(Qty)
                           FROM productionOrderSchedulingParametersType1
                           GROUP BY ProductionOrderId) S ON S.ProductionOrderId=P.ProductionOrderId
                OUTER APPLY (SELECT PlannedQty = ISNULL(NULLIF(S.Qty, 0), CEILING(PO.PlannedQty))) PQ
                LEFT JOIN (SELECT PS.ProductionOrderId, PS.ProcessId, TotalProductionQty = SUM(PS.Quantity)
                           FROM TRN.ProductionSummary PS
                           WHERE PS.ProductionOrderId IN (SELECT X.ProductionOrderId FROM TRN.ProductionSummary X WHERE X.ProductionDate='" + date + @"')
                           GROUP BY PS.ProductionOrderId, PS.ProcessId) PRS ON PRS.ProductionOrderId=P.ProductionOrderId AND PRS.ProcessId=P.ToProcessId
                LEFT JOIN
                (select distinct POD.ProductionOrderId
                    ,Buyer=  REPLACE(REPLACE(
                        STUFF((select distinct ','+XB.UserName from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            left outer join trn.MasterOrderItem XMOI on Xmoi.Id=Xso.MasterOrderItemId
                            left outer join trn.MasterOrder XMO on Xmo.Id=Xmoi.MasterOrderId
                            left outer join [HKP].Buyer XB on XB.Id=XMO.BuyerId
                            where pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,Customer= REPLACE(REPLACE(
                        STUFF((select distinct ','+XP.UserName from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            left outer join trn.MasterOrderItem XMOI on Xmoi.Id=Xso.MasterOrderItemId
                            left outer join trn.MasterOrder XMO on Xmo.Id=Xmoi.MasterOrderId
                            left outer join [HKP].[Party] Xp on XP.Id=XMO.PartyId
                            where pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,BuyerOrder = REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.BuyerReferenceNo from
                            trn.MasterOrder XMOI
                            INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,OwnOrder =REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.OwnReferenceNo from
                            trn.MasterOrder XMOI
                            INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,BuyerItem=REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.BuyerReferenceNo from
                            TRN.MasterOrderItem XMOI
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=XMOI.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,OwnItem=REPLACE(REPLACE(
                        STUFF((select distinct ','+XMOI.OwnReferenceNo from
                            trn.MasterOrderItem XMOI
                            INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=XMOI.Id
                            INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id
                            where podx.ProductionOrderId=pod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    ,PONumber=REPLACE(REPLACE(
                        STUFF((select distinct ','+CPO.PONumber from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            LEFT JOIN [TRN].[CustomerPO] CPO ON CPO.Id = XSO.CustomerPOId
                            WHERE pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    , Description=REPLACE(REPLACE(
                        STUFF((select distinct ','+XSO.Description from
                            trn.SalesOrder XSO
                            JOIN trn.ProductionOrderDetail AS Xpod ON Xpod.SalesOrderId=Xso.Id
                            WHERE pod.ProductionOrderId=Xpod.ProductionOrderId for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        ,'&amp;','&'), 'amp;', '')
                    FROM TRN.SalesOrder SO
                    LEFT JOIN  TRN.ProductionOrderDetail POD ON POD.SalesOrderId=SO.Id
                ) PD ON PD.ProductionOrderId=PO.Id
                LEFT JOIN (" + GetLineWipSql(date) + @") LW ON LW.ProductionOrderId=P.ProductionOrderId AND LW.WorkCenterMasterId=ISNULL(P.WorkCenterMasterId,P.ToWorkCenterMasterId)
                WHERE P.ProductionDate='" + date + @"'  " + wc + " Order BY ISNULL(WCM.UserName,TWCM.UserName)";
            return _sqlRepository.GetDataCollection(_sql, null);
        }

        // WIP Report এর Sewing WIP, এক কোয়েরিতে। GetProductionListWithWCRowProcessWise এর prSum অংশের একই নিয়ম।
        //   রিপোর্টে Cutting, Cutting Cage, FD ইত্যাদির জন্য বারবার সার্ভারে যায়; Line WIP এর জন্য শুধু Base Process (Sewing) এর UD অংশ লাগে।
        //   LineWip = UD In - UD Kill - UD Out,  "As on" date (ঐ তারিখ সহ), তাই একই তারিখের WIP Report এর সাথে মেলে।
        //   In / Out = শুধু Grade A,  Kill = A ছাড়া অন্য Grade + TRN.Quality এর DefectiveQty
        private string GetLineWipSql(string date)
        {
            DataTable bp = _sqlRepository.GetDataTable("SELECT BaseProcessId FROM dbo.PlanningTypes WHERE PlanningType='PlanningType1'");
            string p = bp.Rows.Count > 0 ? bp.Rows[0]["BaseProcessId"].ToString() : "";
            if (p == "") throw new Exception("Base process (PlanningType1) is not set, so Line WIP cannot be calculated.");

            string orders = "ProductionOrderId IN (SELECT D.ProductionOrderId FROM TRN.ProductionSummary D WHERE D.ProductionDate='" + date + "')";
            string upTo = "CONVERT(DATE,ProductionDate)<='" + date + "'";
            return @"SELECT K.ProductionOrderId, K.WorkCenterMasterId, LineWip = SUM(K.InQty) - SUM(K.KillQty) - SUM(K.OutQty)
                    FROM (SELECT ProductionOrderId, ToWorkCenterMasterId AS WorkCenterMasterId, CASE WHEN ProductionGrade='A' THEN Quantity ELSE 0 END AS InQty, 0 AS OutQty, 0 AS KillQty
                          FROM TRN.ProductionSummary
                          WHERE ToProcessId='" + p + "' AND " + upTo + " AND " + orders + @"
                          UNION ALL
                          SELECT ProductionOrderId, WorkCenterMasterId, 0, CASE WHEN ProductionGrade='A' THEN Quantity ELSE 0 END, CASE WHEN ProductionGrade<>'A' THEN Quantity ELSE 0 END
                          FROM TRN.ProductionSummary
                          WHERE ProcessId='" + p + "' AND " + upTo + " AND " + orders + @"
                          UNION ALL
                          SELECT ProductionOrderId, WorkCenterMasterID, 0, 0, ISNULL(DefectiveQty,0)
                          FROM TRN.Quality
                          WHERE WorkCenterMasterID IN (SELECT W.Id FROM SCS.WorkCenterMaster W WHERE W.ProcessId='" + p + "') AND " + upTo + " AND " + orders + @") K
                    GROUP BY K.ProductionOrderId, K.WorkCenterMasterId";
        }

        // Download : Excel রিপোর্ট
        [HttpGet, Authorize]
        public ActionResult DailyInputPlanReport(string date)
        {
            DateTime d;
            if (!TryParseReportDate(date, out d)) return Content("Invalid Date.");

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;
            var sheet = workbook.Worksheets[0];
            sheet.Name = "Input Plan";
            BuildInputPlanSheet(sheet, _sqlRepository.GetDataTable(GetInputPlanSql(d, null)), d);
            reportUtility.PageSetup(ref sheet, 12, ExcelPageOrientation.Landscape);
            sheet.PageSetup.IsFitToPage = true;          // প্রিন্টে সব কলাম এক পাতার চওড়ায়
            sheet.PageSetup.FitToPagesWide = 1;
            sheet.PageSetup.FitToPagesTall = 0;
            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                workbook.Close();
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "DailyLineWiseInputPlan_" + d.ToString("dd-MMM-yyyy") + ".xlsx");
            }
        }

        private static void BuildInputPlanSheet(IWorksheet sheet, DataTable dt, DateTime date)
        {
            // A Line | B Style | C SO Desc | D Line WIP | E Pre/Day Issue | F WIP Today | G Today Output | H L/B | I Day Plan | J WIP Next Day | K Day Issue | L Remarks
            const int lastCol = 12, headRow = 4;
            Func<object, double> num = v => v == null || v == DBNull.Value ? 0 : Convert.ToDouble(v);

            sheet.Range[1, 3].Text = "Daily line wise Input Plan";
            sheet.Range[1, 1, 1, 2].Merge();
            sheet.Range[1, 3, 1, lastCol].Merge();
            sheet.Range[2, 1].Text = "Date";
            sheet.Range[2, 1, 2, 2].Merge();
            sheet.Range[2, 3].Text = date.ToString("dddd, MMMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture);
            sheet.Range[2, 3, 2, lastCol].Merge();

            string[] notes = { "", "", "", "", "Entry", "D+E", "Today Forecast Target from Bulletin", "F-G", "Entry", "H+I", "", "" };
            string[] heads = { "Line", "StyleNo", "SO Description", "Line WIP", "Pre/Day Issue", "WIP for Today", "Today Output",
                               "L/B after today Output", "Day Plan", "WIP For Next Day", "Day Issue Qty.", "Remarks" };
            double[] widths = { 8, 14, 26, 13, 13, 13, 14, 14, 16, 12, 22, 20 };
            for (int c = 1; c <= lastCol; c++)
            {
                if (notes[c - 1] != "") sheet.Range[3, c].Text = notes[c - 1];
                sheet.Range[headRow, c].Text = heads[c - 1];
                sheet.SetColumnWidth(c, widths[c - 1]);
            }

            int row = headRow + 1;
            if (dt == null || dt.Rows.Count == 0)
            {
                sheet.Range[row, 1].Text = "No data found for " + date.ToString("dd-MMM-yyyy");
                sheet.Range[row, 1, row, lastCol].Merge();
                row++;
            }
            else
            {
                foreach (DataRow r in dt.Rows)
                {
                    sheet.Range[row, 1].Text = r["LineNo"].ToString().Replace("Line-", "").Trim();      // Line-01 -> 01
                    sheet.Range[row, 2].Text = r["StyleNo"].ToString();
                    sheet.Range[row, 3].Text = r["SoDescription"].ToString();
                    sheet.Range[row, 4].Number = num(r["LineWip"]);
                    sheet.Range[row, 5].Number = num(r["PreDayIssue"]);
                    sheet.Range[row, 6].Formula = "=D" + row + "+E" + row;
                    sheet.Range[row, 7].Number = num(r["TodayOutput"]);
                    sheet.Range[row, 8].Formula = "=F" + row + "-G" + row;
                    sheet.Range[row, 9].Number = num(r["DayPlan"]);
                    sheet.Range[row, 10].Formula = "=H" + row + "+I" + row;
                    row++;                                   // K, L ফাঁকা থাকে, হাতে লেখার জন্য
                }
            }
            int last = row - 1;

            // ---- ফরম্যাট ----
            var all = sheet.Range[1, 1, last, lastCol];
            all.CellStyle.Font.Size = 12;
            all.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            all.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            all.WrapText = true;
            all.BorderInside(ExcelLineStyle.Thin);
            all.BorderAround(ExcelLineStyle.Thin);
            if (dt != null && dt.Rows.Count > 0)
            {
                bool whole = dt.Rows.Cast<DataRow>().All(r => num(r["LineWip"]) % 1 == 0 && num(r["PreDayIssue"]) % 1 == 0
                    && num(r["TodayOutput"]) % 1 == 0 && num(r["DayPlan"]) % 1 == 0);
                sheet.Range[headRow + 1, 4, last, 10].NumberFormat = whole ? "#,##0" : "#,##0.00";
                sheet.Range[headRow + 1, 4, last, 10].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignRight;
                sheet.Range[headRow + 1, 5, last, 5].CellStyle.Color = Color.Yellow;
                sheet.AutoFilters.FilterRange = sheet.Range[headRow, 1, last, lastCol];
            }
            foreach (int c in new[] { 5, 9 })
            {
                sheet.Range[3, c, headRow, c].CellStyle.Color = Color.Yellow;
                sheet.Range[3, c].CellStyle.Font.Bold = true;
                sheet.Range[3, c].CellStyle.Font.Size = 16;
            }
            sheet.Range[3, 7].CellStyle.Font.Size = 11;
            sheet.SetRowHeight(1, 20);
            sheet.SetRowHeight(2, 20);
            sheet.SetRowHeight(3, 48);
            sheet.SetRowHeight(headRow, 80);
            for (int r = headRow + 1; r <= last; r++) sheet.SetRowHeight(r, 45);
            sheet.Range[headRow + 1, 3].FreezePanes();
        }
        #endregion


    }
}