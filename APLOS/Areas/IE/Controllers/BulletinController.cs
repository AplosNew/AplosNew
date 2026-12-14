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
                var workbook = DailyBulletinManpowerReport(out string reportFileName, identity.Name, reportDate,identity.PlantId);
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
            const int cAch = 14, cYes = 15, cWh1 = 16, cToday = 17;
            const int cAlloc = 18;   // CHANGED (০৯-ডিসেম্বর): দ্বিতীয় Working hour কলাম (cWh2) বাদ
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
            reportUtility.SetHeaderText(ref sheet, hdr1, cAch, "Target & achievement", 9);
            sheet.Range[hdr1, cAch, hdr1, cToday].Merge();
            reportUtility.SetHeaderText(ref sheet, hdr2, cAch, "Achieve", 9);
            reportUtility.SetHeaderText(ref sheet, hdr2, cYes, "Yesterday committed tgt", 11);
            reportUtility.SetHeaderText(ref sheet, hdr2, cWh1, "Working hour", 8);
            reportUtility.SetHeaderText(ref sheet, hdr2, cToday, "Today focus target", 10);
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
                    reportUtility.SetText(ref sheet, row, cToday, DbmToD(r["TodayForecastTarget"]));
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
            sheet.Range[hdr2 + 1, cDays, dataEnd, cToday].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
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
            const int cSOp = 12, cSHp = 13, cAch = 14, cYes = 15, cToday = 17;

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
            string companyName = GetReportCompanyName(identity.PlantId);

            // _report = যে ক্লাসে SummaryEfficiencyReport বসিয়েছ (DailyBulletinManpowerReport যেখানে আছে)
            IWorkbook workbook = SummaryEfficiencyReport(out string reportFileName, companyName, dFrom, dTo);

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
        private string GetReportCompanyName(string plantId)
        {
            var dt = _sqlRepository.GetDataTable("SELECT TOP 1 UserName FROM ORG.Plant WHERE Id='" + (plantId ?? "").Replace("'", "''") + "'");
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0][0].ToString() : "";
        }

        //[HttpGet, Authorize]
        //public ActionResult GetEfficiencyManpowerReport(ReportFormat reportFormat, DateTime fromDate,DateTime toDate)
        //{
        //    try
        //    {
        //        var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
        //        var workbook = SummaryEfficiencyReport(out string reportFileName, identity.CompanyName,  fromDate,  toDate);
        //        switch (reportFormat)
        //        {
        //            case ReportFormat.Pdf:
        //                return RenderReportAsPdf(workbook, reportFileName);

        //            case ReportFormat.Excel:
        //                return RenderReportAsExcel(workbook, reportFileName);

        //            default:
        //                return RenderReportAsExcel(workbook, reportFileName);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}



        // =====================================================================================
        //  Summary Efficiency Report  (Syncfusion XlsIO)
        //  - Sheet 1  "Summary"     : fromDate..toDate এর পুরো সামারি
        //  - Sheet 2+ "dd-MMM-yyyy" : প্রতিটা তারিখের আলাদা শিট (যে তারিখে ডাটা নেই সেটা বাদ)
        //  - কলাম সিকোয়েন্স (আপডেট ১৩-ডিসেম্বর):
        //      A WorkCenterName | B Buyer | C Style | D No of Day | E Output | F SMV | G MO | H Carder
        //      I ProduceMinute | J WorkingHour | K AvailableMinute | L McBreakdown | M TargetQty
        //      N LostTime | O LostValue | P OverAllEfficiency | Q StandardEfficiency | R PO
        //  - L = McBreakdown (ইউজার হাতে দিবে, ফাঁকা থাকে)
        //  - N = LostTime  : =IF($L5=60,(($M5-$E5)*$F5)/1,(($M5-$E5)*$F5)/60-$L5)
        //                    (আগের ফর্মুলাই, শুধু নতুন কলাম অনুযায়ী: K->L, F->M, D->E, E->F)
        //  - O = LostValue : =$N5*2.7
        //  - একদম নিচে Total রো (লাইভ SUM ফর্মুলা)। Efficiency টোটাল = মোট ProduceMinute / মোট AvailableMinute
        //  এই মেম্বারগুলো রিপোর্ট ক্লাসের ভেতরে বসবে (_sqlRepository আগের মতোই)।
        // =====================================================================================

        // কলাম নম্বর
        private const int SerWorkCenter = 1, SerBuyer = 2, SerStyle = 3, SerNoOfDay = 4, SerOutput = 5, SerSMV = 6,
                          SerMO = 7, SerCarder = 8, SerProduceMinute = 9, SerWorkingHour = 10, SerAvailableMinute = 11,
                          SerMcBreakdown = 12, SerTargetQty = 13, SerLostTime = 14, SerLostValue = 15,
                          SerOverAllEff = 16, SerStandardEff = 17, SerPO = 18;
        private const int SerLastCol = SerPO;
        private const int SerHeaderRow = 4;
        private const double SerLostValueRate = 2.7;

        public IWorkbook SummaryEfficiencyReport(out string reportFileName, string companyName, DateTime fromDate, DateTime toDate)
        {
            if (toDate < fromDate) { var t = fromDate; fromDate = toDate; toDate = t; }

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "SummaryReport_" + fromDate.ToString("dd-MMM-yyyy") + "_To_" + toDate.ToString("dd-MMM-yyyy");

            // ---- Sheet 1 : Summary ----
            var summarySheet = workbook.Worksheets[0];
            summarySheet.Name = "Summary";
            BuildSummaryEfficiencySheet(summarySheet, GetSummaryEfficiencySQL(fromDate, toDate), companyName,
                "Summary Report From " + fromDate.ToString("dd-MMM-yyyy") + " To " + toDate.ToString("dd-MMM-yyyy"));

            // ---- Sheet 2+ : প্রতিটা তারিখের জন্য একটা শিট ----
            for (DateTime d = fromDate.Date; d <= toDate.Date; d = d.AddDays(1))
            {
                var dtDay = GetSummaryEfficiencySQL(d, d);
                if (dtDay == null || dtDay.Rows.Count == 0) continue;   // ডাটা না থাকলে শিট বানাবে না

                var daySheet = workbook.Worksheets.Create(d.ToString("dd-MMM-yyyy"));
                BuildSummaryEfficiencySheet(daySheet, dtDay, companyName,
                    "Summary Report From " + d.ToString("dd-MMM-yyyy") + " To " + d.ToString("dd-MMM-yyyy"));
            }

            workbook.ActiveSheetIndex = 0;
            return workbook;
        }

        private void BuildSummaryEfficiencySheet(IWorksheet sheet, DataTable dt, string companyName, string subTitle)
        {
            string lastColName = GetSerColumnName(SerLastCol);

            // ---- টাইটেল ----
            sheet.Range["A1:" + lastColName + "1"].Merge();
            sheet.Range["A1"].Text = companyName;
            sheet.Range["A1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            sheet.Range["A2:" + lastColName + "2"].Merge();
            sheet.Range["A2"].Text = subTitle;
            sheet.Range["A2"].CellStyle.Font.Bold = true;
            sheet.Range["A2"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;

            // ---- হেডার ----
            var headers = new[]
            {
                new { Col = SerWorkCenter,      Text = "WorkCenterName",     Width = 14.0 },
                new { Col = SerBuyer,           Text = "Buyer",              Width = 22.0 },
                new { Col = SerStyle,           Text = "Style",              Width = 16.0 },
                new { Col = SerNoOfDay,         Text = "No of Day",          Width = 9.0  },
                new { Col = SerOutput,          Text = "Output",             Width = 13.0 },
                new { Col = SerSMV,             Text = "SMV",                Width = 10.0 },
                new { Col = SerMO,              Text = "MO",                 Width = 10.0 },
                new { Col = SerCarder,          Text = "Carder",             Width = 10.0 },
                new { Col = SerProduceMinute,   Text = "ProduceMinute",      Width = 14.0 },
                new { Col = SerWorkingHour,     Text = "WorkingHour",        Width = 13.0 },
                new { Col = SerAvailableMinute, Text = "AvailableMinute",    Width = 15.0 },
                new { Col = SerMcBreakdown,     Text = "McBreakdown",        Width = 13.0 },
                new { Col = SerTargetQty,       Text = "TargetQty",          Width = 13.0 },
                new { Col = SerLostTime,        Text = "LostTime",           Width = 13.0 },
                new { Col = SerLostValue,       Text = "LostValue",          Width = 13.0 },
                new { Col = SerOverAllEff,      Text = "OverAllEfficiency",  Width = 16.0 },
                new { Col = SerStandardEff,     Text = "StandardEfficiency", Width = 17.0 },
                new { Col = SerPO,              Text = "PO",                 Width = 10.0 },
            };
            foreach (var h in headers)
            {
                sheet.Range[SerHeaderRow, h.Col].Text = h.Text;
                sheet.Range[SerHeaderRow, h.Col].ColumnWidth = h.Width;
            }
            var hdr = sheet.Range[SerHeaderRow, 1, SerHeaderRow, SerLastCol];
            hdr.CellStyle.Font.Bold = true;
            hdr.BorderAround(ExcelLineStyle.Thin);
            hdr.BorderInside(ExcelLineStyle.Thin);

            int row = SerHeaderRow + 1;

            if (dt == null || dt.Rows.Count == 0)
            {
                sheet.Range[row, 1, row, SerLastCol].Merge();
                sheet.Range[row, 1].Text = "No data found";
                row++;
            }
            else
            {
                int first = row;
                foreach (DataRow r in dt.Rows)
                {
                    sheet.Range[row, SerWorkCenter].Text = r["WorkCenterName"].ToString();
                    sheet.Range[row, SerBuyer].Text = r["Buyer"].ToString();
                    sheet.Range[row, SerStyle].Text = r["Style"].ToString();
                    SetSerNumber(sheet, row, SerNoOfDay, r["NoOfDay"]);          // এখন NULL -> ফাঁকা
                    SetSerNumber(sheet, row, SerOutput, r["Output"]);
                    SetSerNumber(sheet, row, SerSMV, r["SMV"]);
                    SetSerNumber(sheet, row, SerMO, r["MO"]);
                    SetSerNumber(sheet, row, SerCarder, r["Carder"]);
                    SetSerNumber(sheet, row, SerProduceMinute, r["ProduceMinute"]);
                    SetSerNumber(sheet, row, SerWorkingHour, r["WorkingHour"]);
                    SetSerNumber(sheet, row, SerAvailableMinute, r["AvailableMinute"]);
                    // L : McBreakdown -> ফাঁকা, ইউজার নিজে ভ্যালু দিবে
                    SetSerNumber(sheet, row, SerTargetQty, r["TargetQty"]);

                    // N : LostTime  =IF($L5=60,(($M5-$E5)*$F5)/1,(($M5-$E5)*$F5)/60-$L5)
                    sheet.Range[row, SerLostTime].Formula =
                        "=IF($L" + row + "=60,(($M" + row + "-$E" + row + ")*$F" + row + ")/1,(($M" + row + "-$E" + row + ")*$F" + row + ")/60-$L" + row + ")";

                    // O : LostValue =$N5*2.7
                    sheet.Range[row, SerLostValue].Formula = "=$N" + row + "*" + SerLostValueRate.ToString(System.Globalization.CultureInfo.InvariantCulture);

                    SetSerNumber(sheet, row, SerOverAllEff, r["OverAllEfficiency"]);
                    SetSerNumber(sheet, row, SerStandardEff, r["StandardEfficiency"]);
                    sheet.Range[row, SerPO].Text = r["PO"].ToString();
                    row++;
                }
                int last = row - 1;

                var body = sheet.Range[first, 1, last, SerLastCol];
                body.BorderAround(ExcelLineStyle.Hair);
                body.BorderInside(ExcelLineStyle.Hair);

                // McBreakdown কলাম আনলক রাখা হলো যাতে শিট প্রটেক্ট করলেও ইউজার লিখতে পারে
                sheet.Range[first, SerMcBreakdown, last, SerMcBreakdown].CellStyle.Locked = false;

                // ---- Total রো (লাইভ SUM, তাই McBreakdown দিলে টোটালও বদলাবে) ----
                int totalRow = row;
                sheet.Range[totalRow, 1, totalRow, SerStyle].Merge();
                sheet.Range[totalRow, 1].Text = "Total";

                int[] sumCols = { SerOutput, SerMO, SerCarder, SerProduceMinute, SerWorkingHour, SerAvailableMinute,
                                  SerMcBreakdown, SerTargetQty, SerLostTime, SerLostValue };
                foreach (int c in sumCols)
                {
                    string cn = GetSerColumnName(c);
                    sheet.Range[totalRow, c].Formula = "=SUM(" + cn + first + ":" + cn + last + ")";
                }

                // Efficiency টোটাল = মোট ProduceMinute / মোট AvailableMinute (গড় নয়)
                string effFormula = "=IFERROR($I" + totalRow + "/$K" + totalRow + ",0)";
                sheet.Range[totalRow, SerOverAllEff].Formula = effFormula;
                sheet.Range[totalRow, SerStandardEff].Formula = effFormula;

                var tot = sheet.Range[totalRow, 1, totalRow, SerLastCol];
                tot.CellStyle.Font.Bold = true;
                tot.CellStyle.ColorIndex = ExcelKnownColors.Grey_25_percent;
                tot.BorderAround(ExcelLineStyle.Thin);
                tot.BorderInside(ExcelLineStyle.Thin);
                row++;

                // ---- নম্বর ফরম্যাট (Total রো সহ) ----
                sheet.Range[first, SerNoOfDay, totalRow, SerNoOfDay].NumberFormat = "0";
                sheet.Range[first, SerOutput, totalRow, SerTargetQty].NumberFormat = "#,##0.00";
                sheet.Range[first, SerLostTime, totalRow, SerLostValue].NumberFormat = "#,##0.00";
                sheet.Range[first, SerOverAllEff, totalRow, SerStandardEff].NumberFormat = "0.00%";
                sheet.Range[first, SerNoOfDay, totalRow, SerStandardEff].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignRight;
                sheet.Range[first, SerPO, totalRow, SerPO].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;
            }

            sheet.UsedRange.CellStyle.Font.Size = 9;
            sheet.Range["A1"].CellStyle.Font.Size = 11;
            sheet.IsGridLinesVisible = true;
            sheet.IsDisplayZeros = false;   // MO/Carder না থাকলে 0 না দেখিয়ে ফাঁকা দেখাবে
            sheet.Range[SerHeaderRow + 1, 1].FreezePanes();

            var ru = new ReportUtility();
            ru.PageSetup(ref sheet, SerLastCol, ExcelPageOrientation.Landscape);
        }

        private static void SetSerNumber(IWorksheet sheet, int row, int col, object value)
        {
            if (value == null || value == DBNull.Value) return;
            double d;
            if (double.TryParse(value.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out d))
                sheet.Range[row, col].Number = d;
        }

        private static string GetSerColumnName(int col)
        {
            string name = "";
            while (col > 0) { int m = (col - 1) % 26; name = (char)('A' + m) + name; col = (col - 1) / 26; }
            return name;
        }

        // =================================================================================
        //  SQL : তোমার দেওয়া সামারি কোয়েরি, সাথে
        //   - WorkCenterName = DT.Line  (DailyBulletinManpower এর লাইন, GROUP BY তে যোগ)
        //   - NoOfDay = NULL (পরে তুমি কোয়েরি আপডেট করবে)
        //   - Buyer = PartyName (না পেলে StylePartyName)
        //   - SMV = MAX(TotalSPT)  (SUM দিলে কয়েক দিনের রেঞ্জে SMV গুণ হয়ে যেত)
        // =================================================================================
        private DataTable GetSummaryEfficiencySQL(DateTime fromDate, DateTime toDate)
        {
            var cmdText = @"DECLARE @fromDate DATE = '" + fromDate.ToString("yyyy-MM-dd") + @"', @toDate DATE = '" + toDate.ToString("yyyy-MM-dd") + @"';
SELECT
     Buyer = ISNULL(NULLIF(X.PartyName, ''), ISNULL(X.StylePartyName, ''))
    ,X.*
FROM (
    SELECT
        DT.StyleNo Style, pb.ProductionOrderId PO,
        WorkCenterName = ISNULL(CAST(DT.Line AS VARCHAR(50)), ''),
        NoOfDay = CAST(DT.NoOfDays AS DECIMAL(18,2)),   -- পরে কোয়েরি আপডেট করে বসাবে
        ISNULL(PBC.MCtotalMP,0) MO, ISNULL(PBC.TotalManpower,0) Carder,
        SUM(ISNULL(DT.Achieve,0)) [Output],
        MAX(ISNULL(PBC.TotalSPT,0)) SMV,
        SUM(ISNULL(DT.Achieve,0)*PBC.TotalSPT) ProduceMinute,
        SUM(DT.WorkingHour*60) WorkingHour,
        SUM(DT.TodayForecastTarget) TargetQty,
        SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)) AvailableMinute,
        ISNULL(SUM(DT.Achieve*PBC.TotalSPT) / NULLIF(SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)),0), 0) OverAllEfficiency,
        ISNULL(SUM(DT.Achieve*PBC.TotalSPT) / NULLIF(SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)),0), 0) StandardEfficiency
       ,PartyName = REPLACE(REPLACE(STUFF((SELECT DISTINCT ','+P.UserName FROM hkp.Party P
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
    GROUP BY DT.StyleNo,DT.NoOfDays, PO.Id, pb.ProductionOrderId, DT.Line, ISNULL(PBC.MCtotalMP,0), ISNULL(PBC.TotalManpower,0)
) X
ORDER BY X.OverAllEfficiency DESC, X.WorkCenterName;";

            return _sqlRepository.GetDataTable(cmdText);
        }

        #endregion
    }
}