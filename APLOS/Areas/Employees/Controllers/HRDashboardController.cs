#region Using

using Aplos.Controllers;
using Library.Core;
using Library.Crosscutting.Security;
using Library.Service.Employees;
using Library.Service.Helpers;
using Library.ViewModel.Accounts;
using Syncfusion.XlsIO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web.Mvc;

#endregion Using

namespace Aplos.Areas.Employees.Controllers
{
    public class HRDashboardController : BaseController
    {
        #region Constructor

        private readonly Library.HumanResource.Dashboard.HRDashboardService _HRDashboardService;

        public HRDashboardController()
        {
            _HRDashboardService = new Library.HumanResource.Dashboard.HRDashboardService();
        }

        #endregion Constructor
        public ActionResult Aplos()
        {
            return View();
        }
      
        [HttpGet, Authorize]
        public ActionResult HROverAllStatusDefault(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            return Json(_HRDashboardService.HROverAllStatusDefault(identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult HROverAllStatusDynamic(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            return Json(_HRDashboardService.HROverAllStatusDynamic(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult HRLongAbsentismDefault(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.HRLongAbsentismDefault(identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ActionResult ConsecutiveLateStatsDynamic(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ConsecutiveLateStatsDynamic(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ConsecutiveAbsentStatsDynamic(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ConsecutiveAbsentStatsDynamic(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ConsecutivePresentStatusDynamic(string CompanyId, string hrFromDate, string hrToDate, string dayCount,string presentComparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            //return Json(_HRDashboardService.ModalConsecutivePresentDateList( identity.CompanyGroupId, identity.CompanyId, identity.PlantId, hrFromDate, hrToDate, dayCount , presentComparator), JsonRequestBehavior.AllowGet);

            var jsondata = Json(_HRDashboardService.ModalConsecutivePresentDateList(identity.CompanyGroupId, CompanyId, identity.PlantId, hrFromDate, hrToDate, dayCount, presentComparator), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;

            return jsondata;
         
        }


        [HttpPost, Authorize]
        public ActionResult GetEEmpJobCardInfoWithInDateTimes(string companyId, string wrHrFromDate, string wrHrToDate, string hours, string presentComparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.GetEEmpJobCardInfoWithInDateTimes(wrHrFromDate,wrHrToDate, companyId, hours, presentComparator), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;

            return jsondata;
            //return Json(_HRDashboardService.GetEEmpJobCardInfoWithInDateTimes(wrHrDate, companyId, hours, presentComparator), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ActionResult PrintPresent(string hrFromDate, string hrToDate, string dayCount, string presentComparator)
        {
            try
            {

                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

                var fileName = "attdStatus" + DateTime.Now.ToString("yyMMdd") + identity.Name + ".xls";
                string fullPath = System.Web.Hosting.HostingEnvironment.MapPath("~/") + fileName;


                var workbook = _HRDashboardService.GetEmployeePresentStatusReport(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, hrFromDate, hrToDate, dayCount, presentComparator,identity.UserId);
                workbook.Version = ExcelVersion.Excel97to2003;
                workbook.SaveAs(fullPath);

                return Json(new { FileName = fileName, Error = false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Message = ex.Message, Error = true }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet, Authorize]
        public ActionResult OrgStructureListColList(string CompanyId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.OrgStructureListColList(identity.CompanyGroupId, CompanyId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult JoiningStatusDaily(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            return Json(_HRDashboardService.JoiningStatusDaily(identity.CompanyGroupId, identity.CompanyId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult DynamicJoiningOrSeparationStatusDaily(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DynamicJoiningOrSeparationStatusDaily(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult AbsentismStatusDaily(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            return Json(_HRDashboardService.AbsentismStatusDaily(identity.CompanyGroupId, identity.CompanyId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult DynamicAbsentismStatusDaily(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DynamicAbsentismStatusDaily(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        

        [HttpPost, Authorize]
        public ActionResult DynamicLeaveStatus(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DynamicLeaveStatus(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ActionResult ListProbationOverDue(IEnumerable<ChartColumnList> ChartColumnList, int seq, string condition, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            var jsondata = Json(_HRDashboardService.ListProbationOverDue(ChartColumnList, seq, condition, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;


            return jsondata;
        }


        [HttpPost, Authorize]
        public ActionResult ListSeparationStatus(IEnumerable<ChartColumnList> ChartColumnList, int seq, string condition, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ListSeparationStatus(ChartColumnList, seq, condition, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult DefaultAttnStatus(string hrDate, string EmplyeeTypeOrCategoryId,string PODirectIndirectStatus)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DefaultAttnStatus(identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId, PODirectIndirectStatus), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult DrillDownAttnStatus(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DrillDownAttnStatus(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyPresentStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyPresentStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public ActionResult ModalOnRoleEmployeeList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalOnRoleEmployeeList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyAbsentStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyAbsentStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public ActionResult ModalLongAbsenteismStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalLongAbsenteismStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyLateStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyLateStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyLeaveStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyLeaveStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyLeaveStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ActionResult ModalHRDailyLateInStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyLateInStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyLeaveStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult ModalHRDailyEarlyOutStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyEarlyOutStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyLeaveStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult ModalHRDailyLunchOutStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyLunchOutStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyLeaveStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyShiftNotAssignedStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyShiftNotAssignedStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyShiftNotAssignedStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyAttdnNotProcessedStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.ModalHRDailyAttdnNotProcessedStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.ModalHRDailyAttdnNotProcessedStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }
        //[HttpPost, Authorize]
        //public ActionResult ModalHRDailyLateStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        //{
        //    var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
        //    var jsondata = Json(_HRDashboardService.ModalHRDailyLateStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        //    jsondata.MaxJsonLength = int.MaxValue;
        //    return jsondata;
        //}

        [HttpPost, Authorize]
        public ActionResult ModalHRDailyOffDayStatusList(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalHRDailyOffDayStatusList(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalOthersDetail(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalOthersDetail(ChartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ConsecutiveAbsentStats(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ConsecutiveAbsentStats(hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ConsecutiveLateStats(string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ConsecutiveLateStats(hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalConsecutiveLateStats(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalConsecutiveLateStats(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ModalConsecutiveAbsentStats(IEnumerable<ChartColumnList> ChartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalConsecutiveAbsentStats(ChartColumnList, seq, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult ListOfIncrementDue(IEnumerable<ChartColumnList> ChartColumnList, int seq, string condition, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ListOfIncrementDue(ChartColumnList, seq, condition, identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult LeaveStatus(string companyGroupId, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.LeaveStatus(identity.CompanyGroupId, hrDate, EmplyeeTypeOrCategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult DateWiseAbsentList(string companyId, string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.DateWiseAbsentList(identity.CompanyGroupId, companyId, hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.DateWiseAbsentList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult GetReportingPersonCbo(string companyId, string plantId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.GetReportingPersonCbo(identity.CompanyGroupId, companyId, plantId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Authorize]
        public ActionResult DateWiseLatetListStatus(string companyId,  string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_HRDashboardService.DateWiseLatetListStatus(identity.CompanyGroupId, companyId,  hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
            //return Json(_HRDashboardService.DateWiseLatetListStatus(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult DateJoiningStatus(string companyId, string plantId, string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DateJoiningStatus(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult DateSepartaionStatus(string companyId, string plantId, string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.DateSepartaionStatus(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult ROPersonWiseAttnStatus(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWiseAttnStatus(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult ROPersonWisePresentStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWisePresentStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ROPersonWiseAbsentStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWiseAbsentStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ROPersonWiseLatetStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWiseLatetStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult ROPersonWiseLeavetStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWiseLeavetStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ROPersonWiseWeekOffHolidayStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ROPersonWiseWeekOffHolidayStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ModalROPHRDailyShiftNotAssignedStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalROPHRDailyShiftNotAssignedStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ModalROHRDailyAttdnNotProcessedStatusList(string companyId, string plantId, string hrFromDate, string hrToDate, string reportingPersonId, string EmplyeeTypeOrCategoryId, GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalROHRDailyAttdnNotProcessedStatusList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, reportingPersonId, EmplyeeTypeOrCategoryId, parameters), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult ModalEmployeeWiseAbsentDateList(string companyId, string plantId, string hrFromDate, string hrToDate, string employeeCode, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalEmployeeWiseAbsentDateList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, employeeCode, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }



        [HttpGet, Authorize]
        public ActionResult ModalEmployeeWiseLateDateList(string companyId, string plantId, string hrFromDate, string hrToDate, string employeeCode, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalEmployeeWiseLateDateList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, employeeCode, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ModalEmployeeWisePresentStatusDateWiseList(string companyId, string plantId, string hrFromDate, string hrToDate, string EmpSystemId, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalEmployeeWisePresentStatusDateWiseList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, EmpSystemId, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ModalEmployeeWisePresentDateList(string companyId, string plantId, string hrFromDate, string hrToDate, string EmpSystemId, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalEmployeeWisePresentDateList(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, EmpSystemId, dayCount, comparator), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public ActionResult ModalConsecutiveAbsentDateList(string companyId, string plantId, string empSystemID, string hrDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalConsecutiveAbsentDateList(identity.CompanyGroupId, companyId, plantId, empSystemID, hrDate), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult ModalConsecutiveLateDateList(string companyId, string plantId, string empSystemID, string hrDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.ModalConsecutiveLateDateList(identity.CompanyGroupId, companyId, plantId, empSystemID, hrDate), JsonRequestBehavior.AllowGet);
        }


        #region Excel Reports
        [HttpPost, Authorize]
        public ActionResult GetchartColumnList(IEnumerable<ChartColumnList> chartColumnList)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_HRDashboardService.GetChartColumnList(chartColumnList), JsonRequestBehavior.AllowGet);
        }


        [HttpGet, Authorize]
        public ActionResult GetDailyAbsentReportfromDashboardData(IEnumerable<ChartColumnList> chartColumnList, int seq, string hrDate, string EmplyeeTypeOrCategoryId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "AbsentList" + hrDate + ".xls";
            var workbook = _HRDashboardService.HRDailyAbsentStatusListForExcel(chartColumnList, identity.CompanyGroupId, seq, hrDate, EmplyeeTypeOrCategoryId);
            workbook.Version = ExcelVersion.Excel97to2003;
            workbook.SaveAs(fileName, HttpContext.ApplicationInstance.Response, ExcelDownloadType.Open);
            return null;
        }//DateWiseAbsentListInExcel

        [HttpGet, Authorize]
        public ActionResult DateWiseAbsentListInExcel(string companyGroupId, string companyId, string plantId, string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "AbsentList" + hrFromDate + ".xls";
            var workbook = _HRDashboardService.DateWiseAbsentListInExcel(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator);
            workbook.Version = ExcelVersion.Excel97to2003;
            workbook.SaveAs(fileName, HttpContext.ApplicationInstance.Response, ExcelDownloadType.Open);
            return null;
        }//DateWiseAbsentListInExcel

        [HttpGet, Authorize]
        public ActionResult DateWiseJoiningListInExcel(string companyGroupId, string companyId, string plantId, string hrFromDate, string hrToDate, string dayCount, string comparator)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "JoiningList" + hrFromDate + ".xls";
            var workbook = _HRDashboardService.DateWiseJoiningListInExcel(identity.CompanyGroupId, companyId, plantId, hrFromDate, hrToDate, dayCount, comparator);
            workbook.Version = ExcelVersion.Excel97to2003;
            workbook.SaveAs(fileName, HttpContext.ApplicationInstance.Response, ExcelDownloadType.Open);
            return null;
        }//DateWiseAbsentListInExcel
        #endregion

        #region Employee Grievance Dashboard
        // =====================================================================================
        //  কন্ট্রোলার: আগের Grievance মেথডগুলি মুছে এই পুরো region টা বসাও।
        //  তারপর 3_Controller_ExcelReport.cs এর region টাও একই কন্ট্রোলারে বসাও।
        //  using: System, System.IO, System.Web.Mvc, Syncfusion.XlsIO
        // =====================================================================================

        // পেজ খোলা (তোমার কন্ট্রোলারে View-এর অ্যাকশন অন্য নামে থাকলে এটা বাদ দাও)
        [HttpGet, Authorize]
        public ActionResult GrievanceDashboard()
        {
            return View();
        }

        // From Date - To Date অনুযায়ী ড্যাশবোর্ডের সব ডাটা।
        // Auto Refresh আগের version পাঠায়; ডাটা না বদলালে শুধু Changed = false ফেরত যায়।
        [HttpGet, Authorize]
        public JsonResult GetGrievanceDashboard(string fromDate, string toDate, string version = null)
        {
            try
            {
                DateTime from = ParseGrievanceDate(fromDate, "From Date");
                DateTime to = ParseGrievanceDate(toDate, "To Date");
                if (from > to) throw new Exception("From Date cannot be after To Date.");

                // version আগে নেওয়া হয়, যাতে মাঝখানে এন্ট্রি হলে পরের বার ধরা পড়ে
                string current = _HRDashboardService.GetGrievanceVersion(from, to);
                if (!string.IsNullOrEmpty(version) && version == current)
                    return Json(new { Error = false, Changed = false }, JsonRequestBehavior.AllowGet);

                var result = Json(new
                {
                    Error = false,
                    Changed = true,
                    Version = current,
                    Issues = _HRDashboardService.GetGrievanceIssues(from, to),
                    Master = _HRDashboardService.GetGrievanceMaster(from, to)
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
        [HttpGet, Authorize]
        public ActionResult GrievanceExcelReport(string fromDate, string toDate, string filters)
        {
            try
            {
                DateTime from = ParseGrievanceDate(fromDate, "From Date");
                DateTime to = ParseGrievanceDate(toDate, "To Date");

                string reportFileName;
                IWorkbook workbook = BuildGrievanceWorkbook(out reportFileName, from, to, filters,
                    _HRDashboardService.GetGrievanceIssues(from, to), _HRDashboardService.GetGrievanceMaster(from, to));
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

        private static DateTime ParseGrievanceDate(string value, string name)
        {
            string[] formats = { "dd-MMM-yyyy", "d-MMM-yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
            DateTime d;
            if (!DateTime.TryParseExact((value ?? "").Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.None, out d))
                throw new Exception(name + " is required.");
            return d.Date;
        }
        #endregion
        #region Employee Grievance Dashboard : Excel Report
        // =====================================================================================
        //  2_Controller.cs এর region এর ঠিক নিচে, একই কন্ট্রোলারে বসাও।
        //  শিট: Summary, Category Summary, Responsible Person, All Issues
        //  হিসাব স্ক্রিনের মতোই। ReportUtility অন্য রিপোর্টের মতোই ব্যবহার হয়েছে।
        //  using: System.Linq, System.Collections.Generic, System.Drawing, Syncfusion.XlsIO
        // =====================================================================================
        private const string GrievanceStandardShift = "SF2512";   // নির্ধারিত সময় এই শিফটের মাস্টার থেকে (JS-এর মতো)
        private static readonly string[] GrievanceFlags = { "Active", "Closed", "Overdue" };

        private IWorkbook BuildGrievanceWorkbook(out string reportFileName, DateTime from, DateTime to, string filters,
            List<Dictionary<string, object>> issues, List<Dictionary<string, object>> master)
        {
            reportFileName = "EmployeeGrievance_" + from.ToString("dd-MMM-yyyy") + "_to_" + to.ToString("dd-MMM-yyyy");
            string filterText;
            issues = FilterGrievance(issues, filters, out filterText);
            string period = "Date: " + from.ToString("dd-MMM-yyyy") + " to " + to.ToString("dd-MMM-yyyy") + "     Filter: " + filterText;

            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 4);
            workbook.Version = ExcelVersion.Excel2013;

            string[] names = { "Summary", "Category Summary", "Responsible Person", "All Issues" };
            int[] lastCols = { 6, 4, 7, 14 };
            for (int i = 0; i < names.Length; i++)
            {
                var sheet = workbook.Worksheets[i];
                sheet.Name = names[i];
                GrTitle(sheet, 1, lastCols[i], i == 0 ? "Employee Grievance Dashboard" : "Employee Grievance - " + names[i], 14);
                sheet.Range[2, 1].Text = period;
                if (i == 0) GrSummarySheet(sheet, issues);
                else if (i == 1) GrCategorySheet(sheet, issues, master);
                else if (i == 2) GrPersonSheet(sheet, issues);
                else GrIssueSheet(sheet, issues);
                reportUtility.PageSetup(ref sheet, lastCols[i], ExcelPageOrientation.Landscape);
            }
            workbook.Worksheets[0].Activate();
            return workbook;
        }

        // filters = {"Importance":["..."],"IssueRaiseDate":["2026-12-10"]}; তারিখ শুরুর অংশ দিয়ে মেলে (বছর / মাস / দিন)
        private static List<Dictionary<string, object>> FilterGrievance(List<Dictionary<string, object>> rows, string filters, out string filterText)
        {
            string[] allowed = { "Importance", "ResponsiblePerson", "IssueFlag", "Shift", "Issue", "Category", "EmployeeId", "IssueRaiseDate" };
            filterText = "All";
            if (string.IsNullOrWhiteSpace(filters)) return rows;

            var texts = new List<string>();
            foreach (var f in new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string, List<string>>>(filters))
            {
                if (!allowed.Contains(f.Key) || f.Value == null || f.Value.Count == 0) continue;
                string key = f.Key;
                List<string> values = f.Value;
                rows = rows.Where(r => key == "IssueRaiseDate"
                    ? values.Any(v => GrText(r, key).StartsWith(v, StringComparison.Ordinal))
                    : values.Contains(GrText(r, key) == "" ? "(Blank)" : GrText(r, key))).ToList();
                texts.Add(key == "EmployeeId" ? "Employee = " + (rows.Count > 0 ? GrText(rows[0], "EmployeeName") : "")
                                              : key + " = " + string.Join(", ", values));
            }
            if (texts.Count > 0) filterText = string.Join("; ", texts);
            return rows;
        }

        // ---------- শিট ১ : Summary ----------
        private static void GrSummarySheet(IWorksheet sheet, List<Dictionary<string, object>> rows)
        {
            GrWidths(sheet, 34, 44, 14, 14, 14, 14);
            int total = GrCount(rows);
            int row = GrHeader(sheet, 4, "Total Issues", "Active Issues", "Closed Issues", "Overdue Issues", "Closure Rate %");
            sheet.Range[row, 1].Number = total;
            for (int i = 0; i < 3; i++)
                sheet.Range[row, 2 + i].Number = GrCount(rows.Where(r => GrText(r, "IssueFlag") == GrievanceFlags[i]));
            sheet.Range[row, 5].Number = rows.Count == 0 ? 0 : rows.Count(r => GrText(r, "IssueFlag") == "Closed") / (double)rows.Count;
            sheet.Range[row, 5].NumberFormat = "0.0%";
            sheet.Range[row, 1, row, 5].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[row, 1, row, 5].CellStyle.Font.Bold = true;
            GrBorder(sheet, 4, row, 5);

            // DateWise Issue Trend
            GrTitle(sheet, row += 2, 2, "DateWise Issue Trend", 12);
            int first = row + 1;
            row = GrHeader(sheet, first, "Date", "Total Issues");
            foreach (var g in rows.GroupBy(r => GrText(r, "IssueRaiseDate").Split(' ')[0]).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                GrDate(sheet, row, 1, g.Key, "dd-MMM-yyyy");
                sheet.Range[row++, 2].Number = GrCount(g);
            }
            GrBorder(sheet, first, row - 1, 2);

            // Top 5 Issues
            GrTitle(sheet, ++row, 3, "Top 5 Issues", 12);
            first = row + 1;
            row = GrHeader(sheet, first, "Issue", "Total Issues", "%");
            var top = GrTop(rows, "Issue", 5);
            int topTotal = top.Sum(g => GrCount(g));
            foreach (var g in top)
            {
                sheet.Range[row, 1].Text = g.Key;
                sheet.Range[row, 2].Number = GrCount(g);
                sheet.Range[row, 3].Number = GrCount(g) / (double)topTotal;
                sheet.Range[row++, 3].NumberFormat = "0.0%";
            }
            GrBorder(sheet, first, row - 1, 3);

            // Top 5 Issues by Employees
            GrTitle(sheet, ++row, 6, "Top 5 Issues by Employees", 12);
            first = row + 1;
            row = GrHeader(sheet, first, "EmployeeName", "Issue", "EmployeeCode", "Active", "Closed", "Overdue");
            foreach (var e in GrTop(rows, "EmployeeId", 5))
                foreach (var g in GrTop(e, "Issue", int.MaxValue))
                {
                    sheet.Range[row, 1].Text = GrText(e.First(), "EmployeeName");
                    sheet.Range[row, 2].Text = g.Key;
                    sheet.Range[row, 3].Text = GrText(e.First(), "EmployeeCode");
                    GrFlagCells(sheet, row++, 4, g, GrievanceFlags);
                }
            GrBorder(sheet, first, row - 1, 6);

            // খোলা ইস্যু : Importance ও Responsible Person অনুযায়ী
            var open = rows.Where(r => GrText(r, "IssueFlag") != "Closed").ToList();
            string[] titles = { "Avoidable vs Unavoidable Issues (Open)", "Responsible Person wise Issue Summary (Open)" };
            string[] fields = { "Importance", "ResponsiblePerson" };
            for (int i = 0; i < 2; i++)
            {
                GrTitle(sheet, ++row, 4, titles[i], 12);
                first = row + 1;
                row = GrHeader(sheet, first, fields[i], "Total Issues", "Active", "Overdue");
                foreach (var g in GrTop(open, fields[i], int.MaxValue))
                {
                    sheet.Range[row, 1].Text = g.Key;
                    sheet.Range[row, 2].Number = GrCount(g);
                    GrFlagCells(sheet, row++, 3, g, new[] { "Active", "Overdue" });
                }
                GrBorder(sheet, first, row - 1, 4);
            }
        }

        // ---------- শিট ২ : Category অনুযায়ী নির্ধারিত ও আসল সময়ের গড় (ঘণ্টা) ----------
        private static void GrCategorySheet(IWorksheet sheet, List<Dictionary<string, object>> rows, List<Dictionary<string, object>> master)
        {
            GrWidths(sheet, 36, 50, 26, 32);
            var types = new HashSet<string>(rows.Select(r => GrText(r, "Issue")));
            var std = master.Where(m => GrText(m, "ShiftId") == GrievanceStandardShift && types.Contains(GrText(m, "IssueType"))).ToList();

            int row = GrHeader(sheet, 4, "Category", "IssueType", "Avg Standard Resolve Time", "Average Actual Resolution Hours");
            foreach (var c in rows.GroupBy(r => GrText(r, "Category")).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                int first = row;
                var inCategory = std.Where(m => GrText(m, "Category") == c.Key).ToList();
                foreach (var g in c.GroupBy(r => GrText(r, "Issue")).OrderBy(g => g.Key, StringComparer.Ordinal))
                    GrTimeRow(sheet, row++, g.Key, inCategory.Where(m => GrText(m, "IssueType") == g.Key), g, false);
                GrTimeRow(sheet, row++, "Total", inCategory, c, true);
                sheet.Range[first, 1].Text = c.Key;
                sheet.Range[first, 1, row - 1, 1].Merge();
            }
            if (rows.Count > 0)
            {
                sheet.Range[row, 1].Text = "Total";
                sheet.Range[row, 1].CellStyle.Font.Bold = true;
                GrTimeRow(sheet, row++, "", std, rows, true);
            }
            GrBorder(sheet, 4, row - 1, 4);
            sheet.Range[5, 1].FreezePanes();
        }

        private static void GrTimeRow(IWorksheet sheet, int row, string issue, IEnumerable<Dictionary<string, object>> std,
            IEnumerable<Dictionary<string, object>> act, bool bold)
        {
            sheet.Range[row, 2].Text = issue;
            double? s = GrAverage(std, "ResolveTime"), a = GrAverage(act, "ResolutionHours");
            if (s.HasValue) sheet.Range[row, 3].Number = s.Value / 60;      // ResolveTime মিনিটে
            if (a.HasValue) sheet.Range[row, 4].Number = a.Value;
            sheet.Range[row, 3, row, 4].NumberFormat = "0.00";
            if (bold) sheet.Range[row, 2, row, 4].CellStyle.Font.Bold = true;
        }

        // ---------- শিট ৩ : খোলা ইস্যু, দায়িত্বপ্রাপ্ত ব্যক্তি অনুযায়ী ----------
        private static void GrPersonSheet(IWorksheet sheet, List<Dictionary<string, object>> rows)
        {
            GrWidths(sheet, 26, 16, 28, 44, 44, 20, 12);
            string[] cols = { "ResponsiblePerson", "EmployeeCode", "EmployeeName", "Issue", "Remarks", "IssueRaiseDate", "IssueFlag" };
            GrList(sheet, cols, rows.Where(r => GrText(r, "IssueFlag") != "Closed")
                .OrderBy(r => GrText(r, "ResponsiblePerson"), StringComparer.Ordinal)
                .ThenBy(r => GrText(r, "Issue"), StringComparer.Ordinal)
                .ThenBy(r => GrText(r, "EmployeeCode"), StringComparer.Ordinal));
        }

        // ---------- শিট ৪ : সব ইস্যু ----------
        private static void GrIssueSheet(IWorksheet sheet, List<Dictionary<string, object>> rows)
        {
            GrWidths(sheet, 16, 28, 34, 44, 44, 26, 20, 20, 12, 12, 16, 16, 12, 18);
            GrList(sheet, new[] { "EmployeeCode", "EmployeeName", "Category", "Issue", "Remarks", "ResponsiblePerson", "IssueRaiseDate", "IssueResolveDate",
                                  "Status", "IssueFlag", "CriticalityLevel", "Importance", "Shift", "ResolutionHours" }, rows);
        }

        private static void GrList(IWorksheet sheet, string[] cols, IEnumerable<Dictionary<string, object>> rows)
        {
            int row = GrHeader(sheet, 4, cols);
            foreach (var r in rows)
            {
                for (int c = 0; c < cols.Length; c++)
                {
                    string value = GrText(r, cols[c]);
                    if (value == "") continue;
                    if (cols[c].EndsWith("Date")) GrDate(sheet, row, c + 1, value, "dd-MMM-yyyy hh:mm");
                    else if (cols[c] == "ResolutionHours")
                    {
                        sheet.Range[row, c + 1].Number = Convert.ToDouble(r[cols[c]]);
                        sheet.Range[row, c + 1].NumberFormat = "0.00";
                    }
                    else sheet.Range[row, c + 1].Text = value;
                }
                row++;
            }
            GrBorder(sheet, 4, row - 1, cols.Length);
            sheet.AutoFilters.FilterRange = sheet.Range[4, 1, Math.Max(row - 1, 4), cols.Length];
            sheet.Range[5, 1].FreezePanes();
        }

        // ---------- ছোট হেল্পার ----------
        private static string GrText(Dictionary<string, object> row, string key)
        {
            object v;
            return row.TryGetValue(key, out v) && v != null
                ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture).Trim() : "";
        }

        private static int GrCount(IEnumerable<Dictionary<string, object>> rows)
        {
            return rows.Count(r => GrText(r, "EmployeeCode") != "");
        }

        private static double? GrAverage(IEnumerable<Dictionary<string, object>> rows, string key)
        {
            var v = rows.Where(r => GrText(r, key) != "").Select(r => Convert.ToDouble(r[key])).ToList();
            return v.Count == 0 ? (double?)null : v.Average();
        }

        // Top N; শেষ জায়গায় সমান হলে সবাই থাকে (স্ক্রিনের মতো)
        private static List<IGrouping<string, Dictionary<string, object>>> GrTop(IEnumerable<Dictionary<string, object>> rows, string field, int n)
        {
            var list = rows.GroupBy(r => GrText(r, field)).Where(g => GrCount(g) > 0)
                .OrderByDescending(g => GrCount(g)).ThenBy(g => g.Key, StringComparer.Ordinal).ToList();
            if (list.Count <= n) return list;
            int min = GrCount(list[n - 1]);
            return list.Where(g => GrCount(g) >= min).ToList();
        }

        private static void GrFlagCells(IWorksheet sheet, int row, int col, IEnumerable<Dictionary<string, object>> rows, string[] flags)
        {
            foreach (string f in flags)
                sheet.Range[row, col++].Number = GrCount(rows.Where(r => GrText(r, "IssueFlag") == f));
        }

        private static void GrDate(IWorksheet sheet, int row, int col, string value, string format)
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

        private static void GrTitle(IWorksheet sheet, int row, int lastCol, string text, int size)
        {
            sheet.Range[row, 1].Text = text;
            sheet.Range[row, 1, row, lastCol].Merge();
            sheet.Range[row, 1].CellStyle.Font.Bold = true;
            sheet.Range[row, 1].CellStyle.Font.Size = size;
        }

        // হেডার বসিয়ে পরের রো নম্বর ফেরত দেয়
        private static int GrHeader(IWorksheet sheet, int row, params string[] heads)
        {
            for (int c = 0; c < heads.Length; c++) sheet.Range[row, c + 1].Text = heads[c];
            var range = sheet.Range[row, 1, row, heads.Length];
            range.CellStyle.Font.Bold = true;
            range.CellStyle.Color = Color.LightGray;
            range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            return row + 1;
        }

        private static void GrBorder(IWorksheet sheet, int first, int last, int lastCol)
        {
            var range = sheet.Range[first, 1, last, lastCol];
            range.BorderInside(ExcelLineStyle.Thin);
            range.BorderAround(ExcelLineStyle.Thin);
            range.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            range.WrapText = true;
        }

        private static void GrWidths(IWorksheet sheet, params double[] widths)
        {
            for (int c = 0; c < widths.Length; c++) sheet.SetColumnWidth(c + 1, widths[c]);
        }
        #endregion


    }
}