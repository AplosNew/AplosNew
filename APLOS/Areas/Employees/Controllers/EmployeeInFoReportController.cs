using Aplos.Controllers;
using Aplos.HumanResource;
using Aplos.Properties;
using ConnectionManager;
using Library.Crosscutting.Security;
using Library.Data.Sql;
using Library.Model.Enums;
using Library.Service.Employees;
using Library.Service.Helpers;
using Library.Service.HumanResources;
using Newtonsoft.Json;
using OTSBD;
using Syncfusion.XlsIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Aplos.Areas.Employees.Controllers
{
    public class EmployeeInFoReportController : BaseController
    {
        #region Constructor

        private readonly IAttendanceManagementService _AttendanceManagementService;
        private readonly IEmployeeProfileService _employeeProfileService;
        private readonly ISqlRepository _sqlRepository;
        public EmployeeInFoReportController(
              IAttendanceManagementService AttendanceManagementService, IEmployeeProfileService employeeProfileService, ISqlRepository R
            )
        {
            _AttendanceManagementService = AttendanceManagementService;
            _employeeProfileService = employeeProfileService;
            _sqlRepository = R;
        }

        #endregion Constructor

        #region -- Pages


        public ActionResult Aplos()
        {
            return View();
        }

        public ActionResult Report()
        {
            return View();
        }
        public ActionResult Filter()
        {
            return View();
        }
        public ActionResult UserFilter()
        {
            return View();
        }
        public ActionResult Trend()
        {
            return View();
        }

        public ActionResult AttendVerificationStatus()
        {
            return View();
        }

        #endregion -- Pages

        #region -----------------------------------Excel Report--------------------------------------------------


        [HttpPost, Authorize]
        public ActionResult EmployeeInFoIndexReport(ReportFormat reportFormat, string radioValue, bool IsCheck, bool LA, bool TBS)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var reportFileName = "EmployeeInformation";
            var workbook = EmployeeInFoIndexReportWorkSheet(radioValue, IsCheck, LA, TBS);
            switch (reportFormat)
            {
                case ReportFormat.Pdf:
                    return RenderReportAsPdf(workbook, reportFileName);

                case ReportFormat.Excel:
                    return RenderReportAsExcel(workbook, reportFileName);

                default:
                    return RenderReportAsExcel(workbook, reportFileName);
            }

            //workbook.Version = ExcelVersion.Excel97to2003;
            //workbook.SaveAs(reportFileName, HttpContext.ApplicationInstance.Response, ExcelDownloadType.Open);
            return null;
        }

        private IWorkbook EmployeeInFoIndexReportWorkSheet(string radioValue, bool IsCheck, bool LA, bool TBS)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var excelEngine = new ExcelEngine();
            var report = new ReportUtility();
            var workbook = report.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2016;

            var sheet1 = workbook.Worksheets[0];

            sheet1.Name = "EmployeeInformation";

            #region Variable
            clsReport objRpt = null;
            DataSet dsEmpInfo = null;
            DataView dvEmpID = null;
            DataSet dsCmp = null;
            DataSet dsFactory = null;
            DataSet dsEntityPosition = null;
            Dictionary<string, DataRow> dsShiftAndEffectiveDate, dsTodayShift, dsAlignWithCompany, dsMinimumWage, dsIndividualOT, dsBonus, dsGross; //, dsCTC
            IApplication application = null;
            ReportUtility oRU = null;
            int xlsRow = 1, xlsCol = 1;
            int _FirstVisibleRow = 0;
            bool IsBudgetCodeApplicable = false;

            #endregion Variable

            int ROW = 6;
            int endCol = 1;
            int COL = 1;
            int startRow = 0;
            #region DataSet
            objRpt = new clsReport();
            oRU = new ReportUtility();

            var plantWiseData = GetPlantWiseHRMSSetting();

            GetEmployeesData(identity.CompanyId, radioValue.ToString(), IsCheck, LA, TBS, out dsEmpInfo);
            objRpt.GetEntityPositionInfo(identity.CompanyId, out dsEntityPosition);
            objRpt.GetEmployeesTodaysShift(out dsTodayShift);
            objRpt.GetEmployeesShiftAndEffectiveDate(out dsShiftAndEffectiveDate);
            objRpt.GetEmployeesWeekOffEffectiveDateAlignWithCompany(out dsAlignWithCompany);
            objRpt.GetEmployeesMinimumWage(out dsMinimumWage);
            objRpt.GetEmployeesIndividualOTEntitlement(out dsIndividualOT);
            objRpt.GetEmployeesBonus(out dsBonus);
            objRpt.GetEmployeesGrossSalary(out dsGross);
            //objRpt.GetEmployeesCTCSalary(out dsCTC);

            dvEmpID = new DataView();
            dvEmpID.Table = dsEmpInfo.Tables[0];

            DataView dvEntity = new DataView(dsEntityPosition.Tables[0]);
            dvEntity.RowFilter = "EP='E'";
            dvEntity.Sort = "Sequence";
            DataTable dtEntity = dvEntity.ToTable(true, "UserName", "Sequence");

            DataView dvPosition = new DataView(dsEntityPosition.Tables[0]);
            dvPosition.RowFilter = "EP='P'";
            dvPosition.Sort = "Sequence";
            DataTable dtPosition = dvPosition.ToTable(true, "UserName", "Sequence");

            DataView dvBC = new DataView(dsEmpInfo.Tables[0]);
            DataTable dtBC = dvBC.ToTable(true, "IsPositionCodeApplicable");
            for (int i = 0; i < dtBC.Rows.Count; i++)
            {
                IsBudgetCodeApplicable = bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsPositionCodeApplicable"].ToString());
                if (IsBudgetCodeApplicable)
                {
                    break;
                }
            }

            objRpt.SelectedPlantWiseCompany(identity.PlantId, out dsCmp);
            //objRpt.SelectedPlant(identity.PlantId, out dsFactory);

            #endregion DataSet

            if (dvEmpID.Count > 0)
            {
                xlsRow = 5;

                _FirstVisibleRow = xlsRow;

                #region variable
                string companyId = identity.CompanyId;
                int cSystemID = 0;
                int cEmployeeId = 0;
                int cEmployeeCode = 0;
                int cBudgetCode = 0;
                int cName = 0;
                int cDOJ = 0;
                int cProbPeriod = 0;
                int cDOC = 0;
                int cDOB = 0;
                int cDOS = 0;
                int cCompany = 0;
                int cDepartment = 0;
                int cPaygroup = 0;
                int cGivenDesignation = 0;
                int cLD = 0;
                int cGivenDesignationGroup = 0;
                int cGivenSalaryRule = 0;
                int cSalaryRule = 0;
                int cWeekOff = 0;
                int cIFSCCode = 0;
                //bc
                int cEntityCode = 0;
                int cEntity = 0;
                //po
                int cPositionCode = 0;
                int cDirectManpowerCost = 0;
                int cPosition = 0;
                int cpDesignation = 0;
                int cGN = 0;
                int cNID = 0;
                int cTIN = 0;
                int cES = 0;
                int cJL = 0;
                int cPA = 0;
                int cPA2 = 0;
                int cPhone = 0;
                int cPic = 0;
                int cFP = 0;
                int cN = 0;
                int cEC = 0;
                int cEL = 0;
                int cBL = 0;
                int cBS = 0;
                int cG = 0;
                int cMW = 0;
                int cPH = 0;
                int cOT = 0;
                int cDOT = 0;
                int cPM = 0;
                int cB = 0;
                int cBN = 0;
                int cPF = 0;
                int cESIC = 0;
                int cBonus = 0;
                int colPF = 0;
                int colESIC = 0;
                int colOM = 0;
                int cEmployeeCurrentStatus = 0;
                int cBloodGroup = 0;
                int cReligion = 0;
                int cCaste = 0;
                int ColAttendanceGroup = 0;
                int ColGS = 0;
                int ColSFT = 0;
                int ColAttnBns = 0;
                int cShift = 0;
                int cRoster = 0;
                int cEDate = 0;
                int cWEDate = 0;
                int cMaxOtHour = 0;
                int cAlignWithCC = 0;
                int cIndv = 0;
                int cFather = 0;
                int cMother = 0;
                int cSpouse = 0;
                int cParAddress = 0;
                int cParAddress2 = 0;
                int cPresThana = 0;
                int cPresCity = 0;
                int cParArea = 0;
                int cPresArea = 0;
                int cPresDistrict = 0;
                int cPresState = 0;
                int cPresCountry = 0;
                int cParmThana = 0;
                int cParmArea = 0;
                int cParmCity = 0;
                int cParmDistrict = 0;
                int cParmState = 0;
                int cParmCountry = 0;
                int cDirect = 0;
                int cContractor = 0;
                int cMultipleOperation = 0;
                int cSingleOperation = 0;
                int cTenureMonth = 0;
                //int cCTC = 0;
                int cREN = 0;
                int cREC = 0;

                #endregion variable

                int endXlsCol = 0;
                xlsRow++;
                xlsCol = 1;
                #region Column Header


                oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Employee info", ExcelHAlign.HAlignCenter);
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "SystemID"); cSystemID = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeId"); cEmployeeId = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Code"); cEmployeeCode = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Name", 25); cName = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Father Name", 25); cFather = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Mother Name", 25); cMother = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Spouse Name", 25); cSpouse = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Present Address1", 40); cPA = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Present Address2", 40); cPA2 = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Area"); cPresArea = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Thana"); cPresThana = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. City"); cPresCity = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. District"); cPresDistrict = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. State/Division"); cPresState = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Country"); cPresCountry = xlsCol; xlsCol++;

                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Permanent Address1", 40); cParAddress = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Permanent Address2", 40); cParAddress2 = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Area"); cParArea = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Thana"); cParmThana = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. City"); cParmCity = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. District"); cParmDistrict = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. State/Division"); cParmState = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Country"); cParmCountry = xlsCol; xlsCol++;

                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Contractor Name", 15); cContractor = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Gender", 7); cGN = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Religion", 8); cReligion = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Caste", 8); cCaste = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Blood Group", 11); cBloodGroup = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PhoneNo"); cPhone = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Picture", 7); cPic = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Card Number"); cN = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Finger Print", 11); cFP = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "NID"); cNID = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "TIN"); cTIN = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOB"); cDOB = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOJ"); cDOJ = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Tenure(Month)", 14); cTenureMonth = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOS"); cDOS = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "P.Period", 8); cProbPeriod = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOC"); cDOC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Status"); cES = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Current Status", 19); cEmployeeCurrentStatus = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Today's Shift"); ColSFT = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Shift Effective Date"); cEDate = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Roster Shift Name"); cRoster = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Assign Shift Name", 30); cShift = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Week Off", 25); cWeekOff = xlsCol; xlsCol++;
                //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Week Off Effective Date"); cWEDate = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Align With Company", 11); cAlignWithCC = xlsCol; xlsCol++;
                // oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Individual Week Off", 9); cIndv = xlsCol; xlsCol++;
                //  oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Min. OT"); cMaxOtHour = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Job Location", 14); cJL = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Company", 25); cCompany = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Department", 30); cDepartment = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Payroll Group", 17); cPaygroup = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Attendance Group", 18); ColAttendanceGroup = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Std. Designation", 25); cGivenDesignation = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Legal/Given Designation", 25); cLD = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Std. Designation Group", 25); cGivenDesignationGroup = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Emp. Category"); cEC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Ref Emp Code"); cREC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Ref Emp Name"); cREN = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Operation Code", 15); cSingleOperation = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Multiple Operation Code", 15); cMultipleOperation = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Salary Rule", 25); cSalaryRule = xlsCol; xlsCol++;

                //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Salary Rule (GD)", 25); cGivenSalaryRule = xlsCol; xlsCol++;

                if (IsBudgetCodeApplicable)
                {
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "BudgetCode", 11); cBudgetCode = xlsCol; xlsCol++;
                    sheet1.Range[xlsRow - 1, 1, xlsRow - 1, xlsCol - 1].Merge();

                    //bc
                    oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Entity info", ExcelHAlign.HAlignCenter);
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Entity Code", 10); cEntityCode = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Entity", 20); cEntity = xlsCol; xlsCol++;
                    for (int i = 0; i < dtEntity.Rows.Count; i++)
                    {
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, dtEntity.Rows[i]["UserName"].ToString(), 25); xlsCol++;
                    }
                    sheet1.Range[xlsRow - 1, cEntityCode, xlsRow - 1, xlsCol - 1].Merge();

                    //po
                    oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Position info", ExcelHAlign.HAlignCenter);
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Position Code", 10); cPositionCode = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Position", 45); cPosition = xlsCol; xlsCol++;
                    for (int i = 0; i < dtPosition.Rows.Count; i++)
                    {
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, dtPosition.Rows[i]["UserName"].ToString(), 15); xlsCol++;
                    }
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Designation", 15); cpDesignation = xlsCol; xlsCol++;

                    sheet1.Range[xlsRow - 1, cPositionCode, xlsRow - 1, cpDesignation].Merge();
                }//IsBudgetCodeApplicable

                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Budgeted Line"); cBL = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Budgeted Shift"); cBS = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Direct Manpower Cost", 25); cDirectManpowerCost = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Direct Manpower", 25); cDirect = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Location"); cEL = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Grade"); cG = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Minimum Wage"); cMW = xlsCol; xlsCol++;

                if (plantWiseData.Rows.Count > 0)
                {
                    if (Convert.ToBoolean(plantWiseData.Rows[0]["IsSalaryStructureShowInEIReport"]) == true)
                    {
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Gross Amount"); ColGS = xlsCol; xlsCol++;
                    }
                }
                //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "CTC Amount"); cCTC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Individual OT Entitlement"); cOT = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Designation OT Entitlement"); cDOT = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Paid Hours"); cPH = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Payment Mode"); cPM = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Bank Name", 25); cBN = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Account No"); cB = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "IFSC Code", 25); cIFSCCode = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PF", 6); colPF = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PF No"); cPF = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ESIC", 6); colESIC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ESIC No"); cESIC = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Bonus", 6); cBonus = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Attendance Bonus", 25); ColAttnBns = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Title", 25); int ColTrainingTitle = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Topic", 25); int ColTrainingTopic = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Institute", 25); int ColTrainingInstitute = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ExCompany", 25); int ColExCompany = xlsCol; xlsCol++;
                oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ExDesigntion", 25); int ColExDesigntion = xlsCol; xlsCol++;
                xlsCol--;
                endXlsCol = xlsCol;
                xlsRow++;
                startRow = xlsRow;
                #endregion

                for (int i = 0; i < dsEmpInfo.Tables[0].Rows.Count; i++)
                {
                    oRU.SetText(ref sheet1, xlsRow, cSystemID, dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cEmployeeId, dsEmpInfo.Tables[0].Rows[i]["EmployeeId"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cEmployeeCode, dsEmpInfo.Tables[0].Rows[i]["EmployeeCode"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cName, dsEmpInfo.Tables[0].Rows[i]["EmployeeName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cFather, dsEmpInfo.Tables[0].Rows[i]["FatherName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cMother, dsEmpInfo.Tables[0].Rows[i]["MotherName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cSpouse, dsEmpInfo.Tables[0].Rows[i]["SpouseName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPA, dsEmpInfo.Tables[0].Rows[i]["PresentAddress1"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPA2, dsEmpInfo.Tables[0].Rows[i]["PresentAddress2"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresArea, dsEmpInfo.Tables[0].Rows[i]["PresentArea"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresThana, dsEmpInfo.Tables[0].Rows[i]["PresThana"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresCity, dsEmpInfo.Tables[0].Rows[i]["PresCity"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresDistrict, dsEmpInfo.Tables[0].Rows[i]["PresDistrict"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresState, dsEmpInfo.Tables[0].Rows[i]["PresState"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPresCountry, dsEmpInfo.Tables[0].Rows[i]["PresCountry"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParAddress, dsEmpInfo.Tables[0].Rows[i]["ParmanentAddress1"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParAddress2, dsEmpInfo.Tables[0].Rows[i]["ParmanentAddress2"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParArea, dsEmpInfo.Tables[0].Rows[i]["ParmanentArea"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParmThana, dsEmpInfo.Tables[0].Rows[i]["ParmThana"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParmCity, dsEmpInfo.Tables[0].Rows[i]["ParmCity"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParmDistrict, dsEmpInfo.Tables[0].Rows[i]["ParmDistrict"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParmState, dsEmpInfo.Tables[0].Rows[i]["ParmState"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cParmCountry, dsEmpInfo.Tables[0].Rows[i]["ParmCountry"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cGN, dsEmpInfo.Tables[0].Rows[i]["GenderID"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cContractor, dsEmpInfo.Tables[0].Rows[i]["ContractorName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cReligion, dsEmpInfo.Tables[0].Rows[i]["Religion"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cCaste, dsEmpInfo.Tables[0].Rows[i]["Caste"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cBloodGroup, dsEmpInfo.Tables[0].Rows[i]["BloodGroup"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPhone, dsEmpInfo.Tables[0].Rows[i]["CellPhnNo"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPic, dsEmpInfo.Tables[0].Rows[i]["Picture"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cN, dsEmpInfo.Tables[0].Rows[i]["CardNumber"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cFP, dsEmpInfo.Tables[0].Rows[i]["Fingerprint"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cNID, dsEmpInfo.Tables[0].Rows[i]["NationalID"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cTIN, dsEmpInfo.Tables[0].Rows[i]["TIN"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDOB, dsEmpInfo.Tables[0].Rows[i]["DOB"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDOJ, dsEmpInfo.Tables[0].Rows[i]["DOJ"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDOS, dsEmpInfo.Tables[0].Rows[i]["DOS"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cProbPeriod, dsEmpInfo.Tables[0].Rows[i]["ProbationPeriod"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDOC, dsEmpInfo.Tables[0].Rows[i]["DOC"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cWeekOff, dsEmpInfo.Tables[0].Rows[i]["WeekOff"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cIFSCCode, dsEmpInfo.Tables[0].Rows[i]["IFSCCode"].ToString());
                    if (bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsConfirmed"].ToString()) == false)
                    {
                        sheet1.Range[xlsRow, cDOC].CellStyle.Font.Color = ExcelKnownColors.Red;
                    }
                    oRU.SetText(ref sheet1, xlsRow, cES, dsEmpInfo.Tables[0].Rows[i]["EmployeeStatus"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cEmployeeCurrentStatus, dsEmpInfo.Tables[0].Rows[i]["EmployeeCurrentStatus"].ToString());

                    oRU.SetText(ref sheet1, xlsRow, cJL, dsEmpInfo.Tables[0].Rows[i]["JobLocation"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cCompany, dsEmpInfo.Tables[0].Rows[i]["Company"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDepartment, dsEmpInfo.Tables[0].Rows[i]["Department"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPaygroup, dsEmpInfo.Tables[0].Rows[i]["PayrollGroup"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColAttendanceGroup, dsEmpInfo.Tables[0].Rows[i]["AttendanceGroup"].ToString());
                    //oRU.SetText(ref sheet1, xlsRow, cGivenDesignation, dsEmpInfo.Tables[0].Rows[i]["GivenDesignation"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cGivenDesignation, dsEmpInfo.Tables[0].Rows[i]["StandardDesignation"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cLD, dsEmpInfo.Tables[0].Rows[i]["LegalDesignation"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cGivenDesignationGroup, dsEmpInfo.Tables[0].Rows[i]["StandardDesignationGroup"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cEC, dsEmpInfo.Tables[0].Rows[i]["EmployeeCategory"].ToString());

                    if (dsEmpInfo.Tables[0].Rows[i]["Operation"].ToString() == "Operation Master")
                    {
                        oRU.SetText(ref sheet1, xlsRow, cSingleOperation, dsEmpInfo.Tables[0].Rows[i]["OperationMasterCode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cMultipleOperation, dsEmpInfo.Tables[0].Rows[i]["MultipleOperationMaster"].ToString());
                    }
                    if (dsEmpInfo.Tables[0].Rows[i]["Operation"].ToString() == "Operation Variation")
                    {
                        oRU.SetText(ref sheet1, xlsRow, cSingleOperation, dsEmpInfo.Tables[0].Rows[i]["OperationVariationCode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cMultipleOperation, dsEmpInfo.Tables[0].Rows[i]["MultipleOperationVariation"].ToString());
                    }

                    oRU.SetText(ref sheet1, xlsRow, cDOT, dsEmpInfo.Tables[0].Rows[i]["DesignationOT"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPH, dsEmpInfo.Tables[0].Rows[i]["PaidHours"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPM, dsEmpInfo.Tables[0].Rows[i]["PaymentMode"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cBN, dsEmpInfo.Tables[0].Rows[i]["BankName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cB, dsEmpInfo.Tables[0].Rows[i]["BankAccNo"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cREC, dsEmpInfo.Tables[0].Rows[i]["RefEmpCode"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cREN, dsEmpInfo.Tables[0].Rows[i]["Ref1Name"].ToString());

                    oRU.SetText(ref sheet1, xlsRow, cDirectManpowerCost, dsEmpInfo.Tables[0].Rows[i]["DirectManpowerCost"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cDirect, dsEmpInfo.Tables[0].Rows[i]["Direct"].ToString());
                    if (bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsPositionCodeApplicable"].ToString()))
                    {
                        oRU.SetText(ref sheet1, xlsRow, cBudgetCode, dsEmpInfo.Tables[0].Rows[i]["BudgetCode"].ToString());
                        //entity
                        oRU.SetText(ref sheet1, xlsRow, cEntityCode, dsEmpInfo.Tables[0].Rows[i]["EntityCode"].ToString());

                        oRU.SetText(ref sheet1, xlsRow, cEntity, dsEmpInfo.Tables[0].Rows[i]["Entity"].ToString());

                        for (int c = 0; c < dtEntity.Rows.Count; c++)
                        {
                            string _colname = dtEntity.Rows[c]["UserName"].ToString();
                            oRU.SetText(ref sheet1, xlsRow, cEntity + c + 1, dsEmpInfo.Tables[0].Rows[i]["e" + _colname].ToString());
                        }

                        //position
                        oRU.SetText(ref sheet1, xlsRow, cPositionCode, dsEmpInfo.Tables[0].Rows[i]["PositionCode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPosition, dsEmpInfo.Tables[0].Rows[i]["Position"].ToString());
                        for (int c = 0; c < dtPosition.Rows.Count; c++)
                        {
                            string _colname = dtPosition.Rows[c]["UserName"].ToString();
                            oRU.SetText(ref sheet1, xlsRow, cPosition + c + 1, dsEmpInfo.Tables[0].Rows[i]["p" + _colname].ToString());
                        }
                        oRU.SetText(ref sheet1, xlsRow, cpDesignation, dsEmpInfo.Tables[0].Rows[i]["pDesignation"].ToString());
                    }//is bc applicable

                    oRU.SetText(ref sheet1, xlsRow, cBL, dsEmpInfo.Tables[0].Rows[i]["BudgetLine"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cBS, dsEmpInfo.Tables[0].Rows[i]["BudgetShift"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cEL, dsEmpInfo.Tables[0].Rows[i]["EmployeeLocation"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColAttnBns, dsEmpInfo.Tables[0].Rows[i]["AttenBnsPolicyName"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColTrainingTitle, dsEmpInfo.Tables[0].Rows[i]["TrainingTitle"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColTrainingTopic, dsEmpInfo.Tables[0].Rows[i]["TrainingTopic"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColTrainingInstitute, dsEmpInfo.Tables[0].Rows[i]["TrainingInstitute"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColExCompany, dsEmpInfo.Tables[0].Rows[i]["ExCompany"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, ColExDesigntion, dsEmpInfo.Tables[0].Rows[i]["ExDesigntion"].ToString());

                    oRU.SetText(ref sheet1, xlsRow, colPF, dsEmpInfo.Tables[0].Rows[i]["PF"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cPF, dsEmpInfo.Tables[0].Rows[i]["PFNumber"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, colESIC, dsEmpInfo.Tables[0].Rows[i]["ESIC"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cESIC, dsEmpInfo.Tables[0].Rows[i]["ESICNumber"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cSalaryRule, dsEmpInfo.Tables[0].Rows[i]["SalaryRuleName"].ToString());

                    oRU.SetText(ref sheet1, xlsRow, cG, dsEmpInfo.Tables[0].Rows[i]["Grade"].ToString());
                    oRU.SetText(ref sheet1, xlsRow, cTenureMonth, dsEmpInfo.Tables[0].Rows[i]["TenureMonth"].ToString());

                    // from Other DataSet

                    if (dsTodayShift.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsTodayShift[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];
                        oRU.SetText(ref sheet1, xlsRow, ColSFT, drTemp["ShiftDefinationDescription"].ToString());
                    }

                    if (dsShiftAndEffectiveDate.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsShiftAndEffectiveDate[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];
                        oRU.SetText(ref sheet1, xlsRow, cEDate, drTemp["EffectiveDate"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cRoster, drTemp["ShiftRosterDescription"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cShift, drTemp["ShiftName"].ToString());
                    }

                    if (dsAlignWithCompany.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsAlignWithCompany[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                        // oRU.SetText(ref sheet1, xlsRow, cWEDate, drTemp["WeekOffEffectiveDate"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cAlignWithCC, drTemp["AlignWithCC"].ToString());
                        /*oRU.SetText(ref sheet1, xlsRow, cIndv, drTemp["FstOffDay"].ToString());
                        if (drTemp["AlignWithCC"].ToString() == "Yes")
                        {
                            oRU.SetText(ref sheet1, xlsRow, cIndv, "");
                        }
                        else
                        {
                            oRU.SetText(ref sheet1, xlsRow, cIndv, drTemp["FstOffDay"].ToString());
                        }*/
                    }

                    if (dsMinimumWage.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsMinimumWage[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                        oRU.SetText(ref sheet1, xlsRow, cMW, drTemp["SalaryHeadValue"].ToString());
                    }

                    if (dsBonus.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsBonus[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                        oRU.SetText(ref sheet1, xlsRow, cBonus, drTemp["BONUS"].ToString());
                    }

                    if (plantWiseData.Rows.Count > 0)
                    {
                        if (Convert.ToBoolean(plantWiseData.Rows[0]["IsSalaryStructureShowInEIReport"]) == true)
                        {
                            if (dsGross.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                            {
                                DataRow drTemp = dsGross[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                                oRU.SetText(ref sheet1, xlsRow, ColGS, drTemp["DefineAmount"].ToString());
                            }
                        }
                    }


                    //if (dsCTC.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    //{
                    //    DataRow drTemp = dsCTC[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                    //    oRU.SetText(ref sheet1, xlsRow, cCTC, drTemp["DefineAmount"].ToString());
                    //}

                    if (dsIndividualOT.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                    {
                        DataRow drTemp = dsIndividualOT[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                        oRU.SetText(ref sheet1, xlsRow, cOT, drTemp["OverTime"].ToString());
                    }

                    xlsRow++;
                }
                sheet1.AutoFilters.FilterRange = sheet1.Range[startRow - 1, 1, xlsRow, endXlsCol];
                string CmpName = string.Empty;
                string CompanyImage = string.Empty;
                string FactoryName = string.Empty;
                if (dsCmp.Tables[0].Rows.Count > 0)
                {
                    CmpName = dsCmp.Tables[0].Rows[0]["CompanyName"].ToString();
                    CompanyImage = dsCmp.Tables[0].Rows[0]["CompanyImage"].ToString();
                }
                else
                {
                    CmpName = "";
                }
                #region ******************Report Header******************
                try
                {
                    string strPath = Path.Combine(ResourcesPathReader.GetLogoOrImagePath(), CompanyImage);  // IDCardEng.xlsx
                    Image companyLogo = Image.FromFile(strPath);
                    if (companyLogo != null)
                    {
                        double totalWidth = sheet1.GetColumnWidth(1) + sheet1.GetColumnWidth(2);
                        int totalWidthPixel = (int)(totalWidth * 7.5);
                        int totalheight = (int)((sheet1.GetRowHeight(1) + sheet1.GetRowHeight(2) + sheet1.GetRowHeight(3) + sheet1.GetRowHeight(3)) * 1.50);

                        companyLogo = ReportUtility.FixedSize(companyLogo, totalWidthPixel, totalheight);
                        IPictureShape pic = null;

                        pic = sheet1.Pictures.AddPicture(1, 1, companyLogo);


                    }


                }
                catch (Exception)
                {


                }

                xlsRow = 1;
                xlsCol = 1;
                string FactoryAddress = string.Empty;


                sheet1.Range[xlsRow, 3].Text = CmpName;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 14;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 30;
                sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                if (dsCmp.Tables[0].Rows.Count > 0)
                {
                    //FactoryName = dsFactory.Tables[0].Rows[0]["UserName"].ToString();
                    FactoryName = dsCmp.Tables[0].Rows[0]["Address1"].ToString();
                }
                else
                {
                    FactoryName = "";
                }
                sheet1.Range[xlsRow, 3].Text = FactoryName;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 8;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 20;
                sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                sheet1.Range[xlsRow, 3].Text = "Employee Information";
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 10;
                sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                string strRptDateRange = "";
                strRptDateRange = "";
                sheet1.Range[xlsRow, 3].Text = strRptDateRange;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 20;
                sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 10;
                sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                #endregion ******************Report Header******************

                #region UsedRange Alignment

                sheet1.UsedRange.WrapText = true;
                sheet1.UsedRange.IgnoreErrorOptions = ExcelIgnoreError.All;

                #endregion UsedRange Alignment

                //#region Page Setup

                //sheet1.PageSetup.TopMargin = 0.5;
                //sheet1.PageSetup.BottomMargin = 0.7;
                //sheet1.PageSetup.PrintTitleRows = "$1:$5";
                //sheet1.PageSetup.RightFooter = "&\"Times New Roman\"&06" + "Page " + "&p" + " of " + "&N";
                //sheet1.PageSetup.LeftFooter = "&\"Times New Roman\"&06" + "Printed By: " + identity.Name + "\n" + "Print Date && Time: " + DateTime.Now.ToString("dd-MMM-yyyy h:MM tt").ToString();
                //sheet1.PageSetup.LeftMargin = 0.5;
                //sheet1.PageSetup.RightMargin = 0.2;
                //sheet1.PageSetup.Orientation = ExcelPageOrientation.Landscape;
                //sheet1.PageSetup.FitToPagesTall = 0;
                //sheet1.PageSetup.FitToPagesWide = 1;
                //sheet1.PageSetup.PaperSize = ExcelPaperSize.PaperA4;

                //#endregion Page Setup

            }
            else
            {

            }

            //var startRow = 0;
            var endRow = 0;
            int RowIndex = ROW;
            startRow = ROW;
            ROW++;



            //sheet1.UsedRange.NumberFormat = "#,##0.000";
            //sheet1.UsedRange.WrapText = true;
            //sheet1.UsedRange.CellStyle.Font.Size = 8;
            //report.CompanyHeader(ref sheet1, endCol, "Employee Information", identity.CompanyId);
            report.PageSetup(ref sheet1, 5, ExcelPageOrientation.Landscape);
            return workbook;
        }

        [HttpPost, Authorize]
        public ActionResult XlsEmployeeInfo(ReportFormat reportFormat, string radioValue, bool IsCheck, bool LA, bool TBS)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                var excelEngine = new ExcelEngine();
                var report = new ReportUtility();
                var workbook = report.GetWorkbook(ref excelEngine, 1);
                workbook.Version = ExcelVersion.Excel2016;

                var sheet1 = workbook.Worksheets[0];

                sheet1.Name = "EmployeeInformation";

                #region Variable
                clsReport objRpt = null;
                DataSet dsEmpInfo = null;
                DataView dvEmpID = null;
                DataSet dsCmp = null;
                DataSet dsFactory = null;
                DataSet dsEntityPosition = null;
                Dictionary<string, DataRow> dsShiftAndEffectiveDate, dsTodayShift, dsAlignWithCompany, dsMinimumWage, dsIndividualOT, dsBonus, dsGross; //, dsCTC
                IApplication application = null;
                ReportUtility oRU = null;
                int xlsRow = 1, xlsCol = 1;
                int _FirstVisibleRow = 0;
                bool IsBudgetCodeApplicable = false;

                #endregion Variable

                int ROW = 6;
                int endCol = 1;
                int COL = 1;
                int startRow = 0;
                #region DataSet
                objRpt = new clsReport();
                oRU = new ReportUtility();

                var plantWiseData = GetPlantWiseHRMSSetting();

                GetEmployeesData(identity.CompanyId, radioValue.ToString(), IsCheck, LA, TBS, out dsEmpInfo);
                objRpt.GetEntityPositionInfo(identity.CompanyId, out dsEntityPosition);
                objRpt.GetEmployeesTodaysShift(out dsTodayShift);
                objRpt.GetEmployeesShiftAndEffectiveDate(out dsShiftAndEffectiveDate);
                objRpt.GetEmployeesWeekOffEffectiveDateAlignWithCompany(out dsAlignWithCompany);
                objRpt.GetEmployeesMinimumWage(out dsMinimumWage);
                objRpt.GetEmployeesIndividualOTEntitlement(out dsIndividualOT);
                objRpt.GetEmployeesBonus(out dsBonus);
                objRpt.GetEmployeesGrossSalary(out dsGross);
                //objRpt.GetEmployeesCTCSalary(out dsCTC);

                dvEmpID = new DataView();
                dvEmpID.Table = dsEmpInfo.Tables[0];

                DataView dvEntity = new DataView(dsEntityPosition.Tables[0]);
                dvEntity.RowFilter = "EP='E'";
                dvEntity.Sort = "Sequence";
                DataTable dtEntity = dvEntity.ToTable(true, "UserName", "Sequence");

                DataView dvPosition = new DataView(dsEntityPosition.Tables[0]);
                dvPosition.RowFilter = "EP='P'";
                dvPosition.Sort = "Sequence";
                DataTable dtPosition = dvPosition.ToTable(true, "UserName", "Sequence");

                DataView dvBC = new DataView(dsEmpInfo.Tables[0]);
                DataTable dtBC = dvBC.ToTable(true, "IsPositionCodeApplicable");
                for (int i = 0; i < dtBC.Rows.Count; i++)
                {
                    IsBudgetCodeApplicable = bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsPositionCodeApplicable"].ToString());
                    if (IsBudgetCodeApplicable)
                    {
                        break;
                    }
                }

                objRpt.SelectedPlantWiseCompany(identity.PlantId, out dsCmp);
                //objRpt.SelectedPlant(identity.PlantId, out dsFactory);

                #endregion DataSet

                if (dvEmpID.Count > 0)
                {
                    xlsRow = 5;

                    _FirstVisibleRow = xlsRow;

                    #region variable
                    string companyId = identity.CompanyId;
                    int cSystemID = 0;
                    int cEmployeeId = 0;
                    int cEmployeeCode = 0;
                    int cBudgetCode = 0;
                    int cName = 0;
                    int cDOJ = 0;
                    int cProbPeriod = 0;
                    int cDOC = 0;
                    int cDOB = 0;
                    int cDOS = 0;
                    int cCompany = 0;
                    int cDepartment = 0;
                    int cPaygroup = 0;
                    int cGivenDesignation = 0;
                    int cLD = 0;
                    int cGivenDesignationGroup = 0;
                    int cGivenSalaryRule = 0;
                    int cSalaryRule = 0;
                    int cWeekOff = 0;
                    int cIFSCCode = 0;
                    //bc
                    int cEntityCode = 0;
                    int cEntity = 0;
                    //po
                    int cPositionCode = 0;
                    int cDirectManpowerCost = 0;
                    int cPosition = 0;
                    int cpDesignation = 0;
                    int cGN = 0;
                    int cNID = 0;
                    int cTIN = 0;
                    int cES = 0;
                    int cJL = 0;
                    int cPA = 0;
                    int cPA2 = 0;
                    int cPhone = 0;
                    int cPic = 0;
                    int cFP = 0;
                    int cN = 0;
                    int cEC = 0;
                    int cEL = 0;
                    int cBL = 0;
                    int cBS = 0;
                    int cG = 0;
                    int cMW = 0;
                    int cPH = 0;
                    int cOT = 0;
                    int cDOT = 0;
                    int cPM = 0;
                    int cB = 0;
                    int cBN = 0;
                    int cPF = 0;
                    int cESIC = 0;
                    int cBonus = 0;
                    int colPF = 0;
                    int colESIC = 0;
                    int colOM = 0;
                    int cEmployeeCurrentStatus = 0;
                    int cBloodGroup = 0;
                    int cReligion = 0;
                    int cCaste = 0;
                    int ColAttendanceGroup = 0;
                    int ColGS = 0;
                    int ColSFT = 0;
                    int ColAttnBns = 0;
                    int cShift = 0;
                    int cRoster = 0;
                    int cEDate = 0;
                    int cWEDate = 0;
                    int cMaxOtHour = 0;
                    int cAlignWithCC = 0;
                    int cIndv = 0;
                    int cFather = 0;
                    int cMother = 0;
                    int cSpouse = 0;
                    int cParAddress = 0;
                    int cParAddress2 = 0;
                    int cPresThana = 0;
                    int cPresCity = 0;
                    int cParArea = 0;
                    int cPresArea = 0;
                    int cPresDistrict = 0;
                    int cPresState = 0;
                    int cPresCountry = 0;
                    int cParmThana = 0;
                    int cParmArea = 0;
                    int cParmCity = 0;
                    int cParmDistrict = 0;
                    int cParmState = 0;
                    int cParmCountry = 0;
                    int cDirect = 0;
                    int cContractor = 0;
                    int cMultipleOperation = 0;
                    int cSingleOperation = 0;
                    int cTenureMonth = 0;
                    //int cCTC = 0;
                    int cREN = 0;
                    int cREC = 0;

                    #endregion variable

                    int endXlsCol = 0;
                    xlsRow++;
                    xlsCol = 1;
                    #region Column Header


                    oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Employee info", ExcelHAlign.HAlignCenter);
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "SystemID"); cSystemID = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeId"); cEmployeeId = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Code"); cEmployeeCode = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Name", 25); cName = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Father Name", 25); cFather = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Mother Name", 25); cMother = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Spouse Name", 25); cSpouse = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Present Address1", 40); cPA = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Present Address2", 40); cPA2 = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Area"); cPresArea = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Thana"); cPresThana = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. City"); cPresCity = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. District"); cPresDistrict = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. State/Division"); cPresState = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Pres. Country"); cPresCountry = xlsCol; xlsCol++;

                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Permanent Address1", 40); cParAddress = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Permanent Address2", 40); cParAddress2 = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Area"); cParArea = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Thana"); cParmThana = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. City"); cParmCity = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. District"); cParmDistrict = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. State/Division"); cParmState = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Per. Country"); cParmCountry = xlsCol; xlsCol++;

                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Contractor Name", 15); cContractor = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Gender", 7); cGN = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Religion", 8); cReligion = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Caste", 8); cCaste = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Blood Group", 11); cBloodGroup = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PhoneNo"); cPhone = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Picture", 7); cPic = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Card Number"); cN = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Finger Print", 11); cFP = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "NID"); cNID = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "TIN"); cTIN = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOB"); cDOB = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOJ"); cDOJ = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Tenure(Month)", 14); cTenureMonth = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOS"); cDOS = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "P.Period", 8); cProbPeriod = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOC"); cDOC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Status"); cES = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Current Status", 19); cEmployeeCurrentStatus = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Today's Shift"); ColSFT = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Shift Effective Date"); cEDate = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Roster Shift Name"); cRoster = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Assign Shift Name", 30); cShift = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Week Off", 25); cWeekOff = xlsCol; xlsCol++;
                    //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Week Off Effective Date"); cWEDate = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Align With Company", 11); cAlignWithCC = xlsCol; xlsCol++;
                    // oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Individual Week Off", 9); cIndv = xlsCol; xlsCol++;
                    //  oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Min. OT"); cMaxOtHour = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Job Location", 14); cJL = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Company", 25); cCompany = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Department", 30); cDepartment = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Payroll Group", 17); cPaygroup = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Attendance Group", 18); ColAttendanceGroup = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Std. Designation", 25); cGivenDesignation = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Legal/Given Designation", 25); cLD = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Std. Designation Group", 25); cGivenDesignationGroup = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Emp. Category"); cEC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Ref Emp Code"); cREC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Ref Emp Name"); cREN = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Operation Code", 15); cSingleOperation = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Multiple Operation Code", 15); cMultipleOperation = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Salary Rule", 25); cSalaryRule = xlsCol; xlsCol++;

                    //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Salary Rule (GD)", 25); cGivenSalaryRule = xlsCol; xlsCol++;

                    if (IsBudgetCodeApplicable)
                    {
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "BudgetCode", 11); cBudgetCode = xlsCol; xlsCol++;
                        sheet1.Range[xlsRow - 1, 1, xlsRow - 1, xlsCol - 1].Merge();

                        //bc
                        oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Entity info", ExcelHAlign.HAlignCenter);
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Entity Code", 10); cEntityCode = xlsCol; xlsCol++;
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Entity", 20); cEntity = xlsCol; xlsCol++;
                        for (int i = 0; i < dtEntity.Rows.Count; i++)
                        {
                            oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, dtEntity.Rows[i]["UserName"].ToString(), 25); xlsCol++;
                        }
                        sheet1.Range[xlsRow - 1, cEntityCode, xlsRow - 1, xlsCol - 1].Merge();

                        //po
                        oRU.SetHeaderText(ref sheet1, xlsRow - 1, xlsCol, "Position info", ExcelHAlign.HAlignCenter);
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Position Code", 10); cPositionCode = xlsCol; xlsCol++;
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Position", 45); cPosition = xlsCol; xlsCol++;
                        for (int i = 0; i < dtPosition.Rows.Count; i++)
                        {
                            oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, dtPosition.Rows[i]["UserName"].ToString(), 15); xlsCol++;
                        }
                        oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Designation", 15); cpDesignation = xlsCol; xlsCol++;

                        sheet1.Range[xlsRow - 1, cPositionCode, xlsRow - 1, cpDesignation].Merge();
                    }//IsBudgetCodeApplicable

                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Budgeted Line"); cBL = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Budgeted Shift"); cBS = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Direct Manpower Cost", 25); cDirectManpowerCost = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Direct Manpower", 25); cDirect = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Employee Location"); cEL = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Grade"); cG = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Minimum Wage"); cMW = xlsCol; xlsCol++;

                    if (plantWiseData.Rows.Count > 0)
                    {
                        if (Convert.ToBoolean(plantWiseData.Rows[0]["IsSalaryStructureShowInEIReport"]) == true)
                        {
                            oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Gross Amount"); ColGS = xlsCol; xlsCol++;
                        }
                    }
                    //oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "CTC Amount"); cCTC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Individual OT Entitlement"); cOT = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Designation OT Entitlement"); cDOT = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Paid Hours"); cPH = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Payment Mode"); cPM = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Bank Name", 25); cBN = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Account No"); cB = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "IFSC Code", 25); cIFSCCode = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PF", 6); colPF = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "PF No"); cPF = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ESIC", 6); colESIC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ESIC No"); cESIC = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Bonus", 6); cBonus = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Attendance Bonus", 25); ColAttnBns = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Title", 25); int ColTrainingTitle = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Topic", 25); int ColTrainingTopic = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Training Institute", 25); int ColTrainingInstitute = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ExCompany", 25); int ColExCompany = xlsCol; xlsCol++;
                    oRU.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ExDesigntion", 25); int ColExDesigntion = xlsCol; xlsCol++;
                    xlsCol--;
                    endXlsCol = xlsCol;
                    xlsRow++;
                    startRow = xlsRow;
                    #endregion

                    for (int i = 0; i < dsEmpInfo.Tables[0].Rows.Count; i++)
                    {
                        oRU.SetText(ref sheet1, xlsRow, cSystemID, dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cEmployeeId, dsEmpInfo.Tables[0].Rows[i]["EmployeeId"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cEmployeeCode, dsEmpInfo.Tables[0].Rows[i]["EmployeeCode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cName, dsEmpInfo.Tables[0].Rows[i]["EmployeeName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cFather, dsEmpInfo.Tables[0].Rows[i]["FatherName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cMother, dsEmpInfo.Tables[0].Rows[i]["MotherName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cSpouse, dsEmpInfo.Tables[0].Rows[i]["SpouseName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPA, dsEmpInfo.Tables[0].Rows[i]["PresentAddress1"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPA2, dsEmpInfo.Tables[0].Rows[i]["PresentAddress2"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresArea, dsEmpInfo.Tables[0].Rows[i]["PresentArea"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresThana, dsEmpInfo.Tables[0].Rows[i]["PresThana"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresCity, dsEmpInfo.Tables[0].Rows[i]["PresCity"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresDistrict, dsEmpInfo.Tables[0].Rows[i]["PresDistrict"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresState, dsEmpInfo.Tables[0].Rows[i]["PresState"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPresCountry, dsEmpInfo.Tables[0].Rows[i]["PresCountry"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParAddress, dsEmpInfo.Tables[0].Rows[i]["ParmanentAddress1"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParAddress2, dsEmpInfo.Tables[0].Rows[i]["ParmanentAddress2"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParArea, dsEmpInfo.Tables[0].Rows[i]["ParmanentArea"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParmThana, dsEmpInfo.Tables[0].Rows[i]["ParmThana"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParmCity, dsEmpInfo.Tables[0].Rows[i]["ParmCity"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParmDistrict, dsEmpInfo.Tables[0].Rows[i]["ParmDistrict"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParmState, dsEmpInfo.Tables[0].Rows[i]["ParmState"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cParmCountry, dsEmpInfo.Tables[0].Rows[i]["ParmCountry"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cGN, dsEmpInfo.Tables[0].Rows[i]["GenderID"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cContractor, dsEmpInfo.Tables[0].Rows[i]["ContractorName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cReligion, dsEmpInfo.Tables[0].Rows[i]["Religion"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cCaste, dsEmpInfo.Tables[0].Rows[i]["Caste"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cBloodGroup, dsEmpInfo.Tables[0].Rows[i]["BloodGroup"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPhone, dsEmpInfo.Tables[0].Rows[i]["CellPhnNo"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPic, dsEmpInfo.Tables[0].Rows[i]["Picture"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cN, dsEmpInfo.Tables[0].Rows[i]["CardNumber"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cFP, dsEmpInfo.Tables[0].Rows[i]["Fingerprint"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cNID, dsEmpInfo.Tables[0].Rows[i]["NationalID"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cTIN, dsEmpInfo.Tables[0].Rows[i]["TIN"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDOB, dsEmpInfo.Tables[0].Rows[i]["DOB"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDOJ, dsEmpInfo.Tables[0].Rows[i]["DOJ"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDOS, dsEmpInfo.Tables[0].Rows[i]["DOS"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cProbPeriod, dsEmpInfo.Tables[0].Rows[i]["ProbationPeriod"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDOC, dsEmpInfo.Tables[0].Rows[i]["DOC"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cWeekOff, dsEmpInfo.Tables[0].Rows[i]["WeekOff"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cIFSCCode, dsEmpInfo.Tables[0].Rows[i]["IFSCCode"].ToString());
                        if (bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsConfirmed"].ToString()) == false)
                        {
                            sheet1.Range[xlsRow, cDOC].CellStyle.Font.Color = ExcelKnownColors.Red;
                        }
                        oRU.SetText(ref sheet1, xlsRow, cES, dsEmpInfo.Tables[0].Rows[i]["EmployeeStatus"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cEmployeeCurrentStatus, dsEmpInfo.Tables[0].Rows[i]["EmployeeCurrentStatus"].ToString());

                        oRU.SetText(ref sheet1, xlsRow, cJL, dsEmpInfo.Tables[0].Rows[i]["JobLocation"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cCompany, dsEmpInfo.Tables[0].Rows[i]["Company"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDepartment, dsEmpInfo.Tables[0].Rows[i]["Department"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPaygroup, dsEmpInfo.Tables[0].Rows[i]["PayrollGroup"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColAttendanceGroup, dsEmpInfo.Tables[0].Rows[i]["AttendanceGroup"].ToString());
                        //oRU.SetText(ref sheet1, xlsRow, cGivenDesignation, dsEmpInfo.Tables[0].Rows[i]["GivenDesignation"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cGivenDesignation, dsEmpInfo.Tables[0].Rows[i]["StandardDesignation"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cLD, dsEmpInfo.Tables[0].Rows[i]["LegalDesignation"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cGivenDesignationGroup, dsEmpInfo.Tables[0].Rows[i]["StandardDesignationGroup"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cEC, dsEmpInfo.Tables[0].Rows[i]["EmployeeCategory"].ToString());

                        if (dsEmpInfo.Tables[0].Rows[i]["Operation"].ToString() == "Operation Master")
                        {
                            oRU.SetText(ref sheet1, xlsRow, cSingleOperation, dsEmpInfo.Tables[0].Rows[i]["OperationMasterCode"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cMultipleOperation, dsEmpInfo.Tables[0].Rows[i]["MultipleOperationMaster"].ToString());
                        }
                        if (dsEmpInfo.Tables[0].Rows[i]["Operation"].ToString() == "Operation Variation")
                        {
                            oRU.SetText(ref sheet1, xlsRow, cSingleOperation, dsEmpInfo.Tables[0].Rows[i]["OperationVariationCode"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cMultipleOperation, dsEmpInfo.Tables[0].Rows[i]["MultipleOperationVariation"].ToString());
                        }

                        oRU.SetText(ref sheet1, xlsRow, cDOT, dsEmpInfo.Tables[0].Rows[i]["DesignationOT"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPH, dsEmpInfo.Tables[0].Rows[i]["PaidHours"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPM, dsEmpInfo.Tables[0].Rows[i]["PaymentMode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cBN, dsEmpInfo.Tables[0].Rows[i]["BankName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cB, dsEmpInfo.Tables[0].Rows[i]["BankAccNo"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cREC, dsEmpInfo.Tables[0].Rows[i]["RefEmpCode"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cREN, dsEmpInfo.Tables[0].Rows[i]["Ref1Name"].ToString());

                        oRU.SetText(ref sheet1, xlsRow, cDirectManpowerCost, dsEmpInfo.Tables[0].Rows[i]["DirectManpowerCost"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cDirect, dsEmpInfo.Tables[0].Rows[i]["Direct"].ToString());
                        if (bplib.clsWebLib.GetBoolData(dsEmpInfo.Tables[0].Rows[i]["IsPositionCodeApplicable"].ToString()))
                        {
                            oRU.SetText(ref sheet1, xlsRow, cBudgetCode, dsEmpInfo.Tables[0].Rows[i]["BudgetCode"].ToString());
                            //entity
                            oRU.SetText(ref sheet1, xlsRow, cEntityCode, dsEmpInfo.Tables[0].Rows[i]["EntityCode"].ToString());

                            oRU.SetText(ref sheet1, xlsRow, cEntity, dsEmpInfo.Tables[0].Rows[i]["Entity"].ToString());

                            for (int c = 0; c < dtEntity.Rows.Count; c++)
                            {
                                string _colname = dtEntity.Rows[c]["UserName"].ToString();
                                oRU.SetText(ref sheet1, xlsRow, cEntity + c + 1, dsEmpInfo.Tables[0].Rows[i]["e" + _colname].ToString());
                            }

                            //position
                            oRU.SetText(ref sheet1, xlsRow, cPositionCode, dsEmpInfo.Tables[0].Rows[i]["PositionCode"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cPosition, dsEmpInfo.Tables[0].Rows[i]["Position"].ToString());
                            for (int c = 0; c < dtPosition.Rows.Count; c++)
                            {
                                string _colname = dtPosition.Rows[c]["UserName"].ToString();
                                oRU.SetText(ref sheet1, xlsRow, cPosition + c + 1, dsEmpInfo.Tables[0].Rows[i]["p" + _colname].ToString());
                            }
                            oRU.SetText(ref sheet1, xlsRow, cpDesignation, dsEmpInfo.Tables[0].Rows[i]["pDesignation"].ToString());
                        }//is bc applicable

                        oRU.SetText(ref sheet1, xlsRow, cBL, dsEmpInfo.Tables[0].Rows[i]["BudgetLine"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cBS, dsEmpInfo.Tables[0].Rows[i]["BudgetShift"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cEL, dsEmpInfo.Tables[0].Rows[i]["EmployeeLocation"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColAttnBns, dsEmpInfo.Tables[0].Rows[i]["AttenBnsPolicyName"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColTrainingTitle, dsEmpInfo.Tables[0].Rows[i]["TrainingTitle"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColTrainingTopic, dsEmpInfo.Tables[0].Rows[i]["TrainingTopic"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColTrainingInstitute, dsEmpInfo.Tables[0].Rows[i]["TrainingInstitute"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColExCompany, dsEmpInfo.Tables[0].Rows[i]["ExCompany"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, ColExDesigntion, dsEmpInfo.Tables[0].Rows[i]["ExDesigntion"].ToString());

                        oRU.SetText(ref sheet1, xlsRow, colPF, dsEmpInfo.Tables[0].Rows[i]["PF"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cPF, dsEmpInfo.Tables[0].Rows[i]["PFNumber"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, colESIC, dsEmpInfo.Tables[0].Rows[i]["ESIC"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cESIC, dsEmpInfo.Tables[0].Rows[i]["ESICNumber"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cSalaryRule, dsEmpInfo.Tables[0].Rows[i]["SalaryRuleName"].ToString());

                        oRU.SetText(ref sheet1, xlsRow, cG, dsEmpInfo.Tables[0].Rows[i]["Grade"].ToString());
                        oRU.SetText(ref sheet1, xlsRow, cTenureMonth, dsEmpInfo.Tables[0].Rows[i]["TenureMonth"].ToString());

                        // from Other DataSet

                        if (dsTodayShift.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsTodayShift[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];
                            oRU.SetText(ref sheet1, xlsRow, ColSFT, drTemp["ShiftDefinationDescription"].ToString());
                        }

                        if (dsShiftAndEffectiveDate.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsShiftAndEffectiveDate[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];
                            oRU.SetText(ref sheet1, xlsRow, cEDate, drTemp["EffectiveDate"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cRoster, drTemp["ShiftRosterDescription"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cShift, drTemp["ShiftName"].ToString());
                        }

                        if (dsAlignWithCompany.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsAlignWithCompany[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                            // oRU.SetText(ref sheet1, xlsRow, cWEDate, drTemp["WeekOffEffectiveDate"].ToString());
                            oRU.SetText(ref sheet1, xlsRow, cAlignWithCC, drTemp["AlignWithCC"].ToString());
                            /*oRU.SetText(ref sheet1, xlsRow, cIndv, drTemp["FstOffDay"].ToString());
                            if (drTemp["AlignWithCC"].ToString() == "Yes")
                            {
                                oRU.SetText(ref sheet1, xlsRow, cIndv, "");
                            }
                            else
                            {
                                oRU.SetText(ref sheet1, xlsRow, cIndv, drTemp["FstOffDay"].ToString());
                            }*/
                        }

                        if (dsMinimumWage.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsMinimumWage[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                            oRU.SetText(ref sheet1, xlsRow, cMW, drTemp["SalaryHeadValue"].ToString());
                        }

                        if (dsBonus.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsBonus[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                            oRU.SetText(ref sheet1, xlsRow, cBonus, drTemp["BONUS"].ToString());
                        }

                        if (plantWiseData.Rows.Count > 0)
                        {
                            if (Convert.ToBoolean(plantWiseData.Rows[0]["IsSalaryStructureShowInEIReport"]) == true)
                            {
                                if (dsGross.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                                {
                                    DataRow drTemp = dsGross[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                                    oRU.SetText(ref sheet1, xlsRow, ColGS, drTemp["DefineAmount"].ToString());
                                }
                            }
                        }


                        //if (dsCTC.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        //{
                        //    DataRow drTemp = dsCTC[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                        //    oRU.SetText(ref sheet1, xlsRow, cCTC, drTemp["DefineAmount"].ToString());
                        //}

                        if (dsIndividualOT.ContainsKey(dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()))
                        {
                            DataRow drTemp = dsIndividualOT[dsEmpInfo.Tables[0].Rows[i]["SystemID"].ToString()];

                            oRU.SetText(ref sheet1, xlsRow, cOT, drTemp["OverTime"].ToString());
                        }

                        xlsRow++;
                    }
                    sheet1.AutoFilters.FilterRange = sheet1.Range[startRow - 1, 1, xlsRow, endXlsCol];
                    string CmpName = string.Empty;
                    string CompanyImage = string.Empty;
                    string FactoryName = string.Empty;
                    if (dsCmp.Tables[0].Rows.Count > 0)
                    {
                        CmpName = dsCmp.Tables[0].Rows[0]["CompanyName"].ToString();
                        CompanyImage = dsCmp.Tables[0].Rows[0]["CompanyImage"].ToString();
                    }
                    else
                    {
                        CmpName = "";
                    }
                    #region ******************Report Header******************
                    try
                    {
                        string strPath = Path.Combine(ResourcesPathReader.GetLogoOrImagePath(), CompanyImage);  // IDCardEng.xlsx
                        Image companyLogo = Image.FromFile(strPath);
                        if (companyLogo != null)
                        {
                            double totalWidth = sheet1.GetColumnWidth(1) + sheet1.GetColumnWidth(2);
                            int totalWidthPixel = (int)(totalWidth * 7.5);
                            int totalheight = (int)((sheet1.GetRowHeight(1) + sheet1.GetRowHeight(2) + sheet1.GetRowHeight(3) + sheet1.GetRowHeight(3)) * 1.50);

                            companyLogo = ReportUtility.FixedSize(companyLogo, totalWidthPixel, totalheight);
                            IPictureShape pic = null;

                            pic = sheet1.Pictures.AddPicture(1, 1, companyLogo);


                        }


                    }
                    catch (Exception)
                    {


                    }

                    xlsRow = 1;
                    xlsCol = 1;
                    string FactoryAddress = string.Empty;


                    sheet1.Range[xlsRow, 3].Text = CmpName;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 14;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 30;
                    sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                    xlsRow += 1;
                    if (dsCmp.Tables[0].Rows.Count > 0)
                    {
                        //FactoryName = dsFactory.Tables[0].Rows[0]["UserName"].ToString();
                        FactoryName = dsCmp.Tables[0].Rows[0]["Address1"].ToString();
                    }
                    else
                    {
                        FactoryName = "";
                    }
                    sheet1.Range[xlsRow, 3].Text = FactoryName;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 8;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 20;
                    sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                    xlsRow += 1;
                    sheet1.Range[xlsRow, 3].Text = "Employee Information";
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 10;
                    sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                    xlsRow += 1;
                    string strRptDateRange = "";
                    strRptDateRange = "";
                    sheet1.Range[xlsRow, 3].Text = strRptDateRange;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].Merge();
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Bold = true;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].RowHeight = 20;
                    sheet1.Range[xlsRow, 3].CellStyle.Font.Size = 10;
                    sheet1.Range[xlsRow, 3].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                    sheet1.Range[xlsRow, 3, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                    #endregion ******************Report Header******************

                    #region UsedRange Alignment

                    sheet1.UsedRange.WrapText = true;
                    sheet1.UsedRange.IgnoreErrorOptions = ExcelIgnoreError.All;

                    #endregion UsedRange Alignment


                }
                else
                {

                }

                //var startRow = 0;
                var endRow = 0;
                int RowIndex = ROW;
                startRow = ROW;
                ROW++;
                report.PageSetup(ref sheet1, 5, ExcelPageOrientation.Landscape);


                string fileName = "EmployeeInformation-" + identity.UserId + ".xls";

                string fullPath = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/") + fileName);
                workbook.Version = ExcelVersion.Excel2016;
                workbook.SaveAs(fullPath);
                return Json(new { FileName = fileName, Error = false }, JsonRequestBehavior.AllowGet);


            }

            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
            finally
            {
            }
        }//End Function

        public DataTable GetPlantWiseHRMSSetting()
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                var str = @"select IsSalaryStructureShowInEIReport from PlantWiseHRMSSetting 
                            where PlantID = '" + identity.PlantId + "'";
                return _sqlRepository.GetDataTable(str);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public void GetEmployeesData(string CompanyId, string radioValue, bool IsCheck, bool LA, bool TBS, out DataSet dsRef)
        {
            string strSQL;
            string wc = string.Empty;
            string c = string.Empty;
            string plant = string.Empty;
            string CS = string.Empty;
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            //ConnectionManager.clsConnectionManager con = new clsConnectionManager(120);
            //ConnectionManager.DAL.ConManager objCon;
            try
            {
                if (IsCheck == true)
                {
                    plant = "";
                }
                else
                {
                    plant = " and e.PlantId='" + identity.PlantId + @"' ";
                }
                if (radioValue == "Active")
                {
                    wc = " and e.EmployeeStatus='Active'";
                }
                else if (radioValue == "Separated")
                {
                    wc = " and e.EmployeeStatus='Separated'";
                }
                else
                {
                    wc = "";
                }

                if (TBS == false && LA == false)
                {
                    CS = "AND ISNULL(e.EmployeeCurrentStatus,'') NOT IN('TBS','LONG ABSENTEEISM')";
                }
                else if (LA == true && TBS == false)
                {
                    CS = "AND ISNULL(e.EmployeeCurrentStatus, '') NOT IN('TBS')";
                }
                else if (LA == false && TBS == true)
                {
                    CS = "AND ISNULL(e.EmployeeCurrentStatus, '') NOT IN('LONG ABSENTEEISM')";
                }

                strSQL = @"SELECT E.SystemId, E.EmployeeId, E.EmployeeCode,E.EmployeeName,E.FatherName,E.MotherName,E.SpouseName,E.PresentAddress1,E.PresentAddress2, PRPS.UserName PresThana
                            ,PRCT.UserName PresCity, PRD.UserName PresDistrict, PRST.UserName PresState, PRC.UserName PresCountry,E.ParmanentAddress1,E.ParmanentAddress2,PPS.UserName ParmThana,E.TIN
                            ,PCT.UserName ParmCity,PDS.UserName ParmDistrict,PST.UserName ParmState,PC.UserName ParmCountry,E.ParmanentArea,E.PresentArea,PRT.UserName ContractorName,E.GenderID,Reli.UserName Religion
                            ,BG.UserName BloodGroup,e.CellPhnNo,Picture = CASE WHEN E.EmpPicPath IS NULL THEN 'NO' WHEN (E.EmpPicPath IS NOT NULL) THEN 'YES' ELSE 'NO' END
                            ,E.CardNumber,Fingerprint = CASE WHEN FP.Id IS NULL THEN 'NO' WHEN (FP.Id IS NOT NULL) THEN 'YES' ELSE 'NO' END,E.NationalID,FORMAT(E.DOB,'dd-MMM-yyyy') DOB
                            ,FORMAT(E.DOJ,'dd-MMM-yyyy') DOJ,FORMAT(E.DOS,'dd-MMM-yyyy') DOS,ProbationPeriod = CASE WHEN e.DOCIsDay = 1 THEN e.DOCDay ELSE e.DOCMonth * 30 END
                            ,FORMAT(E.DOC,'dd-MMM-yyyy') DOC,e.IsConfirmed,E.EmployeeStatus,E.EmployeeCurrentStatus
                            ,PD.PaidHours, EB.BankAccNo, B.UserName BankName, E.PaymentMode,J.JobLocation,C.UserName Company,egdsg.UserName StandardDesignation
                            ,ld.UserName LegalDesignation,DG.UserName StandardDesignationGroup,EC.UserName EmployeeCategory,mpb.Code BudgetCode,DesignationOT = CASE WHEN DC.IsOTEntitled = 0 THEN 'NO' WHEN DC.IsOTEntitled = 1 THEN 'YES' END
                            ,ELC.UserName EmployeeLocation, BL.UserName BudgetLine, SD.ShiftDefinationDescription BudgetShift,GD.Grade,ISNULL(PG.UserName, 'No Group') PayrollGroup,ag.UserName AttendanceGroup
                            ,en.Code EntityCode, en.UserName Entity, div.UserName eDivision, sdiv.UserName eSubdivision,u.UserName eUnit, p.UserName ePlant,ps.Code PositionCode, ps.UserName Position, pdept.UserName Department, pdept.UserName pDepartment, pdiv.UserName pDivision, psdiv.UserName pSubdivision, pss.UserName pSubsection, 
                            xps.UserName pSection, dsg.UserName pDesignation,DirectManpowerCost = CASE WHEN ps.DirectManpowerCost = 1 THEN 'YES' ELSE 'NO' END,Direct = CASE WHEN ps.IsDirect = 1 THEN 'YES' ELSE 'NO' END
                            ,srm.SalaryRuleName, abpm.AttenBnsPolicyName,PLC.Operation,OV.Code OperationVariationCode,OM.Code OperationMasterCode 
                                ,MultipleOperationVariation=STUFF((select ', '+P.Code 
                                     FROM EmployeeOperationVariation BTP 
									   join MSt.OperationVariation P ON P.Id=BTP.OperationVariationId
                                        WHERE E.SystemId=BTP.EmpSystemId order by BTP.Sequence for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')

								,MultipleOperationMaster=STUFF((select ', '+P.Code 
                                    FROM EmployeeOperation BTP 
									   join MSt.OperationMaster P ON P.Id=BTP.OperationMasterId
                                        WHERE E.SystemId=BTP.EmpSystemId order by BTP.Sequence for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
                        , PF.DocNumber PFNumber, ESIC.DocNumber ESICNumber, PF = CASE WHEN PFE.EmpSystemID IS NULL THEN '' WHEN PFE.IsEligible = 1 THEN 'YES' ELSE 'NO' END
                        , ESIC = CASE WHEN ESICE.EmpSystemID IS NULL THEN 'NO' WHEN ESICE.IsEligible = 1 THEN 'YES' ELSE 'NO' END,  IsPositionCodeApplicable=1
                        ,TenureMonth=DATEDIFF(month, FORMAT(DOJ,'dd-MMM-yyyy'), FORMAT(GETDATE(),'dd-MMM-yyyy')),Ref.RefEmpCode,REF.Ref1Name,REF.Ref1CellPhnNo,
					   case When
					   (select top 1 WOH.STANDARDNAME from EmployeeWeeklyOff wo
							left join WeekOffHeader WOH on WOH.Id = WO.WOHeaderId
								where wo.EmpSystemID = e.SystemId
								order by effectivedate desc) is null then  (select Top 1 DefaultWeekOff from dbo.PlantWiseHRMSSetting)
								else (select top 1 WOH.STANDARDNAME from EmployeeWeeklyOff wo
							left join WeekOffHeader WOH on WOH.Id = WO.WOHeaderId
								where wo.EmpSystemID = e.SystemId
								order by effectivedate desc)
					   end WeekOff,  EB.IFSCCode,EADD.UserName Caste

,TrainingTitle=STUFF((Select distinct ','+ TrainingTitle from dbo.EmpTrainingInformation Where EmpSystemId=E.SystemId
					   for XML path(''),Type).value('.','varchar(max)'),1,1,'')
					   ,TrainingTopic=STUFF((Select distinct','+TopicCovered from dbo.EmpTrainingInformation Where EmpSystemId=E.SystemId
					   for xml path(''),Type).value('.','varchar(max)'),1,1,'')
					   ,TrainingInstitute=STUFF((Select distinct ','+InstituteName from dbo.EmpTrainingInformation Where EmpSystemId=E.SystemId
					   for xml path(''),Type).value('.','varchar(max)'),1,1,'')

					  ,ExCompany=STUFF((Select distinct ','+ Employer from EmpExperienceInformation Where EmpSystemID=E.SystemId
					  for xml path(''),Type).value('.','varchar(max)'),1,1,'')

					   ,ExDesigntion=STUFF((Select distinct ','+ Designation from EmpExperienceInformation Where EmpSystemID=E.SystemId
					  for xml path(''),Type).value('.','varchar(max)'),1,1,'')

                            FROM EmployeeInformation e
							LEFT JOIN MST.ManpowerBudget mpb ON mpb.Id = e.BudgetCode
                            LEFT JOIN ORG.Company C ON C.Id = E.CompanyId
							LEFT JOIN HKP.Party PRT ON PRT.Id = E.VendorId
							LEFT JOIN SCS.PlantConfig PLC ON PLC.PlantId=E.PlantId AND PLC.CompanyId=E.CompanyId
                            LEFT JOIN [SCS].[Religion] Reli ON Reli.Id = e.ReligionId
							LEFT JOIN MST.OperationVariation OV ON OV.Id = e.OperationVariationId
							LEFT JOIN [MST].[OperationMaster] OM ON OM.Id = E.OperationMasterId
                            LEFT JOIN HKP.BloodGroup BG ON BG.Id = E.BloodGroupID
                            
                            LEFT JOIN EmployeeBankInfo EB ON EB.EmpSystemID = E.SystemId
							AND EB.RowID=(Select top(1) RowID from EmployeeBankInfo Where EmpSystemID=EB.EmpSystemID AND  IsApproved=1 Order BY DateAdded DESC)
                            LEFT JOIN HKP.Bank B ON B.Id = EB.BankSystemID
                            LEFT JOIN SCS.Country PC ON PC.Id = E.ParmCountryID
                            LEFT JOIN SCS.[State] PST ON PST.Id = E.ParmStateId
                            LEFT JOIN SCS.District PDS ON PDS.Id = E.ParmDistrictID
                            LEFT JOIN SCS.City PCT ON PCT.Id = E.ParmCityID
                            LEFT JOIN SCS.PoliceStation PPS ON PPS.Id = E.ParmThanaID
                            LEFT JOIN SCS.Country PRC ON PRC.Id = E.PresCountryID
                            LEFT JOIN SCS.[State] PRST ON PRST.Id = E.PresStateId
                            LEFT JOIN SCS.District PRD ON PRD.Id = E.PresDistrictID
                            LEFT JOIN SCS.City PRCT ON PRCT.Id = E.PresCityID
                            LEFT JOIN SCS.PoliceStation PRPS ON PRPS.Id = E.PresThanaID
                            LEFT JOIN JobLocation J ON J.systemid = E.JobLocationID
							LEFT JOIN hkp.Designation egdsg ON egdsg.id = e.GivenDesignationId
                            LEFT JOIN HKP.LegalDesignation ld ON ld.Id = e.LegalDesignationId
							LEFT JOIN MST.DesignationMasterLegalDesignation DMLD ON DMLD.LegalDesignationId=E.LegalDesignationId
							LEFT JOIN mst.DesignationMaster DGM ON DGM.Id = DMLD.DesignationMasterId
							LEFT JOIN [HKP].[EmployeeCategory] EC ON EC.Id=DGM.EmployeeCategoryId
							LEFT JOIN HKP.DesignationGroup DG ON DG.Id = DGM.DesignationGroupId
							LEFT JOIN SCS.DesignationMasterConfiguration DC ON DGM.Id = DC.DesignationMasterId AND DC.PlantId=E.PlantId
							LEFT JOIN SalaryRuleMaster srm ON srm.SystemId = dc.SalaryRuleMasterId
	                        LEFT JOIN [dbo].[AttdnBonusPmtPolicyMaster] abpm ON abpm.ID = dc.AttdnBonusPmtPolicyMasterId
                            LEFT JOIN [dbo].[EmployeeFPInformation] FP ON FP.EmpSystemId=e.SystemId
                                AND FP.Id=(SELECT TOP 1 ID FROM [dbo].[EmployeeFPInformation] EII WHERE EII.EmpSystemId=e.SystemId)
							LEFT JOIN [MST].[PaidHoursEmployeeAssign] PD ON PD.EmployeeId = e.SystemId
							LEFT JOIN HKP.EmployeeLocation ELC ON ELC.Id = mpb.EmployeeLocationId
							LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID = mpb.ShiftDefinationId
                            LEFT JOIN [ORG].[Line] BL ON BL.Id = mpb.LineId
							LEFT JOIN ORG.Entity en ON en.Id = mpb.EntityId
							LEFT JOIN ORG.Plant p ON p.id = en.PlantId
							LEFT JOIN ORG.Division div ON div.id = en.DivisionId
                            LEFT JOIN ORG.SubDivision sdiv ON sdiv.id = en.SubDivisionId
							LEFT JOIN ORG.Unit u ON u.id = en.UnitId

							LEFT JOIN ORG.Position ps ON ps.Id = mpb.PositionId
                            LEFT JOIN ORG.Division pdiv ON pdiv.id = ps.DivisionId
                            LEFT JOIN ORG.SubDivision psdiv ON psdiv.id = ps.SubDivisionId
							LEFT JOIN ORG.Department pdept ON pdept.id = ps.DepartmentId                            
                            LEFT JOIN ORG.Section xps ON xps.id = ps.SectionId
                            LEFT JOIN ORG.SubSection pss ON pss.id = ps.SubSectionId
                            LEFT JOIN HKP.Designation dsg ON dsg.id = ps.DesignationId

							 LEFT JOIN [dbo].[EmployeeAttendanceGroup] eag ON eag.EmployeeId = e.SystemId
							 AND eag.Id=(SELECT TOP 1 ID FROM [dbo].[EmployeeAttendanceGroup] EAGM WHERE EAGM.EmployeeId=e.SystemId)
                            LEFT JOIN [dbo].[AttendanceGroup] ag ON ag.Id = eag.AttendanceGroupId
                            LEFT JOIN [HKP].[EmployeeAddInfoDetail] EADD ON EADD.Id = e.CasteId
							  LEFT JOIN MST.PayrollGroupMaster PGM ON PGM.EmployeeId = E.SystemId
							  AND PGM.Id=(SELECT TOP 1 ID FROM MST.PayrollGroupMaster EPGM WHERE EPGM.EmployeeId=e.SystemId)
                              LEFT JOIN HKP.PayrollGroup PG ON PG.ID = PGM.PayrollGroupId
                            LEFT JOIN (
	                            SELECT LSGD.PlantId, LSGD.LegalDesignationId, LS.UserName Grade
	                            FROM [MST].[LegalSalaryGradeDesignation] LSGD
	                            JOIN [SCS].[LegalSalaryGrade] LS ON LS.Id = LSGD.LegalSalaryGradeId and ls.PlantId=lsgd.PlantId
	                            ) GD ON GD.PlantId = E.PlantId AND GD.LegalDesignationId = E.LegalDesignationId
                        LEFT JOIN (
	                            SELECT ed.EmpSystemID, ed.DocNumber
	                            FROM EmployeeDocument ed WHERE ed.ComplianceDocumentId = (
			                            SELECT TOP (1) Id FROM hkp.ComplianceDocument WHERE ProfileType = 'PF'
			                            )
	                            ) PF ON PF.EmpSystemID = E.SystemId
                            LEFT JOIN (
	                            SELECT ed.EmpSystemID, ed.DocNumber
	                            FROM EmployeeDocument ed WHERE ComplianceDocumentId = (
			                            SELECT Id FROM hkp.ComplianceDocument WHERE ProfileType = 'ESIC'
			                            )
	                            ) ESIC ON ESIC.EmpSystemID = E.SystemId

								LEFT JOIN (
	                            SELECT IsEligible, SalaryStructureId, EmpSystemId, m.EffectiveDate
	                            FROM [dbo].[EmployeeEligibleForSalaryHeadEnum] n
	                            LEFT JOIN (
		                            SELECT SystemID, EffectiveDate, EmpInfoSystemID
		                            FROM SalaryInfoDefineMaster
		                            UNION
		                            SELECT SystemID, EffectiveDate, EmpInfoSystemID
		                            FROM SalaryInfoBackMaster
		                            ) mm ON mm.SystemID = n.SalaryStructureId
	                            INNER JOIN (
		                            SELECT MAX(EffectiveDate) EffectiveDate, EmpInfoSystemID
		                            FROM (
			                            SELECT EffectiveDate, EmpInfoSystemID
			                            FROM SalaryInfoDefineMaster
			                            WHERE IsApproved = 1 AND EffectiveDate <= GETDATE()
			                            UNION
			                            SELECT EffectiveDate, EmpInfoSystemID
			                            FROM SalaryInfoBackMaster
			                            WHERE IsApproved = 1 AND EffectiveDate <= GETDATE()
			                            ) x
		                            GROUP BY EmpInfoSystemID
		                            ) m ON mm.EffectiveDate = m.EffectiveDate AND m.EmpInfoSystemID = mm.EmpInfoSystemID
	                            WHERE SalaryHeadEnum = 'PF' AND IsEligible = 1
	                            ) PFE ON PFE.EmpSystemID = E.SystemId
                            LEFT JOIN (
	                            SELECT IsEligible, SalaryStructureId, EmpSystemId, m.EffectiveDate
	                            FROM [dbo].[EmployeeEligibleForSalaryHeadEnum] n
	                            LEFT JOIN (
		                            SELECT SystemID, EffectiveDate, EmpInfoSystemID
		                            FROM SalaryInfoDefineMaster
		                            UNION
		                            SELECT SystemID, EffectiveDate, EmpInfoSystemID
		                            FROM SalaryInfoBackMaster
		                            ) mm ON mm.SystemID = n.SalaryStructureId
	                            INNER JOIN (
		                            SELECT MAX(EffectiveDate) EffectiveDate, EmpInfoSystemID
		                            FROM (
			                            SELECT EffectiveDate, EmpInfoSystemID
			                            FROM SalaryInfoDefineMaster
			                            WHERE IsApproved = 1 AND EffectiveDate <= GETDATE()
			                            UNION
			                            SELECT EffectiveDate, EmpInfoSystemID
			                            FROM SalaryInfoBackMaster
			                            WHERE IsApproved = 1 AND EffectiveDate <= GETDATE()
			                            ) x
		                            GROUP BY EmpInfoSystemID
		                            ) m ON mm.EffectiveDate = m.EffectiveDate AND m.EmpInfoSystemID = mm.EmpInfoSystemID
	                            WHERE SalaryHeadEnum = 'ESIC' AND IsEligible = 1
	                            ) ESICE ON ESICE.EmpSystemID = E.SystemId
                            LEFT JOIN PlantWiseHRMSSetting hs ON hs.PlantID = e.PlantId
LEFT JOIN (SELECT R.EmpSystemID,B.EmployeeCode RefEmpCode,R.Ref1Name,R.Ref1CellPhnNo FROM [dbo].[EmpReferenceInformation] R LEFT JOIN dbo.EmployeeInformation B ON B.SystemId=R.RefEmpSystemID) REF ON REF.EmpSystemID=E.SystemId
                            WHERE E.EmpType <> 'Guest'  " + wc + @" " + CS + @" " + plant + @"
                            ORDER BY ISNULL(e.EmployeeCodePreFix,''), e.EmployeeCodeNumeric";

                //objCon = new ConnectionManager.DAL.ConManager("1");
                //objCon.OpenDataSetThroughAdapter(strSQL, out dsRef, false, "1");

                ConnectionManager.clsConnectionManager con = new clsConnectionManager(3600);
                con.getDataSet(strSQL, out dsRef);

            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                //con = null;
            }
        }//End Function
        #endregion--------------------------------------------Xls Report End----------------------------------------------------
        private void SetCellText(IWorksheet sheet, int xlsRow, int xlsCol, string Text)
        {
            //if (string.IsNullOrEmpty(Text) == false)
            //{
            sheet.Range[xlsRow, xlsCol].Text = Text;
            sheet.Range[xlsRow, xlsCol].HorizontalAlignment = ExcelHAlign.HAlignLeft;
            sheet.Range[xlsRow, xlsCol].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[xlsRow, xlsCol].BorderAround(ExcelLineStyle.Hair);
            //}
        }
        private void SetCellText(IWorksheet sheet, int xlsRow, int xlsCol, double Number)
        {
            //if (string.IsNullOrEmpty(Text) == false)
            //{
            sheet.Range[xlsRow, xlsCol].Number = Number;
            sheet.Range[xlsRow, xlsCol].HorizontalAlignment = ExcelHAlign.HAlignLeft;
            sheet.Range[xlsRow, xlsCol].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[xlsRow, xlsCol].BorderAround(ExcelLineStyle.Hair);
            //}
        }

        private void SetHeadText(IWorksheet sheet, int xlsRow, int xlsCol, string text)
        {
            sheet.Range[xlsRow, xlsCol].Text = text;
            sheet.Range[xlsRow, xlsCol].CellStyle.Font.Bold = true;
            sheet.Range[xlsRow, xlsCol].BorderAround(ExcelLineStyle.Hair);
            sheet.Range[xlsRow, xlsCol].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[xlsRow, xlsCol].HorizontalAlignment = ExcelHAlign.HAlignRight;
        }
        private void SetHeadText(string text, IWorksheet sheet, int xlsRow, ref int xlsCol, out int ColIndex, double width)
        {
            ColIndex = 0;
            sheet.Range[xlsRow, xlsCol].Text = text;
            sheet.Range[xlsRow, xlsCol].ColumnWidth = width;
            sheet.Range[xlsRow, xlsCol].CellStyle.Font.Bold = true;
            sheet.Range[xlsRow, xlsCol].CellStyle.Interior.Color = System.Drawing.Color.AliceBlue;
            sheet.Range[xlsRow, xlsCol].BorderAround(ExcelLineStyle.Thin);
            sheet.Range[xlsRow, xlsCol].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[xlsRow, xlsCol].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            ColIndex = xlsCol;
            xlsCol += 1;
        }

        private void SetHeaderValue(string text, IWorksheet sheet, int xlsRow, ref int xlsCol, out int ColIndex, double width)
        {
            ColIndex = 0;
            sheet.Range[xlsRow, xlsCol].Text = text;
            sheet.Range[xlsRow, xlsCol].ColumnWidth = width;
            sheet.Range[xlsRow, xlsCol].CellStyle.Font.Bold = true;
            //sheet.Range[row, col].CellStyle.ColorIndex = ExcelKnownColors.Grey_25_percent;
            sheet.Range[xlsRow, xlsCol].HorizontalAlignment = ExcelHAlign.HAlignLeft;
            sheet.Range[xlsRow, xlsCol].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[xlsRow, xlsCol].BorderAround(ExcelLineStyle.Thin);
            ColIndex = xlsCol;
            xlsCol += 1;
        }
        private void CreateDynamicMonthHead(DataTable dtMonthList, out int _total_head_count, ref IWorksheet sheet1, ref int xlsRow, ref int xlsCol, ref int ColStart, out List<FiscalYearMonthSequence> list)
        {
            try
            {
                list = new List<FiscalYearMonthSequence>();
                _total_head_count = 0;

                int countGross = 0;
                string grossFormula = "";
                string deductionFormula = "";
                for (int ci = 0; ci < dtMonthList.Rows.Count; ci++)
                {
                    _total_head_count++;
                    countGross++;
                    sheet1.Range[xlsRow, ColStart + countGross].Text = dtMonthList.Rows[ci]["MonthName"].ToString().Substring(0, 3) + "," + dtMonthList.Rows[ci]["MonthYear"].ToString().Substring(2, 2);
                    sheet1.Range[xlsRow, ColStart + countGross].ColumnWidth = 8;
                    sheet1.Range[xlsRow, ColStart + countGross].CellStyle.Font.Bold = true;
                    //sheet.Range[row, col].CellStyle.ColorIndex = ExcelKnownColors.Grey_25_percent;
                    sheet1.Range[xlsRow, ColStart + countGross].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    sheet1.Range[xlsRow, ColStart + countGross].VerticalAlignment = ExcelVAlign.VAlignCenter;
                    sheet1.Range[xlsRow, ColStart + countGross].BorderAround(ExcelLineStyle.Thin);

                    FiscalYearMonthSequence fiscalYearMonthSequence = new FiscalYearMonthSequence();
                    fiscalYearMonthSequence.MonthName = dtMonthList.Rows[ci]["MonthName"].ToString();
                    fiscalYearMonthSequence.MonthNo = dtMonthList.Rows[ci]["MonthNumber"].ToString();
                    fiscalYearMonthSequence.LastDayOfMonth = dtMonthList.Rows[ci]["LastDayOfMonth"].ToString();
                    fiscalYearMonthSequence.MonthYear = dtMonthList.Rows[ci]["MonthYear"].ToString();
                    fiscalYearMonthSequence.XLColIndex = ColStart + countGross;

                    list.Add(fiscalYearMonthSequence);
                    xlsCol += 1;
                }//for         
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getFiltersData()
        {
            try
            {
                var sql = @"SELECT distinct M.Id, SD.SystemID ShiftId,SD.UserName ShiftName,P.Id PositionId,P.PositionCategory
,EN.Id EntityId, EN.UserName EntityName,S.Id SectionId,S.UserName Section,SS.Id SubSectionId,SS.UserName SubSection,D.Id DepartmentId,D.UserName Department,E.EmploymentType 
FROM  MST.ManpowerBudget M 
LEFT JOIN ORG.Position P ON P.Id=M.PositionId
LEFT JOIN ORG.Entity EN ON EN.Id=M.EntityId
LEFT JOIN ORG.Section S ON S.Id=P.SectionId
LEFT JOIN ORG.SubSection SS ON SS.Id=P.SubSectionId
LEFT JOIN ORG.Department D ON D.Id=P.DepartmentId
LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID=M.ShiftDefinationId
LEFT JOIN dbo.EmployeeInformation E ON E.BudgetCode=M.Id AND E.EmployeeStatus='Active' AND E.EmpType<>'Guest'
Where M.Active=1";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        [HttpGet, Authorize]
        public ActionResult getColumnFiltersData()
        {
            try
            {
                var sql = @"SELECT name AS ColumnName
FROM sys.dm_exec_describe_first_result_set
(
    N'
    SELECT SD.SystemID ShiftId,SD.UserName ShiftName,P.Id PositionId,P.PositionCategory
,EN.Id EntityId, EN.UserName EntityName,S.Id SectionId,S.UserName Section FROM  MST.ManpowerBudget M 
LEFT JOIN ORG.Position P ON P.Id=M.PositionId
LEFT JOIN ORG.Entity EN ON EN.Id=M.EntityId
LEFT JOIN ORG.Section S ON S.Id=P.SectionId
LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID=M.ShiftDefinationId
    ',
    NULL,
    0
)";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getColumnFiltersData(string masterId)
        {
            try
            {
                var sql = @"SELECT ColumnName,Flag=CAST (CASE WHEN Id is null THEN 0 ELSE 1 END AS bit),FilterApply,MandatoryDisplay,Id
FROM [dbo].[FavouriteMasterChild] Where FavouriteMasterId='"+ masterId + @"'
union all
SELECT name AS ColumnName,Flag=CAST (0 AS bit),FilterApply=CAST (0 AS bit),MandatoryDisplay=CAST (0 AS bit),null Id
FROM sys.dm_exec_describe_first_result_set
(
    N'
    SELECT SD.SystemID ShiftId,P.PositionCategory
,EN.Id EntityId,S.Id SectionId FROM MST.ManpowerBudget M 
LEFT JOIN ORG.Position P ON P.Id=M.PositionId
LEFT JOIN ORG.Entity EN ON EN.Id=M.EntityId
LEFT JOIN ORG.Section S ON S.Id=P.SectionId
LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID=M.ShiftDefinationId
    ',
    NULL,
    0
)
Where name not in(SELECT ColumnName FROM [dbo].[FavouriteMasterChild] Where FavouriteMasterId='" + masterId + @"')
";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        [HttpGet, Authorize]
        public ActionResult getShiftCbo()
        {
            try
            {
                var sql = @"Select distinct SD.SystemID ShiftId, ShiftName=(SD.ShiftDefinationDescription+'-'+SD.UserName) from MST.ManpowerBudget M
JOIN dbo.ShiftDefination SD ON SD.SystemID=M.ShiftDefinationId
Where M.Active=1 AND SD.IsActive=1";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        [HttpGet, Authorize]
        public ActionResult getPositionCbo()
        {
            try
            {
                var sql = @"Select distinct P.PositionCategory from MST.ManpowerBudget M
JOIN ORG.Position P ON P.Id=M.PositionId
Where M.Active=1 AND P.PositionCategory<>''";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getEntityCbo()
        {
            try
            {
                var sql = @"Select distinct EN.Id EntityId, EN.UserName EntityName from MST.ManpowerBudget M
LEFT JOIN ORG.Entity EN ON EN.Id=M.EntityId
Where M.Active=1 ";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getSectionCbo()
        {
            try
            {
                var sql = @"Select distinct S.Id SectionId,S.UserName Section from MST.ManpowerBudget M
LEFT JOIN ORG.Position P ON P.Id=M.PositionId
LEFT JOIN ORG.Section S ON S.Id=P.SectionId
Where M.Active=1 ";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getMenuMasterCbo()
        {
            try
            {
                var sql = @"Select * from MST.MenuMaster";
                JsonResult json = Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult GetFavouriteMaster()
        {
            try
            {
                var sql = @"Select * from [dbo].[FavouriteMaster]";
                JsonResult json = Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult GetUserFavouriteMaster()
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

                var sql = @"Select UF.*,U.UserId [User],U.FullName,FM.StandardName FavouriteMaster from [dbo].[UserFavourite] UF
LEFT JOIN SEC.[User] U ON U.Id=UF.UserId
LEFT JOIN [dbo].[FavouriteMaster] FM ON Fm.Id=UF.FavouriteMasterId
Where UF.UserId='"+ identity.UserId + "'";
                JsonResult json = Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult GetFavouriteMasterChild(string masterId, string fmasterId)
        {
            try
            {
                var sql = @"SELECT ColumnName,Flag=CAST (CASE WHEN Id is null THEN 0 ELSE 1 END AS bit),IsView,IsReport,Id
FROM [dbo].[UserFavouriteChild] Where UserFavouriteId='"+ masterId + @"'
union all
Select ColumnName,Flag=CAST (0 AS bit),IsView=CAST (1 AS bit),IsReport=CAST (0 AS bit),null Id from [dbo].[FavouriteMasterChild] Where FavouriteMasterId='"+ fmasterId + @"'
AND ColumnName not in(SELECT ColumnName FROM [dbo].[UserFavouriteChild] Where UserFavouriteId='" + masterId + @"')";
                JsonResult json = Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet, Authorize]
        public ActionResult getFavouriteFiltersData()
        {
            try
            {
                var sql = @"SELECT SD.SystemID ShiftId,SD.UserName ShiftName,P.Id PositionId,P.PositionCategory
,EN.Id EntityId, EN.UserName EntityName,S.Id SectionId,S.UserName Section FROM dbo.FavouriteFilter M
LEFT JOIN ORG.Position P ON P.Id=M.PositionCategory
LEFT JOIN ORG.Entity EN ON EN.Id=M.EntityId
LEFT JOIN ORG.Section S ON S.Id=P.SectionId
LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID=M.ShiftId";
                return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpPost, Authorize]
        public JsonResult _SaveFavouriteFilter(Dictionary<string, object> data)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            string _Id = string.Empty;
            try
            {
                #region Entity 

                //objCon = new ConnectionManager.DAL.ConManager("1");
                //string strSQL = "Delete FROM DailyHRFavouriteFilter";

                //objCon = new ConnectionManager.DAL.ConManager("1");
                //objCon.OpenConnection("1");
                //objCon.BeginTransaction();
                //objCon.ExecuteNonQueryWrapper(strSQL, true, "1");
                //objCon.CommitTransaction();

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.FavouriteFilter Where UserId='" + identity.UserId + "'", out dsBC, false, "1");

                if (data != null)
                {
                    DataView dv = new DataView(dsBC.Tables[0]);
                    dv.RowFilter = "Id='" + Convert.ToInt64(data["Id"]) + "'";

                    if (dv.Count == 0)
                    {
                        data["UserId"] = identity.UserId;
                        if (string.IsNullOrEmpty(identity.EmployeeId))
                        {
                            data["EmployeeId"] = null;
                        }
                        else
                        {
                            data["EmployeeId"] = identity.EmployeeId;
                        }

                        AddNewRow(dsBC.Tables[0], data);
                    }
                    else
                    {
                        DataRow drmo = dv[0].Row;
                        EditRow(drmo, data);
                    }
                }
                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public JsonResult SaveFavouriteFilter(Dictionary<string, object> data)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC, dsMaster;
            string _Id = string.Empty;
            try
            {
                #region Entity 

                //objCon = new ConnectionManager.DAL.ConManager("1");
                //string strSQL = "Delete FROM DailyHRFavouriteFilter";

                //objCon = new ConnectionManager.DAL.ConManager("1");
                //objCon.OpenConnection("1");
                //objCon.BeginTransaction();
                //objCon.ExecuteNonQueryWrapper(strSQL, true, "1");
                //objCon.CommitTransaction();

                objCon = new ConnectionManager.DAL.ConManager("1");

                objCon.OpenDataSetThroughAdapter("select * from dbo.FavouriteMaster where StandardName='" + data["StandardName"] + "' AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same Standard Name already exists!!!");

                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.FavouriteMaster Where Href='" + data["Href"] + "'", out dsBC, false, "1");

                if (data != null)
                {
                    DataView dv = new DataView(dsBC.Tables[0]);
                    dv.RowFilter = "Id='" + data["Id"] + "'";

                    if (dv.Count == 0)
                    {
                        //data["UserId"] = identity.UserId;
                        //if (string.IsNullOrEmpty(identity.EmployeeId))
                        //{
                        //    data["EmployeeId"] = null;
                        //}
                        //else
                        //{
                        //    data["EmployeeId"] = identity.EmployeeId;
                        //}
                        bplib.clsGenID genid = new bplib.clsGenID();
                        genid.GenID("FavouriteMaster", out _Id);

                        data["Id"] = _Id;
                        AddNewRow(dsBC.Tables[0], data);
                    }
                    else
                    {
                        DataRow drmo = dv[0].Row;
                        EditRow(drmo, data);
                    }
                }
                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public JsonResult SaveFavouriteChild(List<Dictionary<string, object>> data, string masterId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            string _Id = string.Empty;
            try
            {
                objCon = new ConnectionManager.DAL.ConManager("1");
                string strSQL = "Delete FROM dbo.FavouriteMasterChild Where FavouriteMasterId='" + masterId + "'";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSQL, true, "1");
                objCon.CommitTransaction();

                #region Entity 

                objCon = new ConnectionManager.DAL.ConManager("1");                              
                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.FavouriteMasterChild Where FavouriteMasterId='" + masterId + "'", out dsBC, false, "1");

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        DataView dv = new DataView(dsBC.Tables[0]);
                        dv.RowFilter = "Id='" + Convert.ToInt64(item["Id"]) + "'";

                        if (dv.Count == 0)
                        {
                            item["FavouriteMasterId"] = masterId;
                            AddNewRow(dsBC.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }


                }

                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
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
            dr["AddedBy"] = identity.Name;
            dr["AddedDate"] = System.DateTime.Now.ToString();
            dr["AddedFromIP"] = identity.IPAddress;
            dr["UpdatedBy"] = identity.Name;
            dr["UpdatedDate"] = System.DateTime.Now.ToString();
            dr["UpdatedFromIP"] = identity.IPAddress;
            dr.EndEdit();
        }

        [HttpPost, Authorize]
        public ActionResult GetDailyReportData(Dictionary<string, string> parameters, string date)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                DataTable dtTask = null;
                dtTask = GetDailyReportData(parameters, date, identity.PlantId);
                var jsondata = Json(CustomJsonResultService.DataTableToJson(dtTask), JsonRequestBehavior.AllowGet);
                jsondata.MaxJsonLength = int.MaxValue;
                return jsondata;

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost, Authorize]
        public JsonResult SaveUserFavouriteFilter(Dictionary<string, object> data)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC, dsMaster;
            string _Id = string.Empty;
            try
            {
                #region Entity 


                objCon = new ConnectionManager.DAL.ConManager("1");

                objCon.OpenDataSetThroughAdapter("select * from dbo.UserFavourite where UserName='" + data["UserName"] + "' AND  Id<>'" + data["Id"] + "' AND  UserId='" + data["UserId"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same User Name already exists!!!");

                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.UserFavourite Where Id='" + data["Id"] + "'", out dsBC, false, "1");

                if (data != null)
                {
                    DataView dv = new DataView(dsBC.Tables[0]);
                    dv.RowFilter = "Id='" + data["Id"] + "'";

                    if (dv.Count == 0)
                    {
                       
                        bplib.clsGenID genid = new bplib.clsGenID();
                        genid.GenID("UserFavourite", out _Id);

                        data["Id"] = _Id;
                        AddNewRow(dsBC.Tables[0], data);
                    }
                    else
                    {
                        DataRow drmo = dv[0].Row;
                        EditRow(drmo, data);
                    }
                }
                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Data=data,Message = AplosMessage.Success });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public JsonResult SaveUserFavouriteChild(List<Dictionary<string, object>> data, string masterId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            string _Id = string.Empty;
            try
            {
                objCon = new ConnectionManager.DAL.ConManager("1");
                string strSQL = "Delete FROM dbo.UserFavouriteChild Where UserFavouriteId='" + masterId + "'";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSQL, true, "1");
                objCon.CommitTransaction();

                #region Entity 

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.UserFavouriteChild Where UserFavouriteId='" + masterId + "'", out dsBC, false, "1");

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        DataView dv = new DataView(dsBC.Tables[0]);
                        dv.RowFilter = "Id='" + Convert.ToInt64(item["Id"]) + "'";

                        if (dv.Count == 0)
                        {
                            item["UserFavouriteId"] = masterId;
                            AddNewRow(dsBC.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }


                }

                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }


        //[HttpPost, Authorize]
        //public ActionResult GetDailyReport(Dictionary<string, string> parameters, string date)
        //{

        //    try
        //    {

        //        var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
        //        string fileName = "";

        //        fileName = GetDailyReportXL(parameters, date, identity.CompanyGroupId, identity.CompanyId, identity.PlantId, "DailyReport");
        //        return Json(new { FileName = fileName, Error = false }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(ex.Message, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpPost, Authorize]
        public ActionResult GetDailyReport(string reportFileName, List<Dictionary<string, object>> data,string date)
        {
            try
            {
                DataTable dt = new DataTable("DD");
                foreach (string item in data[0].Keys)
                {
                    if (item.ToUpper().Contains("ID") || item.ToUpper().Contains("PK") || item.ToUpper().Contains("EJVALUE"))
                        continue;

                    dt.Columns.Add(item);
                }


                for (int i = 0; i < data.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    foreach (string item in data[i].Keys)
                    {
                        if (item.ToUpper().Contains("ID") || item.ToUpper().Contains("PK") || item.ToUpper().Contains("EJVALUE"))
                            continue;

                        dr[item] = data[i][item];
                    }

                    dt.Rows.Add(dr);
                }

                string fileName = "";
                fileName = GetDailyReportXL(dt, "", reportFileName, date);
                return Json(new { FileName = fileName, Error = false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public string GetDailyReportXL(DataTable data, string ReportHeader, string reportFileName, string date)
        {
            clsReport objRpt = null;
            clsReport objRptSR = null;
            ExcelEngine excelEngine = null;
            IApplication application = null;
            IWorkbook workbook = null;
            IWorksheet sheet = null;
            var filePath = "";
            var SheetName = "DailyReport";
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                excelEngine = new ExcelEngine();
                application = excelEngine.Excel;
                workbook = application.Workbooks.Create(1);
                var reportUtility = new ReportUtility();
                workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
                workbook.Worksheets[0].Name = "Data";
                sheet = workbook.Worksheets[0];

                //Add rich-text Excel comment
                IFont fontCaption = workbook.CreateFont();
                fontCaption.Size = 8f;
                IFont fontRegular = workbook.CreateFont();
                fontRegular.Italic = true;
                fontRegular.Size = 6f;

                // ExcelEngine excelEngine = null;

                workbook.Version = ExcelVersion.Excel2013;
                var sheet1 = workbook.Worksheets[0];

                #region Logo
                string strPath = "";
                Image companyLogo = null;
                try
                {
                    DataTable dtCompanyImage = _sqlRepository.GetDataTable("SELECT * FROM ORG.COMPANY WHERE ID = '" + identity.CompanyId + @"'");

                    strPath = Path.Combine(ResourcesPathReader.GetLogoOrImagePath(), dtCompanyImage.Rows[0]["Image"].ToString());
                    companyLogo = Image.FromFile(strPath);
                }
                catch (Exception)
                {
                }
                #endregion
                objRpt = new clsReport();

                objRptSR = new clsReport(_sqlRepository);

                DataTable dtTask = data;
                if (dtTask.Rows.Count == 0)
                {
                    throw new Exception("No Data Found....");
                }

                DataTable dtCmp = objRptSR.SelectedCompanyDT(identity.CompanyId);

                DataTable dtFactory = objRptSR.SelectedPlantDT(identity.PlantId);

                excelEngine = new ExcelEngine();
                application = excelEngine.Excel;

                #region Header
                int xlsRow = 1, xlsCol = 1;
                int endXlsCol = 1;
                string FactoryName = "";
                string CmpName = "";
                xlsRow = 6;
                int StartRow = xlsRow;
                sheet1[xlsRow, xlsCol].Text = "Category";
                int colCat = xlsCol;
                sheet1[xlsRow, xlsCol].ColumnWidth = 8;
                xlsCol++;

                int colDiv = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Division";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15;
                xlsCol++;

                int colDep = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Deployment";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 9;
                xlsCol++;

                int colSan = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Sanction";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 9;
                xlsCol++;

                int colAct = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Active Emp";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 9;
                
                xlsCol++;
                int colNetOnroll = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Net Onroll";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 9;
                xlsCol++;

                int colOnrollSS = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Onroll Short Surplus";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 17;
                xlsCol++;

                int colLeave = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Leave Yesterday";
                IRange range1 = sheet1[xlsRow, xlsCol];
                //ICommentShape shape1 = range1.AddComment();
                //shape1.RichText.Append("Emp Due Task FP / Total Due Task FP", fontCaption);
                //shape1.IsTextLocked = false;
                //shape1.AutoSize = false;

                xlsCol++;
                int colLeavePer = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Leave%";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12;

                xlsCol++;
                int colLongAbsenteeism = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "LongAbsenteeism";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12;

                xlsCol++;
                int colTBS = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "TBS";
                sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12;

                xlsCol++;
                int colWeekoff = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Weekoff Yesterday";

                xlsCol++;
                int colAbsent = xlsCol;
                sheet1[xlsRow, xlsCol].Text = "Absent Yesterday";

                xlsCol++;
                int colAbsentper = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Absent % Yesterday";

                xlsCol++;
                int colND = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Net Deployed Yesterday";

                xlsCol++;
                int colSA = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Scan Applicable";


                xlsCol++;
                int colSC = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Scan Complete Yesterday";

                xlsCol++;
                int colSP = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Scan Pending Yesterday";

                xlsCol++;
                int colYI = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Yesterday's In";
                IRange range2 = sheet1[xlsRow, xlsCol];
                //ICommentShape shape2 = range2.AddComment();
                //shape2.RichText.Append("(Task Completed On Time*2+Task Completed Late*1+Early Task*2)-Task Unread", fontCaption);
                //shape2.IsTextLocked = false;
                //shape2.AutoSize = false;

                xlsCol++;
                int colVM = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Varification Missing Yesterday";

                xlsCol++;
                int colPD = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Production Data Yesterday";

                xlsCol++;
                int colZPD = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Prod Data Missing Yesterday";

                xlsCol++;
                int colIPM = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "In Punch Missing Yesterday";

                xlsCol++;
                int colTR = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Trainee Yesterday";

                xlsCol++;
                int colLast30DOJ = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Last 30 Days Joining";

                xlsCol++;
                int colLast30DOS = xlsCol;
                sheet1.Range[xlsRow, xlsCol].Text = "Last 30 Days Left";

                endXlsCol = xlsCol;

                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].WrapText = true;
                sheet1.Range[xlsRow, 6, xlsRow, endXlsCol].ColumnWidth = 12;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 38;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Font.Bold = true;
                sheet.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Font.Color = ExcelKnownColors.Black;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.VerticalAlignment = ExcelVAlign.VAlignTop;
                sheet.Range[xlsRow, 1, xlsRow, endXlsCol].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range[xlsRow, 1, xlsRow, endXlsCol].BorderAround(ExcelLineStyle.Thick);
                #endregion

                /// string Percentage = "";
                int startRow = 0;
                int perStartRow = 0;
                xlsRow++;
                startRow = xlsRow;
                perStartRow = xlsRow;

                for (int i = 0; i < dtTask.Rows.Count; i++)
                {
                    sheet1.Range[xlsRow, colCat].Text = dtTask.Rows[i]["EmpCategory"].ToString();
                    sheet1.Range[xlsRow, colDiv].Text = dtTask.Rows[i]["Division"].ToString();

                    sheet1.Range[xlsRow, colDep].Number = clsStaticInfo.dbl(dtTask.Rows[i]["Deployment"].ToString());
                    sheet1.Range[xlsRow, colSan].Number = clsStaticInfo.dbl(dtTask.Rows[i]["Sanction"].ToString());
                    sheet1.Range[xlsRow, colAct].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ActiveEmployee"].ToString());
                    sheet1.Range[xlsRow, colLeavePer].Number = clsStaticInfo.dbl(dtTask.Rows[i]["LeavePer"].ToString());
                    sheet1.Range[xlsRow, colNetOnroll].Number = clsStaticInfo.dbl(dtTask.Rows[i]["NetOnroll"].ToString());
                    sheet1.Range[xlsRow, colOnrollSS].Number = clsStaticInfo.dbl(dtTask.Rows[i]["OnrollShortSurplus"].ToString());
                    sheet1.Range[xlsRow, colLeave].Number = clsStaticInfo.dbl(dtTask.Rows[i]["LeaveYesterday"].ToString());
                    sheet1.Range[xlsRow, colWeekoff].Number = clsStaticInfo.dbl(dtTask.Rows[i]["WeekOffYesterday"].ToString());
                    sheet1.Range[xlsRow, colAbsent].Number = clsStaticInfo.dbl(dtTask.Rows[i]["AbsentYesterday"].ToString());
                    sheet1.Range[xlsRow, colAbsentper].Number = clsStaticInfo.dbl(dtTask.Rows[i]["AbsentPerYesterday"].ToString());
                    sheet1.Range[xlsRow, colND].Number = clsStaticInfo.dbl(dtTask.Rows[i]["NetDeployedYesterday"].ToString());
                    sheet1.Range[xlsRow, colSA].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ScanApplicable"].ToString());
                    sheet1.Range[xlsRow, colSC].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ScanComplete"].ToString());
                    sheet1.Range[xlsRow, colSP].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ScanPending"].ToString());
                    sheet1.Range[xlsRow, colYI].Number = clsStaticInfo.dbl(dtTask.Rows[i]["TotalInTime"].ToString());
                    sheet1.Range[xlsRow, colVM].Number = clsStaticInfo.dbl(dtTask.Rows[i]["VarificationMissingYesterday"].ToString());
                    sheet1.Range[xlsRow, colPD].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ProductionEmp"].ToString());
                    sheet1.Range[xlsRow, colZPD].Number = clsStaticInfo.dbl(dtTask.Rows[i]["ZeroProductionEmp"].ToString());
                    sheet1.Range[xlsRow, colIPM].Number = clsStaticInfo.dbl(dtTask.Rows[i]["NoInTimeYesterday"].ToString());
                    sheet1.Range[xlsRow, colTR].Number = clsStaticInfo.dbl(dtTask.Rows[i]["TraineePresentValue"].ToString());
                    sheet1.Range[xlsRow, colLast30DOJ].Number = clsStaticInfo.dbl(dtTask.Rows[i]["JoinedLast30Days"].ToString());
                    sheet1.Range[xlsRow, colLast30DOS].Number = clsStaticInfo.dbl(dtTask.Rows[i]["LeftLast30Days"].ToString());
                    sheet1.Range[xlsRow, colLongAbsenteeism].Number = clsStaticInfo.dbl(dtTask.Rows[i]["LongAbsenteeism"].ToString());
                    sheet1.Range[xlsRow, colTBS].Number = clsStaticInfo.dbl(dtTask.Rows[i]["TBS"].ToString());

                    xlsRow++;
                }

                sheet1.AutoFilters.FilterRange = sheet1.Range[StartRow - 1, 1, xlsRow, endXlsCol];
                #region ******************Report Header******************

                xlsRow = 1;
                FactoryName = string.Empty;
                string FactoryAddress = string.Empty;

                if (dtCmp.Rows.Count > 0)
                {
                    CmpName = dtCmp.Rows[0]["CompanyName"].ToString();
                }
                else
                {
                    CmpName = "";
                }
                sheet1.Range[xlsRow, xlsCol].Text = CmpName;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Size = 12;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 17;
                sheet1.Range[xlsRow, 1].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet1.Range[xlsRow, 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                if (dtFactory.Rows.Count > 0)
                {
                    FactoryName = dtFactory.Rows[0]["UserName"].ToString();
                }
                else
                {
                    FactoryName = "";
                }
                sheet1.Range[xlsRow, xlsCol].Text = FactoryName;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Size = 10;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 18;
                sheet1.Range[xlsRow, 1].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet1.Range[xlsRow, 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                if (dtFactory.Rows.Count > 0)
                {
                    FactoryAddress = dtFactory.Rows[0]["Address1"].ToString();
                }
                else
                {
                    FactoryAddress = "";
                }
                sheet1.Range[xlsRow, xlsCol].Text = FactoryAddress;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].Merge();
                //sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Size = 10;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 22;
                sheet1.Range[xlsRow, 1].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet1.Range[xlsRow, 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                xlsRow += 1;
                sheet1.Range[xlsRow, xlsCol].Text = "Daily Report: " + date;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].Merge();
                sheet1.Range[xlsRow, xlsCol].CellStyle.Font.Size = 10;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 20;
                sheet1.Range[xlsRow, 1].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 1].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet1.Range[xlsRow, 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Interior.Color = System.Drawing.Color.Snow;

                #endregion ******************Report Header******************

                #region Freeze Panes

                sheet1.IsDisplayZeros = false;
                sheet1.UsedRange["A7"].FreezePanes();
                sheet1.FirstVisibleColumn = 1;
                sheet1.FirstVisibleRow = 6;

                #endregion Freeze Panes

                #region UsedRange Alignment

                sheet1.UsedRange.WrapText = true;
                sheet1.UsedRange.CellStyle.Font.Size = 10;
                sheet1.Range["A1"].CellStyle.Font.Size = 14;
                sheet1.Range["A2"].CellStyle.Font.Size = 10;
                sheet1.UsedRange.IgnoreErrorOptions = ExcelIgnoreError.All;
                sheet1.UsedRange.CellStyle.Font.FontName = "Arial Narrow";
                #endregion UsedRange Alignment

                #region Page Setup
                sheet1.PageSetup.TopMargin = 0.5;
                sheet1.PageSetup.BottomMargin = 0.7;
                sheet1.PageSetup.PrintTitleRows = "$1:$5";
                sheet1.PageSetup.RightFooter = "&\"Times New Roman\"&06" + "Page " + "&p" + " of " + "&N";
                sheet1.PageSetup.LeftFooter = "&\"Times New Roman\"&06" + "Printed By: " + SheetName + "\n" + "Print Date && Time: " + DateTime.Now.ToString("dd-MMM-yyyy h:MM tt").ToString();
                sheet1.PageSetup.LeftMargin = 0.5;
                sheet1.PageSetup.RightMargin = 0.2;
                sheet1.PageSetup.Orientation = ExcelPageOrientation.Portrait;
                sheet1.PageSetup.FitToPagesTall = 0;
                sheet1.PageSetup.FitToPagesWide = 1;
                sheet1.PageSetup.PaperSize = ExcelPaperSize.PaperA4;
                sheet1.IsDisplayZeros = false;
                #endregion Page Setup

                filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, reportFileName+ ".xlsx");
                workbook.SaveAs(filePath);
                workbook.Close();
                excelEngine.Dispose();
                return filePath;
            }
            catch (System.Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetDailyReportData(Dictionary<string, string> parameters, string date, string plantId)
        {
            string strSql = @"DECLARE @PlantId varchar(10) = '" + plantId + @"'
DECLARE @ReportDate date = '" + date + @"'
DECLARE @ProductionDate date = '" + date + @"'

;WITH Base AS
(
    -- Only divisions/categories that belong to THIS plant
        SELECT DISTINCT
        D.Id DivisionId,
        D.UserName Division,
        EmpC.Id EmpCategoryId,
        EmpC.UserName EmpCategory
    FROM EmployeeInformation E
    JOIN MST.ManpowerBudget mb ON mb.Id = E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=PR.DesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId  
            AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
            AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @") 
            AND MB.EntityId IN(" + parameters["EntityId"] + @")
            AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
            AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
),

---------------------------------------------------------
-- ACTIVE EMPLOYEE
---------------------------------------------------------
ActiveEmp AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,COUNT(E.SystemId) ActiveEmployee
    FROM EmployeeInformation E
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId
      AND (E.EmployeeStatus<>'Separated' OR E.DOS IS NULL OR E.DOS>@ReportDate)
      AND E.DOJ<=@ReportDate
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @") 
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- DEPLOYMENT
---------------------------------------------------------
Deployment AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,SUM(LBD.Deployment) Deployment
    FROM MST.ManpowerBudget mmb
    JOIN MST.ManpowerBudgetDetail LBD ON LBD.ManpowerBudgetId=mmb.Id
    LEFT JOIN ORG.Position PR ON mmb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=PR.DesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE LBD.EffectiveDate <= @ReportDate
      AND EXISTS (SELECT 1 FROM EmployeeInformation E WHERE E.BudgetCode=mmb.Id AND E.PlantId=@PlantId)
AND mmb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND mmb.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- Sanction
---------------------------------------------------------
Sanction AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,SUM(mmb.Deployment) Sanction
    FROM MST.ManpowerBudget mmb
    LEFT JOIN ORG.Position PR ON mmb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=PR.DesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE mmb.Active=1
      AND EXISTS (SELECT 1 FROM EmployeeInformation E WHERE E.BudgetCode=mmb.Id AND E.PlantId=@PlantId)
AND mmb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND mmb.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- Scan Applicable
---------------------------------------------------------
ScanApplicable AS
(
    
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,COUNT(E.SystemId) ScanApplicableEmployee
    FROM EmployeeInformation E
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId
      AND (E.EmployeeStatus<>'Separated' OR E.DOS IS NULL OR E.DOS>@ReportDate)
      AND E.DOJ<=@ReportDate AND PR.PhysicalVarification=1
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- YESTERDAY PhysicalVerification
---------------------------------------------------------
YesterdayPhysicalVerification AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,
        SUM(CASE WHEN A.InTime IS NOT NULL THEN 1 END) ScanComplete,
        SUM(CASE WHEN A.InTime IS NULL THEN 1 END) ScanPending
    FROM PhysicalVerification A
    JOIN EmployeeInformation E ON E.SystemId=A.EmpSystemID
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId AND A.Workdate=@ReportDate
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- YESTERDAY STATUS
---------------------------------------------------------
YesterdayStatus AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,
        SUM(CASE WHEN A.DayStatus='P' OR A.DayStatus='L' THEN 1 END) PresentValue,
        SUM(CASE WHEN A.LTSystemID<>'' THEN 1 END) LeaveEmp,
        SUM(CASE WHEN A.DayStatus='W' THEN 1 END) WeekOffEmp,
        SUM(CASE WHEN A.DayStatus='A' THEN 1 END) AbsentEmp,
        SUM(CASE WHEN A.InTime IS NULL THEN 1 END) NoInTimeEmp,
        SUM(CASE WHEN A.InTime IS NOT NULL THEN 1 END) TotalInTime
    FROM AttdnProcessData A
    JOIN EmployeeInformation E ON E.SystemId=A.EmpSystemID
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE A.PlantId=@PlantId AND A.Workdate=@ReportDate
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),
---------------------------------------------------------
-- Trainee Yesterday
---------------------------------------------------------
TraineeYesterday AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,
        SUM(CASE WHEN A.DayStatus='P' OR A.DayStatus='L'  OR A.DayStatus='OD'
        OR A.DayStatus='HDCL' OR A.DayStatus='HDP'  OR A.DayStatus='HDPL'
        OR A.DayStatus='SDCL' OR A.DayStatus='SDP'  OR A.DayStatus='SDPL'
        THEN 1 END) TraineePresentValue
       
    FROM AttdnProcessData A
    JOIN EmployeeInformation E ON E.SystemId=A.EmpSystemID
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    LEFT JOIN HKP.Designation DG ON DG.Id=E.GivenDesignationId
    WHERE A.PlantId=@PlantId AND A.Workdate=@ReportDate AND DG.UserName='Trainee'
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- ⭐ LAST 5 DAYS CONTINUOUS ABSENT (NEW)
---------------------------------------------------------
--Last5DaysAbsentEmp AS
--(
--    SELECT A.EmpSystemID
--    FROM AttdnProcessData A
--    WHERE A.PlantId=@PlantId
--      AND A.DayStatus='A'
--      AND CONVERT(date,A.Workdate) BETWEEN DATEADD(DAY,-4,@ReportDate) AND @ReportDate
--    GROUP BY A.EmpSystemID
--    HAVING COUNT(DISTINCT CONVERT(date,A.WorkDate)) = 5
--),
--Last5DaysAbsentAgg AS
--(
--    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,COUNT(E.SystemId) Absent5DaysEmp
--    FROM Last5DaysAbsentEmp L5
--    JOIN EmployeeInformation E ON E.SystemId=L5.EmpSystemID
--    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
--    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
--    JOIN ORG.Division D ON D.Id=PR.DivisionId
--    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
--    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
--    WHERE (E.EmployeeStatus<>'Separated' OR E.DOS IS NULL OR E.DOS>@ReportDate)
--      AND E.DOJ<=@ReportDate
--AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
--AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
--AND MB.EntityId IN(" + parameters["EntityId"] + @")
--AND PR.SectionId IN(" + parameters["SectionId"] + @")
--AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
--AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
--AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
--    GROUP BY D.Id,EmpC.Id
--),

---------------------------------------------------------
-- PRODUCTION
---------------------------------------------------------
Production AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,
        SUM(CASE WHEN A.Qty<>0 THEN 1 END) ProdEmp,
        SUM(CASE WHEN A.Qty=0 THEN 1 END) ZeroProdEmp
    FROM OperationWiseEmployees A
    JOIN EmployeeInformation E ON E.SystemId=A.EmployeeId
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE A.Date=@ProductionDate AND E.PlantId=@PlantId
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
),

---------------------------------------------------------
-- MOVEMENT
---------------------------------------------------------
Movement AS
(
    SELECT D.Id DivisionId,EmpC.Id EmpCategoryId,
        SUM(CASE WHEN E.DOJ BETWEEN DATEADD(DAY,-30,@ReportDate) AND @ReportDate THEN 1 END) Joined30,
        SUM(CASE WHEN E.DOS BETWEEN DATEADD(DAY,-30,@ReportDate) AND @ReportDate THEN 1 END) Left30
    FROM EmployeeInformation E
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id,EmpC.Id
)
,
---------------------------------------------------------
-- LONG ABSENTEEISM / TBS (separate columns)
---------------------------------------------------------
CurrentStatusEmp AS
(
    SELECT D.Id DivisionId, EmpC.Id EmpCategoryId,
        SUM(CASE WHEN E.EmployeeCurrentStatus = 'LONG ABSENTEEISM' THEN 1 ELSE 0 END) LongAbsenteeism,
        SUM(CASE WHEN E.EmployeeCurrentStatus = 'TBS' THEN 1 ELSE 0 END) TBS
    FROM EmployeeInformation E
    LEFT JOIN MST.ManpowerBudget mb ON mb.Id=E.BudgetCode
    LEFT JOIN ORG.Position PR ON mb.PositionId=PR.Id
    JOIN ORG.Division D ON D.Id=PR.DivisionId
    LEFT JOIN MST.DesignationMaster DesM ON DesM.DesignationId=E.GivenDesignationId
    LEFT JOIN HKP.EmployeeCategory EmpC ON EmpC.Id=DesM.EmployeeCategoryId
    WHERE E.PlantId=@PlantId
      AND (E.EmployeeStatus<>'Separated' OR E.DOS IS NULL OR E.DOS>@ReportDate)
      AND E.DOJ<=@ReportDate
      AND E.EmployeeCurrentStatus IN ('LONG ABSENTEEISM','TBS')
     AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @")  
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
    GROUP BY D.Id, EmpC.Id
)
---------------------------------------------------------
-- FINAL RESULT
---------------------------------------------------------
SELECT 
    B.Division,
    B.EmpCategory,
    ISNULL(DP.Deployment,0) Deployment,
    ISNULL(SC.Sanction,0) Sanction,
    ISNULL(A.ActiveEmployee,0) ActiveEmployee,
   -- ISNULL(L5.Absent5DaysEmp,0) AbsentLast5Days,   -- ⭐ NEW COLUMN
    NetOnroll=ISNULL(A.ActiveEmployee,0)-ISNULL(CS.LongAbsenteeism,0)-ISNULL(CS.TBS,0),
    OnrollShortSurplus=ISNULL(A.ActiveEmployee,0)-ISNULL(SC.Sanction,0),
    ISNULL(Y.LeaveEmp,0) LeaveYesterday,
    ISNULL(Y.WeekOffEmp,0) WeekOffYesterday,
    AbsentYesterday =
    CASE
        WHEN ISNULL(Y.AbsentEmp,0) - ISNULL(CS.LongAbsenteeism,0) - ISNULL(CS.TBS,0) < 0
            THEN 0
        ELSE ISNULL(Y.AbsentEmp,0) - ISNULL(CS.LongAbsenteeism,0) - ISNULL(CS.TBS,0)
    END,
AbsentPerYesterday =
    ISNULL(
        CAST(
            ROUND(
                CAST(
                    CASE
                        WHEN ISNULL(Y.AbsentEmp,0) - ISNULL(CS.LongAbsenteeism,0) - ISNULL(CS.TBS,0) < 0
                            THEN 0
                        ELSE ISNULL(Y.AbsentEmp,0) - ISNULL(CS.LongAbsenteeism,0) - ISNULL(CS.TBS,0)
                    END
                AS DECIMAL(18,4)) * 100.0
                / NULLIF((ISNULL(A.ActiveEmployee,0) - ISNULL(CS.LongAbsenteeism,0) - ISNULL(CS.TBS,0)), 0)
            , 2)
        AS DECIMAL(10,2))
    , 0),
 LeavePer = ISNULL(
        CAST(ROUND(
            CAST(ISNULL(Y.LeaveEmp,0) AS DECIMAL(18,4)) * 100.0
            / NULLIF(ISNULL(A.ActiveEmployee,0), 0)
        , 2) AS DECIMAL(10,2))
    , 0),
    NetDeployedYesterday=ISNULL(A.ActiveEmployee,0)-ISNULL(Y.AbsentEmp,0)-ISNULL(Y.LeaveEmp,0)-ISNULL(Y.WeekOffEmp,0)-ISNULL(CS.LongAbsenteeism,0)-ISNULL(CS.TBS,0),
    ISNULL(SA.ScanApplicableEmployee,0) ScanApplicable,
    ISNULL(YPV.ScanComplete,0)ScanComplete,
    ISNULL(YPV.ScanPending,0)ScanPending,
    ISNULL(Y.TotalInTime,0) TotalInTime,
    ISNULL(Y.NoInTimeEmp,0) NoInTimeYesterday,
    VarificationMissingYesterday=ISNULL(Y.PresentValue,0)-ISNULL(YPV.ScanComplete,0),
    ISNULL(P.ProdEmp,0) ProductionEmp,
    ISNULL(P.ZeroProdEmp,0) ZeroProductionEmp,
    ISNULL(TY.TraineePresentValue,0) TraineePresentValue,
    ISNULL(M.Joined30,0) JoinedLast30Days,
    ISNULL(M.Left30,0) LeftLast30Days,
        ISNULL(CS.LongAbsenteeism,0) LongAbsenteeism,
    ISNULL(CS.TBS,0) TBS
FROM Base B
LEFT JOIN ActiveEmp A ON A.DivisionId=B.DivisionId AND A.EmpCategoryId=B.EmpCategoryId
LEFT JOIN Deployment DP ON DP.DivisionId=B.DivisionId AND DP.EmpCategoryId=B.EmpCategoryId
LEFT JOIN Sanction SC ON SC.DivisionId=B.DivisionId AND SC.EmpCategoryId=B.EmpCategoryId
LEFT JOIN ScanApplicable SA ON SA.DivisionId=B.DivisionId AND SA.EmpCategoryId=B.EmpCategoryId
LEFT JOIN YesterdayPhysicalVerification YPV ON YPV.DivisionId=B.DivisionId AND YPV.EmpCategoryId=B.EmpCategoryId
LEFT JOIN TraineeYesterday TY ON TY.DivisionId=B.DivisionId AND TY.EmpCategoryId=B.EmpCategoryId
LEFT JOIN YesterdayStatus Y ON Y.DivisionId=B.DivisionId AND Y.EmpCategoryId=B.EmpCategoryId
--LEFT JOIN Last5DaysAbsentAgg L5 ON L5.DivisionId=B.DivisionId AND L5.EmpCategoryId=B.EmpCategoryId
LEFT JOIN CurrentStatusEmp CS ON CS.DivisionId=B.DivisionId AND CS.EmpCategoryId=B.EmpCategoryId
LEFT JOIN Production P ON P.DivisionId=B.DivisionId AND P.EmpCategoryId=B.EmpCategoryId
LEFT JOIN Movement M ON M.DivisionId=B.DivisionId AND M.EmpCategoryId=B.EmpCategoryId
ORDER BY B.EmpCategory,B.Division";
            return _sqlRepository.GetDataTable(strSql);

        }


        [HttpGet, Authorize]
        public ActionResult GetAttendanceVerificationStatusReport(ReportFormat reportFormat, DateTime fromDate, DateTime toDate, bool yesNo)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                var workbook = AttendanceVerificationStatusReport(out string reportFileName, identity.CompanyId, identity.PlantId, identity.PlantName, fromDate, toDate, yesNo);
                switch (reportFormat)
                {
                    case ReportFormat.Pdf:
                        return RenderReportAsPdf(workbook, reportFileName);

                    case ReportFormat.Excel:
                        return RenderReportAsExcel(workbook, reportFileName);

                    default:
                        return View();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public IWorkbook AttendanceVerificationStatusReport(out string reportFileName, string companyId, string plantId, string plantName, DateTime fromDate, DateTime toDate, bool yesNo)
        {
            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;
            var sheet = workbook.Worksheets[0];
            sheet.Name = "Voucher";


            reportFileName = "AttendanceVerificationStatus" + toDate.ToString("dd-MMM-yyyy");

            var dsLocal = GetAttendanceVerificationStatusSQL(fromDate, toDate, yesNo);


            var row = 3;

            var colLast = 1;

            int xlsCol = 1;
            int colMonth = 0;
            int colIsCorrect = 0;
            int colCreatedDate = 0;
            int colSysId = 0;
            int colCode = 0;
            int colEmployeeName = 0;
            int colDOB = 0;
            int colDOJ = 0;
            int colDOS = 0;
            int colEmployeestatus = 0;
            int colEmployeeCurrentStatus = 0;
            int colGenderID = 0;
            int colcellphnno = 0;
            int colDepartment = 0;
            int colSection = 0;
            int colSubSection = 0;
            int colLegalDesignation = 0;
            int colGivenDesignation = 0;
            int colBudgetCode = 0;
            int colPositionCode = 0;
            int colPLant = 0;
            int colAplosId = 0;
            int colDivision = 0;
            int colMBActive = 0;
            int colEmploymentType = 0;
            int colAccountGroup = 0;
            int colLinename = 0;
            int colSkilltype = 0;



            row++;

            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Month", 8); colMonth = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "IsCorrect", 10); colIsCorrect = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "CreatedDate"); colCreatedDate = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "SysId", 8); colSysId = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Code", 8); colCode = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "EmployeeName", 8); colEmployeeName = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "DOB", 8); colDOB = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "DOJ", 8); colDOJ = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "DOS", 8); colDOS = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Employeestatus", 8); colEmployeestatus = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "EmployeeCurrentStatus", 8); colEmployeeCurrentStatus = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Gender", 8); colGenderID = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "CellPhone", 8); colcellphnno = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Department", 8); colDepartment = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Section", 8); colSection = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "SubSection", 12); colSubSection = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "LegalDesignation", 8); colLegalDesignation = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "GivenDesignation", 8); colGivenDesignation = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "BudgetCode", 15); colBudgetCode = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "PositionCode", 8); colPositionCode = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Plant", 8); colPLant = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "AplosId", 8); colAplosId = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Division", 8); colDivision = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "MBActive", 8); colMBActive = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "EmploymentType", 8); colEmploymentType = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "AccountGroup", 8); colAccountGroup = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "LineName", 8); colLinename = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "SkillType", 8); colSkilltype = xlsCol; xlsCol++;
            colLast = xlsCol;

            if (dsLocal.Rows.Count > 0)
            {
                double totalTranAmount = 0;
                double totalBookCurrencyAmount = 0;
                var xRow = row;
                row++;
                for (int i = 0; i < dsLocal.Rows.Count; i++)
                {
                    reportUtility.SetText(ref sheet, row, colMonth, dsLocal.Rows[i]["Month"].ToString());
                    reportUtility.SetText(ref sheet, row, colIsCorrect, dsLocal.Rows[i]["IsCorrect"].ToString());
                    reportUtility.SetText(ref sheet, row, colCreatedDate, dsLocal.Rows[i]["CreatedDate"].ToString());
                    reportUtility.SetText(ref sheet, row, colSysId, dsLocal.Rows[i]["SysId"].ToString());
                    //sheet.Range[row, colDate].Text = dsLocal.Rows[i]["Date"].ToString();
                    reportUtility.SetText(ref sheet, row, colCode, dsLocal.Rows[i]["Code"].ToString());
                    reportUtility.SetText(ref sheet, row, colEmployeeName, dsLocal.Rows[i]["EmployeeName"].ToString());
                    reportUtility.SetText(ref sheet, row, colDOB, dsLocal.Rows[i]["DOB"].ToString());
                    reportUtility.SetText(ref sheet, row, colDOJ, dsLocal.Rows[i]["DOJ"].ToString());
                    reportUtility.SetText(ref sheet, row, colDOS, dsLocal.Rows[i]["DOS"].ToString());
                    reportUtility.SetText(ref sheet, row, colEmployeestatus, dsLocal.Rows[i]["Employeestatus"].ToString());

                    reportUtility.SetText(ref sheet, row, colEmployeeCurrentStatus, dsLocal.Rows[i]["EmployeeCurrentStatus"].ToString());
                    reportUtility.SetText(ref sheet, row, colGenderID, dsLocal.Rows[i]["GenderID"].ToString());
                    reportUtility.SetText(ref sheet, row, colcellphnno, dsLocal.Rows[i]["cellphnno"].ToString());
                    reportUtility.SetText(ref sheet, row, colDepartment, dsLocal.Rows[i]["Department"].ToString());
                    reportUtility.SetText(ref sheet, row, colSection, dsLocal.Rows[i]["Section"].ToString());//OTSBD.clsStaticInfo.dbl
                    reportUtility.SetText(ref sheet, row, colSubSection, dsLocal.Rows[i]["SubSection"].ToString());
                    reportUtility.SetText(ref sheet, row, colLegalDesignation, dsLocal.Rows[i]["LegalDesignation"].ToString());
                    reportUtility.SetText(ref sheet, row, colGivenDesignation, dsLocal.Rows[i]["GivenDesignation"].ToString());
                    reportUtility.SetText(ref sheet, row, colBudgetCode, dsLocal.Rows[i]["BudgetCode"].ToString());
                    reportUtility.SetText(ref sheet, row, colPositionCode, dsLocal.Rows[i]["PositionCode"].ToString());
                    reportUtility.SetText(ref sheet, row, colPLant, dsLocal.Rows[i]["PLant"].ToString());
                    reportUtility.SetText(ref sheet, row, colAplosId, dsLocal.Rows[i]["AplosId"].ToString());
                    reportUtility.SetText(ref sheet, row, colDivision, dsLocal.Rows[i]["Division"].ToString());
                    reportUtility.SetText(ref sheet, row, colMBActive, dsLocal.Rows[i]["MBActive"].ToString());
                    reportUtility.SetText(ref sheet, row, colEmploymentType, dsLocal.Rows[i]["EmploymentType"].ToString());
                    reportUtility.SetText(ref sheet, row, colAccountGroup, dsLocal.Rows[i]["AccountGroup"].ToString());
                    reportUtility.SetText(ref sheet, row, colLinename, dsLocal.Rows[i]["Linename"].ToString());
                    reportUtility.SetText(ref sheet, row, colSkilltype, dsLocal.Rows[i]["Skilltype"].ToString());

                    sheet.Range[row, 1, row, colLast].BorderInside(ExcelLineStyle.Hair);
                    sheet.Range[row, 1, row, colLast].BorderAround(ExcelLineStyle.Hair);
                    row++;

                }



                //sheet.UsedRange.AutofitColumns();
                // sheet[1, 2].ColumnWidth = 40;
                sheet.UsedRange.CellStyle.Font.Size = 8;
                row += 4;
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;


                sheet.Range["A1"].RowHeight = 20;
                sheet.Range["A1"].CellStyle.Font.Size = 14;
                sheet.Range["A1" + ":" + GetColumnNameForXls(colLast) + "1"].Merge();
                sheet.Range["A1" + ":" + GetColumnNameForXls(colLast) + "1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range["A1" + ":" + GetColumnNameForXls(colLast) + "1"].CellStyle.VerticalAlignment = ExcelVAlign.VAlignTop;
                sheet.Range["A1" + ":" + GetColumnNameForXls(colLast) + "1"].CellStyle.Font.Bold = true;
                sheet.Range["A1"].Text = identity.CompanyName;
                sheet.Range["A2"].RowHeight = 15;
                sheet.Range["A2"].CellStyle.Font.Size = 10;
                sheet.Range["A2" + ":" + GetColumnNameForXls(colLast) + "2"].Merge();
                sheet.Range["A2" + ":" + GetColumnNameForXls(colLast) + "2"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range["A2" + ":" + GetColumnNameForXls(colLast) + "2"].CellStyle.VerticalAlignment = ExcelVAlign.VAlignTop;
                sheet.Range["A2" + ":" + GetColumnNameForXls(colLast) + "2"].CellStyle.Font.Bold = true;
                sheet.Range["A2"].Text = "Attendance Verification Status " + " On " + fromDate.ToString("dd-MMM-yyyy") + " To " + toDate.ToString("dd-MMM-yyyy");
                //reportUtility.CompanyPlantHeader(ref sheet, colLast, "Transaction Report of " + " On " + toDate.ToString("dd-MMM-yyyy"), companyId, plantId, plantName, null);
                reportUtility.PageSetup(ref sheet, colLast, ExcelPageOrientation.Portrait);
            }

            return workbook;
        }
        private string GetColumnNameForXls(int ColumnNo)
        {
            ColumnNo = ColumnNo - 1;
            if (ColumnNo < 0)
            {
                return "";
            }

            var CharVelue1 = 0;
            var CharVelue2 = 0;
            char ch1, ch2;
            string ColumnName;
            int reminder, div;

            reminder = ColumnNo % 26;
            div = ColumnNo / 26;

            if (div == 0)
            {
                CharVelue1 = 65;
                CharVelue1 = CharVelue1 + reminder;
            }
            if (div > 0)
            {
                CharVelue1 = 65;
                CharVelue2 = 65;
                CharVelue1 = CharVelue1 + div;
                CharVelue2 = CharVelue2 + reminder;
            }

            if (CharVelue2 == 0)
            {
                ch1 = (char)CharVelue1;
                ColumnName = "" + ch1;
            }
            else
            {
                CharVelue1 = CharVelue1 - 1;
                ch1 = (char)CharVelue1;
                ch2 = (char)CharVelue2;
                ColumnName = "" + ch1 + ch2;
            }

            return ColumnName;
        }


        private DataTable GetAttendanceVerificationStatusSQL(DateTime fromDate, DateTime toDate, bool yesNo)
        {
            
            var cmdText = @"declare @fromDate varchar(20)='" + fromDate + "',@toDate varchar(20)='" + toDate + @"'
Select AC.[Month] , AC.IsCorrect , AC.CreatedDate , 
EMP.SystemId as SysId, EMP.Employeecode as Code,EMP.EmployeeName,DOB, DOJ, DOS, Employeestatus
,EmployeeCurrentStatus, 
		GenderID, cellphnno,Un.Username as Entity
, DP.StandardName as Department, SC.StandardName as Section, SBC.Id SubSectionId,SBC.StandardName as SubSection, 
x.UserName as Category,LDSG.Id LegalDegId, LDSG.StandardName as LegalDesignation, GDSG.StandardName as GivenDesignation, 
MB.Code BudgetCode,POS.Code PositionCode  , PT.Username PLant
,US.UserId AplosId  , SD.SystemId ShiftId , Dv.Username Division , MB.Active MBActive , emp.EmploymentType
,MB.Id BudgetId , AG.StandardName AccountGroup , ln.Username Linename , ln.id Lineid, POS.Skilltype
from AttendanceCorrect AC
left join EmployeeInformation emp on emp.systemid = AC.Empsystemid
LEFT JOIN MST.ManpowerBudget MB ON MB.Id = emp.BudgetCode 
left join org.Position pos on pos.Id =  mb.PositionId
left join org.division Dv on DV.Id = POS.Divisionid
left join ORG.Entity UN on UN.Id =  MB.EntityId
left join ORG.Department DP on DP.ID = POS.DepartmentId
left join ORG.Section SC on SC.Id = POS.SectionId
left join ORG.SubSection SBC on SBC.Id = POS.SubSectionId
LEFT JOIN HKP.DesignationGroup EDSGG on EDSGG.id=EMP.DesignationGroupId
LEFT JOIN hkp.Designation LDSG on LDSG.id = POS.DesignationId
LEFT JOIN HKP.LegalDesignation GDSG on GDSG.Id=EMP.LegalDesignationId
left join mst.DesignationMasterLegalDesignation dmld on dmld.LegalDesignationId = GDSG.Id
left join mst.DesignationMaster dm on dm.Id = dmld.DesignationMasterId
left join hkp.EmployeeCategory x on x.Id=dm.EmployeeCategoryId
left join sec.[User] US on US.EmployeeId = emp.SystemId
left join hkp.EmployeeMobileAppsAuthorization EMA on EMA.EmployeeId = emp.SystemId
left join ShiftDefination SD on SD.SystemId = MB.ShiftDefinationid
left join org.plant PT on PT.Id = emp.PlantId
left join [dbo].[AccountsGroup] AG on AG.Id = MB.AccountsGroupId
left join org.line ln on ln.id = mb.Lineid
where AC.CreatedDate between DATEADD(dd, DATEDIFF(dd, 0, '" + fromDate + "'), 0) AND DATEADD(dd, DATEDIFF(dd, 0, '" + toDate + "'), 0)   ";
            return _sqlRepository.GetDataTable(cmdText);
        }

        [HttpPost, Authorize]
        public ActionResult GetDailyAttdnReportData(string date, string empCatId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                DataTable dtTask = null;
                dtTask = GetDailyAttReportData(date, identity.PlantId, empCatId);
                var jsondata = Json(CustomJsonResultService.DataTableToJson(dtTask), JsonRequestBehavior.AllowGet);
                jsondata.MaxJsonLength = int.MaxValue;
                return jsondata;

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public DataTable GetDailyAttReportData(string date, string plantId, string empCatId)
        {
            string strSql = @"DECLARE @FromDate DATE = DATEADD(DAY, -1, CAST('"+ date + @"' AS DATE));
DECLARE @ToDate   DATE = CAST(GETDATE() AS DATE);
DECLARE @ShiftColumns NVARCHAR(MAX);
DECLARE @SQL NVARCHAR(MAX);
SELECT @ShiftColumns =
STUFF
(
    (
        SELECT
            ', SUM(CASE WHEN A.ShiftName = ''' + X.ShiftName + '''THEN A.SkilledPresent ELSE 0 END) AS ' + QUOTENAME(X.ShiftName)
        FROM
        (
            SELECT DISTINCT ShiftDefinationName AS ShiftName FROM dbo.ShiftDefination WHERE PlantId = '" + plantId + @"' AND IsActive = 1 AND ShiftDefinationName IS NOT NULL
        ) X
        ORDER BY X.ShiftName FOR XML PATH(''), TYPE ).value('.', 'NVARCHAR(MAX)'), 1, 1, ''
);
SET @SQL = N' 
;WITH A AS
(
    SELECT APD.WorkDate, APD.EmpSystemId, APD.BudgetId, ShiftDefinationID = MB.ShiftDefinationID, E.UserName AS Entity, E.Id AS EntityId, S.UserName AS Section,
        CASE WHEN APD.ActualBudgetCode IS NULL THEN MB.Code ELSE APD.ActualBudgetCode END AS FinalBudgetCode, EI.LegalDesignationId, EI.EmploymentType,
        CASE WHEN EI.DOJ IS NOT NULL THEN DATEDIFF(DAY, EI.DOJ, APD.WorkDate) ELSE NULL END AS Tenure,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0 THEN 1 ELSE 0 END AS Present,
        CASE WHEN ISNULL(APD.WeekOffValue,0) > 0 THEN 1 ELSE 0 END AS WeekOff,
        CASE WHEN ISNULL(APD.PresentValue,0)  + ISNULL(APD.LateValue,0) > 0 AND EI.EmploymentType = ''Contractual'' THEN 1 ELSE 0 END AS Contractor,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0  AND DATEDIFF(DAY, EI.DOJ, APD.WorkDate) > 45 THEN 1 ELSE 0 END AS Trainee_Above45,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0  AND DATEDIFF(DAY, EI.DOJ, APD.WorkDate) BETWEEN 22 AND 45 THEN 1 ELSE 0 END AS Trainee_22to45,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0  AND DATEDIFF(DAY, EI.DOJ, APD.WorkDate) <= 21 THEN 1 ELSE 0 END AS Trainee_Below21,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0  THEN 1 ELSE 0 END AS TotalTrainee,
        CASE WHEN ISNULL(APD.PresentValue,0) + ISNULL(APD.LateValue,0) > 0 AND ISNULL(EI.EmploymentType,'''') <> ''Contractual'' THEN 1 ELSE 0 END AS SkilledPresent
    FROM dbo.AttdnProcessData APD
    LEFT JOIN MST.ManpowerBudget MB ON APD.BudgetId = MB.Id
    INNER JOIN ORG.Entity E ON MB.EntityId = E.Id AND E.PlantId = APD.PlantId
    LEFT JOIN ORG.Position P ON MB.PositionId = P.Id
    LEFT JOIN ORG.Section S ON P.SectionId = S.Id
    LEFT JOIN EmployeeInformation EI ON APD.EmpSystemId = EI.SystemId
 LEFT JOIN MST.DesignationMaster DM ON Dm.DesignationId=EI.GivenDesignationId
 LEFT JOIN HKP.EmployeeCategory EC ON EC.Id=DM.EmployeeCategoryId
    WHERE APD.WorkDate >= @FromDate AND APD.WorkDate < DATEADD(DAY,1,@ToDate) AND APD.PlantId = ''" + plantId + @"'' AND EC.Id=''"+ empCatId+ @"''
),
EMP AS
(
    SELECT A.WorkDate,A.EmpSystemId,A.EntityId,A.Entity,A.Section,A.Present,A.WeekOff,A.Contractor,A.TotalTrainee,A.SkilledPresent,A.Trainee_Above45,A.Trainee_22to45,A.Trainee_Below21,SD.ShiftDefinationName AS ShiftName
    FROM A
    LEFT JOIN dbo.ShiftDefination SD ON SD.SystemId = A.ShiftDefinationID AND SD.PlantId = ''" + plantId + @"'' AND SD.IsActive = 1
),
D AS
(
    SELECT MB.EntityId,S.UserName AS Section,SUM(ISNULL(MB.Deployment,0)) AS Deployment
    FROM MST.ManpowerBudget MB
    LEFT JOIN ORG.Entity E ON MB.EntityId = E.Id
    LEFT JOIN ORG.Position P ON MB.PositionId = P.Id
    LEFT JOIN ORG.Section S ON P.SectionId = S.Id
    INNER JOIN ORG.Division DV ON P.DivisionId = DV.Id
       AND DV.UserName = ''Yarn'' WHERE MB.Active = 1 AND E.PlantId = ''" + plantId+@"'' 
       GROUP BY MB.EntityId,S.UserName
),
W AS
(
    SELECT WorkDate,EntityId,Section,SUM(WeekOff) AS WeekOff
    FROM EMP WHERE WeekOff = 1
    GROUP BY WorkDate,EntityId,Section
)
SELECT
    CONVERT(VARCHAR(10), A.WorkDate, 105) AS WorkDate,A.Entity,A.Section,ISNULL(D.Deployment,0) AS Deployment,ISNULL(W.WeekOff,0) AS WeekOff,
    ' + @ShiftColumns + ', SUM(A.SkilledPresent) AS SkilledPresent,ISNULL(D.Deployment,0) - SUM(A.Present) AS Gap, SUM(A.Contractor) AS Contractor,
    SUM(A.Trainee_Above45) AS Trainee_Above45, SUM(A.Trainee_22to45) AS Trainee_22to45, SUM(A.Trainee_Below21) AS Trainee_Below21,
    SUM(A.TotalTrainee) AS TotalTrainee, SUM(A.Present) AS TotalPresent
FROM EMP A
LEFT JOIN D ON D.EntityId = A.EntityId AND ISNULL(D.Section,'''') = ISNULL(A.Section,'''')
LEFT JOIN W ON W.WorkDate = A.WorkDate AND W.EntityId = A.EntityId AND ISNULL(W.Section,'''') = ISNULL(A.Section,'''')
GROUP BY A.WorkDate,A.EntityId,A.Entity, A.Section,D.Deployment,W.WeekOff
ORDER BY A.WorkDate,A.EntityId,A.Section
';
EXEC sp_executesql
    @SQL,
    N'@FromDate DATE, @ToDate DATE',
    @FromDate = @FromDate,
    @ToDate   = @ToDate;";
            return _sqlRepository.GetDataTable(strSql);

        }

        [HttpPost, Authorize]
        public ActionResult GetDailyGraphData(Dictionary<string, string> parameters, string fdate, string tdate)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                DataTable dtTask = null;
                dtTask = GetDailyGraphReportData(parameters, fdate,tdate, identity.PlantId);
                var jsondata = Json(CustomJsonResultService.DataTableToJson(dtTask), JsonRequestBehavior.AllowGet);
                jsondata.MaxJsonLength = int.MaxValue;
                return jsondata;

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public DataTable GetDailyGraphReportData(Dictionary<string, string> parameters, string fdate, string tdate, string plantId)
        {
            string strSql = @"DECLARE @PlantId VARCHAR(10) = '"+ plantId + @"';
DECLARE @FromDate DATE = '"+fdate+@"';
DECLARE @ToDate   DATE = '"+tdate+ @"';
 
;WITH
-- ============================================================
-- 1. REPORT DATES
-- ============================================================
Dates AS
(
    SELECT @FromDate AS ReportDate 
    UNION ALL 
    SELECT DATEADD(DAY, 1, ReportDate) FROM Dates
    WHERE ReportDate < @ToDate
),
 
-- ============================================================
-- 2. ELIGIBLE BUDGETS
-- ============================================================
EligibleBudget AS
(
    SELECT MB.Id AS BudgetId
    FROM MST.ManpowerBudget MB
    INNER JOIN ORG.Position PR ON PR.Id = MB.PositionId
    WHERE EXISTS
    (
        SELECT 1 FROM EmployeeInformation E
        WHERE E.BudgetCode = MB.Id AND E.PlantId = @PlantId
    )
   
AND mb.ShiftDefinationId IN(" + parameters["ShiftId"] + @") 
AND PR.PositionCategory IN(" + parameters["PositionCategory"] + @") 
AND MB.EntityId IN(" + parameters["EntityId"] + @")
AND PR.SectionId IN(" + parameters["SectionId"] + @")
AND PR.SubSectionId IN(" + parameters["SubSectionId"] + @")
AND PR.DepartmentId IN(" + parameters["DepartmentId"] + @")
),
 
-- ============================================================
-- 3. ELIGIBLE EMPLOYEES
-- ============================================================
EligibleEmployees AS
(
    SELECT E.SystemId,E.BudgetCode,E.DOJ,E.DOS,E.EmployeeStatus,E.EmploymentType,E.GivenDesignationId
    FROM EmployeeInformation E
    INNER JOIN EligibleBudget EB ON EB.BudgetId = E.BudgetCode
    WHERE E.PlantId = @PlantId
AND E.EmploymentType IN(" + parameters["EmploymentType"] + @")
),
 
-- ============================================================
-- 4. ACTUAL ACTIVE EMPLOYEES
-- ============================================================
ActualActive AS
(
    SELECT DT.ReportDate,COUNT(DISTINCT E.SystemId) AS ActualActiveCount
    FROM Dates DT
    INNER JOIN EligibleEmployees E ON E.DOJ <= DT.ReportDate
       AND (E.EmployeeStatus <> 'Separated' OR E.DOS IS NULL OR E.DOS > DT.ReportDate)
    GROUP BY DT.ReportDate
),
 
-- ============================================================
-- 5. JOINED AND LEFT
-- ============================================================
Movement AS
(
    SELECT DT.ReportDate, COUNT(DISTINCT CASE
            WHEN CAST(E.DOJ AS DATE) = DT.ReportDate
            THEN E.SystemId
        END) AS JoinedCount, 
        COUNT(DISTINCT CASE
            WHEN CAST(E.DOS AS DATE) = DT.ReportDate
            THEN E.SystemId
        END) AS LeftCount 
    FROM Dates DT
    CROSS JOIN EligibleEmployees E
    WHERE CAST(E.DOJ AS DATE) = DT.ReportDate OR CAST(E.DOS AS DATE) = DT.ReportDate
    GROUP BY DT.ReportDate
),
 
-- ============================================================
-- 6. TBS AND LONG ABSENTEEISM
-- ============================================================
CurrentStatusEmp AS
(
    SELECT
        DT.ReportDate,
            COUNT(DISTINCT CASE
            WHEN A.EmployeeCurrentStatus = 'TBS'
            THEN A.EmpSystemID
             END) AS TBSCount, 
        COUNT(DISTINCT CASE
            WHEN A.EmployeeCurrentStatus = 'LONG ABSENTEEISM'
            THEN A.EmpSystemID
        END) AS LongAbsenteeismCount
 
    FROM Dates DT
    INNER JOIN AttdnProcessData A
        ON A.WorkDate >= DT.ReportDate
       AND A.WorkDate < DATEADD(DAY, 1, DT.ReportDate)
       AND A.PlantId = @PlantId
    INNER JOIN EligibleEmployees E  ON E.SystemId = A.EmpSystemID
       AND E.DOJ <= DT.ReportDate
       AND(E.EmployeeStatus <> 'Separated' OR E.DOS IS NULL OR E.DOS > DT.ReportDate)
    GROUP BY DT.ReportDate
),
 
-- ============================================================
-- 7. NET DEPLOYMENT
-- Exclude TBS / Long Absenteeism only when not punched
-- ============================================================
NetDeployment AS
(
    SELECT
        DT.ReportDate, COUNT(DISTINCT E.SystemId) AS NetDeploymentCount
 
    FROM Dates DT
    INNER JOIN EligibleEmployees E ON E.DOJ <= DT.ReportDate
       AND (E.EmployeeStatus <> 'Separated' OR E.DOS IS NULL OR E.DOS > DT.ReportDate)
 
    WHERE NOT EXISTS
    (
        SELECT 1  FROM AttdnProcessData A
        WHERE A.EmpSystemID = E.SystemId
          AND A.PlantId = @PlantId
          AND A.WorkDate >= DT.ReportDate
          AND A.WorkDate < DATEADD(DAY, 1, DT.ReportDate)
          AND ISNULL(A.EmployeeCurrentStatus, '') IN ('TBS','LONG ABSENTEEISM')
          AND A.InTime IS NULL
    )
 
    GROUP BY DT.ReportDate
),
 
-- ============================================================
-- 8. DAILY ATTENDANCE
-- ============================================================
DailyAttendance AS
(
    SELECT DT.ReportDate, 
        COUNT(DISTINCT CASE
            WHEN A.ProcessFinalDayStatus IN ('P','L','HDP','HWP','SDP')
            THEN A.EmpSystemID
        END) AS PresentCount, 
        COUNT(DISTINCT CASE
            WHEN A.ProcessFinalDayStatus = 'A'
            THEN A.EmpSystemID
        END) AS AbsentCount, 
        COUNT(DISTINCT CASE
            WHEN A.ProcessFinalDayStatus IN ('CL','ML','PL','LWP')
            THEN A.EmpSystemID
        END) AS LeaveCount, 
        COUNT(DISTINCT CASE
            WHEN A.ProcessFinalDayStatus = 'W'
            THEN A.EmpSystemID
        END) AS WeekoffCount
 
    FROM Dates DT
    INNER JOIN AttdnProcessData A  ON A.WorkDate >= DT.ReportDate
       AND A.WorkDate < DATEADD(DAY, 1, DT.ReportDate)
       AND A.PlantId = @PlantId
 
    INNER JOIN EligibleEmployees E ON E.SystemId = A.EmpSystemID
       AND E.DOJ <= DT.ReportDate
       AND (E.EmployeeStatus <> 'Separated' OR E.DOS IS NULL OR E.DOS > DT.ReportDate) 
    WHERE ISNULL(A.EmployeeCurrentStatus, '') NOT IN ('TBS','LONG ABSENTEEISM') OR A.InTime IS NOT NULL 
    GROUP BY DT.ReportDate
),
 
-- ============================================================
-- 9. DAILY SUMMARY
-- ============================================================
DailySummary AS
(
    SELECT
        DT.ReportDate, 
        ISNULL(AA.ActualActiveCount, 0) AS ActualActiveCount,
        ISNULL(ND.NetDeploymentCount, 0) AS NetDeploymentCount, 
        ISNULL(M.JoinedCount, 0) AS JoinedCount,
        ISNULL(M.LeftCount, 0) AS LeftCount, 
        ISNULL(CS.TBSCount, 0) AS TBSCount,
        ISNULL(CS.LongAbsenteeismCount, 0) AS LongAbsenteeismCount, 
        ISNULL(DA.PresentCount, 0) AS PresentCount,
        ISNULL(DA.AbsentCount, 0) AS AbsentCount,
        ISNULL(DA.LeaveCount, 0) AS LeaveCount,
        ISNULL(DA.WeekoffCount, 0) AS WeekoffCount
 
    FROM Dates DT 
    LEFT JOIN ActualActive AA ON AA.ReportDate = DT.ReportDate 
    LEFT JOIN NetDeployment ND ON ND.ReportDate = DT.ReportDate 
    LEFT JOIN Movement M ON M.ReportDate = DT.ReportDate 
    LEFT JOIN CurrentStatusEmp CS ON CS.ReportDate = DT.ReportDate 
    LEFT JOIN DailyAttendance DA ON DA.ReportDate = DT.ReportDate
)
 
-- ============================================================
-- 10. FINAL OUTPUT
-- ============================================================
SELECT
    FORMAT(DS.ReportDate,'dd-MMM-yyyy')ReportDate,  V.Particular, V.EmployeeCount, V.Denominator, 
    CAST
    (
        CASE
            WHEN V.Denominator = 0 THEN 0
            ELSE V.EmployeeCount * 100.0 / V.Denominator
        END
        AS DECIMAL(10,2)
    ) AS Percentage
 
FROM DailySummary DS
 
CROSS APPLY
(
    VALUES
    (
        'Present',
        DS.PresentCount,
        CAST(DS.NetDeploymentCount AS DECIMAL(18,2)),
        1
    ),
    (
        'Absent',
        DS.AbsentCount,
        CAST(DS.NetDeploymentCount AS DECIMAL(18,2)),
        2
    ),
    (
        'Leave',
        DS.LeaveCount,
        CAST(DS.NetDeploymentCount AS DECIMAL(18,2)),
        3
    ),
    (
        'Weekoff',
        DS.WeekoffCount,
        CAST(DS.NetDeploymentCount AS DECIMAL(18,2)),
        4
    ),
    (
        'TBS',
        DS.TBSCount,
        CAST(DS.ActualActiveCount AS DECIMAL(18,2)),
        5
    ),
    (
        'LongAbsenteeism',
        DS.LongAbsenteeismCount,
        CAST(DS.ActualActiveCount AS DECIMAL(18,2)),
        6
    ),
    (
        'Joined',
        DS.JoinedCount,
        CAST
        (
            (
                DS.ActualActiveCount
                - DS.JoinedCount
                + DS.LeftCount
                + DS.ActualActiveCount
            ) / 2.0
            AS DECIMAL(18,2)
        ),
        7
    ),
    (
        'Left',
        DS.LeftCount,
        CAST
        (
            (
                DS.ActualActiveCount
                - DS.JoinedCount
                + DS.LeftCount
                + DS.ActualActiveCount
            ) / 2.0
            AS DECIMAL(18,2)
        ),
        8
    )
) V
(
    Particular,
    EmployeeCount,
    Denominator,
    SortOrder
)
 
ORDER BY
    DS.ReportDate,
    V.SortOrder
 
OPTION (MAXRECURSION 0);";
            return _sqlRepository.GetDataTable(strSql);

        }

        #region OperationStatus

        public ActionResult OperationStatus()
        {
            return View();
        }

        [Authorize, HttpGet]
        public JsonResult GetCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,DataName AS Text FROM [dbo].[operationstatusSetting]"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDataDisplayUserNames(string tabName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            return Json(employeeProfile.GetDataDisplayUsers(tabName), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ContentResult GetOSMasterDataList(string userName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var ser = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            return Content(ser.Serialize(employeeProfile.GetOS1MasterGrid(userName)), "application/json");
        }

         

        [HttpGet, Authorize]
        public ActionResult GetOSMasterCboList()
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var data = employeeProfile.GetOSMasterColumnList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

       

        [HttpPost, Authorize]
        public ContentResult GetOS2DataList(string userName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();

            var ser = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            return Content(ser.Serialize(employeeProfile.GetOS2Grid(userName)), "application/json");
        }

        [HttpGet, Authorize]
        public ActionResult GetOS2CboList()
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var data = employeeProfile.GetOS2ColumnList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ContentResult GetOS2SecondDataList(string userName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();

            var data = employeeProfile.GetOS2SecondGrid(userName);
            string jsonData = JsonConvert.SerializeObject(data);
            return Content(jsonData, "application/json");
        }

       


        [HttpGet, Authorize]
        public ActionResult GetOS2SecondCboList()
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var data = employeeProfile.GetOS2SecondColumnList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

         
        [HttpPost, Authorize]
        public ContentResult GetProductionDataList(string userName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();

            //var ser = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            //return Content(ser.Serialize(employeeProfile.GetProductionData(userName)), "application/json");

            var data = employeeProfile.GetProductionGrid(userName);
            string jsonData = JsonConvert.SerializeObject(data);
            return Content(jsonData, "application/json");
        }


        [HttpGet, Authorize]
        public ActionResult GetProductionCboList()
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var data = employeeProfile.GetProductionColumnList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ContentResult GetWorkCenterDataList(string userName)
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();

            var ser = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            return Content(ser.Serialize(employeeProfile.GetWorkCenterGrid(userName)), "application/json");
        }

        

        [HttpGet, Authorize]
        public ActionResult GetWorkCenterCboList()
        {
            EmployeeProfile employeeProfile = new EmployeeProfile();
            var data = employeeProfile.GetWorkCenterColumnList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetDataList(string column, string value, string entryType)
        {
            string strkey = "1=1";
            // column comes from the browser, so only known column names are allowed into the SQL text
            string[] allowedColumns = new string[] { "Id", "DataName", "ColumnName", "Operator", "OperatorValue", "RepeatValue", "TypeText" };
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false && Array.IndexOf(allowedColumns, column) >= 0)
                strkey = column + " like '%" + SqlEsc(value) + "%'";

            string sql = @"select top 100 * from (SELECT TT.*,CAST(NULL AS varchar(1)) TypeText /* TODO: join lookup table */,CONVERT(varchar(8),TT.StartTime,108) StartTimeText FROM [dbo].[operationstatusSetting] TT) AS TEMP WHERE " + strkey + " order by Id";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public JsonResult CreateOperationStatusSetting(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from [dbo].[operationstatusSetting] where Id='" + SqlEsc(data["Id"]) + "'", out dsMaster, false, "1");

                string _Id = "";

                ConvertTimeFields(data);

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    // Id is an IDENTITY column: SQL Server generates it, so it is not sent with the new row
                    data.Remove("Id");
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

                return Json(new { Error = false, Data = data, Message = smg });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public ActionResult DeleteOperationStatusSetting(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [dbo].[operationstatusSetting] where Id='" + SqlEsc(id) + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost, Authorize]
        public ActionResult GetColumnControlDataList(string column, string value, string entryType)
        {
            string strkey = "1=1";
            // column comes from the browser, so only known column names are allowed into the SQL text
            string[] allowedColumns = new string[] { "Id", "DataName", "ColumnName", "UserName"};
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false && Array.IndexOf(allowedColumns, column) >= 0)
                strkey = column + " like '%" + SqlEsc(value) + "%'";

            string sql = @"select top 100 * from (SELECT TT.* FROM [dbo].[OperationstatusColumnDisplay] TT) AS TEMP WHERE " + strkey + " order by Id";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult CreateOperationStatusColumnControl(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from [dbo].[OperationstatusColumnDisplay] where Id='" + SqlEsc(data["Id"]) + "'", out dsMaster, false, "1");

                string _Id = "";


                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    data.Remove("Id");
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

                return Json(new { Error = false, Data = data, Message = smg });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public ActionResult DeleteOperationStatusColumnControl(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [dbo].[OperationstatusColumnDisplay] where Id='" + SqlEsc(id) + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Time columns arrive from the browser as "HH:mm" text; the DataTable needs a TimeSpan (DBNull when empty)
        private static readonly string[] TimeColumns = new string[] { "StartTime" };

        private static void ConvertTimeFields(Dictionary<string, object> data)
        {
            foreach (string col in TimeColumns)
            {
                object raw;
                if (!data.TryGetValue(col, out raw))
                    continue;

                string txt = Convert.ToString(raw);
                if (string.IsNullOrWhiteSpace(txt))
                {
                    data[col] = DBNull.Value;
                    continue;
                }

                TimeSpan ts;
                if (!TimeSpan.TryParse(txt, out ts))
                    throw new Exception(col + " must be a valid time (HH:mm)");
                data[col] = ts;
            }
        }

        private static string SqlEsc(object value)
        {
            return Convert.ToString(value).Replace("'", "''");
        }

        // =====================================================================
        //  ExportController: যেকোনো গ্রিডের ডাটা একটাই মেথডে পাঠালে Excel (.xlsx) ডাউনলোড হয়
        //
        //  - ৫টা ট্যাবের (Master, OS2.1, OS2.2, Production, WC) সব বাটন এই একই মেথড কল করবে।
        //  - ক্লায়েন্ট যে রো ও কলাম পাঠাবে, ঠিক সেটাই Excel-এ যাবে (গ্রিডে যা দেখছেন তা-ই)।
        //  - Syncfusion XlsIO ব্যবহার করা হয়েছে (আপনার আপলোড স্ক্রিনগুলোর মতো)।
        //
        //  লাগবে (using):
        //    System, System.Collections.Generic, System.Data, System.Globalization, System.IO,
        //    System.Linq, System.Text, System.Text.RegularExpressions, System.Web.Mvc,
        //    System.Web.Script.Serialization (System.Web.Extensions রেফারেন্স), Syncfusion.XlsIO
        //
        //  আপনার অন্য কন্ট্রোলারগুলো কোনো base controller থেকে inherit করলে `: Controller` এর জায়গায় সেটা দিন।
        //
        //  বড় ডেটার জন্য web.config-এ সীমা বাড়ান (নিচের মান ২০০ MB):
        //    <system.web>
        //      <httpRuntime maxRequestLength="204800" executionTimeout="300" />
        //    </system.web>
        //    <system.webServer>
        //      <security><requestFiltering>
        //        <requestLimits maxAllowedContentLength="209715200" />
        //      </requestFiltering></security>
        //    </system.webServer>
        // =====================================================================

        public class ExportColumn
        {
            public string Field { get; set; }   // ডেটার প্রপার্টির নাম
            public string Title { get; set; }   // Excel হেডারে যা দেখাবে (খালি থাকলে Field)
        }

        public class ExportRequest
        {
            public string FileName { get; set; }
            public string SheetName { get; set; }
            public List<ExportColumn> Columns { get; set; }              // না দিলে প্রথম রো-এর key থেকে হবে
            public List<Dictionary<string, object>> Rows { get; set; }
        }

        private const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        private const int MaxRows = 1000000;     // Excel-এর সীমা ১,০৪৮,৫৭৬
        private const int MaxColumns = 500;
        private const int MaxCellChars = 32000;  // Excel সেলের সীমা ৩২,৭৬৭

        // ---------------------------------------------------------------
        //  একটাই মেথড: POST JSON { fileName, sheetName, columns:[{field,title}], rows:[{...}] }
        // ---------------------------------------------------------------
        [HttpPost, Authorize]
        public ActionResult ExportToExcel()
        {
            try
            {
                string json;
                using (var sr = new StreamReader(Request.InputStream, Encoding.UTF8))
                    json = sr.ReadToEnd();

                var ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                ExportRequest req = ser.Deserialize<ExportRequest>(json);

                if (req == null || req.Rows == null || req.Rows.Count == 0)
                    return ExportError(400, "Export করার মতো কোনো ডেটা পাওয়া যায়নি।");
                if (req.Rows.Count > MaxRows)
                    return ExportError(400, "রো সংখ্যা অনেক বেশি (সর্বোচ্চ " + MaxRows + ")। ফিল্টার করে আবার চেষ্টা করুন।");

                // কলাম ঠিক করা: না দিলে প্রথম রো-এর key; "$" দিয়ে শুরু হওয়া ফিল্ড (যেমন $$hashKey) বাদ
                var cols = (req.Columns ?? new List<ExportColumn>())
                    .Where(c => c != null && !string.IsNullOrWhiteSpace(c.Field) && !c.Field.StartsWith("$"))
                    .ToList();
                if (cols.Count == 0)
                    cols = req.Rows[0].Keys.Where(k => !k.StartsWith("$"))
                              .Select(k => new ExportColumn { Field = k, Title = k }).ToList();
                if (cols.Count == 0)
                    return ExportError(400, "কোনো কলাম পাওয়া যায়নি।");
                if (cols.Count > MaxColumns)
                    cols = cols.Take(MaxColumns).ToList();

                byte[] bytes = BuildWorkbook(req, cols);
                string fileName = SafeFileName(req.FileName);
                return File(bytes, XlsxContentType, fileName);
            }
            catch (Exception ex)
            {
                return ExportError(500, "Excel তৈরি করতে সমস্যা: " + ex.Message);
            }
        }

        // ---------------------------------------------------------------
        //  Excel বানানো
        // ---------------------------------------------------------------
        private byte[] BuildWorkbook(ExportRequest req, List<ExportColumn> cols)
        {
            // ১) প্রতিটা কলামের টাইপ ঠিক করে টাইপড DataTable বানানো (সংখ্যা সংখ্যা, তারিখ তারিখ, বাকি টেক্সট)
            var dt = new DataTable();
            var hasTime = new bool[cols.Count];
            for (int c = 0; c < cols.Count; c++)
            {
                bool ht;
                Type t = DetectType(req.Rows, cols[c].Field, out ht);
                hasTime[c] = ht;
                dt.Columns.Add("c" + c, t);   // সাধারণ নাম, যাতে ডুপ্লিকেট/বিশেষ অক্ষরে সমস্যা না হয়
            }

            dt.BeginLoadData();
            foreach (var row in req.Rows)
            {
                var arr = new object[cols.Count];
                for (int c = 0; c < cols.Count; c++)
                {
                    object v;
                    row.TryGetValue(cols[c].Field, out v);
                    arr[c] = ConvertValue(v, dt.Columns[c].DataType);
                }
                dt.Rows.Add(arr);
            }
            dt.EndLoadData();

            // ২) Syncfusion XlsIO দিয়ে ফাইল
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Excel2013;
                IWorkbook workbook = application.Workbooks.Create(1);
                IWorksheet sheet = workbook.Worksheets[0];
                sheet.Name = SafeSheetName(req.SheetName);

                int colCount = cols.Count;
                int lastRow = dt.Rows.Count + 1;

                // হেডার
                for (int c = 0; c < colCount; c++)
                {
                    string title = string.IsNullOrWhiteSpace(cols[c].Title) ? cols[c].Field : cols[c].Title;
                    sheet[1, c + 1].Text = title;
                }
                IRange header = sheet.Range[1, 1, 1, colCount];
                header.CellStyle.Font.Bold = true;
                header.CellStyle.Font.Color = ExcelKnownColors.White;
                header.CellStyle.Color = System.Drawing.Color.FromArgb(27, 32, 56);
                header.WrapText = true;
                header.RowHeight = 23;

                // ডেটা (টাইপসহ)
                sheet.ImportDataTable(dt, false, 2, 1);

                // তারিখের ফরম্যাট
                for (int c = 0; c < colCount; c++)
                {
                    if (dt.Columns[c].DataType == typeof(DateTime))
                        sheet.Range[2, c + 1, lastRow, c + 1].NumberFormat = hasTime[c] ? "dd-mmm-yyyy hh:mm" : "dd-mmm-yyyy";
                }

                // প্রথম রো ফ্রিজ + ফিল্টার + কলামের প্রস্থ (প্রথম ২০০ রো দেখে, সর্বোচ্চ ৫০)
                sheet.Range["A2"].FreezePanes();
                sheet.AutoFilters.FilterRange = sheet.Range[1, 1, lastRow, colCount];
                sheet.Range[1, 1, Math.Min(lastRow, 200), colCount].AutofitColumns();
                for (int c = 1; c <= colCount; c++)
                {
                    if (sheet.Range[1, c].ColumnWidth > 50) sheet.Range[1, c].ColumnWidth = 50;
                    if (sheet.Range[1, c].ColumnWidth < 8) sheet.Range[1, c].ColumnWidth = 8;
                }

                using (var ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);
                    workbook.Close();
                    return ms.ToArray();
                }
            }
        }

        // ---------------------------------------------------------------
        //  টাইপ ও মান
        // ---------------------------------------------------------------
        private static readonly Regex IsoDate = new Regex(
            @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})?$", RegexOptions.Compiled);
        private static readonly Regex MsDate = new Regex(
            @"^/Date\((-?\d+)([+-]\d{4})?\)/$", RegexOptions.Compiled);

        private static bool IsNum(object v)
        {
            return v is byte || v is sbyte || v is short || v is ushort || v is int || v is uint ||
                   v is long || v is ulong || v is decimal || v is double || v is float;
        }

        // "2026-12-14T00:00:00" বা "/Date(1234567890000)/" হলে তারিখ
        private static bool TryParseDate(object v, out DateTime d)
        {
            d = default(DateTime);
            var s = v as string;
            if (s == null) return false;

            if (IsoDate.IsMatch(s))
            {
                if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out d)) return false;
                if (d.Kind == DateTimeKind.Utc) d = d.ToLocalTime();
                return true;
            }

            var m = MsDate.Match(s);
            if (m.Success)
            {
                long ms;
                if (!long.TryParse(m.Groups[1].Value, out ms)) return false;
                d = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(ms).ToLocalTime();
                return true;
            }
            return false;
        }

        private static Type DetectType(List<Dictionary<string, object>> rows, string field, out bool hasTime)
        {
            bool allNum = true, allDate = true, allBool = true, any = false;
            hasTime = false;

            foreach (var r in rows)
            {
                object v;
                if (!r.TryGetValue(field, out v) || v == null) continue;
                var s = v as string;
                if (s != null && s.Length == 0) continue;

                any = true;
                if (!IsNum(v)) allNum = false;
                if (!(v is bool)) allBool = false;

                DateTime d;
                if (TryParseDate(v, out d)) { if (d.TimeOfDay != TimeSpan.Zero) hasTime = true; }
                else allDate = false;

                if (!allNum && !allBool && !allDate) break;
            }

            if (!any) return typeof(string);
            if (allNum) return typeof(double);
            if (allBool) return typeof(bool);
            if (allDate) return typeof(DateTime);
            return typeof(string);
        }

        private static object ConvertValue(object v, Type t)
        {
            if (v == null) return DBNull.Value;
            var s = v as string;
            if (s != null && s.Length == 0 && t != typeof(string)) return DBNull.Value;

            if (t == typeof(double)) return Convert.ToDouble(v, CultureInfo.InvariantCulture);
            if (t == typeof(bool)) return (bool)v;
            if (t == typeof(DateTime))
            {
                DateTime d;
                return TryParseDate(v, out d) ? (object)d : DBNull.Value;
            }

            // টেক্সট কলাম
            string text;
            if (s != null) text = s;
            else if (v is bool) text = ((bool)v) ? "Yes" : "No";
            else if (v is IFormattable) text = ((IFormattable)v).ToString(null, CultureInfo.InvariantCulture);
            else text = Convert.ToString(v, CultureInfo.InvariantCulture);

            if (text != null && text.Length > MaxCellChars) text = text.Substring(0, MaxCellChars);
            return text;
        }

        // ---------------------------------------------------------------
        //  নাম ও এরর
        // ---------------------------------------------------------------
        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) name = "Export";
            name = Regex.Replace(name.Trim(), @"[^\w\.\- ]", "_");
            if (!name.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) name += ".xlsx";
            return name;
        }

        private static string SafeSheetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) name = "Data";
            name = Regex.Replace(name.Trim(), @"[\\/\?\*\[\]:]", "_");
            return name.Length > 31 ? name.Substring(0, 31) : name;
        }

        private ActionResult ExportError(int status, string message)
        {
            Response.StatusCode = status;
            Response.TrySkipIisCustomErrors = true;
            return Json(new { Error = true, Message = message });
        }


        #endregion



        [HttpGet, Authorize]
        public ActionResult GetEmployeeIssuesData()
        {
            try
            {
                var sql = @"select EI.EmployeeCode,EI.EmployeeName,EDI.IssueType AS Issue,EIS.Remarks,EIRP.EmployeeName ResponsiblePerson,EIS.AddedDate AS IssueRaiseDate,EIS.updatedate AS IssueResolveDate,EIS.Status from EmployeeIssues EIS 
left join EmployeeInformation EI on EI.SystemId=EIS.EmployeeId
left join EmployeeInformation EIRP on EIRP.SystemId=EIS.ResponsiblePersonId
left join EmployeeDailyIssue EDI on EDI.Id=EIS.IssueId
Where EI.EmployeeStatus='Active'";
                var jsondata = Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
                jsondata.MaxJsonLength = int.MaxValue;
                return jsondata;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

       

    }
}
