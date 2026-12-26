using Aplos.Controllers;
using Aplos.Properties;
using Library.Core;
using Library.Crosscutting.Security;
using Library.Data;
using Library.Data.Sql;
using Library.Model.Employees;
using Library.Service.Employees;
using Library.Service.Helpers;
using Newtonsoft.Json;
using OTSBD;
using Syncfusion.XlsIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Aplos.HumanResource;
using bplib;
using Library.Model.HumanResources;
using Library.Model.Enums;
using System.Linq;
using Library.Service.HumanResources.Profile;
using System.Globalization;

namespace Aplos.Areas.Employees.Controllers
{
    public class EmployeeInformationController : BaseController
    {
        #region Constructor

        private readonly IEmployeeInformationService _employeeInformationService;
        private readonly IPreRecruitmentEmployeeService _preRecruitmentEmployeeService;
        private readonly IEmployeeResponsiblePersonService _employeeResponsiblePersonService;
        private readonly IEmployeeProfileService _employeeProfileService;
        private readonly IEmpReferenceInformationService _empReferenceInformationService;
        private readonly IEmpAcademicQualificationInformationService _empAcademicQualificationInformationService;
        private readonly IEmpExperienceInformationService _empExperienceInformationService;
        private readonly IEmpTrainingInformationService _empTrainingInformationService;
        private readonly IEmployeeDocumentService _employeeDocumentService;
        private readonly ISqlRepository _sqlRepository;
        public EmployeeInformationController(
              IEmployeeInformationService employeeInformationService
            , IPreRecruitmentEmployeeService preRecruitmentEmployeeService
            , IEmployeeResponsiblePersonService employeeResponsiblePersonService
            , IEmployeeProfileService employeeProfileService
            , IEmpReferenceInformationService empReferenceInformationService
            , IEmpAcademicQualificationInformationService empAcademicQualificationInformationService
            , IEmpExperienceInformationService empExperienceInformationService
            , IEmpTrainingInformationService empTrainingInformationService
            , IEmployeeDocumentService employeeDocumentService
            , ISqlRepository R)
        {
            _employeeInformationService = employeeInformationService;
            _preRecruitmentEmployeeService = preRecruitmentEmployeeService;
            _employeeResponsiblePersonService = employeeResponsiblePersonService;
            _employeeProfileService = employeeProfileService;
            _empReferenceInformationService = empReferenceInformationService;
            _empAcademicQualificationInformationService = empAcademicQualificationInformationService;
            _empExperienceInformationService = empExperienceInformationService;
            _empTrainingInformationService = empTrainingInformationService;
            _employeeDocumentService = employeeDocumentService;
            _sqlRepository = R;
        }

        #endregion Constructor

        EmployeeProfile employeeProfile = new EmployeeProfile();
        private int colOverAllEfficiency;

        #region Pages

        public ActionResult Aplos()
        {
            return View();
        }


        [HttpGet]
        public ActionResult IndividualComplianceReport()
        {
            return View();
        }


        [Authorize, HttpGet]
        public ActionResult ProfileView()
        {
            return View();
        }
        [Authorize]
        public ActionResult Aplos1()
        {
            return View();
        }

        [Authorize, HttpGet]
        public ActionResult JobCard()
        {
            return View();
        }

        [Authorize, HttpGet]
        public ActionResult EmpInfo()
        {
            return View();
        }

        [Authorize, HttpGet]
        public ActionResult EmpRegister()
        {
            return View();
        }


        public ActionResult EmployeeDocumentAddRemove()
        {
            return View();
        }



        public ActionResult MediasoftFairShopDataExport()
        {
            return View();
        }

        [Authorize]
        public ActionResult EmployeeLockAndUnLock()
        {
            return View();
        }

        [Authorize]
        public ActionResult AplosEmp()
        {
            return View();
        }

        [Authorize]
        public ActionResult TrainingType()
        {
            return View();
        }


        public ActionResult DailyIssue()
        {
            return View();
        }

        public ActionResult BulkUpload()
        {
            return View();
        }
        public ActionResult DailyTargetUpload()
        {
            return View();
        }
        #endregion Pages

        #region EmployeeResponsiblePerson

        #region BudgetMaster

        [HttpGet, Authorize]
        public ActionResult BudgetMaster()
        {
            return View();
        }

        [HttpGet, Authorize]
        public JsonResult BudgetMasterResponsiblePerson(string employeeId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMaster(identity.CompanyGroupId, employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult QueryBudgetMasterPopUp(GridParameter parameters, string employeeId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMaster(parameters, identity.CompanyGroupId, employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult QueryBudgetMasterResponsiblePerson(GridParameter parameters, string employeeId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMasterResponsiblePerson(parameters, identity.CompanyGroupId, employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult SaveBudgetMaster(string entityList, string activityList)
        {

            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            List<EmployeeResponsiblePerson> budget = JsonConvert.DeserializeObject<List<EmployeeResponsiblePerson>>(entityList, settings);
            List<EmployeeResponsiblePerson> activity = JsonConvert.DeserializeObject<List<EmployeeResponsiblePerson>>(activityList, settings);

            _employeeResponsiblePersonService.SaveBudgetMaster(budget, activity);
            return Json(new { Message = AplosMessage.Success });
        }

        #endregion BudgetMaster

        #region BudgetMasterActivity

        [HttpGet, Authorize]
        public ActionResult BudgetMasterActivity()
        {
            return View();
        }

        [HttpGet, Authorize]
        public JsonResult BudgetMasterActivityResponsiblePerson(string employeeId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMasterActivity(identity.CompanyGroupId, employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult BudgetMasterActivityResponsiblePersonPopUp(GridParameter parameters, string employeeId, string budgetMasterId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMasterActivity(parameters, identity.CompanyGroupId, employeeId, budgetMasterId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult SaveBudgetMasterActivity(EmployeeResponsiblePerson entity)
        {
            _employeeResponsiblePersonService.SaveBudgetMasterActivity(entity);
            return Json(new { Message = AplosMessage.Success });
        }

        #endregion BudgetMasterActivity

        #region BudgetMasterActivityPhone

        [HttpGet, Authorize]
        public ActionResult BudgetMasterActivityPhone()
        {
            return View();
        }

        [HttpGet, Authorize]
        public JsonResult BudgetMasterActivityPhoneResponsiblePerson(GridParameter parameters, string employeeId, string budgetMasterId, string activityId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeResponsiblePersonService.QueryBudgetMasterActivityPhone(parameters, identity.CompanyGroupId, employeeId, budgetMasterId, activityId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult SaveBudgetMasterActivityPhone(EmployeeResponsiblePerson entity)
        {
            _employeeResponsiblePersonService.SaveBudgetMasterActivityPhone(entity);
            return Json(new { Message = AplosMessage.Success });
        }

        #endregion BudgetMasterActivityPhone

        [HttpGet, Authorize]
        public ActionResult GetInactiveEmployeeList(string col, string val)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var jsondata = Json(_preRecruitmentEmployeeService.inactiveEmps(col, identity.CompanyGroupId, val), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        #endregion EmployeeResponsiblePerson


        [HttpGet, Authorize]
        public JsonResult GetAvailableBudgetCode(string budgetCode)
        {
            return Json(employeeProfile.GetAvailableBudgetCode(budgetCode), JsonRequestBehavior.AllowGet);
        }


        [HttpGet, Authorize]
        public ActionResult GetLocalLanguageLabel(string plantId)
        {
            if (string.IsNullOrEmpty(plantId))
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                plantId = identity.PlantId;
            }
            return Json(_employeeProfileService.GetLocalLanguageLabel(plantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetTemplateCbo(string type)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            IEnumerable<ComboModel> gcomboModels;
            gcomboModels = _employeeProfileService.GetTemplateCbo(identity.PlantId, type);

            if (((List<ComboModel>)gcomboModels).Count == 0)
            {
                gcomboModels = _employeeProfileService.GetDefaultCbo(identity.CompanyGroupId, identity.PlantId);
            }

            return Json(gcomboModels, JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            IEnumerable<ComboModel> gcomboModels;
            gcomboModels = _employeeProfileService.GetCbo(identity.PlantId);

            if (((List<ComboModel>)gcomboModels).Count == 0)
            {
                gcomboModels = _employeeProfileService.GetDefaultCbo(identity.CompanyGroupId, identity.PlantId);
            }

            return Json(gcomboModels, JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetDefaultCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeProfileService.GetDefaultCbo(identity.CompanyGroupId, identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetRelationCbo()
        {
            return Json(_employeeProfileService.GetRelationCbo(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, Authorize]
        public JsonResult GetProfessionCbo()
        {
            return Json(_employeeProfileService.GetProfessionCbo(), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetOperationVariationCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeProfileService.GetOperationVariationCbo(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }


        [Authorize, HttpGet]
        public JsonResult GetOperationMaster(/*string empSystemId*/)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeProfileService.GetOperationMaster(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetOperationVariation(/*string empSystemId*/)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeProfileService.GetOperationVariation(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult EmployeeAppointmentLetterLocal_backupExcel(string empId, string tempId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "Appointment Letter-" + empId + "" + DateTime.Now.ToString("ddMMMyyyy") + "";
            var workbook = _employeeProfileService.EmployeeAppointmentLetterLocal(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            return RenderReportAsExcel(workbook, fileName);
        }


        [HttpGet, Authorize]
        public ActionResult EmployeeAppointmentLetterLocal(string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.EmployeeAppointmentLetterInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }



        [HttpGet, Authorize]
        public ActionResult EmployeeFixationForm(string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.EmployeeFixationFormInWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }



        [HttpGet, Authorize]
        public ActionResult EmployeeServiceBookInWord(string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.EmployeeServiceBookInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception)
            {

                //throw ex;
            }
            return View();
        }

        [HttpGet, Authorize]
        public ActionResult EmployeeNomineeInMSWord(string empId, string reportType, string tempId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.EmployeeNomineeInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            return View();
        }
        [HttpGet, Authorize]
        public ActionResult EmployeeJoiningLetterInMSWord(string empId, string reportType, string tempId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.EmployeeJoiningLetterInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            return View();
        }
        [HttpGet, Authorize]
        public ActionResult LeaveRegister(string CalanderYearId, string FromDate, string ToDate, string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.generateReport(CalanderYearId, FromDate, ToDate, identity.PlantId, empId, reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            return null;
        }
        [HttpGet, Authorize]
        public ActionResult EmployeeAcknowledgementInMSWord(string empId, string reportType, string tempId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.EmployeeAcknowledgementInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            //LetterType.


            return View();
        }

        [HttpGet, Authorize]
        public ActionResult ConfirmationletterInMSWord(string empId, string reportType, string tempId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.ConfirmationletterInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);
            return View();

        }

        [HttpGet, Authorize]
        public ActionResult GetEmployeePersonalFileInMSWord(string empId, string reportType, string tempId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.GetEmployeePersonalFileInMSWord(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);
            return View();

        }

        [HttpGet, Authorize]
        public JsonResult GetWithoutUserEmployeeList(GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeInformationService.GetWithoutUserEmployeeList(parameters, identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetPlantEmployeeList(GridParameter parameters, string plantId, string employeeIds)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            if (string.IsNullOrEmpty(plantId)) plantId = identity.PlantId;
            return Json(_employeeInformationService.Query(parameters, identity.CompanyGroupId, plantId, new JavaScriptSerializer().Deserialize<string[]>(employeeIds)), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeListByCompanyGroup(GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeInformationService.EmployeeListByCompanyGroup(parameters, identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeListByCompany(GridParameter parameters, string companyId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            if (string.IsNullOrEmpty(companyId) || companyId == "null")
                companyId = identity.CompanyId;
            return Json(_employeeInformationService.EmployeeListByCompany(parameters, companyId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeListByPlant(GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_employeeInformationService.EmployeeListByPlant(parameters, identity.CompanyId, identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult EmployeeSearchByEntity(GridParameter parameters, string entityId)
        {
            return Json(_employeeInformationService.EmployeeListByEntity(parameters, entityId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult EmployeeByEmployeeId(string employeeId)
        {
            return Json(_employeeInformationService.EmployeeByEmployeeId(employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeList(GridParameter parameters)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_preRecruitmentEmployeeService.Query(parameters, identity.CompanyGroupId, identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetActiveAndInActiveEmployeeList(GridParameter parameters, string EmployeeStatus)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_preRecruitmentEmployeeService.GetActiveAndInActiveEmployeeList(parameters, identity.CompanyGroupId, identity.PlantId, EmployeeStatus), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult GetEmployeeDataList(string column, string value)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            //return Json(employeeProfile.Query(column, value, identity.CompanyGroupId, identity.PlantId), JsonRequestBehavior.AllowGet);
            var jsondata = Json(employeeProfile.Query(column, value, identity.CompanyGroupId, identity.PlantId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpGet, Authorize]
        public JsonResult GetIsOTEntitled(string designationId)
        {
            clsEmployeeLoad clsEmployee = new clsEmployeeLoad();
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetIsOTEntitled(identity.PlantId, designationId), JsonRequestBehavior.AllowGet);
        }

        //[HttpGet, Authorize]
        //public JsonResult CheckDuplicateEmployeeCode(string systemId, string employeeCode, string EmployeeCodeCheckLevel)
        //{
        //    clsEmployeeLoad clsEmployee = new clsEmployeeLoad();
        //    var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
        //    return Json(clsEmployee.DuplicateEmployeeCode(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, systemId, employeeCode, EmployeeCodeCheckLevel), JsonRequestBehavior.AllowGet);
        //}
        [HttpGet, Authorize]
        public JsonResult CheckDuplicateEmployeeCode(string systemId, string employeeCode, string EmployeeCodeTypeId)
        {
            clsEmployeeLoad clsEmployee = new clsEmployeeLoad();
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(clsEmployee.DuplicateEmployeeCodeWithInGroup(identity.PlantId, systemId, employeeCode, EmployeeCodeTypeId), JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// For Document Dashboard
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="plantId"></param>
        /// <returns></returns>
        [HttpGet, Authorize]
        public JsonResult GetEmployeeListDocDashboard(GridParameter parameters, string plantId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_preRecruitmentEmployeeService.Query(parameters, identity.CompanyGroupId, plantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeListWithPlant(GridParameter parameters, string plantId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(_preRecruitmentEmployeeService.GetEmployeeWithPlant(parameters, plantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetJobData(string empid)
        {
            return Json(employeeProfile.GetJobData(empid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetEmpProfileData()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetData(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, identity.EmployeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetReferenceData(string empid)
        {
            return Json(_empReferenceInformationService.GetData(empid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetQualificationData(string empid)
        {
            return Json(_empAcademicQualificationInformationService.GetData(empid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetExperienceData(string empid)
        {
            return Json(_empExperienceInformationService.GetData(empid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetTrainingData(string empid)
        {
            return Json(_empTrainingInformationService.GetData(empid), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetEmpDocumentDataList(string companyGroupId, string pId, string plantId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetEmpDocumentDataList(identity.CompanyGroupId, pId, plantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetEmpAllDocumentDataList(string companyGroupId, string pId, string plantId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetEmpAllDocumentDataList(identity.CompanyGroupId, pId, plantId), JsonRequestBehavior.AllowGet);
        }


        [HttpPost, Authorize]
        public ActionResult SaveEmployeeComplianceDocument(string empId, string plantId, string givenDesignationId, string budgetId, string empType)
        {
            employeeProfile.GetEmployeeComplianceDocument(empId, plantId, givenDesignationId, budgetId, empType);
            return Json(new { Message = "Document Generate Successfully." });

        }

        [HttpGet, Authorize]
        public ActionResult GetEmployeeNomineeInfo(string empId)
        {
            return Json(employeeProfile.GetEmployeeNomineeInfo(empId), JsonRequestBehavior.AllowGet);
        }


        [HttpGet, Authorize]
        public ActionResult GetEmployeeDependantInfo(string empId)
        {
            return Json(employeeProfile.GetEmployeeDependantInfo(empId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetEmployeeLandLoardInfo(string empId)
        {
            return Json(employeeProfile.GetEmployeeLandLoardInfo(empId), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult CreateDocumentList(string plantId, string empType, string budgetCode, string givenDesignationId)
        {
            return Json(_employeeDocumentService.GetDocumentList(plantId, empType, budgetCode, givenDesignationId), JsonRequestBehavior.AllowGet);
        }



        [HttpGet, Authorize]
        public JsonResult CreateNewDOcument(IEnumerable<EmployeeDocument> employeeDocument, string empId)
        {
            _employeeDocumentService.CreateNewDOcument(employeeDocument, empId);
            return Json(new { Message = AplosMessage.Success });
        }

        #region EmployeeInformation




        [HttpPost]
        public JsonResult CreateNew(EmployeeInformation entity, string EmployeeCodeCheckLevel, EmpReferenceInformation empRef, Dictionary<string, object> empBank, EmployeeWeekOffByDay employeeWeek)
        {
            try
            {
                if (string.IsNullOrEmpty(entity.EmployeeCodeTypeId))
                {
                    throw new Exception("Employee Code Type is required.");
                }
                // , Dictionary<string, object> WeekOff, Dictionary<string, object> OT
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                IdentityParameter para = new IdentityParameter
                {
                    CompanyGroupId = identity.CompanyGroupId,
                    CompanyId = identity.CompanyId,
                    PlantId = identity.PlantId,
                    AddedBy = identity.Name,
                    AddedDate = DateTime.Now,
                    AddedFromIP = identity.IPAddress,
                    UpdatedBy = identity.Name,
                    UpdatedDate = DateTime.Now,
                    UpdatedFromIP = identity.IPAddress
                };

                var empNid = CkeckEmployeeDuplicateNID(entity.SystemId, entity.NationalID);
                if (empNid.Tables[0].Rows.Count > 0)
                {

                    throw new Exception("This National Id: " + entity.NationalID + " is exists for Employee (Code: " + empNid.Tables[0].Rows[0]["EmployeeCode"] + ", Name: " + empNid.Tables[0].Rows[0]["EmployeeName"] + ", Designation: " + empNid.Tables[0].Rows[0]["LegalDesignation"] + ", Department: " + empNid.Tables[0].Rows[0]["Department"] + ")-" + empNid.Tables[0].Rows[0]["EmployeeStatus"] + "");
                }

                else
                {
                    var BlackListData = GetBlackListData(entity.NationalID);
                    if (BlackListData.Tables[0].Rows.Count > 0)
                    {
                        if (BlackListData.Tables[0].Rows[0]["CompanyEmployeeOutsider"].ToString() == "CompanyEmp")
                        {
                            var BlackListEmpData = GetBlackListEmpData(entity.NationalID);
                            if (BlackListEmpData.Tables[0].Rows.Count > 0)
                            {
                                throw new Exception("This National Id: " + entity.NationalID + " is exists for Employee (Code: " + BlackListEmpData.Tables[0].Rows[0]["EmployeeCode"] + ", Name: " + BlackListEmpData.Tables[0].Rows[0]["EmployeeName"] + ", Designation: " + BlackListEmpData.Tables[0].Rows[0]["LegalDesignation"] + ", Department: " + BlackListEmpData.Tables[0].Rows[0]["Department"] + ")-" + BlackListEmpData.Tables[0].Rows[0]["EmployeeStatus"] + "");
                            }
                        }
                        else
                        {
                            var BlackListOutData = GetBlackListOutData(entity.NationalID);
                            if (BlackListOutData.Tables[0].Rows.Count > 0)
                            {
                                throw new Exception("This National Id: " + entity.NationalID + " is exists for Outsider (Name: " + BlackListOutData.Tables[0].Rows[0]["OutsiderName"] + ", Outsider Father Name: " + BlackListOutData.Tables[0].Rows[0]["OutsiderFatherName"] + ").");
                            }
                        }
                    }
                }
                employeeProfile.SaveData(entity, para, EmployeeCodeCheckLevel, empRef, empBank, employeeWeek); //, WeekOff, OT

                return Json(new { EmployeeInformation = entity, Message = AplosMessage.Insert + "Employee Code: " + entity.EmployeeCode + "" });
            }
            catch (Exception ex)
            {

                return Json(new { Error = true, ex.Message });
            }

        }

        private DataSet CkeckEmployeeDuplicateNID(string strSystemID, string strNID)
        {
            GridParameter parameters = null;
            parameters = new GridParameter
            {
                ExportType = "DATASET",
                CmdText = @"SELECT E.EmployeeCode,E.EmployeeName,LD.UserName LegalDesignation,DP.UserName Department,E.EmployeeStatus
                            FROM EmployeeInformation E
                            LEFT JOIN ORG.Plant P ON P.Id=E.PlantId
                            LEFT JOIN HKP.LegalDesignation LD ON LD.Id=E.LegalDesignationId
                            LEFT JOIN ORG.Department DP ON DP.Id=E.DepartmentId
                            WHERE (E.SystemID <>'" + strSystemID + @"') AND (E.NationalID = '" + strNID + "') AND E.EmployeeStatus='Active'"
            };

            return _sqlRepository.GetGridData(parameters).Source;
        }

        private DataSet GetBlackListData(string strNID)
        {
            GridParameter parameters = null;
            parameters = new GridParameter
            {
                ExportType = "DATASET",
                CmdText = @"Select * FROM [dbo].[BlackList] WHERE AadharNumber = '" + strNID + "'"
            };

            return _sqlRepository.GetGridData(parameters).Source;
        }

        private DataSet GetBlackListEmpData(string strNID)
        {
            GridParameter parameters = null;
            parameters = new GridParameter
            {
                ExportType = "DATASET",
                CmdText = @"SELECT E.EmployeeCode,E.EmployeeName,LD.UserName LegalDesignation,DP.UserName Department,E.EmployeeStatus
                                    FROM [dbo].[BlackList] BL
                                    LEFT JOIN EmployeeInformation E ON BL.EmpSystemId=E.SystemId
                                    LEFT JOIN ORG.Plant P ON P.Id=E.PlantId
                                    LEFT JOIN HKP.LegalDesignation LD ON LD.Id=E.LegalDesignationId
                                    LEFT JOIN ORG.Department DP ON DP.Id=E.DepartmentId
                                    WHERE BL.AadharNumber = '" + strNID + "' AND CompanyEmployeeOutsider='CompanyEmp'"
            };

            return _sqlRepository.GetGridData(parameters).Source;
        }


        private DataSet GetBlackListOutData(string strNID)
        {
            GridParameter parameters = null;
            parameters = new GridParameter
            {
                ExportType = "DATASET",
                CmdText = @"Select OutsiderName, OutsiderFatherName FROM [dbo].[BlackList] WHERE AadharNumber = '" + strNID + "'"
            };

            return _sqlRepository.GetGridData(parameters).Source;
        }


        [HttpPost, Authorize]
        public JsonResult Create(FormCollection form)
        {
            var pre = form["employeeInformation"];
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            var employee = JsonConvert.DeserializeObject<EmployeeInformation>(pre, settings);

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            employee.AddedBy = identity.Name;
            employee.DateAdded = DateTime.Now;
            employee.GroupID = identity.CompanyGroupId;
            employee.CompanyId = identity.CompanyId;
            employee.PlantID = identity.PlantId
                ;
            _employeeProfileService.InsetOrUpdateMaster(employee);

            var file = Request.Files["file"];
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName);
                if (extension.ToLower() == ".jpg" || extension.ToLower() == ".png")
                {
                    employee.EmpPicPath = extension;
                    if (!string.IsNullOrEmpty(employee.EmpPicPath))
                        employee.EmpPicPath = employee.SystemId + employee.EmpPicPath;
                }
                else
                    throw new CustomException(Resources.ImageUploadError);
            }

            if (file != null)
            {
                var path = Path.Combine(ResourcesPathReader.GetEmployeeDestinationPicPath()/*Server.MapPath("~" + new AppSettingsReader().GetValue(UrlResources.EmployeeImage, typeof(string)).ToString())*/, employee.EmpPicPath);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                    file.SaveAs(path);
                }
                else
                {
                    file.SaveAs(path);
                }
            }
            return Json(new { EmployeeInformation = employee, Message = AplosMessage.Success });
        }


        [HttpPost, Authorize]
        public JsonResult Edit(FormCollection form)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var pre = form["employeeInformation"];
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            var employee = JsonConvert.DeserializeObject<EmployeeInformation>(pre, settings);
            var file = Request.Files["file"];
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName);
                if (extension.ToLower() == ".jpg" || extension.ToLower() == ".png" || extension.ToLower() == ".jpeg")
                {
                    employee.EmpPicPath = extension;
                    if (!string.IsNullOrEmpty(employee.EmpPicPath))
                        employee.EmpPicPath = employee.SystemId + employee.EmpPicPath;
                }
                else
                    throw new CustomException(Resources.ImageUploadError);
            }
            _employeeProfileService.UpdateMaster(employee, identity.Name);
            if (file != null)
            {
                var path = Path.Combine(ResourcesPathReader.GetEmployeeDestinationPicPath()/*Server.MapPath("~" + new AppSettingsReader().GetValue(UrlResources.EmployeeImage, typeof(string)).ToString())*/, employee.EmpPicPath);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                    file.SaveAs(path);
                }
                else
                {
                    file.SaveAs(path);
                }
            }
            return Json(new { EmployeeInformation = employee, Message = AplosMessage.Updated });
        }

        [HttpPost, Authorize]
        public JsonResult CreatePersonal(EmployeeInformation employeeInformation)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdatePersonal(employeeInformation, identity.Name);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Updated });
        }

        [HttpPost, Authorize]
        public JsonResult CreateAddress(EmployeeInformation employeeInformation)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdateAddress(employeeInformation, identity.Name);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Updated });
        }

        [HttpPost, Authorize]
        public JsonResult CreateLocalInfo(EmployeeInformation employeeInformation)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdateLocalInfo(employeeInformation, identity.Name);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Updated });
        }

        [HttpPost, Authorize]
        public JsonResult CreateRelativeInfo(EmployeeInformation employeeInformation)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdateRelativeInfo(employeeInformation, identity.Name);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Updated });
        }


        [HttpPost, Authorize]
        public JsonResult CreateEmployment(EmployeeInformation employeeInformation)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdateEmployment(employeeInformation, identity.Name);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Success });
        }

        [HttpPost, Authorize]
        public JsonResult CreateAdvanceInfo(EmployeeInformation employeeInformation)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            _employeeProfileService.UpdateAdvanceInfo(employeeInformation, identity.Name, identity.IPAddress);
            return Json(new { EmployeeInformation = employeeInformation, Message = AplosMessage.Updated });
        }

        [HttpPost]
        public JsonResult CreateReference(EmpReferenceInformation empReferenceInformation)
        {
            _empReferenceInformationService.InsertOrUpdate(empReferenceInformation);
            return Json(new { EmpReferenceInformation = empReferenceInformation, Message = AplosMessage.Success });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Create)), Authorize]
        public JsonResult CreateQualification(FormCollection form, HttpPostedFileBase[] file)
        {
            var empAcademicQualificationInformation = new JavaScriptSerializer().Deserialize<EmpAcademicQualificationInformation>(form["empAcademicQualificationInformation"]);

            _empAcademicQualificationInformationService.InsertORUpdateMaster(empAcademicQualificationInformation);

            if (file.IsNotNull())
            {
                var directory = ResourcesPathReader.GetQualificationDestinationPath();
                var path = Path.Combine(directory);

                for (int i = 0; i < file.Length; i++)
                {
                    ResourcesPathReader.IsValidFileExtention(Path.GetExtension(file[i].FileName));
                }

                var fileId = "";
                var fileName = "";
                var filedata = _empAcademicQualificationInformationService.GetQualificationFile(empAcademicQualificationInformation.SystemID);
                if (filedata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(filedata["FileId"].ToString()) &&
                        !string.IsNullOrEmpty(filedata["FileName"].ToString()))
                        fileId = filedata["FileId"].ToString();
                    fileName = filedata["FileName"].ToString();

                    if (fileName != empAcademicQualificationInformation.FileName)
                        if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
                }

                foreach (var item in file)
                {
                    if (item != null)
                    {
                        if (System.IO.File.Exists(path + item.FileName))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(item.FileName));
                        item.SaveAs(path + empAcademicQualificationInformation.SystemID + Path.GetExtension(item.FileName));
                    }
                }

            }
            return Json(new { EmpAcademicQualificationInformation = empAcademicQualificationInformation, Message = AplosMessage.Success });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Create)), Authorize]
        public JsonResult CreateExperience(FormCollection form, HttpPostedFileBase[] file)
        {
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            var empExperienceInformation = JsonConvert.DeserializeObject<EmpExperienceInformation>(form["empExperienceInformation"], settings);

            _empExperienceInformationService.InsertORUpdateMaster(empExperienceInformation);

            if (file.IsNotNull())
            {
                var directory = ResourcesPathReader.GetExperienceDestinationPath();
                var path = Path.Combine(directory);

                for (int i = 0; i < file.Length; i++)
                {
                    ResourcesPathReader.IsValidFileExtention(Path.GetExtension(file[i].FileName));
                }

                var fileId = "";
                var fileName = "";
                var filedata = _empExperienceInformationService.GetExperienceFile(empExperienceInformation.SystemID);
                if (filedata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(filedata["FileId"].ToString()) &&
                        !string.IsNullOrEmpty(filedata["FileName"].ToString()))
                        fileId = filedata["FileId"].ToString();
                    fileName = filedata["FileName"].ToString();

                    if (fileName != empExperienceInformation.FileName)
                        if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
                }

                foreach (var item in file)
                {
                    if (item != null)
                    {
                        if (System.IO.File.Exists(path + item.FileName))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(item.FileName));
                        item.SaveAs(path + empExperienceInformation.SystemID + Path.GetExtension(item.FileName));
                    }
                }

            }

            return Json(new { EmpExperienceInformation = empExperienceInformation, Message = AplosMessage.Success });
        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Create)), Authorize]
        public JsonResult CreateTraining(FormCollection form, HttpPostedFileBase[] file)
        {
            var empTrainingInformation = new JavaScriptSerializer().Deserialize<EmpTrainingInformation>(form["empTrainingInformation"]);

            _empTrainingInformationService.InsertORUpdateMaster(empTrainingInformation);

            if (file.IsNotNull())
            {
                var directory = ResourcesPathReader.GetTrainingDestinationPath();
                var path = Path.Combine(directory);

                for (int i = 0; i < file.Length; i++)
                {
                    ResourcesPathReader.IsValidFileExtention(Path.GetExtension(file[i].FileName));
                }

                var fileId = "";
                var fileName = "";
                var filedata = _empTrainingInformationService.GetTrainingFile(empTrainingInformation.SystemID);
                if (filedata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(filedata["FileId"].ToString()) &&
                        !string.IsNullOrEmpty(filedata["FileName"].ToString()))
                        fileId = filedata["FileId"].ToString();
                    fileName = filedata["FileName"].ToString();

                    if (fileName != empTrainingInformation.FileName)
                        if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
                }

                foreach (var item in file)
                {
                    if (item != null)
                    {
                        if (System.IO.File.Exists(path + item.FileName))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(item.FileName));
                        item.SaveAs(path + empTrainingInformation.SystemID + Path.GetExtension(item.FileName));
                    }
                }
            }



            return Json(new { EmpTrainingInformation = empTrainingInformation, Message = AplosMessage.Success });
        }

        [HttpPost, Authorize]
        public JsonResult CreateNomineeInfo(EmployeeNomineeInfo nomineeInfo)
        {
            _employeeProfileService.InsertOrUpdate(nomineeInfo);
            return Json(new { EmployeeNomineeInfo = nomineeInfo, Message = AplosMessage.Success });
        }


        [HttpPost, Authorize]
        public JsonResult CreateDependantInfo(EmployeeDependantInfo dependantInfo)
        {
            _employeeProfileService.InsertOrUpdatedependantInfo(dependantInfo);
            return Json(new { EmployeeDependantInfo = dependantInfo, Message = AplosMessage.Success });
        }


        [HttpPost, Authorize]
        public JsonResult CreateLandLordInfo(EmployeeLandLordInfo LandLordInfo)
        {
            _employeeProfileService.InsertOrUpdateLandLordInfo(LandLordInfo);
            return Json(new { EmployeeLandLordInfo = LandLordInfo, Message = AplosMessage.Success });
        }

        [HttpPost, Authorize]
        public JsonResult DeleteQualification(string id)
        {
            var directory = ResourcesPathReader.GetQualificationDestinationPath();
            var path = Path.Combine(directory);
            var fileId = "";
            var fileName = "";
            var data = _empAcademicQualificationInformationService.GetQualificationFile(id);
            if (data.Count > 0)
            {
                if (!string.IsNullOrEmpty(data["FileId"].ToString()) &&
                !string.IsNullOrEmpty(data["FileName"].ToString()))
                    fileId = data["FileId"].ToString();
                fileName = data["FileName"].ToString();
                if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                    System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
            }
            _empAcademicQualificationInformationService.Delete(id);
            return Json(new { Message = AplosMessage.Deleted });
        }
        [HttpPost, Authorize]
        public JsonResult DeleteExperience(string id)
        {
            var directory = ResourcesPathReader.GetExperienceDestinationPath();
            var path = Path.Combine(directory);
            var fileId = "";
            var fileName = "";
            var data = _empExperienceInformationService.GetExperienceFile(id);
            if (data.Count > 0)
            {
                if (!string.IsNullOrEmpty(data["FileId"].ToString()) &&
            !string.IsNullOrEmpty(data["FileName"].ToString()))
                    fileId = data["FileId"].ToString();
                fileName = data["FileName"].ToString();
                if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                    System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
            }
            _empExperienceInformationService.Delete(id);
            return Json(new { Message = AplosMessage.Deleted });
        }
        [HttpPost, Authorize]
        public JsonResult DeleteTraining(string id)
        {
            var directory = ResourcesPathReader.GetTrainingDestinationPath();
            var path = Path.Combine(directory);
            var fileId = "";
            var fileName = "";
            var data = _empTrainingInformationService.GetTrainingFile(id);
            if (data.Count > 0)
            {
                if (!string.IsNullOrEmpty(data["FileId"].ToString()) &&
            !string.IsNullOrEmpty(data["FileName"].ToString()))
                    fileId = data["FileId"].ToString();
                fileName = data["FileName"].ToString();
                if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                    System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
            }
            _empTrainingInformationService.Delete(id);
            return Json(new { Message = AplosMessage.Deleted });
        }
        [HttpPost, Authorize]
        public JsonResult DeleteDocument(string id)
        {
            var directory = ResourcesPathReader.GetDocumentDestinationPath();
            var path = Path.Combine(directory);
            var fileId = "";
            var fileName = "";
            var data = _employeeDocumentService.GetDocFile(id);
            if (data.Count > 0)
            {
                if (!string.IsNullOrEmpty(data["FileId"].ToString()) &&
                !string.IsNullOrEmpty(data["FileName"].ToString()))
                    fileId = data["FileId"].ToString();
                fileName = data["FileName"].ToString();

                if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                    System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
            }
            _employeeDocumentService.UpdateEmployeeDocument(id);

            return Json(new { Message = "File detach successfully." });
        }
        [HttpPost]
        public JsonResult DeleteSingleDocument(string id)
        {
            var directory = ResourcesPathReader.GetDocumentDestinationPath();
            var path = Path.Combine(directory);
            var fileId = "";
            var fileName = "";
            var data = _employeeDocumentService.GetDocFile(id);
            var fName = data["FileName"].ToString();
            if (!string.IsNullOrEmpty(fName))
            {
                throw new CustomException("This document cannot be deleted.");
            }
            else
            {
                if (data.Count > 0)
                {
                    if (!string.IsNullOrEmpty(data["FileId"].ToString()) &&
                    !string.IsNullOrEmpty(data["FileName"].ToString()))
                        fileId = data["FileId"].ToString();
                    fileName = data["FileName"].ToString();

                    if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                        System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
                }
                _employeeDocumentService.DeleteEmployeeDocument(id);
            }
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost, Authorize]
        public ActionResult SaveDocumetFile(IEnumerable<HttpPostedFileBase> UploadDefault, string UploadDefault_data)
        {
            try
            {
                UploadDefault_data = UploadDefault_data.Replace("\"", "");
                if (string.IsNullOrEmpty(UploadDefault_data))
                    throw new Exception("Save the Document first");




                foreach (var file in UploadDefault)
                {

                    var fileName = Path.GetFileName(UploadDefault_data + new FileInfo(file.FileName).Extension);
                    var destinationPath = Path.Combine(ResourcesPathReader.GetDocumentDestinationPath(), fileName);

                    if (System.IO.Directory.Exists(ResourcesPathReader.GetDocumentDestinationPath()) == false)
                    {
                        try
                        {
                            System.IO.Directory.CreateDirectory(ResourcesPathReader.GetDocumentDestinationPath());
                        }
                        catch (Exception)
                        {

                        }
                    }


                    ConnectionManager.clsConnection connection = new ConnectionManager.clsConnection();
                    string sql = "select* from dbo.EmployeeDocument where id='" + UploadDefault_data + "'";
                    DataSet dsLocal = null;
                    connection.BeginTransaction();
                    connection.getDataSet(sql, out dsLocal);
                    connection.CommitTransaction();

                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        dsLocal.Tables[0].Rows[0].BeginEdit();

                        dsLocal.Tables[0].Rows[0]["FileName"] = fileName;
                        dsLocal.Tables[0].Rows[0]["FileId"] = UploadDefault_data;

                        dsLocal.Tables[0].Rows[0].EndEdit();

                        file.SaveAs(destinationPath);
                        clsStaticInfo info = new clsStaticInfo();
                        info.SaveDataSets(dsLocal);



                    }
                }
                return Content("");
            }
            catch (Exception ex)
            {
                HttpResponse Response = System.Web.HttpContext.Current.Response;
                Response.Clear();
                Response.ContentType = "application/json; charset=utf-8";
                Response.StatusCode = 204;
                Response.Status = "204 No Content";
                Response.StatusDescription = ex.Message;
                Response.End();

                return Content("");
            }

        }

        [HttpPost, ChaildAction(ParentActionName = nameof(Create)), Authorize]
        public JsonResult CreateDocument(FormCollection form, HttpPostedFileBase[] file)
        {
            var employeeDocument = new JavaScriptSerializer().Deserialize<EmployeeDocument>(form["employeeDocument"]);

            _employeeDocumentService.InsertORUpdateMaster(employeeDocument);

            if (file.IsNotNull())
            {
                var directory = ResourcesPathReader.GetDocumentDestinationPath();
                var path = Path.Combine(directory);

                for (int i = 0; i < file.Length; i++)
                {
                    ResourcesPathReader.IsValidFileExtention(Path.GetExtension(file[i].FileName));
                }

                var fileId = "";
                var fileName = "";
                var filedata = _employeeDocumentService.GetDocFile(employeeDocument.Id);
                if (filedata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(filedata["FileId"].ToString()) &&
                        !string.IsNullOrEmpty(filedata["FileName"].ToString()))
                        fileId = filedata["FileId"].ToString();
                    fileName = filedata["FileName"].ToString();

                    if (fileName != employeeDocument.FileName)
                        if (System.IO.File.Exists(path + fileId + Path.GetExtension(fileName)))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(fileName));
                }

                foreach (var item in file)
                {
                    if (item != null)
                    {
                        if (System.IO.File.Exists(path + item.FileName))
                            System.IO.File.Delete(path + fileId + Path.GetExtension(item.FileName));
                        item.SaveAs(path + employeeDocument.Id + Path.GetExtension(item.FileName));
                    }
                }

            }

            return Json(new { EmployeeDocument = employeeDocument, Message = AplosMessage.Success });
        }

        [HttpPost, Authorize]
        public JsonResult DeleteNominee(string id)
        {
            _employeeProfileService.DeleteNominee(id);
            return Json(new { Message = AplosMessage.Deleted });
        }


        [HttpPost, Authorize]
        public JsonResult DeleteDependant(string id)
        {
            _employeeProfileService.DeleteDependant(id);
            return Json(new { Message = AplosMessage.Deleted });
        }

        [HttpPost, Authorize]
        public JsonResult DeleteLandLoard(string id)
        {
            _employeeProfileService.DeleteLandLoard(id);
            return Json(new { Message = AplosMessage.Deleted });
        }


        private static string GetDoc(List<EmployeeDocument> doc, string fileName)
        {
            return doc.Find(r => r.FileName == fileName).ComplianceDocumentId;
        }

        private static string GetFileId(IEnumerable<EmployeeDocument> list, string fileName)
        {
            foreach (var item in list)
            {
                if (item.FileName == fileName)
                {
                    return item.Id;
                }
            }
            return "";
        }

        private static string GetFileName(IEnumerable<PreRecruitmentDocument> list, string fileid)
        {
            foreach (var item in list)
            {
                if (item.FileId == fileid)
                {
                    return item.FileName;
                }
            }
            return "";
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeCbo()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetEmployeeCbo(identity.CompanyGroupId, identity.CompanyId, identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetJobLocationCbo(string flag)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                return Json(employeeProfile.GetJobLocationCbo(flag, identity.CompanyGroupId, identity.PlantId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult GetAllJobLocationCbo()
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                return Json(employeeProfile.GetAllJobLocationCbo(identity.CompanyGroupId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult GetPlantWiseHRMSSetting()
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                return Json(employeeProfile.GetPlantWiseHRMSSetting(identity.PlantId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult GetOnRollByBudget(string budgetId)
        {
            try
            {
                return Json(employeeProfile.GetOnRollByBudget(budgetId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult GetEmpCodeGenSetting(string employeeCodeTypeId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                return Json(employeeProfile.GetEmpCodeGenSetting(identity.PlantId, employeeCodeTypeId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult SetDOC()
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                return Json(employeeProfile.GetPlantWiseHRMSSetting(identity.PlantId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        [HttpGet, Authorize]
        public JsonResult GetCboShiftDefinationByPlant(string plantId)
        {
            try
            {
                string strSQL = string.Empty;

                strSQL = @"SELECT SystemID,UserName FROM ShiftDefination WHERE PlantId ='" + plantId + @"' ORDER BY UserName";
                return Json(_sqlRepository.GetCombo(strSQL, "SystemID", "UserName"), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }//End Function

        #endregion EmployeeInformation

        //[HttpPost, Authorize]
        //public JsonResult Delete(string id)
        //{
        //    _employeeInformationService.Delete(id);
        //    return Json(new { Message = AplosMessage.Deleted });
        //}

        [HttpGet, Authorize]
        public JsonResult CboList()
        {
            return Json(_preRecruitmentEmployeeService.CboList(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmployeeIndex(string employeeName)
        {
            var path = ResourcesPathReader.GetVirtualFolderName() + "/EmployeeProfiles/EmpPic/";
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(new { results = _employeeInformationService.GetEmployeeIndex(identity.CompanyGroupId, employeeName, path) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetEmployeeById(string employeeId, string employeementType)
        {
            return Json(_employeeProfileService.GetEmployeeById(employeeId, employeementType), JsonRequestBehavior.AllowGet);
        }

        #region Report

        [HttpGet, Authorize]
        public ActionResult JobCardReport(string fromDate, string toDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "Job Card" + DateTime.Now.ToString("ddMMMyyyy") + "";
            var workbook = _employeeProfileService.JobCard_Report(identity.EmployeeId, fromDate, toDate, identity.CompanyGroupId);
            workbook.SaveAs(fileName + ".xlsx", HttpContext.ApplicationInstance.Response, ExcelDownloadType.PromptDialog);
            return null;
        }

        [HttpGet, Authorize]
        public ActionResult EmployeeInfoReport(string employeeId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "Employee Information" + DateTime.Now.ToString("ddMMMyyyy") + "";
            var workbook = _employeeProfileService.EmpInfoReport(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, employeeId);
            workbook.SaveAs(fileName + ".xlsx", HttpContext.ApplicationInstance.Response, ExcelDownloadType.PromptDialog);
            return null;
        }

        [HttpGet]
        public ActionResult EmpRegisterInfo(string radioValue)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var fileName = "Employee Register Information" + DateTime.Now.ToString("ddMMMyyyy") + "";
            var workbook = _employeeProfileService.EmpRegisterReport(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, radioValue);
            workbook.SaveAs(fileName + ".xlsx", HttpContext.ApplicationInstance.Response, ExcelDownloadType.PromptDialog);
            return null;
        }

        [HttpGet, Authorize]
        public JsonResult GetClanderYear()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var data = _employeeProfileService.GetClanderYear(identity.PlantId);
            return Json(new { data }, JsonRequestBehavior.AllowGet);
        }

        #endregion Report

        #region Mediasoft Fair Shop Data Export
        [Authorize]
        public ActionResult MediasoftFairShopEmpDataExport()
        {
            //var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            DataTable data = _employeeProfileService.MediasoftFairShopDataExport();//, strPathHindi, strPathEnglish, strPathBangla);

            //LetterType.
            // WriteDataTableToCSV(data, "FairShop");
            var excelEngine = new ExcelEngine();
            var application = excelEngine.Excel;
            var workbook = application.Workbooks.Create(3);
            var sheet1 = workbook.Worksheets[0];

            sheet1.ImportDataTable(data, true, 1, 1);

            workbook.Version = ExcelVersion.Excel2013;


            workbook.SaveAs(DateTime.Now.ToString("yyMMdd") + " FairShop.csv", ",", HttpContext.ApplicationInstance.Response, ExcelDownloadType.PromptDialog, ExcelHttpContentType.CSV);


            return null;
        }


        public static void WriteDataTableToCSV(DataTable dt, string fileName)
        {
            WriteOutCSVResponseHeaders(fileName);
            WriteOutDataTable(dt);
            System.Web.HttpContext.Current.Response.End();
        }


        /// <summary>
        /// Writes out the response headers needed for outputting a CSV file.
        /// </summary>
        /// <param name="fileName">File name for the outputted file</param>
        public static void WriteOutCSVResponseHeaders(string fileName)
        {
            System.Web.HttpContext.Current.Response.Clear();
            System.Web.HttpContext.Current.Response.ClearHeaders();
            System.Web.HttpContext.Current.Response.ClearContent();
            System.Web.HttpContext.Current.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}-{1}.csv", fileName, DateTime.Now.ToString("dd-MM-yyyy-hh-mm-ss")));
            System.Web.HttpContext.Current.Response.AddHeader("Pragma", "public");
            System.Web.HttpContext.Current.Response.ContentType = "text/csv";
            System.Web.HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
        }


        /// <summary>
        /// Writes out the header row and data rows from a data table.
        /// </summary>
        /// <param name="dt">DataTable which holds the data</param>
        public static void WriteOutDataTable(DataTable dt)
        {
            WriteOutHeaderRow(dt, dt.Columns.Count);
            WriteOutDataRows(dt, dt.Columns.Count, dt.Rows.Count);
        }

        /// <summary>
        /// Writes the header row from a datatable as Http Response
        /// </summary>
        /// <param name="dt">DataTable which holds the data</param>
        /// <param name="colCount">Number of columns</param>
        private static void WriteOutHeaderRow(DataTable dt, int colCount)
        {
            string CSVHeaderRow = string.Empty;
            for (int col = 0; col <= colCount - 1; col++)
            {
                CSVHeaderRow = string.Format("{0}\"{1}\",", CSVHeaderRow, dt.Columns[col].ColumnName);
            }
            WriteRow(CSVHeaderRow);
        }

        /// <summary>
        /// Writes the data rows of a datatable as Http Responses
        /// </summary>
        /// <param name="dt">DataTable which holds the data</param>
        /// <param name="colCount">Number of columns</param>
        /// <param name="rowCount">Number of columns</param>
        private static void WriteOutDataRows(DataTable dt, int colCount, int rowCount)
        {
            string CSVDataRow = string.Empty;
            for (int row = 0; row <= rowCount - 1; row++)
            {
                var dataRow = dt.Rows[row];
                CSVDataRow = string.Empty;
                for (int col = 0; col <= colCount - 1; col++)
                {
                    CSVDataRow = string.Format("{0}\"{1}\",", CSVDataRow, dataRow[col]);
                }
                WriteRow(CSVDataRow);
            }
        }

        /// <summary>
        /// Write out a row as an Http Response.
        /// </summary>
        /// <param name="row">The data row to write out</param>
        private static void WriteRow(string row)
        {
            //System.Web.HttpContext.Current.Response.Write(row.TrimEnd(","));
            System.Web.HttpContext.Current.Response.Write(row.TrimEnd(','));
            System.Web.HttpContext.Current.Response.Write(Environment.NewLine);
        }

        #endregion

        #region Lock and Un-Lock
        [HttpPost]
        public JsonResult CreateLockData(string lockDate)
        {

            _employeeProfileService.CreateLockData(lockDate);
            return Json(new { Message = AplosMessage.Success });
        }
        #endregion

        #region IDCard Issue

        [HttpGet, Authorize]
        public JsonResult GetAutoSequence(string empSystemId)
        {
            return Json(_employeeProfileService.GetAutoSequence(empSystemId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetIssueIdCardByEmployee(string employeeId)
        {
            return Json(_employeeProfileService.GetIssueIdCardByEmployee(employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetWarningLetterByEmployee(string employeeId)
        {
            return Json(_employeeProfileService.GetWarningLetterByEmployee(employeeId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult CreateEmployeeIdCardIssue(EmployeeIdCardIssue employeeIdCardIssue)
        {
            InsertOrUpdateEmployeeIdCardIssue(employeeIdCardIssue);
            return Json(new { Message = AplosMessage.Success });
        }

        private string GeIDIssuePK()
        {
            string sID = string.Empty;
            bplib.clsGenID objGenID = new bplib.clsGenID();
            objGenID.GenerateIDYearly(DateTime.Now.ToShortDateString().ToString(), nameof(EmployeeIdCardIssue), out sID);
            return sID;
        }

        private void InsertOrUpdateEmployeeIdCardIssue(EmployeeIdCardIssue data)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            ConnectionManager.DAL.ConManager objCon;
            try
            {

                string sql = "SELECT * FROM [dbo].[EmployeeIdCardIssue] WHERE Id='" + data.Id + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(sql, out DataSet dsMaster, false, "1");

                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    DataRow dr = dsMaster.Tables[0].NewRow();

                    dr["Id"] = GeIDIssuePK();
                    dr["Sequence"] = data.Sequence;
                    dr["EmpSystemId"] = data.EmpSystemId;
                    dr["EmployeeWorkTypeId"] = data.EmployeeWorkTypeId;
                    dr["IssueDate"] = data.IssueDate;

                    if (String.IsNullOrEmpty(data.ExpiryDate.ToString()))
                    {
                        dr["ExpiryDate"] = DBNull.Value;
                    }
                    else
                    {
                        dr["ExpiryDate"] = data.ExpiryDate;
                    }


                    dr["AddedBy"] = identity.Name;
                    dr["AddedDate"] = DateTime.Now;
                    dr["AddedFromIP"] = identity.IPAddress;


                    dsMaster.Tables[0].Rows.Add(dr);
                }
                else
                {
                    //edit
                    DataRow dr = dsMaster.Tables[0].DefaultView[0].Row;

                    dr.BeginEdit();

                    dr["Sequence"] = data.Sequence;
                    dr["EmpSystemId"] = data.EmpSystemId;
                    dr["EmployeeWorkTypeId"] = data.EmployeeWorkTypeId;
                    dr["IssueDate"] = data.IssueDate;
                    if (String.IsNullOrEmpty(data.ExpiryDate.ToString()))
                    {
                        dr["ExpiryDate"] = DBNull.Value;
                    }
                    else
                    {
                        dr["ExpiryDate"] = data.ExpiryDate;
                    }


                    dr["UpdatedBy"] = identity.Name;
                    dr["UpdatedFromIP"] = identity.IPAddress;
                    dr["UpdatedDate"] = System.DateTime.Now.ToString();

                    dr.EndEdit();
                }

                clsStaticInfo obj = new clsStaticInfo();
                obj.SaveDataSets(dsMaster);
            }
            catch (Exception ex)
            {

                throw (ex);
            }
        }

        #endregion

        #region  EmployeeOperation     

        [HttpGet, Authorize]
        public ActionResult GetSavedOperationData(string empsystemId)
        {
            return Json(employeeProfile.GetSavedOperationData(empsystemId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetAllEmployeeOperationData()
        {
            var jsondata = Json(employeeProfile.GetAllEmployeeOperationData(), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpGet, Authorize]
        public ActionResult GetAllEmployeeOperationArchiveData()
        {
            var jsondata = Json(employeeProfile.GetAllEmployeeOperationArchiveData(), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }


        [HttpGet, Authorize]
        public ActionResult GetAllEmployeeOperationVariationData()
        {
            var jsondata = Json(employeeProfile.GetAllEmployeeOperationVariationData(), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpGet, Authorize]
        public ActionResult GetAllEmployeeOperationVariationArchiveData()
        {
            var jsondata = Json(employeeProfile.GetAllEmployeeOperationVariationArchiveData(), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public JsonResult SaveOperation(List<EmployeeOperation> data, string EmpSystemId)
        {
            try
            {
                CustomIdentity identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

                IdentityParameter para = new IdentityParameter
                {
                    AddedBy = identity.Name,
                    AddedDate = DateTime.Now,
                    AddedFromIP = identity.IPAddress,
                    UpdatedBy = identity.Name,
                    UpdatedDate = DateTime.Now,
                    UpdatedFromIP = identity.IPAddress
                };

                employeeProfile.SaveOperation(data, para, EmpSystemId);
                return Json(new { Error = false, Data = data, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, ex.Message });
            }
        }


        [HttpPost, Authorize]
        public JsonResult DeleteOperation(string id)
        {
            employeeProfile.DeleteEmployeeOperation(id);
            return Json(new { Message = AplosMessage.Deleted });
        }

        #endregion

        [HttpPost, Authorize]
        public ActionResult SaveSignature(IEnumerable<HttpPostedFileBase> UploadDefault, string UploadDefault_data)
        {
            try
            {
                UploadDefault_data = UploadDefault_data.Replace("\"", "");
                if (string.IsNullOrEmpty(UploadDefault_data))
                    throw new Exception("Save Employee first");

                foreach (var file in UploadDefault)
                {

                    var fileName = Path.GetFileName(UploadDefault_data + new FileInfo(file.FileName).Extension);
                    var destinationPath = Path.Combine(ResourcesPathReader.GetCardHolderSignaturePath(), fileName);

                    if (System.IO.Directory.Exists(ResourcesPathReader.GetCardHolderSignaturePath()) == false)
                    {
                        try
                        {
                            System.IO.Directory.CreateDirectory(ResourcesPathReader.GetCardHolderSignaturePath());
                        }
                        catch (Exception)
                        {

                        }
                    }


                    ConnectionManager.clsConnection connection = new ConnectionManager.clsConnection();
                    string sql = "select* from EmployeeInformation where SystemId='" + UploadDefault_data + "'";
                    DataSet dsLocal = null;
                    connection.BeginTransaction();
                    connection.getDataSet(sql, out dsLocal);
                    connection.CommitTransaction();

                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        dsLocal.Tables[0].Rows[0].BeginEdit();

                        dsLocal.Tables[0].Rows[0]["EmpSignature"] = fileName;

                        dsLocal.Tables[0].Rows[0].EndEdit();

                        file.SaveAs(destinationPath);
                        clsStaticInfo info = new clsStaticInfo();
                        info.SaveDataSets(dsLocal);

                    }
                }
                return Content("");
            }
            catch (Exception ex)
            {
                HttpResponse Response = System.Web.HttpContext.Current.Response;
                Response.Clear();
                Response.ContentType = "application/json; charset=utf-8";
                Response.StatusCode = 204;
                Response.Status = "204 No Content";
                Response.StatusDescription = ex.Message;
                Response.End();

                return Content("");
            }

        }

        [HttpPost, Authorize]
        public ActionResult GetFileInfo(string Id)
        {

            try
            {
                return Json(_sqlRepository.GetDataCollection("SELECT EmpSignature FROM dbo.EmployeeInformation WHERE SystemId ='" + Id + "' "), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet, Authorize]
        public ActionResult IncrementHistory(string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.EmployeeIncrementHistory(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }

        [HttpGet, Authorize]
        public ActionResult ExitInterview(string empId, string reportType, string tempId)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                _employeeProfileService.EmployeeExitInterview(identity.CompanyGroupId, identity.CompanyId, identity.PlantId, empId, "Permanent", reportType, tempId);//, strPathHindi, strPathEnglish, strPathBangla);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }

        [Authorize, HttpGet]
        public JsonResult GetApprovalAuthority()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.GetApprovalAuthority(identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        // To add the WeekOff And teh Non Eligible OT
        //[HttpGet, Authorize]
        //public ActionResult getWeekOff()
        //{
        //    return Json(employeeProfile.getWeekOff(), JsonRequestBehavior.AllowGet);
        //}

        [HttpPost, Authorize]
        public ActionResult getNonEligibleOT(string DesgId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(employeeProfile.getNonEligibleOT(DesgId, identity.PlantId), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public ActionResult GetPrintData(string empId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            employeeProfile.GetAPPLICATIONFORMFORRECRUITMENT(empId);

            return View();
        }

        #region TrainingType

        [Authorize, HttpGet]
        public JsonResult GetTrainingTypeCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM HKP.TrainingType"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetDataList(string column, string value, string entryType)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select top 100 * from (SELECT TT.*,E.EmployeeName ResponsiblePerson FROM [HKP].[TrainingType] TT
LEFT JOIN dbo.EmployeeInformation E ON E.SystemId=TT.ResponsiblePersonId) AS TEMP WHERE " + strkey + " order by sequence";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetTrainingTypeAutoSequence()
        {
            return Json(GetSequence(), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult CreateData(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from [HKP].[TrainingType] where NameOfTraining='" + data["NameOfTraining"] + "' AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same Name Of Training already exists!!!");


                con.OpenDataSetThroughAdapter("select * from [HKP].[TrainingType] where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID("TrainingType", out _Id);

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
        [HttpPost, Authorize]
        public ActionResult DeleteData(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [HKP].[TrainingType] where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }

        private double GetSequence()
        {
            DataTable dt = _sqlRepository.GetDataTable(@"SELECT  isnull(Max(Sequence),0) AS Sequence FROM [HKP].[TrainingType]");
            if (dt.Rows.Count > 0)
                return clsStaticInfo.dbl(dt.Rows[0]["Sequence"].ToString()) + 1;

            return 1;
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

        #region Bulk Upload F&F

        [HttpGet, Authorize]
        public ActionResult GetSampleFile(ReportFormat reportFormat)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            IWorkbook workbook = GetSampleFileServiceMaster(identity.Name);
            var reportFileName = "Bulk Upload F&F Sample File";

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

        public IWorkbook GetSampleFileServiceMaster(string Name)
        {
            #region declare
            OTSBD.clsReport objRpt = null;
            OTSBD.clsStaticInfo objStatic = null;
            objStatic = new OTSBD.clsStaticInfo();
            string OTConsiderOn = string.Empty;

            #endregion
            try
            {
                ReportUtility ru = new ReportUtility();

                ExcelEngine excelEngine = null;
                IApplication application = null;
                var workbook = ru.GetWorkbook(ref excelEngine, 1);
                workbook.Version = ExcelVersion.Excel2013;

                objRpt = new OTSBD.clsReport();
                string toDay = DateTime.Now.ToString("dd-MMM-yyyy");

                excelEngine = new ExcelEngine();
                application = excelEngine.Excel;
                workbook = application.Workbooks.Create(2);

                int xlsRow = 1, xlsCol = 1;
                int endXlsCol = 1;

                #region Lunch Out
                IWorksheet sheet1 = null;
                sheet1 = workbook.Worksheets[0];
                IWorksheet sheetSource = null;
                sheetSource = workbook.Worksheets[1];
                xlsRow = 1;
                int maxRow = 5001;
                clsTemplateDownloadProfile clsTemp = new clsTemplateDownloadProfile();
                string[] _UDC = { "A", "B", "C", "D" };
                clsTemp.CreateSource(_UDC, 12, "UserDefineCategory", ref sheetSource); int colUDC = 0;
                #region ------------------Column Header------------------


                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeCode"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 14; int colEC = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "SystemId"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 11; int colSId = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeName"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 21; int colEN = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOJ"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12; int colDOJ = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "DOS"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12; int colDOS = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Entity"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colEntity = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Company"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 20; int colCompany = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Plant"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colPlant = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeStatus"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 17; int colES = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeCurrentStatus"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 22; int colECS = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "EmployeeUserStatus"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 20; int colEUS = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "UserDefineCategory"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 20; colUDC = xlsCol;
                ru.SetList(ref sheet1, xlsRow, maxRow, xlsCol, sheetSource, colUDC, _UDC.Length); xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Remark"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 20; int colRemark = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ToUpdate"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 10; int colToUpdate = xlsCol;
                endXlsCol = xlsCol;

                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].BorderInside(ExcelLineStyle.Hair);
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].BorderAround(ExcelLineStyle.Hair);
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].WrapText = true;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 23;

                xlsRow++;

                //sheet1.Range[xlsRow, colPurchaseApplicable, xlsRow, colPurchaseApplicable].DataValidation.AllowType = ExcelDataType.Integer;
                //sheet1.Range[xlsRow, colSalesApplicable, xlsRow, colSalesApplicable].DataValidation.AllowType = ExcelDataType.Integer;
                //sheet1.Range[xlsRow, colIndependentApplicable, xlsRow, colIndependentApplicable].DataValidation.AllowType = ExcelDataType.Integer;

                #endregion ------------------Column Header------------------

                DataTable dtData = GetEmployeeData();
                for (int i = 0; i < dtData.Rows.Count; i++)
                {
                    sheet1[xlsRow, colEC].Text = dtData.Rows[i]["EmployeeCode"].ToString();
                    sheet1[xlsRow, colSId].Text = dtData.Rows[i]["SystemId"].ToString();
                    sheet1[xlsRow, colEN].Text = dtData.Rows[i]["EmployeeName"].ToString();
                    sheet1[xlsRow, colDOJ].Text = dtData.Rows[i]["DOJ"].ToString();
                    sheet1[xlsRow, colDOS].Text = dtData.Rows[i]["DOS"].ToString();
                    sheet1[xlsRow, colEntity].Text = dtData.Rows[i]["Entity"].ToString();
                    sheet1[xlsRow, colCompany].Text = dtData.Rows[i]["Company"].ToString();
                    sheet1[xlsRow, colPlant].Text = dtData.Rows[i]["Plant"].ToString();
                    sheet1[xlsRow, colES].Text = dtData.Rows[i]["EmployeeStatus"].ToString();
                    sheet1[xlsRow, colECS].Text = dtData.Rows[i]["EmployeeCurrentStatus"].ToString();
                    sheet1[xlsRow, colEUS].Text = dtData.Rows[i]["EmployeeUserStatus"].ToString();
                    sheet1[xlsRow, colUDC].Text = dtData.Rows[i]["UserDefineCategory"].ToString();
                    sheet1[xlsRow, colRemark].Text = dtData.Rows[i]["Remark"].ToString();
                    sheet1[xlsRow, colToUpdate].Text = dtData.Rows[i]["ToUpdate"].ToString();
                    xlsRow++;
                }


                #region UsedRange Alignment

                sheet1.UsedRange.WrapText = true;
                sheet1.UsedRange.CellStyle.Font.Size = 10;
                sheet1.Range["A1"].CellStyle.Font.Size = 10;
                sheet1.Range["A2"].CellStyle.Font.Size = 10;
                sheet1.UsedRange.IgnoreErrorOptions = ExcelIgnoreError.All;

                #endregion UsedRange Alignment

                #region Page Setup
                sheet1.PageSetup.TopMargin = 0.5;
                sheet1.PageSetup.BottomMargin = 0.7;
                sheet1.PageSetup.PrintTitleRows = "$1:$5";
                sheet1.PageSetup.RightFooter = "&\"Times New Roman\"&06" + "Page " + "&p" + " of " + "&N";
                sheet1.PageSetup.LeftFooter = "&\"Times New Roman\"&06" + "Printed By: " + Name + "\n" + "Print Date && Time: " + DateTime.Now.ToString("dd-MMM-yyyy h:MM tt").ToString();
                sheet1.PageSetup.LeftMargin = 0.5;
                sheet1.PageSetup.RightMargin = 0.2;
                sheet1.PageSetup.Orientation = ExcelPageOrientation.Landscape;
                sheet1.PageSetup.FitToPagesTall = 0;
                sheet1.PageSetup.FitToPagesWide = 1;
                sheet1.PageSetup.PaperSize = ExcelPaperSize.PaperA4;
                sheet1.IsDisplayZeros = false;
                sheet1.Name = "Sheet1";
                #endregion Page Setup

                #endregion  Lunch Out

                return workbook;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetEmployeeData()
        {
            var cmdText = @"Select E.EmployeeCode,E.SystemId,E.EmployeeName,FORMAT(E.DOJ,'dd-MMM-yyyy') DOJ,FORMAT(E.DOS,'dd-MMM-yyyy') DOS
,En.UserName Entity,C.UserName Company,P.UserName Plant,E.EmployeeStatus,E.EmployeeCurrentStatus,E.EmployeeUserStatus,E.UserDefineCategory,E.Remark,''ToUpdate
From dbo.EmployeeInformation E
Left Join MST.ManpowerBudget M ON M.Id=E.BudgetCode
Left Join ORG.Entity En ON En.Id=M.EntityId
Left join Org.Company C ON C.Id=E.CompanyId
Left join Org.Plant P ON P.Id=E.PlantId
Where E.EmpType<>'Guest' Order By E.EmployeeCodeNumeric";
            return _sqlRepository.GetDataTable(cmdText);
        }

        [HttpPost, Authorize]
        public JsonResult ImportData(FormCollection form)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                List<UploadedEmployeeViewModel> data = new List<UploadedEmployeeViewModel>();

                var file = Request.Files["file"];

                if (file != null)
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (extension.ToLower() == ".xlsx" || extension.ToLower() == ".xls")
                    {

                    }
                    else
                        throw new CustomException(Resources.ExcelUploadError);
                }
                else
                {
                    throw new CustomException(Resources.ExcelUploadError);
                }
                string path = "";
                if (file != null)
                {
                    path = Path.Combine(ResourcesPathReader.GetAttendanceRawData(), file.FileName);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                        file.SaveAs(path);
                    }
                    else
                    {
                        file.SaveAs(path);
                    }
                }
                FileInfo docFile;
                string exception = "\r\n";
                try
                {
                    try
                    {
                        string connString = string.Empty;
                        ExcelEngine excelEngine = null;
                        IApplication application = null;
                        IWorkbook workbook = null;

                        excelEngine = new ExcelEngine();
                        application = excelEngine.Excel;
                        workbook = excelEngine.Excel.Workbooks.Open(path);

                        DataTable dt = workbook.Worksheets[0].ExportDataTable(workbook.Worksheets[0].UsedRange, ExcelExportDataTableOptions.ColumnNames);
                        DataSet dsExcel = new DataSet();
                        dsExcel.Tables.Add(dt);


                        docFile = new FileInfo(path);
                        if (docFile.Exists)
                        {
                            exception += "\r\nTrying to delete";
                            docFile.Delete();
                        }

                        if (dsExcel.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsExcel.Tables[0].Rows.Count; i++)
                            {
                                UploadedEmployeeViewModel vm = new UploadedEmployeeViewModel();

                                vm.EmployeeCode = dsExcel.Tables[0].Rows[i][0].ToString().Trim();
                                vm.SystemId = dsExcel.Tables[0].Rows[i][1].ToString().Trim();
                                vm.EmployeeName = dsExcel.Tables[0].Rows[i][2].ToString().Trim();
                                vm.DOJ = dsExcel.Tables[0].Rows[i][3].ToString().Trim();
                                vm.DOS = dsExcel.Tables[0].Rows[i][4].ToString().Trim();
                                vm.Entity = dsExcel.Tables[0].Rows[i][5].ToString().Trim();
                                vm.Company = dsExcel.Tables[0].Rows[i][6].ToString().Trim();
                                vm.Plant = dsExcel.Tables[0].Rows[i][7].ToString().Trim();
                                vm.EmployeeStatus = dsExcel.Tables[0].Rows[i][8].ToString().Trim();
                                vm.EmployeeCurrentStatus = dsExcel.Tables[0].Rows[i][9].ToString().Trim();
                                vm.EmployeeUserStatus = dsExcel.Tables[0].Rows[i][10].ToString().Trim();
                                vm.UserDefineCategory = dsExcel.Tables[0].Rows[i][11].ToString().Trim();
                                vm.Remark = dsExcel.Tables[0].Rows[i][11].ToString().Trim();

                                data.Add(vm);

                            }
                        }
                        else
                        {
                            throw new Exception("Please Select File");
                        }
                    }
                    catch (Exception ex)
                    {

                        docFile = new FileInfo(path);
                        if (docFile.Exists)
                        {
                            docFile.Delete();
                        }
                        throw (ex);
                    }

                }
                catch (Exception ex)
                {
                    //throw ex;
                }
                finally
                {
                }
                JsonResult json = Json(data, JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpPost, Authorize]
        public JsonResult SaveUploadedData(List<Dictionary<string, object>> data)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            string _Id = string.Empty;
            try
            {
                #region Entity 

                string tempEmpSysId = "''";
                for (int i = data.Count - 1; i >= 0; i--)
                {
                    var item = data.ElementAt(i);
                    tempEmpSysId += ",'" + item["SystemId"] + "'";
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.EmployeeInformation Where SystemID IN (" + tempEmpSysId + ")", out dsBC, false, "1");

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        DataView dv = new DataView(dsBC.Tables[0]);
                        dv.RowFilter = "SystemId='" + item["SystemId"] + "'";

                        if (dv.Count > 0)
                        {
                            DataRow drmo = dv[0].Row;
                            NewEditLogRow(drmo, item);
                        }
                    }


                }
                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Data = data, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }
        private void NewEditLogRow(DataRow dr, Dictionary<string, object> sourceData)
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
            dr["DateUpdated"] = System.DateTime.Now.ToString();
            dr.EndEdit();
        }

        public class UploadedEmployeeViewModel
        {
            public string EmployeeCode { get; set; }
            public string SystemId { get; set; }
            public string EmployeeName { get; set; }
            public string DOJ { get; set; }
            public string DOS { get; set; }
            public string Entity { get; set; }
            public string Company { get; set; }
            public string Plant { get; set; }
            public string EmployeeStatus { get; set; }
            public string EmployeeCurrentStatus { get; set; }
            public string EmployeeUserStatus { get; set; }
            public string UserDefineCategory { get; set; }
            public string Remark { get; set; }
            public string ToUpdate { get; set; }

        }

        #endregion

        #region Daily Target Upload

        [HttpGet, Authorize]
        public ActionResult GetDailyTargetSampleFile(ReportFormat reportFormat, string entityId, string targetDate, string processId, string shiftId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            IWorkbook workbook = GetDailyTargetSampleFile(identity.Name, entityId, targetDate, processId, shiftId);
            var reportFileName = "Daily Target Upload Sample File";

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
        private void GetWorkCenter(string entityId, string processId, out System.Data.DataSet dsRef)
        {
            string strSQL;
            ConnectionManager.DAL.ConManager objCon;
            try
            {
                strSQL = @"select  UserName+'_#'+Id WorkCenter from [SCS].[WorkCenterMaster] where EntityId='" + entityId + "' AND ProcessId='" + processId + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSQL, out dsRef, false, "1");
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }
        public void CreateSource(DataSet ds, int Col, string Header, ref IWorksheet sheetSource)
        {
            try
            {
                ReportUtility ru = new ReportUtility();
                ru.SetText(ref sheetSource, 1, Col, Header);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var un = ds.Tables[0].Rows[i]["WorkCenter"].ToString();
                    int k = i + 2;
                    ru.SetText(ref sheetSource, k, Col, un);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public IWorkbook GetDailyTargetSampleFile(string Name, string entityId, string targetDate, string processId, string shiftId)
        {
            #region declare
            OTSBD.clsReport objRpt = null;
            OTSBD.clsStaticInfo objStatic = null;
            objStatic = new OTSBD.clsStaticInfo();
            string OTConsiderOn = string.Empty;
            DataSet dsWorkcenter;
            #endregion
            try
            {
                ReportUtility ru = new ReportUtility();

                ExcelEngine excelEngine = null;
                IApplication application = null;
                var workbook = ru.GetWorkbook(ref excelEngine, 1);
                workbook.Version = ExcelVersion.Excel2013;

                objRpt = new OTSBD.clsReport();
                string toDay = DateTime.Now.ToString("dd-MMM-yyyy");

                excelEngine = new ExcelEngine();
                application = excelEngine.Excel;
                workbook = application.Workbooks.Create(2);
                GetWorkCenter(entityId, processId, out dsWorkcenter);
                int xlsRow = 1, xlsCol = 1;
                int endXlsCol = 1;

                #region Lunch Out
                IWorksheet sheet1 = null;
                sheet1 = workbook.Worksheets[0];
                IWorksheet sheetSource = null;
                sheetSource = workbook.Worksheets[1];
                xlsRow = 1;

                CreateSource(dsWorkcenter, 1, "WorkCenter", ref sheetSource); int WorkCenterCol = 1;

                int maxRow = 5001;
                clsTemplateDownloadProfile clsTemp = new clsTemplateDownloadProfile();
                string[] _UDC = { "A", "B", "C", "D" };
                clsTemp.CreateSource(_UDC, 12, "UserDefineCategory", ref sheetSource); int colUDC = 0;
                #region ------------------Column Header------------------



                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "TargetDate"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colTargetDate = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Shift"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 14; int colShiftName = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Process"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 14; int colProcessId = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "WorkCenter", ExcelKnownColors.Red); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 20; int colWorkCenter = xlsCol; //xlsCol += 1;
                //ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "WorkCenter", ExcelKnownColors.Red);
                //ru.SetList(ref sheet1, xlsRow + 1, maxRow, xlsCol, dsSalutation); xlsCol += 1;
                ru.SetList(ref sheet1, xlsRow, maxRow, xlsCol, sheetSource, WorkCenterCol, dsWorkcenter.Tables[0].Rows.Count); xlsCol += 1;

                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "ProductionOrderId"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 22; int colProductionOrderId = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "StyleNo"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 22; int colStyleNo = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "QtyPerHour"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 12; int colQtyPerHour = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Operator"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 10; int colOperator = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Helper"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 10; int colHelper = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "SPT"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 10; int colSPT = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "Remarks"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 22; int colRemarks = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "WorkCenterIncharge"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colWorkCenterIncharge = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "QCIncharge"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colQCIncharge = xlsCol; xlsCol += 1;
                ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "WorkingHour"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colWorkingHour = xlsCol; xlsCol += 1;
                //ru.SetHeaderText(ref sheet1, xlsRow, xlsCol, "WorkCenterMasterId"); sheet1.Range[xlsRow, xlsCol].ColumnWidth = 15; int colWorkCenterId = xlsCol; xlsCol += 1;


                endXlsCol = xlsCol;

                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].BorderInside(ExcelLineStyle.Hair);
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].BorderAround(ExcelLineStyle.Hair);
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].WrapText = true;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].CellStyle.Font.Bold = true;
                sheet1.Range[xlsRow, 1, xlsRow, endXlsCol].RowHeight = 23;

                xlsRow++;

                #endregion ------------------Column Header------------------

                DataTable dtData = GetDailyTargetData(entityId, targetDate, processId, shiftId);
                for (int i = 0; i < dtData.Rows.Count; i++)
                {


                    sheet1[xlsRow, colTargetDate].Text = dtData.Rows[i]["TargetDate"].ToString(); //targetDate;
                    sheet1[xlsRow, colShiftName].Text = dtData.Rows[i]["ShiftName"].ToString();
                    sheet1[xlsRow, colProcessId].Text = dtData.Rows[i]["ProcessName"].ToString();
                    sheet1[xlsRow, colWorkCenter].Text = dtData.Rows[i]["WorkCenter"].ToString();
                    sheet1[xlsRow, colProductionOrderId].Text = dtData.Rows[i]["ProductionOrderId"].ToString();
                    sheet1[xlsRow, colStyleNo].Text = dtData.Rows[i]["StyleNo"].ToString();
                    sheet1[xlsRow, colQtyPerHour].Text = dtData.Rows[i]["QtyPerHour"].ToString();
                    sheet1[xlsRow, colOperator].Text = dtData.Rows[i]["Operator"].ToString();
                    sheet1[xlsRow, colHelper].Text = dtData.Rows[i]["Helper"].ToString();
                    sheet1[xlsRow, colSPT].Text = dtData.Rows[i]["SPT"].ToString();
                    sheet1[xlsRow, colRemarks].Text = dtData.Rows[i]["Remarks"].ToString();
                    sheet1[xlsRow, colWorkCenterIncharge].Text = dtData.Rows[i]["WorkCenterIncharge"].ToString();
                    sheet1[xlsRow, colQCIncharge].Text = dtData.Rows[i]["QCIncharge"].ToString();
                    sheet1[xlsRow, colWorkingHour].Text = dtData.Rows[i]["WorkingHour"].ToString();
                    xlsRow++;
                }


                #region UsedRange Alignment

                sheet1.UsedRange.WrapText = true;
                sheet1.UsedRange.CellStyle.Font.Size = 10;
                sheet1.Range["A1"].CellStyle.Font.Size = 10;
                sheet1.Range["A2"].CellStyle.Font.Size = 10;
                sheet1.UsedRange.IgnoreErrorOptions = ExcelIgnoreError.All;

                #endregion UsedRange Alignment

                #region Page Setup
                sheet1.PageSetup.TopMargin = 0.5;
                sheet1.PageSetup.BottomMargin = 0.7;
                sheet1.PageSetup.PrintTitleRows = "$1:$5";
                sheet1.PageSetup.RightFooter = "&\"Times New Roman\"&06" + "Page " + "&p" + " of " + "&N";
                sheet1.PageSetup.LeftFooter = "&\"Times New Roman\"&06" + "Printed By: " + Name + "\n" + "Print Date && Time: " + DateTime.Now.ToString("dd-MMM-yyyy h:MM tt").ToString();
                sheet1.PageSetup.LeftMargin = 0.5;
                sheet1.PageSetup.RightMargin = 0.2;
                sheet1.PageSetup.Orientation = ExcelPageOrientation.Landscape;
                sheet1.PageSetup.FitToPagesTall = 0;
                sheet1.PageSetup.FitToPagesWide = 1;
                sheet1.PageSetup.PaperSize = ExcelPaperSize.PaperA4;
                sheet1.IsDisplayZeros = false;
                sheet1.Name = "Sheet1";
                #endregion Page Setup

                #endregion  Lunch Out

                return workbook;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetDailyTargetData(string entityId, string targetDate, string processId, string shiftId)
        {
            var cmdText = @"SELECT DT.TargetDate,DT.TargetQty,DT.SPT,SD.UserName ShiftName,wcm.UserName+'_#'+wcm.Id WorkCenter
            ,DT.WorkCenterMasterId,P.UserName ProcessName,DT.ProductionOrderId,DT.Operator,DT.Helper,DT.Remarks, DT.ShiftId,DT.ProcessId
,WI.EmployeeCode WorkCenterIncharge,QC.EmployeeCode QCIncharge,DT.WorkingHour,DT.QtyPerHour ,DT.StyleNo 
            FROM [dbo].[DailyTarget] DT 
            LEFT JOIN ShiftDefination  SD ON SD.SystemId=DT.ShiftId
            LEFT JOIN [SCS].[WorkCenterMaster] wcm on wcm.Id=DT.WorkCenterMasterId
            LEFT JOIN TRN.ProductionOrder PO ON PO.Id=DT.ProductionOrderId
            LEFT JOIN trn.ProductionBulletinTemplate pb on DT.ProductionOrderId = pb.ProductionOrderId
			LEFT JOIN [HKP].[Process] P ON P.Id=DT.ProcessId
			LEFT JOIN [DBO].[EmployeeInformation] WI ON WI.SystemId=DT.WorkCenterIncharge
			LEFT JOIN [DBO].[EmployeeInformation] QC ON QC.SystemId=DT.QCIncharge
            WHERE DT.ShiftId='" + shiftId + "' and DT.ProcessId='" + processId + @"' 
            AND DT.TargetDate = (
            SELECT MAX(DT2.TargetDate)
            FROM [dbo].[DailyTarget] DT2
            WHERE DT2.ShiftId=DT.ShiftId AND DT2.ProcessId=DT.ProcessId AND DT2.TargetDate<='" + targetDate + @"'
            )";

            return _sqlRepository.GetDataTable(cmdText);
        }

        [HttpPost, Authorize]
        public JsonResult ImportDailyTargetData(FormCollection form)
        {
            try
            {
                ConnectionManager.DAL.ConManager objCon;
                DataSet dsBC;
                DataSet dsWorkCenIncharge;
                DataSet dsQCIncharge;
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                List<UploadedDailyTargetViewModel> data = new List<UploadedDailyTargetViewModel>();

                var file = Request.Files["file"];

                if (file != null)
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (extension.ToLower() == ".xlsx" || extension.ToLower() == ".xls")
                    {

                    }
                    else
                        throw new CustomException(Resources.ExcelUploadError);
                }
                else
                {
                    throw new CustomException(Resources.ExcelUploadError);
                }
                string path = "";
                if (file != null)
                {
                    path = Path.Combine(ResourcesPathReader.GetAttendanceRawData(), file.FileName);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                        file.SaveAs(path);
                    }
                    else
                    {
                        file.SaveAs(path);
                    }
                }
                FileInfo docFile;
                string exception = "\r\n";
                try
                {
                    try
                    {
                        string connString = string.Empty;
                        ExcelEngine excelEngine = null;
                        IApplication application = null;
                        IWorkbook workbook = null;

                        excelEngine = new ExcelEngine();
                        application = excelEngine.Excel;
                        workbook = excelEngine.Excel.Workbooks.Open(path);

                        DataTable dt = workbook.Worksheets[0].ExportDataTable(workbook.Worksheets[0].UsedRange, ExcelExportDataTableOptions.ColumnNames);
                        DataSet dsExcel = new DataSet();
                        dsExcel.Tables.Add(dt);

                        docFile = new FileInfo(path);
                        if (docFile.Exists)
                        {
                            exception += "\r\nTrying to delete";
                            docFile.Delete();
                        }

                        if (dsExcel.Tables[0].Rows.Count > 0)
                        {
                            string productionOrderIds = string.Join(",",
                            dt.AsEnumerable().Where(row => row["ProductionOrderId"] != DBNull.Value)
                            .Select(row => row["ProductionOrderId"].ToString()));

                            ///
                            // ফাঁকা/NULL/স্পেস মান বাদ + ডুপ্লিকেট বাদ + একক উদ্ধৃতি escape
                            Func<DataTable, string, string> BuildInList = (table, column) =>
                                string.Join(",",
                                    table.AsEnumerable()
                                         .Where(row => row[column] != DBNull.Value
                                                    && !string.IsNullOrWhiteSpace(row[column].ToString()))
                                         .Select(row => row[column].ToString().Trim())
                                         .Distinct()
                                         .Select(v => "'" + v.Replace("'", "''") + "'"));

                            string workcenterIncharges = BuildInList(dt, "WorkCenterIncharge");
                            string qcIncharges = BuildInList(dt, "QCIncharge");


                            objCon = new ConnectionManager.DAL.ConManager("1");
                            objCon.OpenDataSetThroughAdapter("SELECT * FROM [TRN].[ProductionOrder]  where Id in (" + productionOrderIds + " )", out dsBC, false, "1");

                            if (!string.IsNullOrEmpty(workcenterIncharges))
                                objCon.OpenDataSetThroughAdapter(
                                    "SELECT * FROM [DBO].[EmployeeInformation] WHERE EmployeeCode IN (" + workcenterIncharges + ")",
                                    out dsWorkCenIncharge, false, "1");
                            else
                                dsWorkCenIncharge = new DataSet();

                            if (!string.IsNullOrEmpty(qcIncharges))
                                objCon.OpenDataSetThroughAdapter(
                                    "SELECT * FROM [DBO].[EmployeeInformation] WHERE EmployeeCode IN (" + qcIncharges + ")",
                                    out dsQCIncharge, false, "1");
                            else
                                dsQCIncharge = new DataSet();

                            for (int i = 0; i < dsExcel.Tables[0].Rows.Count; i++)
                            {
                                if (i == 14)
                                {

                                }
                                if (!string.IsNullOrEmpty(dsExcel.Tables[0].Rows[i][3].ToString().Trim()))
                                {
                                    UploadedDailyTargetViewModel vm = new UploadedDailyTargetViewModel();
                                    DataView dv = new DataView(dsBC.Tables[0]);
                                    dsBC.Tables[0].DefaultView.RowFilter = "Id='" + dsExcel.Tables[0].Rows[i][4].ToString().Trim() + "'";
                                    // dsWorkCenIncharge.Tables[0].DefaultView.RowFilter = "EmployeeCode='" + dsExcel.Tables[0].Rows[i][11].ToString().Trim() + "'";

                                    if (dsExcel.Tables[0].Rows[i][4].ToString().Trim() != DBNull.Value.ToString() && dsBC.Tables[0].DefaultView.Count == 0)
                                    {
                                        throw new Exception("ProductionOrder no '" + dsExcel.Tables[0].Rows[i][4].ToString().Trim() + "' not valid PO. Please check !!");

                                    }


                                    vm.TargetDate = dsExcel.Tables[0].Rows[i][0].ToString().Trim();
                                    vm.ShiftName = dsExcel.Tables[0].Rows[i][1].ToString().Trim();
                                    vm.ProcessId = dsExcel.Tables[0].Rows[i][2].ToString().Trim();
                                    vm.WorkCenter = dsExcel.Tables[0].Rows[i][3].ToString().Trim();
                                    vm.ProductionOrderId = dsExcel.Tables[0].Rows[i][4].ToString().Trim();
                                    vm.StyleNo = dsExcel.Tables[0].Rows[i][5].ToString().Trim();
                                    vm.QtyPerHour = ParseDecimalOrFormula(dsExcel.Tables[0].Rows[i][6]);
                                    vm.Operator = ParseDecimalOrFormula(dsExcel.Tables[0].Rows[i][7]);
                                    vm.Helper = ParseDecimalOrFormula(dsExcel.Tables[0].Rows[i][8]);
                                    vm.SPT = ParseDecimalOrFormula(dsExcel.Tables[0].Rows[i][9]);
                                    vm.Remarks = dsExcel.Tables[0].Rows[i][10].ToString().Trim();
                                    //vm.WorkCenterIncharge = dsWorkCenIncharge.Tables[0].DefaultView[0]["SystemId"].ToString();
                                    vm.TargetQty = vm.QtyPerHour * Convert.ToDecimal(dsExcel.Tables[0].Rows[i][13]);
                                    vm.WorkingHour = Convert.ToDecimal(dsExcel.Tables[0].Rows[i][13]);

                                    Func<DataSet, object, string> SystemIdByCode = (ds, code) =>
                                    {
                                        if (ds == null || ds.Tables.Count == 0 || code == null || code == DBNull.Value) return string.Empty;
                                        var row = ds.Tables[0].AsEnumerable()
                                            .FirstOrDefault(r => r["EmployeeCode"].ToString().Trim() == code.ToString().Trim());
                                        return row != null && row["SystemId"] != DBNull.Value ? row["SystemId"].ToString() : string.Empty;
                                    };

                                    vm.WorkCenterIncharge = SystemIdByCode(dsWorkCenIncharge, dt.Rows[i]["WorkCenterIncharge"]);
                                    vm.QCIncharge = SystemIdByCode(dsQCIncharge, dt.Rows[i]["QCIncharge"]);

                                    data.Add(vm);
                                }
                            }
                        }
                        else
                        {
                            throw new Exception("Please Select File");
                        }
                    }
                    catch (Exception ex)
                    {
                        docFile = new FileInfo(path);
                        if (docFile.Exists)
                        {
                            docFile.Delete();
                        }
                        throw (ex);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                }
                JsonResult json = Json(data, JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });
            }
        }
        private decimal ParseDecimalOrFormula(object cellValue)
        {
            if (cellValue == null || cellValue == DBNull.Value)
                return 0;

            string text = cellValue.ToString().Trim();
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // Direct number (covers the normal case, e.g. "25", "25.5")
            if (decimal.TryParse(text, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal directValue))
                return directValue;

            // Strip a leading "=" if the cell was entered as an Excel formula string, e.g. "=200/4"
            if (text.StartsWith("="))
                text = text.Substring(1).Trim();

            // Simple two-operand expression: 200/4, 200*4, 200+4, 200-4
            var match = System.Text.RegularExpressions.Regex.Match(
                text, @"^(-?\d+(\.\d+)?)\s*([\+\-\*/])\s*(-?\d+(\.\d+)?)$");

            if (match.Success)
            {
                decimal left = decimal.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                decimal right = decimal.Parse(match.Groups[4].Value, System.Globalization.CultureInfo.InvariantCulture);
                char op = match.Groups[3].Value[0];

                switch (op)
                {
                    case '/':
                        return right == 0 ? 0 : left / right;
                    case '*':
                        return left * right;
                    case '+':
                        return left + right;
                    case '-':
                        return left - right;
                }
            }

            // Couldn't parse as a number or a simple formula — default to 0
            return 0;
        }
        private int ParseIntOrDefault(object cellValue)
        {
            if (cellValue == null || cellValue == DBNull.Value)
                return 0;

            string text = cellValue.ToString().Trim();
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // handles "25", "25.0" style cells (Excel numeric cells often round-trip as double text)
            if (int.TryParse(text, out int intVal))
                return intVal;

            if (decimal.TryParse(text, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal decVal))
                return (int)decVal;

            return 0;
        }
        [HttpPost, Authorize]
        public JsonResult SaveDailyTargetUploadedData(List<Dictionary<string, object>> data, string targetDate, string processId, string shiftId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            DataSet dsPO;

            DataSet dsWorkCenIncharge = new DataSet();
            DataSet dsQCIncharge = new DataSet();
            string _Id = string.Empty;
            try
            {
                #region Entity 
                string productionOrderIds = string.Join(",",
                            data.AsEnumerable().Where(row => row["ProductionOrderId"] != DBNull.Value)
                            .Select(row => row["ProductionOrderId"].ToString()));

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM [dbo].[DailyTarget]  where ShiftId='" + shiftId + "' and ProcessId='" + processId + "' and TargetDate='" + targetDate + @"'", out dsBC, false, "1");
                objCon.OpenDataSetThroughAdapter(@"select pb.ProductionOrderId,bt.TotalSPT from  trn.ProductionBulletinTemplate pb 
            LEFT JOIN trn.ProductionBulletinTemplateMaster pt on pt.ProductionBulletinTemplateId = pb.Id
            LEFT JOIN DBO.ProducitonBulletinCalculation bt on  pt.Id = bt.ProductionBulletinTemplateMasterId
            WHERE pb.ProductionOrderId IN ('" + productionOrderIds + "') ", out dsPO, false, "1");

                if (data != null)
                {
                    // EmployeeCode -> SystemId (ফাঁকা কোড বাদ)
                    Func<DataSet, Dictionary<string, string>> ToMap = ds =>
                    {
                        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        if (ds != null && ds.Tables.Count > 0)
                            foreach (DataRow r in ds.Tables[0].Rows)
                            {
                                string code = r["EmployeeCode"].ToString().Trim();
                                if (code != "" && !map.ContainsKey(code))
                                    map[code] = r["SystemId"] == DBNull.Value ? "" : r["SystemId"].ToString();
                            }
                        return map;
                    };

                    var wcMap = ToMap(dsWorkCenIncharge);
                    var qcMap = ToMap(dsQCIncharge);

                    // কী না থাকলে বা মান ফাঁকা হলে "" ফেরত দেয়
                    Func<Dictionary<string, object>, string, string> Get = (d, key) =>
                        d.ContainsKey(key) && d[key] != null ? d[key].ToString().Trim() : "";
                    foreach (var item in data)
                    {
                        //item["TargetDate"] = Convert.ToDateTime(item["TargetDate"]);
                        DataView dv = new DataView(dsBC.Tables[0]);
                        dsBC.Tables[0].DefaultView.RowFilter = "ShiftId='" + shiftId + "' AND ProcessId= '" + processId + "' AND TargetDate= '" + item["TargetDate"] + "' AND ProductionOrderId = '" + item["ProductionOrderId"] + "'AND WorkCenterMasterId = '" + GetPK(item["WorkCenter"].ToString()) + "'";

                        if (dsBC.Tables[0].DefaultView.Count == 0)
                        {
                            DataView po = new DataView(dsPO.Tables[0]);
                            dsPO.Tables[0].DefaultView.RowFilter = "ProductionOrderId='" + item["ProductionOrderId"] + "'";
                            //dsWorkCenIncharge.Tables[0].DefaultView.RowFilter = "EmployeeCode='" + item["WorkCenterInCharge"] + "'";
                            //dsQCIncharge.Tables[0].DefaultView.RowFilter = "EmployeeCode='" + item["QCInCharge"] + "'";
                            string wcSystemId;
                            if (!wcMap.TryGetValue(Get(item, "WorkCenterIncharge"), out wcSystemId) || string.IsNullOrWhiteSpace(wcSystemId))
                                item["WorkCenterIncharge"] = DBNull.Value;
                            else
                                item["WorkCenterIncharge"] = wcSystemId;

                            string qcSystemId;
                            if (!qcMap.TryGetValue(Get(item, "QCIncharge"), out qcSystemId) || string.IsNullOrWhiteSpace(qcSystemId))
                                item["QCIncharge"] = DBNull.Value;
                            else
                                item["QCIncharge"] = qcSystemId;


                            if (dsPO.Tables[0].DefaultView.Count > 0)
                            {
                                item["SPT"] = Convert.ToDecimal(dsPO.Tables[0].DefaultView[0]["TotalSPT"]).ToString();
                            }
                            item["ShiftId"] = shiftId;
                            item["ProcessId"] = processId;
                            item["TargetDate"] = targetDate;
                            item["WorkCenterMasterId"] = GetPK(item["WorkCenter"].ToString());
                            AddNewRow(dsBC.Tables[0], item);
                        }
                        else
                        {


                            DataRow dr = dsBC.Tables[0].DefaultView[0].Row;
                            dr.BeginEdit();
                            dr["ShiftId"] = shiftId;
                            dr["ProcessId"] = processId;
                            dr["TargetDate"] = targetDate;
                            dr["WorkCenterMasterId"] = GetPK(item["WorkCenter"].ToString());
                            dr["TargetQty"] = item["TargetQty"];
                            dr["SPT"] = item["SPT"];
                            dr["ProductionOrderId"] = item["ProductionOrderId"];
                            dr["Operator"] = item["Operator"];
                            dr["Helper"] = item["Helper"];
                            dr["Remarks"] = item["Remarks"];
                            dr["StyleNo"] = item["StyleNo"];
                            dr["QtyPerHour"] = item["QtyPerHour"];
                            dr["WorkingHour"] = item["WorkingHour"];
                            Func<Dictionary<string, string>, object, object> ResolveIncharge = (map, v) =>
                            {
                                string s = (v == null || v == DBNull.Value) ? "" : v.ToString().Trim();
                                if (s == "") return DBNull.Value;
                                string sys;
                                return (map.TryGetValue(s, out sys) && sys != "") ? (object)sys : s;
                            };
                            if (item.ContainsKey("WorkCenterIncharge"))
                                item["WorkCenterIncharge"] = ResolveIncharge(wcMap, item["WorkCenterIncharge"]);
                            if (item.ContainsKey("QCIncharge"))
                                item["QCIncharge"] = ResolveIncharge(qcMap, item["QCIncharge"]);

                            dr["AddedBy"] = dsBC.Tables[0].Rows[0]["AddedBy"].ToString();
                            dr["AddedDate"] = dsBC.Tables[0].Rows[0]["AddedDate"];
                            dr["AddedFromIP"] = dsBC.Tables[0].Rows[0]["AddedFromIP"].ToString();
                            dr["UpdatedBy"] = identity.Name;
                            dr["UpdatedDate"] = System.DateTime.Now.ToString();
                            dr["UpdatedFromIP"] = identity.IPAddress;

                            dr.EndEdit();
                        }
                    }

                }

                #endregion
                OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                obj.SaveDataSets(dsBC);
                return Json(new { Error = false, Data = data, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }
        string GetPK(string colvalue)
        {
            string r = string.Empty;
            string token = "_#";
            try
            {
                //var k = colvalue;
                if (colvalue != null)
                {
                    var _index = colvalue.IndexOf(token);
                    if (_index != -1)
                    {
                        r = colvalue.Substring(_index + token.Length).Trim().Replace("\n", "").Replace("\r", "");
                    }
                }
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost, Authorize]
        public ActionResult GetTargetEmployeeList()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            return Json(GetTargetEmployeeData(), JsonRequestBehavior.AllowGet);

        }

        public IEnumerable<object> GetTargetEmployeeData()
        {
            try
            {
                var sql = @"SELECT P.UserName ProcessName,dte.EntityId,EN.UserName EntityName,WG.UserName WorkGroupName,EM.EmployeeName ,ER.EmployeeName ReportingOfficerName,dte.*
FROM [dbo].[DailyTargetEmployee] dte 
LEFT JOIN HKP.Process P ON P.Id=dte.ProcessId
LEFT JOIN HKP.WorkGroup WG ON WG.Id=dte.WorkGroupId
LEFT JOIN DBO.EmployeeInformation EM ON EM.SystemId=dte.EmployeeId
LEFT JOIN DBO.EmployeeInformation ER ON ER.SystemId=dte.ReportingOfficerId
left join ORG.Entity EN on EN.Id = dte.EntityId";
                return _sqlRepository.GetDataCollection(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost, Authorize]
        public JsonResult SaveDailyTargetEmployeeData(Dictionary<string, object> data, string entityId)
        {

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsBC;
            string _Id = string.Empty;
            try
            {
                #region Entity 
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM [dbo].[DailyTargetEmployee]  where Id='" + data["Id"] + "'", out dsBC, false, "1");
                if (data != null)
                {
                    DataView dv = new DataView(dsBC.Tables[0]);
                    dv.RowFilter = "Id='" + data["Id"] + "'";

                    if (dv.Count == 0)
                    {
                        data["EntityId"] = entityId;
                        AddNewRow(dsBC.Tables[0], data);
                    }
                    else
                    {
                        DataRow drmo = dv[0].Row;
                        EditRow(drmo, data);
                    }

                    OTSBD.clsStaticInfo obj = new OTSBD.clsStaticInfo();
                    obj.SaveDataSets(dsBC);
                }

                #endregion
                return Json(new { Error = false, Data = data, Message = AplosMessage.Updated });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        private string GetDailyTargetEmployeePK()
        {
            string sID = string.Empty;
            bplib.clsGenID objGenID = new bplib.clsGenID();
            objGenID.GenerateIDYearly(DateTime.Now.ToShortDateString().ToString(), "DailyTargetEmployee", out sID);
            return sID;
        }
        public class UploadedDailyTargetViewModel
        {
            public string TargetDate { get; set; }
            public string QCIncharge { get; set; }
            public string ShiftId { get; set; }
            public string WorkCenterMasterId { get; set; }
            public string ProductionOrderId { get; set; }
            public string ProcessId { get; set; }
            public decimal QtyPerHour { get; set; }
            public decimal TargetQty { get; set; }
            public decimal SPT { get; set; }
            public decimal Operator { get; set; }
            public decimal Helper { get; set; }
            public string Remarks { get; set; }
            public decimal WorkingHour { get; set; }
            public string ShiftName { get; set; }
            public string WorkCenter { get; set; }
            public string WorkCenterIncharge { get; set; }
            public string PO { get; set; }
            public string StyleNo { get; set; }

            public string AddedBy { get; set; }
            public DateTime AddedDate { get; set; }
            public string AddedFromIP { get; set; }
            public string UpdatedBy { get; set; }
            public DateTime UpdatedDate { get; set; }
            public string UpdatedFromIP { get; set; }

        }

        [HttpGet, Authorize]
        public ActionResult GetDailyTargetReport(ReportFormat reportFormat, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                var workbook = DailyTargetReport(out string reportFileName, identity.CompanyId, identity.PlantId, identity.PlantName, fromDate, toDate);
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



        public IWorkbook DailyTargetReport(out string reportFileName, string companyId, string plantId, string plantName, DateTime fromDate, DateTime toDate)
        {
            var reportUtility = new ReportUtility();
            var excelEngine = new ExcelEngine();
            var workbook = reportUtility.GetWorkbook(ref excelEngine, 1);
            workbook.Version = ExcelVersion.Excel2013;

            reportFileName = "DailyTargetReport" + toDate.ToString("dd-MMM-yyyy");

            var dsSummary = GetDailyTargetSummaryReportSQL(fromDate, toDate);
            var dsLocal = GetDailyTargetReportSQL(fromDate, toDate);

            // ---- Sheet 1: Summary (one row per date, totals) -----------------------
            var summarySheet = workbook.Worksheets[0];
            summarySheet.Name = "Summary";
            BuildSummarySheet(summarySheet, reportUtility, dsSummary, fromDate, toDate);

            // ---- Sheet 2+: one sheet per distinct TargetDate ------------------------
            var distinctDates = dsLocal.AsEnumerable()
                .Select(r => r.Field<string>("TargetDate"))
                .Where(d => !string.IsNullOrEmpty(d))
                .Distinct()
                .ToList();

            foreach (var dateText in distinctDates)
            {
                var sheet = workbook.Worksheets.Create();
                sheet.Name = SanitizeSheetName(dateText);

                DataRow[] dayRows = dsLocal.Select("TargetDate = '" + dateText.Replace("'", "''") + "'");
                BuildDetailSheet(sheet, reportUtility, dayRows, dateText);
            }

            return workbook;
        }

        private void BuildSummarySheet(IWorksheet sheet, ReportUtility reportUtility, DataTable dsLocal, DateTime fromDate, DateTime toDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            int row = 1;

            sheet.Range["A1"].RowHeight = 20;
            sheet.Range["A1"].CellStyle.Font.Size = 14;
            sheet.Range["A1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].Text = identity.CompanyName;

            sheet.Range["A2"].CellStyle.Font.Size = 10;
            sheet.Range["A2"].CellStyle.Font.Bold = true;
            sheet.Range["A2"].Text = "Summary Report From " + fromDate.ToString("dd-MMM-yyyy") + " To " + toDate.ToString("dd-MMM-yyyy");

            row = 4;
            int col = 1;

            reportUtility.SetHeaderText(ref sheet, row, col, "Buyer", 18); int colBuyer = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "Style", 12); int colStyle = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "PO", 8); int colPO = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "Output", 10); int colOutput = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "SMV", 10); int colSMV = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "TargetQty", 10); int colTargetQty = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "ProduceMinute", 10); int colProduceMinute = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "WorkCenterName", 10); int colWorkCenterName = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "MO", 10); int colMO = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "Carder", 10); int colCarder = col; col++;

            reportUtility.SetHeaderText(ref sheet, row, col, "McBreakdown", 10); int colMcBreakdown = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "LostTime", 10); int colLostTime = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "LostValue", 10); int colLostValue = col; col++;

            reportUtility.SetHeaderText(ref sheet, row, col, "WorkingHour", 10); int colWorkingHour = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "AvailableMinute", 12); int colAvailableMinute = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "OverAllEfficiency", 12); int colOverAllEfficiency = col; col++;
            reportUtility.SetHeaderText(ref sheet, row, col, "StandardEfficiency", 12); int colStandardEfficiency = col; col++;
            int colLast = col - 1;


            row++;

            // WorkCenter অনুযায়ী গ্রুপ, গ্রুপের efficiency = মোট ProduceMinute / মোট AvailableMinute
            var groups = dsLocal.AsEnumerable()
                .GroupBy(r => r["WorkCenterMasterId"].ToString())
                .Select(g =>
                {
                    var list = g.ToList();
                    double produce = list.Sum(x => ToD(x["ProduceMinute"]));
                    double avail = list.Sum(x => ToD(x["AvailableMinute"]));
                    return new { Rows = list, Eff = avail > 0 ? produce / avail : 0d };
                })
                .OrderByDescending(x => x.Eff)                                  // আগের মতো efficiency অনুযায়ী
                .ThenBy(x => x.Rows[0]["WorkCenterName"].ToString())
                .ToList();

            foreach (var g in groups)
            {
                int groupStart = row;

                foreach (var r in g.Rows)
                {
                    var tempBuyer = string.IsNullOrEmpty(r["PartyName"].ToString()) ? r["StylePartyName"].ToString() : r["PartyName"].ToString();
                    reportUtility.SetText(ref sheet, row, colBuyer, tempBuyer);
                    reportUtility.SetText(ref sheet, row, colStyle, r["Style"].ToString());
                    reportUtility.SetText(ref sheet, row, colPO, r["PO"].ToString());
                    reportUtility.SetText(ref sheet, row, colOutput, ToD(r["Output"]));
                    reportUtility.SetText(ref sheet, row, colSMV, ToD(r["SMV"]));
                    reportUtility.SetText(ref sheet, row, colProduceMinute, ToD(r["ProduceMinute"]));
                    reportUtility.SetText(ref sheet, row, colMO, ToD(r["MO"]));
                    reportUtility.SetText(ref sheet, row, colCarder, ToD(r["Carder"]));
                    reportUtility.SetText(ref sheet, row, colWorkingHour, ToD(r["WorkingHour"]));
                    reportUtility.SetText(ref sheet, row, colTargetQty, ToD(r["TargetQty"]));
                    reportUtility.SetText(ref sheet, row, colAvailableMinute, ToD(r["AvailableMinute"]));

                    WriteLossColumns(sheet, row, colTargetQty, colOutput, colSMV, colMcBreakdown, colLostTime, colLostValue);
                    sheet.Range[row, 1, row, colLast].BorderInside(ExcelLineStyle.Hair);
                    sheet.Range[row, 1, row, colLast].BorderAround(ExcelLineStyle.Hair);
                    row++;
                }

                int groupEnd = row - 1;

                // WorkCenter ও Efficiency গ্রুপের প্রথম রো-তে একবারই বসবে
                reportUtility.SetText(ref sheet, groupStart, colWorkCenterName, g.Rows[0]["WorkCenterName"].ToString());
                reportUtility.SetText(ref sheet, groupStart, colOverAllEfficiency, g.Eff);
                // Standard Efficiency = ΣProduceMinute / (ΣAvailableMinute - ΣLostTime), গ্রুপের রো ধরে
                string produceRng = "R" + groupStart + "C" + colProduceMinute + ":R" + groupEnd + "C" + colProduceMinute;
                string availRng = "R" + groupStart + "C" + colAvailableMinute + ":R" + groupEnd + "C" + colAvailableMinute;
                string lostRng = "R" + groupStart + "C" + colLostTime + ":R" + groupEnd + "C" + colLostTime;

                sheet.Range[groupStart, colStandardEfficiency].FormulaR1C1 =
    "=IF(OR(SUM(" + availRng + ")<=0,(SUM(" + availRng + ")-SUM(" + lostRng + "))<=0),0,SUM(" + produceRng + ")/(SUM(" + availRng + ")-SUM(" + lostRng + ")))";
                //sheet.Range[groupStart, colStandardEfficiency].FormulaR1C1 =
                //    "=IF((SUM(" + availRng + ")-SUM(" + lostRng + "))<=0,0,SUM(" + produceRng + ")/(SUM(" + availRng + ")-SUM(" + lostRng + ")))";
                //sheet.Range[groupStart, colStandardEfficiency].NumberFormat = "0.00";

                // একাধিক রো থাকলে merge
                if (groupEnd > groupStart)
                {
                    foreach (var c in new[] { colWorkCenterName, colOverAllEfficiency, colStandardEfficiency })
                    {
                        var rng = sheet.Range[groupStart, c, groupEnd, c];
                        rng.Merge();
                        rng.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
                        rng.BorderAround(ExcelLineStyle.Hair);
                    }
                }
            }
            sheet.Range[5, colOverAllEfficiency, row - 1, colStandardEfficiency].NumberFormat = "0.00%";

            sheet.UsedRange.CellStyle.Font.Size = 8;
            sheet.Range["A1:" + reportUtility.GetColumnNameForXls(colLast) + "1"].Merge();
            sheet.Range["A1:" + reportUtility.GetColumnNameForXls(colLast) + "1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["A2:" + reportUtility.GetColumnNameForXls(colLast) + "2"].Merge();

            reportUtility.PageSetup(ref sheet, colLast, ExcelPageOrientation.Portrait);
        }



        private double ToD(object v)
        {
            double d;
            if (v == null || v == DBNull.Value || !double.TryParse(v.ToString(), out d)) return 0;
            return d;
        }
        private void WriteLossColumns(IWorksheet sheet, int row, int colTarget, int colOutput, int colSmv,
                              int colMc, int colLostTime, int colLostValue)
        {
            // R1C1: RC<n> = এই রো-র n নম্বর কলাম
            string target = "RC" + colTarget;
            string output = "RC" + colOutput;
            string smv = "RC" + colSmv;
            string mc = "RC" + colMc;
            string lost = "RC" + colLostTime;

            // N = (Target - Output) * SMV
            string n = "((" + target + "-" + output + ")*" + smv + ")";

            // Mc = 60 হলে (60 - 60 = 0 বলে) 1 দিয়ে ভাগ, কোনো বিয়োগ নেই
            // অন্যথায়: Lost Time = N / 60 - Mc
            sheet.Range[row, colLostTime].FormulaR1C1 =
                "=IF(" + mc + "=60," + n + "/1," + n + "/60-" + mc + ")";

            // Lost Value = Lost Time * 2.7
            sheet.Range[row, colLostValue].FormulaR1C1 = "=" + lost + "*2.7";

            sheet.Range[row, colMc].NumberFormat = "#,##0.00";
            sheet.Range[row, colLostTime].NumberFormat = "#,##0.00";
            sheet.Range[row, colLostValue].NumberFormat = "#,##0.00";
        }
        private void BuildDetailSheet(IWorksheet sheet, ReportUtility reportUtility, DataRow[] dataRows, string dateText)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            var row = 3;
            int xlsCol = 1;

            row++;

            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Buyer", 18); int colBuyer = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Style", 12); int colStyle = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "PO", 8); int colPO = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Output"); int colOutput = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "SMV", 8); int colSMV = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "ProduceMinute", 8); int colProduceMinute = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "TargetDate", 12); int colTargetDate = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "WorkCenterName", 8); int colWorkCenterName = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "MO", 8); int colMO = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "Carder", 8); int colCarder = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "McBreakdown", 8); int colMcBreakdown = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "LostTime", 8); int colLostTime = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "LostValue", 8); int colLostValue = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "WorkingHour", 8); int colWorkingHour = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "TargetQty", 8); int colTargetQty = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "AvailableMinute", 8); int colAvailableMinute = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "OverAllEfficiency", 8); int colOverAllEfficiency = xlsCol; xlsCol++;
            reportUtility.SetHeaderText(ref sheet, row, xlsCol, "StandardEfficiency", 8); int colStandardEfficiency = xlsCol; xlsCol++;
            int colLast = xlsCol - 1;

            if (dataRows.Length > 0)
            {
                row++;
                foreach (var r in dataRows)
                {
                    var tempBuyer = string.IsNullOrEmpty(r["PartyName"].ToString()) ? r["StylePartyName"].ToString() : r["PartyName"].ToString();
                    reportUtility.SetText(ref sheet, row, colBuyer, tempBuyer);
                    reportUtility.SetText(ref sheet, row, colStyle, r["Style"].ToString());
                    reportUtility.SetText(ref sheet, row, colPO, r["PO"].ToString());
                    reportUtility.SetText(ref sheet, row, colOutput, Convert.ToDouble(r["Output"].ToString()));
                    reportUtility.SetText(ref sheet, row, colSMV, Convert.ToDouble(r["SMV"].ToString()));
                    reportUtility.SetText(ref sheet, row, colProduceMinute, Convert.ToDouble(r["ProduceMinute"].ToString()));
                    reportUtility.SetText(ref sheet, row, colTargetDate, r["TargetDate"].ToString());
                    reportUtility.SetText(ref sheet, row, colWorkCenterName, r["WorkCenterName"].ToString());
                    reportUtility.SetText(ref sheet, row, colMO, Convert.ToDouble(r["MO"].ToString()));
                    reportUtility.SetText(ref sheet, row, colCarder, Convert.ToDouble(r["Carder"].ToString()));
                    reportUtility.SetText(ref sheet, row, colWorkingHour, Convert.ToDouble(r["WorkingHour"].ToString()));
                    reportUtility.SetText(ref sheet, row, colTargetQty, Convert.ToDouble(r["TargetQty"].ToString()));
                    reportUtility.SetText(ref sheet, row, colAvailableMinute, Convert.ToDouble(r["AvailableMinute"].ToString()));
                    reportUtility.SetText(ref sheet, row, colOverAllEfficiency, Convert.ToDouble(r["OverAllEfficiency"].ToString()));
                    //reportUtility.SetText(ref sheet, row, colStandardEfficiency, Convert.ToDouble(r["StandardEfficiency"].ToString()));
                    WriteLossColumns(sheet, row, colTargetQty, colOutput, colSMV, colMcBreakdown, colLostTime, colLostValue);
                    sheet.Range[row, colStandardEfficiency].FormulaR1C1 =
    "=IF((RC" + colAvailableMinute + "-RC" + colLostTime + ")<=0,0,RC" + colProduceMinute + "/(RC" + colAvailableMinute + "-RC" + colLostTime + "))";
                    sheet.Range[row, colStandardEfficiency].NumberFormat = "0.00";
                    sheet.Range[row, 1, row, colLast].BorderInside(ExcelLineStyle.Hair);
                    sheet.Range[row, 1, row, colLast].BorderAround(ExcelLineStyle.Hair);
                    row++;
                }
            }

            sheet.UsedRange.CellStyle.Font.Size = 8;

            sheet.Range["A1"].RowHeight = 20;
            sheet.Range["A1"].CellStyle.Font.Size = 14;
            sheet.Range["A1:" + reportUtility.GetColumnNameForXls(colLast) + "1"].Merge();
            sheet.Range["A1:" + reportUtility.GetColumnNameForXls(colLast) + "1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["A1:" + reportUtility.GetColumnNameForXls(colLast) + "1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].Text = identity.CompanyName;

            sheet.Range["A2"].RowHeight = 15;
            sheet.Range["A2"].CellStyle.Font.Size = 10;
            sheet.Range["A2:" + reportUtility.GetColumnNameForXls(colLast) + "2"].Merge();
            sheet.Range["A2:" + reportUtility.GetColumnNameForXls(colLast) + "2"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["A2:" + reportUtility.GetColumnNameForXls(colLast) + "2"].CellStyle.Font.Bold = true;
            sheet.Range["A2"].Text = "Daily Target Report For " + dateText;

            reportUtility.PageSetup(ref sheet, colLast, ExcelPageOrientation.Portrait);
        }

        private string SanitizeSheetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Sheet";
            foreach (var c in new[] { ':', '\\', '/', '?', '*', '[', ']' })
                name = name.Replace(c, '-');
            return name.Length > 31 ? name.Substring(0, 31) : name;
        }

        private DataTable GetDailyTargetSummaryReportSQL(DateTime fromDate, DateTime toDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            var cmdText = @"DECLARE @fromDate DATE = '" + fromDate + "', @toDate   DATE = '" + toDate + @"';
SELECT  
    DT.StyleNo Style, DT.ProductionOrderId PO,
    DT.WorkCenterMasterId, wcm.UserName WorkCenterName,
    ISNULL(PBC.MCtotalMP,0) MO, ISNULL(PBC.TotalManpower,0) Carder,
    SUM(ISNULL(PS.Quantity,0)) [Output],
    SUM(DT.SPT) SMV,
    SUM(ISNULL(PS.Quantity,0)*DT.SPT) ProduceMinute,
    SUM(DT.WorkingHour*60) WorkingHour,
    SUM(DT.TargetQty) TargetQty,
    SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)) AvailableMinute,
    ISNULL(SUM(PS.Quantity*DT.SPT) / NULLIF(SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)),0), 0) OverAllEfficiency,
    ISNULL(SUM(PS.Quantity*DT.SPT) / NULLIF(SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)),0), 0) StandardEfficiency
,PartyName = REPLACE(REPLACE(STUFF((select distinct ','+P.UserName from hkp.Party P
																LEFT JOIN	trn.MasterOrder XMOI ON P.Id=XMOI.PartyId	 
								                                INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id	 
								                                INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id  
								                                INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id                                                
							                                where podx.ProductionOrderId=po.Id	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
										,'&amp;','&'), 'amp;', '')
,StylePartyName = REPLACE(REPLACE(STUFF((select distinct ','+P.UserName from HKP.Party P
																LEFT JOIN	trn.MasterOrder XMOI ON P.Id=XMOI.PartyId	 
								                                INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id	 
							                                WHERE MOI.BuyerReferenceNo=DT.StyleNo	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
										,'&amp;','&'), 'amp;', '')
FROM [dbo].[DailyTarget] DT 
LEFT JOIN ShiftDefination SD ON SD.SystemId=DT.ShiftId
LEFT JOIN [SCS].[WorkCenterMaster] wcm ON wcm.Id=DT.WorkCenterMasterId
LEFT JOIN TRN.ProductionOrder PO ON PO.Id=DT.ProductionOrderId
LEFT JOIN(
    SELECT ProductionOrderId,WorkCenterMasterId,ProcessId,ProductionShiftId,ProductionDate,SUM(Quantity) Quantity 
    FROM TRN.ProductionSummary GROUP BY ProductionOrderId,WorkCenterMasterId,ProcessId,ProductionShiftId,ProductionDate
) PS ON PS.ProductionOrderId=PO.Id 
     AND PS.WorkCenterMasterId=DT.WorkCenterMasterId 
     AND ps.ProcessId=DT.ProcessId  AND DT.TargetDate=PS.ProductionDate
     AND DT.ShiftId=PS.ProductionShiftId
LEFT JOIN trn.ProductionBulletinTemplate pb ON DT.ProductionOrderId = pb.ProductionOrderId
LEFT JOIN trn.ProductionBulletinTemplateMaster pbm ON pbm.ProductionBulletinTemplateId = pb.Id
LEFT JOIN DBO.ProducitonBulletinCalculation PBC ON PBC.ProductionBulletinTemplateMasterId=pbm.Id
WHERE DT.TargetDate BETWEEN @fromDate AND @toDate
GROUP BY DT.StyleNo,PO.Id, DT.ProductionOrderId, DT.WorkCenterMasterId, wcm.UserName, ISNULL(PBC.MCtotalMP,0), ISNULL(PBC.TotalManpower,0)
ORDER BY ISNULL(SUM(PS.Quantity*DT.SPT) / NULLIF(SUM(ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)),0), 0) DESC
            ";
            return _sqlRepository.GetDataTable(cmdText);
        }

        private DataTable GetDailyTargetReportSQL(DateTime fromDate, DateTime toDate)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            var cmdText = @"DECLARE @fromDate DATE = '" + fromDate.ToString("yyyy-MM-dd") + "', @toDate DATE = '" + toDate.ToString("yyyy-MM-dd") + @"';
    SELECT  dt.id,DT.StyleNo Style,DT.ProductionOrderId PO
    ,ISNULL(PS.Quantity,0) [Output] ,DT.SPT SMV,ProduceMinute=ISNULL(PS.Quantity*DT.SPT,0)
    ,REPLACE(CONVERT(VARCHAR(11), CAST(DT.TargetDate AS date), 106), ' ', '-') [TargetDate]
    ,DT.WorkCenterMasterId,wcm.UserName WorkCenterName,ISNULL(PBC.MCtotalMP,0) MO,ISNULL(PBC.TotalManpower,0) Carder
    ,(DT.WorkingHour*60) WorkingHour,DT.TargetQty,AvailableMinute=ISNULL(PBC.TotalManpower*(DT.WorkingHour*60),0)
    ,OverAllEfficiency=ISNULL((PS.Quantity*DT.SPT)/(PBC.TotalManpower*(DT.WorkingHour*60)),0)
    ,StandardEfficiency=ISNULL((PS.Quantity*DT.SPT)/(PBC.TotalManpower*(DT.WorkingHour*60)),0)
,PartyName = REPLACE(REPLACE(STUFF((select distinct ','+P.UserName from hkp.Party P
																LEFT JOIN	trn.MasterOrder XMOI ON P.Id=XMOI.PartyId	 
								                                INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id	 
								                                INNER JOIN trn.SalesOrder AS sox ON sox.MasterOrderItemId=moi.Id  
								                                INNER JOIN trn.ProductionOrderDetail AS podx ON podx.SalesOrderId=sox.Id                                                
							                                where podx.ProductionOrderId=po.Id	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
										,'&amp;','&'), 'amp;', '')
,StylePartyName = REPLACE(REPLACE(STUFF((select distinct ','+P.UserName from HKP.Party P
																LEFT JOIN	trn.MasterOrder XMOI ON P.Id=XMOI.PartyId	 
								                                INNER JOIN  trn.MasterOrderItem MOI ON MOI.MasterOrderId=XMOI.Id	 
							                                WHERE MOI.BuyerReferenceNo=DT.StyleNo	for xml path(''),TYPE).value('.', 'VARCHAR(MAX)'), 1, 1, '')
										,'&amp;','&'), 'amp;', '')
    FROM [dbo].[DailyTarget] DT 
    LEFT JOIN ShiftDefination  SD ON SD.SystemId=DT.ShiftId
    LEFT JOIN [SCS].[WorkCenterMaster] wcm on wcm.Id=DT.WorkCenterMasterId
    LEFT JOIN TRN.ProductionOrder PO ON PO.Id=DT.ProductionOrderId
    LEFT JOIN(select ProductionOrderId,WorkCenterMasterId,ProcessId,ProductionShiftId,ProductionDate,SUM(Quantity) Quantity 
        from TRN.ProductionSummary group by ProductionOrderId,WorkCenterMasterId,ProcessId,ProductionShiftId,ProductionDate) PS ON PS.ProductionOrderId=PO.Id 
            and PS.WorkCenterMasterId=DT.WorkCenterMasterId and ps.ProcessId=DT.ProcessId AND DT.TargetDate=PS.ProductionDate
            and DT.ShiftId=PS.ProductionShiftId
    LEFT JOIN trn.ProductionBulletinTemplate pb on DT.ProductionOrderId = pb.ProductionOrderId
    LEFT JOIN trn.ProductionBulletinTemplateMaster pbm on pbm.ProductionBulletinTemplateId = pb.Id
    LEFT JOIN DBO.ProducitonBulletinCalculation PBC ON PBC.ProductionBulletinTemplateMasterId=pbm.Id
    where DT.TargetDate between @fromDate AND @toDate
    order by CAST(DT.TargetDate AS date) ASC, ISNULL((PS.Quantity*DT.SPT)/(PBC.TotalManpower*(DT.WorkingHour*60)),0) desc
    ";
            return _sqlRepository.GetDataTable(cmdText);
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

        #endregion

        #region DailyIssue

        [HttpPost, Authorize]
        public ActionResult GetDailyIssueDataList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select  * from (SELECT TT.*,E.EmployeeName ResponsiblePerson,SD.UserName ShiftName FROM dbo.EmployeeDailyIssue TT
LEFT JOIN dbo.EmployeeInformation E ON E.SystemId=TT.ResponsiblePersonId
LEFT JOIN dbo.ShiftDefination SD ON SD.SystemID=TT.ShiftId) AS TEMP WHERE " + strkey + "";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CreateDailyIssue(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from dbo.EmployeeDailyIssue where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID("EmployeeDailyIssue", out _Id);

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

                return Json(new { Error = false, Data = data, Message = smg });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }
        [HttpPost]
        public ActionResult DeleteDailyIssue(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.EmployeeDailyIssue where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult DeleteResPerson(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.DailyIssueResponsiblePerson where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public JsonResult CreateResPerson(List<Dictionary<string, object>> data)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsEntity;
            try
            {

                #region Entity 
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM dbo.DailyIssueResponsiblePerson", out dsEntity, false, "1");
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        DataView dv = new DataView(dsEntity.Tables[0]);
                        dv.RowFilter = "Id='" + Convert.ToInt64(item["Id"]) + "' AND EmpSystemId='" + item["EmpSystemId"] + "'";

                        if (dv.Count == 0)
                        {
                            AddNewRow(dsEntity.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }
                }

                #endregion

                clsStaticInfo obj = new clsStaticInfo();
                obj.SaveDataSets(dsEntity);

                return Json(new { Error = false, Message = AplosMessage.Success });

            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        [HttpGet, Authorize]
        public ActionResult GetResPersonList()
        {
            string CmdText = @"SELECT SSU.*,EI.EmployeeName,EI.CompanyId,EI.PlantId,EI.GroupId,EI.EmployeeCode
                                      ,EI.BudgetCode,E.UserName EntityName,D.UserName Designation,
                                      PR.UserName PositionName,DEG.UserName GivenDesignation,DEPT.UserName Department,S.UserName Section,SS.UserName SubSection
                                      ,PL.UserName Plant,LDEG.UserName LegalDesignation, L.UserName Line,EI.EmpPicPath,EI.EmployeeStatus,C.UserName Company
									  FROM dbo.DailyIssueResponsiblePerson SSU
									  LEFT JOIN dbo.EmployeeInformation EI on ei.SystemId=ssu.EmpSystemId
                                      LEFT JOIN MST.ManpowerBudget PMB ON EI.BudgetCode=PMB.Id
                                      LEFT JOIN ORG.Position PR ON PMB.PositionId=PR.Id
                                      LEFT JOIN ORG.Entity E ON PMB.EntityId=E.Id
                                      LEFT JOIN ORG.Section S ON S.Id=PR.SectionId
                                      LEFT JOIN ORG.SubSection SS ON SS.Id=PR.SubSectionId
                                      LEFT JOIN HKP.Designation D ON PR.DesignationId=D.Id
                                      LEFT JOIN ORG.Department DEPT ON PR.DepartmentId=DEPT.Id
                                      LEFT JOIN ORG.Plant PL ON PL.Id=EI.PlantId
                                      LEFT JOIN ORG.Company C ON C.Id=EI.CompanyId
                                      LEFT JOIN ORG.Line L ON L.Id=PMB.LineId
                                      LEFT JOIN HKP.Designation DEG ON EI.GivenDesignationId=DEG.Id
                                      LEFT JOIN HKP.LegalDesignation LDEG ON EI.LegalDesignationId=LDEG.Id
									  ORDER BY EI.EmployeeStatus";
            var jsondata = Json(_sqlRepository.GetDataCollection(CmdText), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }

        [HttpPost, Authorize]
        public JsonResult CreateDailyIssueAction(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from dbo.DailyIssueActionTobeTaken where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    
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
        public ActionResult DeleteDailyIssueAction(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.DailyIssueActionTobeTaken where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet, Authorize]
        public ActionResult GetDailyIssueActionList(string masterId)
        {
            string CmdText = @"Select * from dbo.DailyIssueActionTobeTaken Where EmployeeDailyIssueId='"+ masterId + "'";
            var jsondata = Json(_sqlRepository.GetDataCollection(CmdText), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }
        #endregion
    }
}