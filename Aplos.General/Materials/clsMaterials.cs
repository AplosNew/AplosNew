using Library.Core;
using Library.Crosscutting.Security;
using Library.Data.Sql;
using Library.Service.Helpers;
using Library.Service.Systems;
using OTSBD;
using Syncfusion.XlsIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Drawing;

using Library.Core;
using Library.Crosscutting.Security;
using Library.Data.Sql;
using Library.Data.UnitOfWorks;
using Library.Service.Helpers;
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
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using static Library.Service.Helpers.ReportUtility;
using Library.Model.Parties;
using System.Collections.Specialized;

namespace Library.General.Materials
{
    public class clsMaterials
    {
        SqlRepository _sqlRepository;
        ConnectionManager.clsConnectionManager ConManager;
        public clsMaterials()
        {
            _sqlRepository = new SqlRepository();
            ConManager = new ConnectionManager.clsConnectionManager();
        }


        public IEnumerable<object> GetQuickInventoryList(string column, string value)
        {
            try
            {
                string strkey = "1=1";
                if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                    strkey = column + " like '%" + value + "%'";

                string sql = @"select * from (Select QI.Id,FORMAT(QI.[Date],'dd-MMM-yyyy')[Date],CONVERT(varchar(5),QI.[Time],108)[Time],QI.Purpose,QI.SalesOrderId,QI.CostingItemId,QI.UOMId,
QI.Qty,QI.GRNNo,QI.ReciveById,QI.IssueById,QI.IssueToId,QI.ReturnById,QI.Remarks,
U.Code UoM,CI.UserName CostingItem,RB.EmployeeName ReciveBy,IB.EmployeeName	IssueBy,IT.EmployeeName IssueTo,RIB.EmployeeName ReturnBy
from [dbo].[QuickInventory] QI
LEFT JOIN HKP.CostingItem CI ON CI.Id=QI.CostingItemId
LEFT JOIN dbo.EmployeeInformation RB ON RB.SystemId=QI.ReciveById
LEFT JOIN dbo.EmployeeInformation IB ON IB.SystemId=QI.IssueById
LEFT JOIN dbo.EmployeeInformation IT ON IT.SystemId=QI.IssueToId
LEFT JOIN dbo.EmployeeInformation RIB ON RIB.SystemId=QI.ReturnById
LEFT JOIN SCS.UnitOfMeasurement U ON U.Id=QI.UOMId) AS TEMP WHERE " + strkey + "";
                return _sqlRepository.GetDataCollection(sql, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<object> GetCostingItem()
        {
            try
            {
                string sql = @"select ci.*, cc.UserName As CostingCategory, csc.UserName AS CostingComponent,csc.CostingSegment
,uom.UserName as UnitOfMeasurment, p.UserName as Process, pg.UserName as PurchaseGroup
,a.UserName as Activity, b.UserName as BudgetName
FROM [HKP].[CostingItem] as ci
LEFT JOIN [HKP].[CostingCategory] AS cc ON cc.Id = ci.CostingCategoryId
LEFT JOIN [HKP].[CostingComponent] AS csc ON csc.Id = ci.CostingComponentId
LEFT JOIN [SCS].[UnitOfMeasurement] AS uom ON uom.id = ci.UnitOfMeasurementId
left join hkp.Process p ON p.Id = ci.ProcessId
left join ORG.PurchaseGroup pg ON pg.Id = ci.PurchaseGroupId
left join HKP.Activity a ON a.Id = ci.ActivityId
left join MST.BudgetMaster bm ON bm.Id = ci.BudgetMasterId
left join HKP.Budget b ON b.Id = bm.BudgetId";
                return _sqlRepository.GetDataCollection(sql, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<object> GetSalesOrder(string plantId)
        {
            try
            {
                string sql = @"SELECT 
                             MO.Type,isnull(moi.Consignment,0) AS Consignment,
                             CASE WHEN ISNULL(eout.Id,'')<>'' OR ISNULL(TOUT.Id,'')<>'' THEN CONCAT(POWN.UserName,'(',EOWN.UserName,')') ELSE '' END AS OrderOwner
                            ,TEMP.* FROM (SELECT ROW_NUMBER() OVER (ORDER BY MasterOrderItemId) AS RN,0 AS Checked,null AS Id,null AS PacketRegistrationMasterId
	                            , MOI.MasterOrderId, MO.MasterOrderNo, SO.MasterOrderItemId,moi.BuyerReferenceNo,moi.OwnReferenceNo,mo.BuyerReferenceNo BuyerOrderNo,mo.OwnReferenceNo AS OwnOrderNo
	                            , SO.Id AS SalesOrderId, P.UserName AS Customer,B.UserName AS Buyer,PM.Id AS ProductID,isnull(MOI.ProductionGrouping,'') AS ProductionGrouping 
	                            , MOI.MaterialMasterId, MM.UserName AS MaterialMasterName,PM.UserName AS ProductName
	                            , MOI.ArticleId, ART.StandardName AS ArticleName
	                            , DeliveryDate = REPLACE(CONVERT(CHAR(11), DeliveryDate, 106),' ','-')
	                            , CommitmentDate = REPLACE(CONVERT(CHAR(11), CommitmentDate, 106),' ','-')
	                            , isnull(DEST.UserName,'') AS DestinationName, isnull(SHP.UserName,'') AS ShipmentModeName
	                            , isnull(PO.PONumber,'') AS PONumber, OS.UserName AS OrderStatusName, OC.UserName AS OrderCategoryName
	                            , SO.Qty, SO.Rate,SO.Description,CASE WHEN isnull(so.WeekNo,0)=0 THEN  DATEPART(week,so.DeliveryDate) ELSE so.WeekNo END AS DeliveryWeek
	                            , Flag = CAST(0 AS BIT),SO.DestinationDescription
                       FROM [TRN].[SalesOrder] AS SO 
                       JOIN [TRN].[MasterOrderItem] AS MOI ON SO.MasterOrderItemId=MOI.Id
                       JOIN [TRN].[MasterOrder] AS MO ON MOI.MasterOrderId = MO.Id
                       LEFT JOIN [MST].[MaterialMaster] AS MM ON MOI.MaterialMasterId = MM.Id 
					   LEFT JOIN trn.ProductDefinition AS pd ON pd.MaterialMasterId=moi.MaterialMasterId
					   LEFT JOIN [MST].[ProductMaster] PM ON pm.Id=pd.ProductMasterId
                       LEFT JOIN [MST].[MaterialMasterArticle] AS ART ON MOI.ArticleId = ART.Id
                       LEFT JOIN [HKP].[Party] AS P ON MO.PartyId = P.Id
					   LEFT JOIN HKP.BUYER b on b.Id=MO.BuyerId
                       LEFT JOIN [MST].[Destination] AS DEST ON SO.DestinationId = DEST.Id
                       LEFT JOIN [MST].[ShipMode] AS SHP ON SO.ShipmentModeId = SHP.Id
                       LEFT JOIN [TRN].[CustomerPO] AS PO ON SO.CustomerPOId = PO.Id
                       LEFT JOIN [HKP].[OrderStatus] AS OS ON SO.OrderStatusId = OS.Id
                       LEFT JOIN [HKP].[OrderCategory] AS OC ON SO.OrderCategoryId = OC.Id
                       LEFT JOIN org.Entity AS EOUT ON EOUT.Id=ISNULL(moi.EntityIdWithinCompany,moi.EntityIdWithinGroup)

                       WHERE   
                       (
                            --if there is no jobwork, i can create my own production order
                       	    (ISNULL(moi.JobWorkType,'')='' AND MO.PlantId='"+plantId+@"' )
                                OR 
                       	    (ISNULL(moi.JobWorkType,'')<>'' AND EOUT.PlantId='"+plantId+@"' )
                       )
                       AND OS.Id='Active' AND MOI.ArticleId <> ''
                        
											
						) AS TEMP 
                            LEFT JOIN [TRN].[MasterOrderItem] AS MOI ON TEMP.MasterOrderItemId=MOI.Id
                            LEFT JOIN [TRN].[MasterOrder] AS MO ON MOI.MasterOrderId = MO.Id
							LEFT JOIN org.Entity AS EOUT ON EOUT.Id=ISNULL(moi.EntityIdWithinCompany,moi.EntityIdWithinGroup)
							LEFT JOIN org.Plant AS POUT ON POUT.Id=EOUT.PlantId
							LEFT JOIN hkp.Party AS TOUT ON tout.Id=moi.PartyId
							LEFT JOIN org.Plant AS POWN ON POWN.Id=MO.PlantId
							LEFT JOIN org.Entity AS EOWN ON EOWN.Id=MO.EntityId

WHERE 1=1  and MO.PlantId='"+plantId+@"' AND  TEMP.SalesOrderId IN(Select SalesOrderId from TRN.SecondCharacteristics) ORDER BY  TEMP.ProductionGrouping,TEMP.MaterialMasterId,TEMP.ArticleId";
                return _sqlRepository.GetDataCollection(sql, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<object> GetSpareAndConsumableTransationList(string column, string value)
        {
            try
            {
                string strkey = "1=1";
                if (string.IsNullOrEmpty(column) == false && string.IsNullOrEmpty(value) == false)
                    strkey = column + " like '%" + value + "%'";

                string sql = @"select * from (Select QI.Id,FORMAT(QI.[Date],'dd-MMM-yyyy')[Date],CONVERT(varchar(5),QI.[Time],108)[Time],QI.Purpose,QI.SalesOrderId,QI.CostingItemId,QI.UOMId,
QI.Qty,QI.GRNNo,QI.ReciveById,QI.IssueById,QI.IssueToId,QI.ReturnById,QI.Remarks,
U.Code UoM,CI.UserName CostingItem,RB.EmployeeName ReciveBy,IB.EmployeeName	IssueBy,IT.EmployeeName IssueTo,RIB.EmployeeName ReturnBy
from [dbo].[SpareAndConsumableTransation] QI
LEFT JOIN HKP.CostingItem CI ON CI.Id=QI.CostingItemId
LEFT JOIN dbo.EmployeeInformation RB ON RB.SystemId=QI.ReciveById
LEFT JOIN dbo.EmployeeInformation IB ON IB.SystemId=QI.IssueById
LEFT JOIN dbo.EmployeeInformation IT ON IT.SystemId=QI.IssueToId
LEFT JOIN dbo.EmployeeInformation RIB ON RIB.SystemId=QI.ReturnById
LEFT JOIN SCS.UnitOfMeasurement U ON U.Id=QI.UOMId) AS TEMP WHERE " + strkey + "";
                return _sqlRepository.GetDataCollection(sql, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<object> GetQRBudgetCode(string CompanyGroupId,string CompanyId, string PlantId, string QuickInventoryId)
        {
            try
            {
                string sql = @"
SELECT QR.*,M.Code,M.EntityCode,M.EntityName,M.PositionCode,M.PositionName,M.EmploymentType,M.Plant,M.Division,M.Unit,M.Department,M.Section,M.SubSection,M.Line,M.ShiftDefination,M.Designation
FROM MST.ManpowerBudgetQuickInventoryResponsible AS QR
LEFT JOIN
(
    SELECT
        PMB.Id,PMB.Code,ERD.Code AS EntityCode,ERD.UserName AS EntityName,PRD.Code AS PositionCode,PRD.UserName AS PositionName,PMB.EmploymentType,P.UserName AS Plant,
        D.UserName AS Division,U.UserName AS Unit,DEPT.UserName AS Department, SEC.UserName AS Section,SUBSEC.UserName AS SubSection,L.UserName AS Line,SH.UserName AS ShiftDefination,DES.UserName AS Designation
    FROM MST.ManpowerBudget AS PMB
    INNER JOIN ORG.Entity AS ERD ON ERD.Id = PMB.EntityId
    INNER JOIN ORG.Position AS PRD ON PRD.Id = PMB.PositionId
    LEFT JOIN ORG.Plant AS P ON P.Id = ERD.PlantId
    LEFT JOIN ORG.Division AS D ON D.Id = ERD.DivisionId
    LEFT JOIN ORG.Unit AS U ON U.Id = ERD.UnitId
    LEFT JOIN ORG.Department AS DEPT ON DEPT.Id = PRD.DepartmentId
    LEFT JOIN ORG.Section AS SEC ON SEC.Id = PRD.SectionId
    LEFT JOIN ORG.SubSection AS SUBSEC ON SUBSEC.Id = PRD.SubSectionId
    LEFT JOIN ORG.Line AS L ON L.Id = PMB.LineId
    LEFT JOIN dbo.ShiftDefination AS SH ON SH.SystemID = PMB.ShiftDefinationId
    LEFT JOIN HKP.Designation AS DES ON DES.Id = PRD.DesignationId
    WHERE
        PMB.Active = 1 AND PMB.Archive = 0 AND ERD.CompanyGroupId = '"+CompanyGroupId+@"' AND ERD.CompanyId = '"+CompanyId+@"' AND ERD.PlantId = '"+PlantId+@"' AND ERD.Active = 1 AND ERD.Archive = 0
) AS M  ON M.Id = QR.ManpowerBudgetId
WHERE QR.QuickInventoryId = '"+ QuickInventoryId + @"'";

                return _sqlRepository.GetDataCollection(sql, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}


