#region Using
using Library.Core;
using Library.Model.Machines;
using Aplos.Properties;
using Library.Data;
using Library.Service.Machines;

using System.Web.Mvc;
using Library.Crosscutting.Security;
using System.Threading;
using Library.Data.Sql;
using System.Collections.Generic;
using System.Data;
using OTSBD;
using System;
using Library.General.Materials;

#endregion

namespace Aplos.Areas.Machines.Controllers
{
    public class SpareAndConsumableItemManagementController : Controller
    {
        #region -- Constrator
        clsMaterials materials = new clsMaterials();
        private readonly ISqlRepository _sqlRepository;
        string TableName = "dbo.SpareAndConsumableItemCategory";
        public SpareAndConsumableItemManagementController(ISqlRepository R)
        {
            _sqlRepository = R;

        }
        #endregion

        #region -- Pages

        public ActionResult Aplos()
        {
            return View();
        }
        [Authorize]
        public ActionResult Category()
        {
            return View();
        }

        public ActionResult Transation()
        {
            return View();
        }

        #endregion

        #region -- Operations
        [HttpPost, Authorize]
        public ActionResult GetSpareAndConsumableItemManagementDataList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select  * from (SELECT M.*,C.UserName Category ,P.UserName Plant ,E.UserName Entity,U.Code UoM 
FROM dbo.SpareAndConsumableItemMaster M
LEFT JOIN ORG.Plant P ON P.Id=M.PlantId
LEFT JOIN ORG.Entity E ON E.Id=M.EntityId
LEFT JOIN dbo.SpareAndConsumableItemCategory C ON C.Id=M.CategoryId
LEFT JOIN SCS.UnitOfMeasurement U ON U.Id=M.UOMId) AS TEMP WHERE " + strkey + "";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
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

        [HttpPost]
        public JsonResult Create(Dictionary<string, object> data)
        {
            try
            {
                string smg = "";
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from dbo.SpareAndConsumableItemMaster where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID("SpareAndConsumableItemManagement", out _Id);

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
        public ActionResult Delete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from dbo.SpareAndConsumableItemMaster where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);

            }
        }



        #endregion

        #region Category

        [HttpGet, Authorize]
        public JsonResult GetCategoryCbo()
        {
            return Json(_sqlRepository.GetDataCollection("SELECT Id as Value,UserName AS Text FROM " + TableName + ""), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult GetCategoryList(string column, string value)
        {
            string strkey = "1=1";
            if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                strkey = column + " like '%" + value + "%'";

            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            string sql = @"select top 100 * from (Select C.*,E.EmployeeName ResponsiblePerson,M.UserName MachineCategory from [dbo].[SpareAndConsumableItemCategory] C
LEFT JOIN dbo.EmployeeInformation E ON E.SystemId=C.ResponsiblePersonId
LEFT JOIN HKP.MachineCategory M ON M.Id=C.MachineCategoryId) AS TEMP WHERE " + strkey + "";
            return Json(_sqlRepository.GetDataCollection(sql, null), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult CreateCategory(Dictionary<string, object> data)
        {
            try
            {
                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");

                con.OpenDataSetThroughAdapter("select * from " + TableName + " where UserName='" + data["UserName"] + "' AND  Id<>'" + data["Id"] + "'", out dsMaster, false, "1");
                if (dsMaster.Tables[0].Rows.Count > 0)
                    throw new Exception("Same User Name already exists!!!");


                con.OpenDataSetThroughAdapter("select * from " + TableName + " where Id='" + data["Id"] + "'", out dsMaster, false, "1");

                string _Id = "";

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID(TableName, out _Id);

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

                return Json(new { Error = false, Data = data, Message = AplosMessage.Success });

            }
            catch (Exception ex)
            {

                return Json(new { Error = true, Message = ex.Message });

            }
        }

        public ActionResult DeleteCategory(string id)
        {

            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new Exception("Select entry first");

                ConnectionManager.clsConnection con = new ConnectionManager.clsConnection();
                con.BeginTransaction();
                con.executeQuery("delete from " + TableName + " where Id='" + id + "'");
                con.CommitTransaction();

                return Json(new { Error = false, Message = AplosMessage.Deleted }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region -- Transation
        string TableName1 = "dbo.SpareAndConsumableTransation";

        [HttpPost, Authorize]
        public ActionResult GetTransationList(string column, string value)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            JsonResult json = Json(materials.GetSpareAndConsumableTransationList(column, value), JsonRequestBehavior.AllowGet);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }

        [HttpPost]
        public JsonResult CreateTransation(Dictionary<string, object> data)
        {
            try
            {
                string _Id = GetStr(data, "Id");

                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from " + TableName1 + " where Id='" + SqlSafe(_Id) + "'", out dsMaster, false, "1");

                #region issue qty validation
                string purpose = GetStr(data, "Purpose");
                if (purpose.Equals("Issue", StringComparison.OrdinalIgnoreCase))
                {
                    string soId = GetStr(data, "SalesOrderId");
                    string itemId = GetStr(data, "CostingItemId");

                    decimal issueQty;
                    if (!decimal.TryParse(GetStr(data, "Qty"), System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out issueQty) || issueQty <= 0)
                    {
                        return Json(new { Error = true, Message = "Issue Qty must be greater than 0." });
                    }

                    // Balance = Receive + Return - Issue - Reject (current row excluded when editing)
                    string sqlBal = @"select
                    isnull(sum(case when Purpose = 'Receive' then Qty else 0 end), 0) as ReceiveQty,
                    isnull(sum(case when Purpose = 'Issue'   then Qty else 0 end), 0) as IssueQty,
                    isnull(sum(case when Purpose = 'Return'  then Qty else 0 end), 0) as ReturnQty,
                    isnull(sum(case when Purpose = 'Reject'  then Qty else 0 end), 0) as RejectQty
                from dbo.QuickInventory
                where SalesOrderId = '" + SqlSafe(soId) + @"'
                  and isnull(CostingItemId, '') = '" + SqlSafe(itemId) + @"'
                  and Id <> '" + SqlSafe(_Id) + "'";

                    DataSet dsBal;
                    con.OpenDataSetThroughAdapter(sqlBal, out dsBal, false, "1");

                    decimal receiveQty = 0, issuedQty = 0, returnQty = 0, rejectQty = 0;
                    if (dsBal.Tables[0].Rows.Count > 0)
                    {
                        DataRow r = dsBal.Tables[0].Rows[0];
                        receiveQty = Convert.ToDecimal(r["ReceiveQty"]);
                        issuedQty = Convert.ToDecimal(r["IssueQty"]);
                        returnQty = Convert.ToDecimal(r["ReturnQty"]);
                        rejectQty = Convert.ToDecimal(r["RejectQty"]);
                    }
                    decimal available = receiveQty + returnQty - issuedQty - rejectQty;

                    if (issueQty > available)
                    {
                        return Json(new
                        {
                            Error = true,
                            Message = "Issue Qty (" + issueQty.ToString("0.##") + ") cannot exceed available balance ("
                                      + available.ToString("0.##") + "). Received: " + receiveQty.ToString("0.##")
                                      + ", Returned: " + returnQty.ToString("0.##")
                                      + ", Issued: " + issuedQty.ToString("0.##")
                                      + ", Rejected: " + rejectQty.ToString("0.##") + "."
                        });
                    }
                }
                #endregion issue qty validation

                #region data update
                if (dsMaster.Tables[0].Rows.Count == 0)
                {
                    bplib.clsGenID genid = new bplib.clsGenID();
                    genid.GenID(TableName, out _Id);

                    data["Id"] = _Id;
                    AddNewRow(dsMaster.Tables[0], data);
                }
                else
                {
                    EditRow(dsMaster.Tables[0].Rows[0], data);
                }
                #endregion data update

                clsStaticInfo _info = new clsStaticInfo();
                _info.SaveDataSets(dsMaster);

                return Json(new { Error = false, Data = data, Message = AplosMessage.Success });
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message });
            }
        }

        private static string GetStr(Dictionary<string, object> data, string key)
        {
            if (data == null || !data.ContainsKey(key) || data[key] == null) return "";
            return Convert.ToString(data[key], System.Globalization.CultureInfo.InvariantCulture).Trim();
        }

        // Escapes single quotes since ConManager takes a plain SQL string (SQL injection safety)
        private static string SqlSafe(string value)
        {
            return (value ?? "").Replace("'", "''");
        }



        public ActionResult DeleteTransation(string id)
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


        #endregion
    }
}