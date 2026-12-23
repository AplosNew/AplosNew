#region using
using Aplos.Controllers;
using Library.Model.Materials;
using Aplos.Properties;
using Library.Service.Materials;
using Library.Core;
using System.Web.Mvc;
using System.Collections.Generic;
using Library.Data.Sql;
using System.Data;
using Library.Crosscutting.Security;
using System;
using System.Threading;
using OTSBD;
using Library.General.Materials;

#endregion

namespace Aplos.Areas.Materials.Controllers
{
    public class QuickInventoryController : BaseController
    {
        #region -- Constructor
        private readonly ISqlRepository _sqlRepository;
        clsMaterials materials = new clsMaterials();
        public QuickInventoryController(ISqlRepository R)
        {
            _sqlRepository = R;
        }
        #endregion

        #region Pages
   
        public ActionResult Aplos()
        {
            return View();
        }
        #endregion

        #region -- Operations
        string TableName = "dbo.QuickInventory";

        [HttpPost, Authorize]
        public ActionResult GetList(string column, string value)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            JsonResult json = Json(materials.GetQuickInventoryList(column, value), JsonRequestBehavior.AllowGet);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }

        [HttpGet, Authorize]
        public ActionResult GetCostingItem()
        {
            return Json(materials.GetCostingItem(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet, Authorize]
        public ActionResult GetSalesOrder()
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            JsonResult json = Json(materials.GetSalesOrder(identity.PlantId), JsonRequestBehavior.AllowGet);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }

        [HttpPost]
        public JsonResult Create(Dictionary<string, object> data)
        {
            try
            {
                string _Id = GetStr(data, "Id");

                DataSet dsMaster;
                ConnectionManager.DAL.ConManager con = new ConnectionManager.DAL.ConManager("1");
                con.OpenDataSetThroughAdapter("select * from " + TableName + " where Id='" + SqlSafe(_Id) + "'", out dsMaster, false, "1");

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

       

        public ActionResult Delete(string id)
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

        [HttpPost, Authorize]
        public JsonResult CreateResPerson(List<Dictionary<string, object>> data, string masterId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;
            ConnectionManager.DAL.ConManager objCon;
            DataSet dsEntity;
            try
            {

                #region Entity 
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter("SELECT * FROM [MST].[ManpowerBudgetQuickInventoryResponsible] Where QuickInventoryId='" + masterId + "'", out dsEntity, false, "1");
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        DataView dv = new DataView(dsEntity.Tables[0]);
                        dv.RowFilter = "Id='" + Convert.ToInt64(item["Id"]) + "' AND ManpowerBudgetId='" + item["ManpowerBudgetId"] + "'";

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
        public ActionResult GetQRBudgetCode(string masterId)
        {
            var identity = (CustomIdentity)Thread.CurrentPrincipal.Identity;

            var jsondata = Json(materials.GetQRBudgetCode(identity.CompanyGroupId,identity.CompanyId,identity.PlantId,masterId), JsonRequestBehavior.AllowGet);
            jsondata.MaxJsonLength = int.MaxValue;
            return jsondata;
        }
        #endregion
    }
}