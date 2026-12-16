#region Using

using Aplos.Controllers;
using Aplos.Properties;
using Library.Core;
using Library.Crosscutting.Security;
using Library.Data.Sql;
using Library.Model.Setups;
using Library.Service.Enums;
using Library.Service.Helpers;
using Library.Service.Setups;
using Newtonsoft.Json;
using OTSBD;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

#endregion Using

namespace Aplos.Areas.Commercial.Controllers
{
    public class ComplianceController : BaseController
    {
        string TableName = "hkp.ComplianceMaster";
        string TableName1 = "hkp.ComplianceCategoryType";



        #region Constructor

        private readonly ISqlRepository _sqlRepository;
        public ComplianceController(ISqlRepository R)
        {
            _sqlRepository = R;
        }

        #endregion Constructor

        public ActionResult Aplos()
        {
            return View();
        }
        [Authorize]
        public ActionResult Compliance()
        {
            return View();
        }
        [Authorize]
        public ActionResult Group()
        {
            return View();
        }
        [Authorize]
        public ActionResult Category()
        {
            return View();
        }
        [Authorize]
        public ActionResult SubCategory()
        {
            return View();
        }

        public ActionResult Transaction()
        {
            return View();
        }

        public ActionResult Audit()
        {
            return View();
        }

        [Authorize, HttpGet]
        public JsonResult GetEntityCbo()
        {
            return Json(_sqlRepository.GetDataCollection(@"SELECT E.Id [Value],(P.UserName +'-'+E.UserName) [Text] FROM ORG.Entity E
LEFT JOIN ORG.Plant P ON P.Id = E.PlantId
Order By P.UserName"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult _GetList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select  * from (select 
                    CM.*,
                    G.UserName ComplianceGroup,
                    C.UserName Category,
                    SC.UserName SubCategory,
                    HasFile = CASE WHEN FileName IS NOT NULL AND FileName != '' THEN 1 ELSE 0 END
                    from hkp.ComplianceMaster CM
                    LEFT JOIN hkp.ComplianceCategoryType G ON G.Id=CM.ComplianceGroupId
                    LEFT JOIN hkp.ComplianceCategoryType C ON C.Id=CM.CategoryId
                    LEFT JOIN hkp.ComplianceCategoryType SC ON SC.Id=CM.SubCategoryId) AS TEMP WHERE " + strkey + "";

            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetList(GridParameter parameters)
        {
            parameters.searchBy = "ComplianceGroup";
            parameters.sort = "Id";
            parameters.CmdText = @"select 
                    CM.*,
                    G.UserName ComplianceGroup,
                    C.UserName Category,
                    SC.UserName SubCategory,
                    HasFile = CASE WHEN FileName IS NOT NULL AND FileName != '' THEN 1 ELSE 0 END
                    from hkp.ComplianceMaster CM
                    LEFT JOIN hkp.ComplianceCategoryType G ON G.Id = CM.ComplianceGroupId
                    LEFT JOIN hkp.ComplianceCategoryType C ON C.Id = CM.CategoryId
                    LEFT JOIN hkp.ComplianceCategoryType SC ON SC.Id = CM.SubCategoryId";

            return Json(_sqlRepository.GetGridData(parameters), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Create(Dictionary<string, object> data)
        {
            try
            {
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from " + TableName + " where ItemName='" + data["ItemName"] + "'  AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Item Name already exists!!!");

                con.OpenDataSetThroughAdapter("select * from " + TableName + " where   Code='" + data["Code"] + "' AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Code already exists!!!");



                con.OpenDataSetThroughAdapter("select * from " + TableName + " where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenerateIDYearly(DateTime.Now.ToShortDateString().ToString(), nameof(TableName), out _Id);

                    data["Id"] = _Id;
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    _Id = data["Id"].ToString();
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);
                return Json(new { Error = false, Message = AplosMessage.Insert });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        #region upload File
        [HttpPost, Authorize]
        public ActionResult SaveDefault(IEnumerable<HttpPostedFileBase> UploadDefault, string UploadDefault_data)
        {
            try
            {
                UploadDefault_data = UploadDefault_data.Replace("\"", "");
                if (string.IsNullOrEmpty(UploadDefault_data))
                    throw new Exception("Save the Compliance data first");




                foreach (var file in UploadDefault)
                {

                    var fileName = Path.GetFileName(UploadDefault_data + new FileInfo(file.FileName).Extension);
                    var destinationPath = Path.Combine(ResourcesPathReader.GetComplianceFilePath(), fileName);

                    if (System.IO.Directory.Exists(ResourcesPathReader.GetComplianceFilePath()) == false)
                    {
                        try
                        {
                            System.IO.Directory.CreateDirectory(ResourcesPathReader.GetComplianceFilePath());
                        }
                        catch (Exception)
                        {

                        }
                    }


                    ConnectionManager.clsConnection connection = new ConnectionManager.clsConnection();
                    string sql = "select* from hkp.ComplianceMaster where id='" + UploadDefault_data + "'";
                    DataSet dsLocal = null;
                    connection.BeginTransaction();
                    connection.getDataSet(sql, out dsLocal);
                    connection.CommitTransaction();

                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        dsLocal.Tables[0].Rows[0].BeginEdit();

                        dsLocal.Tables[0].Rows[0]["FileName"] = file.FileName;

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
        [Authorize]
        public ActionResult RemoveDefault(string[] fileNames)
        {
            foreach (var fullName in fileNames)
            {
                var fileName = Path.GetFileName(fullName);
                var physicalPath = Path.Combine(Server.MapPath("~/App_Data"), fileName);
                if (System.IO.File.Exists(physicalPath))
                {
                    System.IO.File.Delete(physicalPath);
                }
            }
            return Content("");
        }

        #endregion upload File

        [HttpPost]
        public JsonResult _Create()
        {
            try
            {
                // Get form data
                string dataJson = Request.Form["data"] ?? "";

                if (string.IsNullOrEmpty(dataJson))
                {
                    return Json(new { Error = true, Message = "No data received from form" });
                }

                // Parse JSON data
                var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(dataJson) ?? new Dictionary<string, object>();

                // Get ID from data
                string id = "0";
                if (data.ContainsKey("Id") && data["Id"] != null)
                {
                    id = data["Id"].ToString();
                }

                // Check if we should delete existing file
                bool deleteExistingFile = data.ContainsKey("DeleteExistingFile") &&
                                          data["DeleteExistingFile"] != null &&
                                          Convert.ToBoolean(data["DeleteExistingFile"]);

                // Handle file upload
                if (Request.Files != null && Request.Files.Count > 0)
                {
                    var file = Request.Files[0];
                    if (file != null && file.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(file.FileName);
                        string extension = Path.GetExtension(fileName).ToLower();

                        // Validate file type
                        string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png" };
                        if (!allowedExtensions.Contains(extension))
                        {
                            return Json(new { Error = true, Message = "Invalid file type. Allowed: PDF, DOC, DOCX, XLS, XLSX, JPG, PNG" });
                        }

                        // Validate file size (2MB limit)
                        if (file.ContentLength > 2097152)
                        {
                            return Json(new { Error = true, Message = "File size exceeds 2MB limit" });
                        }

                        // **YOUR SERVER'S ABSOLUTE PATH**
                        string basePath = @"F:\aPOP\Pratibha\";
                        string uploadFolder = Path.Combine(basePath, "Uploads", "Compliance");

                        // Create directory if it doesn't exist
                        if (!Directory.Exists(uploadFolder))
                        {
                            try
                            {
                                Directory.CreateDirectory(uploadFolder);
                            }
                            catch (Exception dirEx)
                            {
                                return Json(new { Error = true, Message = $"Cannot create upload folder: {dirEx.Message}" });
                            }
                        }

                        // Generate unique filename
                        string uniqueFileName = Guid.NewGuid().ToString() + extension;
                        string fullPhysicalPath = Path.Combine(uploadFolder, uniqueFileName);

                        // Save the file
                        try
                        {
                            file.SaveAs(fullPhysicalPath);
                        }
                        catch (Exception saveEx)
                        {
                            return Json(new { Error = true, Message = $"Cannot save file: {saveEx.Message}" });
                        }

                        // Store file info in data dictionary
                        // Store RELATIVE path for consistency
                        string relativePath = "/Uploads/Compliance/" + uniqueFileName;

                        data["FileName"] = fileName;
                        data["FilePath"] = relativePath; // Store relative path
                        data["FileSize"] = file.ContentLength;
                        data["FileType"] = file.ContentType;

                        // Also store as BLOB for reliability (optional but recommended)
                        using (BinaryReader br = new BinaryReader(file.InputStream))
                        {
                            data["FileContent"] = br.ReadBytes(file.ContentLength);
                        }
                    }
                }
                else if (deleteExistingFile && id != "0")
                {
                    // Delete existing file when user clears attachment
                    DeleteExistingFileOnServer(id);

                    // Clear file fields
                    data["FileName"] = DBNull.Value;
                    data["FilePath"] = DBNull.Value;
                    data["FileSize"] = DBNull.Value;
                    data["FileType"] = DBNull.Value;
                    data["FileContent"] = DBNull.Value;
                }

                // Database operations
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                // Check if record exists
                con.OpenDataSetThroughAdapter($"select * from hkp.ComplianceMaster where Id='{id}'", out dsMaster, false, "1");

                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    // New record
                    bplib.clsGenID genid = new bplib.clsGenID();
                    string newId;
                    genid.GenerateIDYearly(DateTime.Now.ToShortDateString(), "hkp.ComplianceMaster", out newId);

                    data["Id"] = newId;
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    // Update existing record
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }

                // Save to database
                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                return Json(new
                {
                    Error = false,
                    Message = "Saved successfully",
                    Id = data["Id"],
                    HasFile = data.ContainsKey("FileName") && data["FileName"] != DBNull.Value
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = true,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // Helper to delete existing file from server
        private void DeleteExistingFileOnServer(string id)
        {
            try
            {
                // Get existing file path from database
                string sql = $"SELECT FilePath FROM hkp.ComplianceMaster WHERE Id = '{id}'";
                var dataList = _sqlRepository.GetDataCollection(sql, null);

                if (dataList != null && dataList.Count > 0 && dataList[0].ContainsKey("FilePath"))
                {
                    string filePath = dataList[0]["FilePath"]?.ToString();

                    if (!string.IsNullOrEmpty(filePath))
                    {
                        // Convert to physical path on YOUR server
                        string physicalPath = ConvertRelativeToAbsolutePath(filePath);

                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log but don't throw - file deletion failure shouldn't stop main operation
                System.Diagnostics.Debug.WriteLine($"Error deleting file: {ex.Message}");
            }
        }

        // Convert relative path to absolute path for YOUR server
        private string ConvertRelativeToAbsolutePath(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return relativePath;

            // Clean the path
            relativePath = relativePath.Trim();

            // Remove leading / or ~ if present
            if (relativePath.StartsWith("~/"))
                relativePath = relativePath.Substring(2);
            else if (relativePath.StartsWith("/"))
                relativePath = relativePath.Substring(1);

            // **YOUR SERVER'S BASE PATH**
            string basePath = @"F:\aPOP\Pratibha\";

            // Combine paths (replace forward slashes with backslashes for Windows)
            return Path.Combine(basePath, relativePath.Replace("/", "\\"));
        }

        public ActionResult Delete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from " + TableName + " where id='" + id + "'");
                con.executeQuery("delete from dbo.ComplianceResponsiblePerson where ComplianceMasterId='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [Authorize]
        public ActionResult DeleteRP(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.ComplianceResponsiblePersonAndAuditor where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        private void AddNewRow(DataTable dt, Dictionary<string, object> sourceData)
        {
            try
            {
                if (dt == null || sourceData == null)
                {
                    System.Diagnostics.Debug.WriteLine("AddNewRow: dt or sourceData is null");
                    return;
                }

                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                DataRow dr = dt.NewRow();

                System.Diagnostics.Debug.WriteLine($"Adding new row with {sourceData.Count} fields");

                foreach (var item in sourceData.Keys)
                {
                    try
                    {
                        if (sourceData[item] != null && dt.Columns.Contains(item))
                        {
                            dr[item] = sourceData[item];
                            System.Diagnostics.Debug.WriteLine($"Set column {item} = {sourceData[item]}");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error setting column {item}: {ex.Message}");
                    }
                }

                // Set audit fields
                dr["AddedBy"] = identity?.Name ?? "System";
                dr["AddedDate"] = DateTime.Now;
                dr["AddedFromIP"] = identity?.IPAddress ?? "127.0.0.1";

                dt.Rows.Add(dr);
                System.Diagnostics.Debug.WriteLine("Row added successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AddNewRow: {ex.Message}");
                throw;
            }
        }

        private void EditRow(DataRow dr, Dictionary<string, object> sourceData)
        {
            try
            {
                if (dr == null || sourceData == null)
                {
                    System.Diagnostics.Debug.WriteLine("EditRow: dr or sourceData is null");
                    return;
                }

                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
                dr.BeginEdit();

                System.Diagnostics.Debug.WriteLine($"Editing row with {sourceData.Count} fields");

                foreach (var item in sourceData.Keys)
                {
                    try
                    {
                        if (sourceData[item] != null && dr.Table.Columns.Contains(item))
                        {
                            dr[item] = sourceData[item];
                            System.Diagnostics.Debug.WriteLine($"Updated column {item} = {sourceData[item]}");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error updating column {item}: {ex.Message}");
                    }
                }

                // Set audit fields
                dr["UpdatedBy"] = identity?.Name ?? "System";
                dr["UpdatedDate"] = DateTime.Now;
                dr["UpdatedFromIP"] = identity?.IPAddress ?? "127.0.0.1";

                dr.EndEdit();
                System.Diagnostics.Debug.WriteLine("Row edited successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in EditRow: {ex.Message}");
                throw;
            }
        }

        [HttpPost, Authorize]
        public JsonResult CreateRP(List<Dictionary<string, object>> RPDataList, string masterId)
        {
            try
            {
                DataSet dsRP;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from dbo.ComplianceResponsiblePersonAndAuditor where ComplianceMasterId='" + masterId + "'", out dsRP, false, "1");

                #region RPDataList 
                if (RPDataList != null)
                {
                    foreach (var item in RPDataList)
                    {
                        DataView dv = new DataView(dsRP.Tables[0]);
                        dv.RowFilter = "Id='" + item["Id"] + "'";

                        if (dv.Count == 0)
                        {
                            AddNewRow(dsRP.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }
                }

                #endregion


                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsRP);

                return Json(new { Error = false, Message = AplosMessage.Updated });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        [HttpPost, Authorize]
        public JsonResult CreateAD(List<Dictionary<string, object>> RPDataList, string masterId)
        {
            try
            {
                DataSet dsRP;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from dbo.ComplianceResponsiblePersonAndAuditor where ComplianceMasterId='" + masterId + "'", out dsRP, false, "1");

                #region RPDataList 
                if (RPDataList != null)
                {
                    foreach (var item in RPDataList)
                    {
                        DataView dv = new DataView(dsRP.Tables[0]);
                        dv.RowFilter = "Id='" + item["Id"] + "'";

                        if (dv.Count == 0)
                        {
                            AddNewRow(dsRP.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }
                }

                #endregion


                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsRP);

                return Json(new { Error = false, Message = AplosMessage.Updated });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        [Authorize, HttpGet]
        public JsonResult GetRP(string masterId)
        {
            return Json(_sqlRepository.GetDataCollection(@"SELECT RP.Id,RP.EmpSystemID
							    	,E.EmployeeName
                                    ,LD.UserName LegalDesignation
							    	,DEPT.UserName AS Department
									,SC.UserName AS Section
                                    ,E.EmployeeCode
									,E.EmpPicPath
                                    ,P.UserName Plant
									,SS.UserName SubSection
							    FROM dbo.ComplianceResponsiblePersonAndAuditor RP
                                LEFT JOIN EmployeeInformation E ON E.SystemId=RP.EmpSystemID
							    LEFT JOIN MST.ManpowerBudget PMB ON E.BudgetCode = PMB.Id
							    LEFT JOIN ORG.Position PR ON PMB.PositionId = PR.Id
							    LEFT JOIN ORG.Department DEPT ON PR.DepartmentId = DEPT.Id
							    LEFT JOIN ORG.Division DV ON PR.DivisionId = DV.Id
							    LEFT JOIN ORG.Section SC ON PR.SectionId = SC.Id
							    LEFT JOIN ORG.Entity EN ON PMB.EntityId = EN.Id
							    LEFT JOIN HKP.Designation D ON PR.DesignationId = D.Id
							    LEFT JOIN HKP.Designation GD ON E.GivenDesignationId = GD.Id
                                LEFT JOIN HKP.LegalDesignation LD ON E.LegalDesignationId = LD.Id
                                LEFT JOIN ORG.Plant P ON P.Id=E.PlantId
								LEFT JOIN ORG.SubSection SS ON SS.Id=PR.SubSectionId
                                LEFT JOIN ORG.Company C ON C.Id=E.CompanyId Where ComplianceMasterId='" + masterId + "' AND SourceType ='ResponsiblePerson'"), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetAuditorData(string masterId)
        {
            return Json(_sqlRepository.GetDataCollection(@"SELECT RP.Id,RP.EmpSystemID
							    	,E.EmployeeName
                                    ,LD.UserName LegalDesignation
							    	,DEPT.UserName AS Department
									,SC.UserName AS Section
                                    ,E.EmployeeCode
									,E.EmpPicPath
                                    ,P.UserName Plant
									,SS.UserName SubSection
							    FROM dbo.ComplianceResponsiblePersonAndAuditor RP
                                LEFT JOIN EmployeeInformation E ON E.SystemId=RP.EmpSystemID
							    LEFT JOIN MST.ManpowerBudget PMB ON E.BudgetCode = PMB.Id
							    LEFT JOIN ORG.Position PR ON PMB.PositionId = PR.Id
							    LEFT JOIN ORG.Department DEPT ON PR.DepartmentId = DEPT.Id
							    LEFT JOIN ORG.Division DV ON PR.DivisionId = DV.Id
							    LEFT JOIN ORG.Section SC ON PR.SectionId = SC.Id
							    LEFT JOIN ORG.Entity EN ON PMB.EntityId = EN.Id
							    LEFT JOIN HKP.Designation D ON PR.DesignationId = D.Id
							    LEFT JOIN HKP.Designation GD ON E.GivenDesignationId = GD.Id
                                LEFT JOIN HKP.LegalDesignation LD ON E.LegalDesignationId = LD.Id
                                LEFT JOIN ORG.Plant P ON P.Id=E.PlantId
								LEFT JOIN ORG.SubSection SS ON SS.Id=PR.SubSectionId
                                LEFT JOIN ORG.Company C ON C.Id=E.CompanyId Where ComplianceMasterId='" + masterId + "' AND SourceType ='Auditor'"), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpGet]
        public JsonResult GetComplianceCheckPointsData(string masterId)
        {
            string sql = @"SELECT M.Id,CP.Id CheckPointsId,CP.ComplianceMasterId,CP.CheckPointName,CheckMark=CASE WHEN M.CheckMark=1 THEN 'True' WHEN M.CheckMark=0 THEN 'False' ELSE '' END FROM dbo.ComplianceCheckPoints CP
LEFT JOIN [TRN].[ComplianceAuditorMap] M ON  CP.Id=M.CheckPointsId
Where CP.ComplianceMasterId='" + masterId + "'";
            return Json(_sqlRepository.GetDataCollection(sql), JsonRequestBehavior.AllowGet);
        }

        [Authorize, HttpPost]
        public JsonResult CreateCheckPoint(Dictionary<string, object> data)
        {
            try
            {
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from dbo.ComplianceCheckPoints where CheckPointName='" + data["CheckPointName"] + "'  AND  ComplianceMasterId='" + data["ComplianceMasterId"] + "' AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Check Point Name already exists!!!");

                con.OpenDataSetThroughAdapter("select * from dbo.ComplianceCheckPoints where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    _Id = data["Id"].ToString();
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);
                return Json(new { Error = false, Message = AplosMessage.Insert });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        [Authorize]
        public ActionResult DeleteComplianceCheckPoints(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.ComplianceCheckPoints where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet, Authorize]
        public ActionResult GetCTList()
        {
            string sql = @"";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetCTList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select top 100 * from (select CT.*,CONVERT(varchar(5),ComplianceTime,108)ComTime,FORMAT(CT.ComplianceDate,'dd-MMM-yyyy')ComDate,EmployeeCode=(E.EmployeeCode+'-'+E.EmployeeName),CMV.ComplianceValue,CMR.LocationReference 
from [TRN].[ComplianceTransaction] CT
LEFT JOIN dbo.EmployeeInformation E ON E.SystemId=CT.EmployeeId
LEFT JOIN HKP.ComplianceMaster CMV ON CMV.Id=CT.ValueId
LEFT JOIN HKP.ComplianceMaster CMR ON CMR.Id=CT.LocationId) AS TEMP WHERE " + strkey + "";



            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult CreateTransaction(Dictionary<string, object> data)
        {
            try
            {
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from [TRN].[ComplianceTransaction] where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenerateIDYearly(DateTime.Now.ToShortDateString().ToString(), nameof(TableName), out _Id);

                    data["Id"] = _Id;
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    _Id = data["Id"].ToString();
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);
                return Json(new { Error = false, Message = AplosMessage.Insert });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        public ActionResult DeleteTransaction(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from [TRN].[ComplianceTransaction] where id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        #region Group
        [AllowAnonymous]
        public JsonResult GetCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM " + TableName + ""), JsonRequestBehavior.AllowGet);
        }


        [Authorize, HttpGet]
        public JsonResult GetGroupCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM " + TableName1 + " Where EntryType='Group'"), JsonRequestBehavior.AllowGet);
        }


        [Authorize, HttpGet]
        public JsonResult GetCategoryCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM " + TableName1 + " Where EntryType='Category'"), JsonRequestBehavior.AllowGet);
        }


        [Authorize, HttpGet]
        public JsonResult GetSubCategoryCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM " + TableName1 + " Where EntryType='SubCategory'"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetDataList(string column, string value, string entryType)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select top 100 * from (SELECT * FROM " + TableName1 + " Where EntryType='" + entryType + "') AS TEMP WHERE " + strkey + " order by sequence";



            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public JsonResult GetCategoryTypeAutoSequence(string entryType)
        {
            return Json(GetCategoryTypeSequence(entryType), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public JsonResult CreateData(Dictionary<string, object> data, string entryType)
        {
            try
            {
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from " + TableName1 + " where Code='" + data["Code"] + "' AND  Id<>'" + data["Id"] + "' AND EntryType='" + entryType + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same Code already exists!!!");

                con.OpenDataSetThroughAdapter("select * from " + TableName1 + " where UserName='" + data["UserName"] + "' AND  Id<>'" + data["Id"] + "' AND EntryType='" + entryType + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same User Name already exists!!!");


                con.OpenDataSetThroughAdapter("select * from " + TableName1 + " where Id='" + data["Id"] + "' AND EntryType='" + entryType + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID(TableName1, out _Id);

                    data["Id"] = _Id;
                    data["EntryType"] = entryType;
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    _Id = data["Id"].ToString();
                    data["EntryType"] = entryType;
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                return Json(new { Error = false, Data = data, Sequence = GetCategoryTypeSequence(entryType), Message = AplosMessage.Updated });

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
                con.executeQuery("delete from " + TableName1 + " where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }

        private double GetCategoryTypeSequence(string entryType)
        {
            DataTable dt = _sqlRepository.GetDataTable(@"SELECT  isnull(Max(Sequence),0) AS Sequence FROM " + TableName1 + " Where EntryType='" + entryType + "'");
            if (dt.Rows.Count > 0)
                return clsStaticInfo.dbl(dt.Rows[0]["Sequence"].ToString()) + 1;

            return 1;
        }
        #endregion


        [HttpPost, Authorize]
        public ActionResult GetComplianceDataList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select top 100 * from (select CM.*,G.UserName ComplianceGroup,C.UserName Category,SC.UserName SubCategory 
,RPACount=(Select Count(Id) from dbo.ComplianceResponsiblePersonAndAuditor Where EmpSystemID='" + identity.EmployeeId + @"'AND ComplianceMasterId=CM.Id)
from hkp.ComplianceMaster CM
LEFT JOIN hkp.ComplianceCategoryType G ON G.Id=CM.ComplianceGroupId
LEFT JOIN hkp.ComplianceCategoryType C ON C.Id=CM.CategoryId
LEFT JOIN hkp.ComplianceCategoryType SC ON SC.Id=CM.SubCategoryId
Where CM.Id IN(Select ComplianceMasterId from dbo.ComplianceResponsiblePersonAndAuditor Where EmpSystemID='" + identity.EmployeeId + @"')) AS TEMP WHERE " + strkey + "";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetComplianceAuditDataList(string masterId)
        {

            string sql = @"select CA.Id,CA.ScorePoint,CA.Remark,CM.ComplianceGroupId,CM.Code,CM.CategoryId,CM.SubCategoryId,CM.ItemName,CM.CriticalityLevel,CM.ComplianceValue,CM.Remarks,CM.LocationReference,CM.ScanApplicable,CM.CodeApplicable,G.UserName ComplianceGroup,C.UserName Category,SC.UserName SubCategory,CA.ComplianceMasterId,CM.AuditFrequency,CM.AuditFrequencyUnit 
from TRN.ComplianceAudit CA
LEFT JOIN hkp.ComplianceMaster CM ON CM.Id=CA.ComplianceMasterId
LEFT JOIN hkp.ComplianceCategoryType G ON G.Id=CM.ComplianceGroupId
LEFT JOIN hkp.ComplianceCategoryType C ON C.Id=CM.CategoryId
LEFT JOIN hkp.ComplianceCategoryType SC ON SC.Id=CM.SubCategoryId
Where CM.Id='" + masterId + "'";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CreateAudit(Dictionary<string, object> data, List<Dictionary<string, object>> CheckPList, string SourceType)
        {
            string tblname = "ComplianceAudit";
            try
            {
                var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

                DataSet dsMaster, dsCheckPoint, dsEmp;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from TRN.ComplianceAudit where Id='" + data["Id"] + "'", out dsMaster, false, "1");
                con.OpenDataSetThroughAdapter("select * from TRN.ComplianceAuditorMap where 1=2", out dsCheckPoint, false, "1");
                con.OpenDataSetThroughAdapter("select * from dbo.ComplianceResponsiblePersonAndAuditor where ComplianceMasterId='" + data["ComplianceMasterId"] + "' AND SourceType='" + SourceType + "' AND EmpSystemId='" + identity.EmployeeId + "'", out dsEmp, false, "1");
                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenerateIDYearly(DateTime.Now.ToShortDateString().ToString(), nameof(tblname), out _Id);

                    data["Id"] = _Id;
                    data["EmpSystemId"] = identity.EmployeeId;

                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    _Id = data["Id"].ToString();
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                if (CheckPList != null)
                {
                    foreach (var item in CheckPList)
                    {
                        DataView dv = new DataView(dsCheckPoint.Tables[0]);
                        dv.RowFilter = "Id='" + item["Id"] + "'";

                        if (dv.Count == 0)
                        {
                            item["ComplianceResponsiblePersonAndAuditorId"] = dsEmp.Tables[0].Rows[0]["Id"].ToString();
                            AddNewRow(dsCheckPoint.Tables[0], item);
                        }
                        else
                        {
                            DataRow drmo = dv[0].Row;
                            EditRow(drmo, item);
                        }
                    }
                }

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster, dsCheckPoint);
                return Json(new { Error = false, Message = AplosMessage.Insert });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        // Clean SQL input
        private string CleanSqlInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return input.Replace("'", "''");
        }

        [Authorize, HttpGet]
        public ActionResult DownloadFile(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return Content("Error: File ID is required");
                }

                // Clean input to prevent SQL injection
                id = CleanSqlInput(id);

                // Query database for file information
                string sql = $@"
            SELECT 
                Id,
                FileName,
                FilePath,
                FileContent,
                FileType
            FROM hkp.ComplianceMaster 
            WHERE Id = '{id}'";

                var dataList = _sqlRepository.GetDataCollection(sql, null);

                if (dataList == null || dataList.Count == 0)
                {
                    return Content("Error: File record not found in database");
                }

                var data = dataList[0];

                // Get file name
                string fileName = "download.file";
                if (data.ContainsKey("FileName") && data["FileName"] != null && !string.IsNullOrEmpty(data["FileName"].ToString()))
                {
                    fileName = data["FileName"].ToString();
                }

                // **OPTION 1: First try to get file from BLOB (Most Reliable)**
                if (data.ContainsKey("FileContent") && data["FileContent"] != null && data["FileContent"] is byte[])
                {
                    byte[] fileBytes = (byte[])data["FileContent"];
                    string contentType = GetContentType(data, fileName);

                    return File(fileBytes, contentType, fileName);
                }

                // **OPTION 2: Try to get file from file system**
                if (data.ContainsKey("FilePath") && data["FilePath"] != null && !string.IsNullOrEmpty(data["FilePath"].ToString()))
                {
                    string filePath = data["FilePath"].ToString();

                    // Method 1: Convert relative path to YOUR server's absolute path
                    string physicalPath = ConvertRelativeToAbsolutePath(filePath);

                    if (System.IO.File.Exists(physicalPath))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(physicalPath);
                        string contentType = GetContentType(data, fileName);
                        return File(fileBytes, contentType, fileName);
                    }

                    // Method 2: Try Server.MapPath (in case relative path is different)
                    try
                    {
                        string mappedPath = Server.MapPath(filePath);
                        if (System.IO.File.Exists(mappedPath))
                        {
                            byte[] fileBytes = System.IO.File.ReadAllBytes(mappedPath);
                            string contentType = GetContentType(data, fileName);
                            return File(fileBytes, contentType, fileName);
                        }
                    }
                    catch { }

                    // Method 3: Try with ~ prefix
                    try
                    {
                        if (!filePath.StartsWith("~"))
                        {
                            string mappedPath = Server.MapPath("~" + filePath);
                            if (System.IO.File.Exists(mappedPath))
                            {
                                byte[] fileBytes = System.IO.File.ReadAllBytes(mappedPath);
                                string contentType = GetContentType(data, fileName);
                                return File(fileBytes, contentType, fileName);
                            }
                        }
                    }
                    catch { }

                    // Method 4: Try common alternative paths on YOUR server
                    string[] alternativePaths = GetAlternativeFilePaths(filePath, fileName);

                    foreach (string altPath in alternativePaths)
                    {
                        if (System.IO.File.Exists(altPath))
                        {
                            byte[] fileBytes = System.IO.File.ReadAllBytes(altPath);
                            string contentType = GetContentType(data, fileName);
                            return File(fileBytes, contentType, fileName);
                        }
                    }

                    // If we get here, file was not found
                    return Content($"Error: File not found on server. Path: {filePath}");
                }

                return Content("Error: No file attached to this record");
            }
            catch (Exception ex)
            {
                return Content($"Error downloading file: {ex.Message}");
            }
        }

        // Helper: Get alternative file paths to try
        private string[] GetAlternativeFilePaths(string filePath, string fileName)
        {
            var possiblePaths = new List<string>();

            if (string.IsNullOrEmpty(filePath))
                return possiblePaths.ToArray();

            // **YOUR SERVER'S BASE PATH**
            string basePath = @"F:\aPOP\Pratibha\";

            // 1. Try with just the filename in uploads folder
            possiblePaths.Add(Path.Combine(basePath, "Uploads", "Compliance", fileName));

            // 2. Try extracting just the filename from the path
            string justFileName = Path.GetFileName(filePath);
            possiblePaths.Add(Path.Combine(basePath, "Uploads", "Compliance", justFileName));

            // 3. Try different folder structures
            string[] possibleFolders = {
                "Uploads\\Compliance\\",
                "Content\\Uploads\\Compliance\\",
                "App_Data\\Uploads\\Compliance\\",
                "Files\\Compliance\\",
                "Documents\\Compliance\\"
            };

            foreach (string folder in possibleFolders)
            {
                possiblePaths.Add(Path.Combine(basePath, folder, fileName));
                possiblePaths.Add(Path.Combine(basePath, folder, Path.GetFileName(filePath)));
            }

            // 4. Try application root combinations
            possiblePaths.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads", "Compliance", fileName));

            // Remove duplicates
            return possiblePaths.Distinct().ToArray();
        }

        // Helper: Get content type
        private string GetContentType(Dictionary<string, object> data, string fileName)
        {
            // First try to get from FileType column
            if (data.ContainsKey("FileType") && data["FileType"] != null && !string.IsNullOrEmpty(data["FileType"].ToString()))
            {
                return data["FileType"].ToString();
            }

            // Fall back to file extension
            return GetMimeType(fileName);
        }

        // Helper: Get MIME type from file extension
        private string GetMimeType(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "application/octet-stream";

            string extension = Path.GetExtension(fileName).ToLower();

            switch (extension)
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".txt": return "text/plain";
                case ".zip": return "application/zip";
                case ".rar": return "application/x-rar-compressed";
                default: return "application/octet-stream";
            }
        }

        [Authorize, HttpPost]
        public JsonResult DeleteFileOnly(string id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"DeleteFileOnly called for ID: {id}");

                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { Error = true, Message = "ID is required" });
                }

                // Clean input
                id = CleanSqlInput(id);

                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                // Get the record
                con.OpenDataSetThroughAdapter($"select * from hkp.ComplianceMaster where Id='{id}'", out dsMaster, false, "1");

                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    return Json(new { Error = true, Message = "Record not found" });
                }

                DataRow row = dsMaster.Tables[0].Rows[0];

                // Delete physical file if exists
                if (row["FilePath"] != DBNull.Value && !string.IsNullOrEmpty(row["FilePath"].ToString()))
                {
                    string filePath = row["FilePath"].ToString();
                    DeleteExistingFile(id);
                }

                // Clear file information in database
                row["FileName"] = DBNull.Value;
                row["FilePath"] = DBNull.Value;
                row["FileContent"] = DBNull.Value;
                row["FileSize"] = DBNull.Value;
                row["FileType"] = DBNull.Value;

                // Save changes
                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                System.Diagnostics.Debug.WriteLine("File deleted successfully from database");

                return Json(new
                {
                    Error = false,
                    Message = "File deleted successfully",
                    HasFile = false
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteFileOnly ERROR: {ex.Message}");
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        // Helper method to delete existing file (for DeleteFileOnly method)
        private void DeleteExistingFile(string id)
        {
            try
            {
                // Get existing file path from database
                string sql = $"SELECT FilePath FROM hkp.ComplianceMaster WHERE Id = '{id}'";
                var dataList = _sqlRepository.GetDataCollection(sql, null);

                if (dataList != null && dataList.Count > 0 && dataList[0].ContainsKey("FilePath"))
                {
                    string filePath = dataList[0]["FilePath"]?.ToString();

                    if (!string.IsNullOrEmpty(filePath))
                    {
                        // Convert to physical path on YOUR server
                        string physicalPath = ConvertRelativeToAbsolutePath(filePath);

                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting file: {ex.Message}");
            }
        }
    }
}