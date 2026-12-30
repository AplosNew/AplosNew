using Library.Crosscutting.Security;
using Library.Data;
using Library.Data.Sql;
using OTSBD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Threading;
#region Using

using Library.Service.Enums;
using Library.Service.Logs;
using Library.Model.Products;
using Library.Core;
using Library.Model.Accounts;
using Library.Service.Core;
using Syncfusion.DocIO.DLS;
using Library.Service.Helpers;
using System.IO;
using Syncfusion.DocIO;
using System.Collections.Specialized;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;
using System.Text.RegularExpressions;

#endregion Using

namespace Library.MaterialManagement.InventoryManagements
{
	public class GatePassService
	{
		private readonly SqlRepository _sqlRepository;

		#region Constructor
		public GatePassService()
		{
			_sqlRepository = new SqlRepository();
		}
		#endregion Constructor


		public IEnumerable<object> getGatePassRegister()
        {
            try
            {
				var sql = @"select gpd.Id as GatePassDetailId , gpd.GatePassMasterId , gpd.MaterialMasterId ,mm.UserName as Material , gpd.ArticleId, mma.StandardName as Article,
							gpd.FirstCharacteristicsId, cf.UserName as FirstCharacteristics, gpd.FirstCharacteristicsValueId, cvf.UserName as FirstCharacteristicsValue,
							gpd.SecondCharacteristicsId, cs.UserName as SecondCharacteristics, gpd.SecondCharacteristicsValueId, cvs.UserName as SecondCharacteristicsValue,
							gpd.ThirdCharacteristicsId, ct.UserName as ThirdCharacteristics, gpd.ThirdCharacteristicsValueId, cvt.UserName as ThirdCharacteristicsValue,
							gpd.MaterialDetail ,gpd.TransactionQty , gpd.TransactionUoMId , uom.Username as UOM, gpd.Remarks , gpd.IsReturnable , 
							format(gpd.ReturnableDate,'dd-MMM-yyyy') as GPDReturnableDate,gpd.IsMutilated , gpd.Rate, gpd.ChallanNo , gpd.ChallanNoDetailId , gpd.PurposeofGatePass ,
							gpd.ConsignmentNo , gpd.DriverName as GPDDriverName,
							--- Master Table
							gpm.CompanyGroupId, cg.UserName as CompanyGroup,gpm.PlantId , p.UserName as Plant, gpm.GatePassType , gpm.GatePassStatus,
							format(gpm.ReturnableDate,'dd-MMM-yyyy') as GPMReturnableDate,format(gpm.GatePassEntryDate,'dd-MMM-yyyy') as GatePassEntryDate , gpm.FromEmployeeId ,
							fromemp.EmployeeName as FromEmployee, gpm.Through, gpm.CourierName,gpm.RunnerEmployeeId, gpm.ToType, gpm.ToPartyCode , 
							pty.Username as ToParty, gpm.ToBuyerId, b.UserName as ToBuyer,gpm.ToPlantId, pl.Username as ToPlant, gpm.ToUnitId , u.UserName as ToUnit,
							gpm.ToDivisionId , div.Username as ToDivision,gpm.ToDepartment as ToDepartmentId, dept.UserName as ToDepartment,
							gpm.DepartmentEmployeeId, DeptEmp.EmployeeName as DepartmentEmployee, gpm.OtherCompanyName,gpm.PersonName,gpm.MobileNo,gpm.Address,gpm.Remarks as GPMRemarks,
							gpm.CheckedBy, CheckEmp.EmployeeName as CheckedByEmployee, gpm.CheckedByStatus , gpm.CheckedHoldRejectReason, gpm.ApprovedBy , ApprEmp.EmployeeName as ApprovedByEmployee,
							gpm.ApprovedHoldRejectReason, gpm.SenderSecurityEmployeeId , SenderSecEmp.EmployeeName as SenderSecurityEmployee , gpm.SenderSecurityApprovedStatus,
							gpm.ReceiverSecurityEmployeeId , ReceiverSecEmp.EmployeeName as ReceiverSecurityEmployee , gpm.ReceiverSecurityApprovedStatus , gpm.VendorBuyerOtherCompanyReceivedStatus,
							gpm.ChallanNo as GPMChallanNo , gpm.TransportAgentMobileNo, gpm.TransportAgentName , gpm.VehicleNo, gpm.GateOutStatus, gpm.GateRegisterType, gpm.ReceivedChallanNO,
							gpm.InvoiceNo, gpm.PurposeofGatePass as GPMPurposeOfGatePass, gpm.ConsignmentNo as GPMConsignmentNo, gpm.DriverName, gpm.NoOfPackages
							from trn.GatePassDetails gpd
							left join mst.MaterialMaster mm on mm.Id = gpd.MaterialMasterId
							left join mst.MaterialMasterArticle mma on mma.Id = gpd.ArticleId
							left join hkp.Characteristics cf on cf.Id = gpd.FirstCharacteristicsId
							left join hkp.CharacteristicsValue cvf on cvf.Id = gpd.FirstCharacteristicsValueId
							left join hkp.Characteristics cs on cs.Id = gpd.SecondCharacteristicsId
							left join hkp.CharacteristicsValue cvs on cvs.Id = gpd.SecondCharacteristicsValueId
							left join hkp.Characteristics ct on ct.Id = gpd.ThirdCharacteristicsId
							left join hkp.CharacteristicsValue cvt on cvt.Id = gpd.ThirdCharacteristicsValueId
							left join scs.UnitOfMeasurement uom on uom.Id = gpd.TransactionUoMId
							left join trn.GatePassMaster gpm on gpm.Id = gpd.GatePassMasterId
							left join org.CompanyGroup cg on cg.Id = gpm.CompanyGroupId
							left join org.Plant p on p.Id = gpm.PlantId
							left join dbo.EmployeeInformation FromEmp on fromemp.SystemId = gpm.FromEmployeeId
							left join dbo.EmployeeInformation DeptEmp on DeptEmp.SystemId = gpm.DepartmentEmployeeId
							left join dbo.EmployeeInformation CheckEmp on CheckEmp.SystemId = gpm.CheckedBy
							left join dbo.EmployeeInformation ApprEmp on ApprEmp.SystemId = gpm.ApprovedBy
							left join dbo.EmployeeInformation SenderSecEmp on SenderSecEmp.SystemId = gpm.SenderSecurityEmployeeId
							left join dbo.EmployeeInformation ReceiverSecEmp on ReceiverSecEmp.SystemId = gpm.ReceiverSecurityEmployeeId
							left join hkp.Party pty on pty.Id = gpm.ToPartyCode
							left join hkp.Buyer b on b.Id = gpm.ToBuyerId
							left join org.Plant pl on pl.Id = gpm.ToPlantId
							left join org.Unit u on u.Id = gpm.ToUnitId
							left join org.Division div on div.Id= gpm.ToDivisionId
							left join org.Department dept on dept.Id = gpm.ToDepartment";

				return _sqlRepository.GetDataCollection(sql);
            }
			catch(Exception e)
            {
				throw e;
            }
        }

		public DataTable getGatePassRegisterReport()
		{
			try
			{
				var sql = @"select gpd.Id as GatePassDetailId , gpd.GatePassMasterId , gpd.MaterialMasterId ,mm.UserName as Material , gpd.ArticleId, mma.StandardName as Article,
							gpd.FirstCharacteristicsId, cf.UserName as FirstCharacteristics, gpd.FirstCharacteristicsValueId, cvf.UserName as FirstCharacteristicsValue,
							gpd.SecondCharacteristicsId, cs.UserName as SecondCharacteristics, gpd.SecondCharacteristicsValueId, cvs.UserName as SecondCharacteristicsValue,
							gpd.ThirdCharacteristicsId, ct.UserName as ThirdCharacteristics, gpd.ThirdCharacteristicsValueId, cvt.UserName as ThirdCharacteristicsValue,
							gpd.MaterialDetail ,gpd.TransactionQty , gpd.TransactionUoMId , uom.Username as UOM, gpd.Remarks , gpd.IsReturnable , 
							format(gpd.ReturnableDate,'dd-MMM-yyyy') as GPDReturnableDate,gpd.IsMutilated , gpd.Rate, gpd.ChallanNo , gpd.ChallanNoDetailId , gpd.PurposeofGatePass ,
							gpd.ConsignmentNo , gpd.DriverName as GPDDriverName,
							--- Master Table
							gpm.CompanyGroupId, cg.UserName as CompanyGroup,gpm.PlantId , p.UserName as Plant, gpm.GatePassType , gpm.GatePassStatus,
							format(gpm.ReturnableDate,'dd-MMM-yyyy') as GPMReturnableDate,format(gpm.GatePassEntryDate,'dd-MMM-yyyy') as GatePassEntryDate , gpm.FromEmployeeId ,
							fromemp.EmployeeName as FromEmployee, gpm.Through, gpm.CourierName,gpm.RunnerEmployeeId, gpm.ToType, gpm.ToPartyCode , 
							pty.Username as ToParty, gpm.ToBuyerId, b.UserName as ToBuyer,gpm.ToPlantId, pl.Username as ToPlant, gpm.ToUnitId , u.UserName as ToUnit,
							gpm.ToDivisionId , div.Username as ToDivision,gpm.ToDepartment as ToDepartmentId, dept.UserName as ToDepartment,
							gpm.DepartmentEmployeeId, DeptEmp.EmployeeName as DepartmentEmployee, gpm.OtherCompanyName,gpm.PersonName,gpm.MobileNo,gpm.Address,gpm.Remarks as GPMRemarks,
							gpm.CheckedBy, CheckEmp.EmployeeName as CheckedByEmployee, gpm.CheckedByStatus , gpm.CheckedHoldRejectReason, gpm.ApprovedBy , ApprEmp.EmployeeName as ApprovedByEmployee,
							gpm.ApprovedHoldRejectReason, gpm.SenderSecurityEmployeeId , SenderSecEmp.EmployeeName as SenderSecurityEmployee , gpm.SenderSecurityApprovedStatus,
							gpm.ReceiverSecurityEmployeeId , ReceiverSecEmp.EmployeeName as ReceiverSecurityEmployee , gpm.ReceiverSecurityApprovedStatus , gpm.VendorBuyerOtherCompanyReceivedStatus,
							gpm.ChallanNo as GPMChallanNo , gpm.TransportAgentMobileNo, gpm.TransportAgentName , gpm.VehicleNo, gpm.GateOutStatus, gpm.GateRegisterType, gpm.ReceivedChallanNO,
							gpm.InvoiceNo, gpm.PurposeofGatePass as GPMPurposeOfGatePass, gpm.ConsignmentNo as GPMConsignmentNo, gpm.DriverName, gpm.NoOfPackages
							from trn.GatePassDetails gpd
							left join mst.MaterialMaster mm on mm.Id = gpd.MaterialMasterId
							left join mst.MaterialMasterArticle mma on mma.Id = gpd.ArticleId
							left join hkp.Characteristics cf on cf.Id = gpd.FirstCharacteristicsId
							left join hkp.CharacteristicsValue cvf on cvf.Id = gpd.FirstCharacteristicsValueId
							left join hkp.Characteristics cs on cs.Id = gpd.SecondCharacteristicsId
							left join hkp.CharacteristicsValue cvs on cvs.Id = gpd.SecondCharacteristicsValueId
							left join hkp.Characteristics ct on ct.Id = gpd.ThirdCharacteristicsId
							left join hkp.CharacteristicsValue cvt on cvt.Id = gpd.ThirdCharacteristicsValueId
							left join scs.UnitOfMeasurement uom on uom.Id = gpd.TransactionUoMId
							left join trn.GatePassMaster gpm on gpm.Id = gpd.GatePassMasterId
							left join org.CompanyGroup cg on cg.Id = gpm.CompanyGroupId
							left join org.Plant p on p.Id = gpm.PlantId
							left join dbo.EmployeeInformation FromEmp on fromemp.SystemId = gpm.FromEmployeeId
							left join dbo.EmployeeInformation DeptEmp on DeptEmp.SystemId = gpm.DepartmentEmployeeId
							left join dbo.EmployeeInformation CheckEmp on CheckEmp.SystemId = gpm.CheckedBy
							left join dbo.EmployeeInformation ApprEmp on ApprEmp.SystemId = gpm.ApprovedBy
							left join dbo.EmployeeInformation SenderSecEmp on SenderSecEmp.SystemId = gpm.SenderSecurityEmployeeId
							left join dbo.EmployeeInformation ReceiverSecEmp on ReceiverSecEmp.SystemId = gpm.ReceiverSecurityEmployeeId
							left join hkp.Party pty on pty.Id = gpm.ToPartyCode
							left join hkp.Buyer b on b.Id = gpm.ToBuyerId
							left join org.Plant pl on pl.Id = gpm.ToPlantId
							left join org.Unit u on u.Id = gpm.ToUnitId
							left join org.Division div on div.Id= gpm.ToDivisionId
							left join org.Department dept on dept.Id = gpm.ToDepartment";

				return _sqlRepository.GetDataTable(sql);
			}
			catch (Exception e)
			{
				throw e;
			}
		}

		//#region Gate Pass Dashboard
		//// =====================================================================================
		////  সার্ভিস ক্লাস (_HRDashboardService): এই পুরো region টা বসাও (Grievance region এর নিচে দিলেই হবে)।
		////  আগে থেকে লাগবে: _sqlRepository (GetDataTable)
		////  using: System, System.Data, System.Collections.Generic
		////
		////  _HRDashboardService ইন্টারফেস টাইপের হলে ইন্টারফেসে এই ২টা যোগ করো:
		////    List<Dictionary<string, object>> GetGatePassList(DateTime from, DateTime to);
		////    string GetGatePassVersion(DateTime from, DateTime to);
		//// =====================================================================================

		//public List<Dictionary<string, object>> GetGatePassList(DateTime from, DateTime to)
		//{
		//	var rows = new List<Dictionary<string, object>>();
		//	DataTable dt = _sqlRepository.GetDataTable(GetGatePassSql(from, to));
		//	if (dt == null) return rows;
		//	foreach (DataRow dr in dt.Rows)
		//	{
		//		var row = new Dictionary<string, object>();
		//		foreach (DataColumn c in dt.Columns)
		//			row[c.ColumnName] = dr[c] == DBNull.Value ? null : dr[c];
		//		rows.Add(row);
		//	}
		//	return rows;
		//}

		//// Auto Refresh : ডাটা বদলেছে কি না দেখার ছোট কোয়েরি।
		//// নতুন গেট পাস, এডিট, বের হওয়া বা ফেরত আসা হলে এই লেখাটা বদলে যায়, তখনই পুরো ডাটা আনা হয়।
		//public string GetGatePassVersion(DateTime from, DateTime to)
		//{
		//	DataTable dt = _sqlRepository.GetDataTable(@"SELECT CONCAT(COUNT(*), '|', COUNT(EGP.ActualOutTime), '|', COUNT(EGP.ActualInTime), '|',
		//                          CHECKSUM_AGG(BINARY_CHECKSUM(EGP.Id, EGP.EmployeeId, EGP.GatePassReasonMasterId, EGP.[From], EGP.[To],
		//                              EGP.ActualOutTime, EGP.ActualInTime, EGP.Remark, EGP.SecurityRemark, EGP.WorkAffected, EGP.UpdateDate))) AS DataVersion
		//                   FROM [MST].[EmployeeGatePass] EGP
		//                   WHERE " + GatePassDateFilter(from, to));
		//	return dt == null || dt.Rows.Count == 0 ? "" : Convert.ToString(dt.Rows[0][0]);
		//}

		//// Power BI-এর কোয়েরি + তার হিসাবের কলামগুলি
		////  - GatepassStatus : বের হয়নি = Not Exited, বের হয়ে ফেরেনি = Outside, ফিরেছে = Returned
		////  - PlannedMinutes : From থেকে To
		////  - OutsideMinutes : ActualOutTime থেকে ActualInTime (না ফিরলে খালি)
		//public string GetGatePassSql(DateTime from, DateTime to)
		//{
		//	return @"SELECT EGP.Id, EGP.EmployeeId, EI.EmployeeCode, EI.EmployeeName, EC.StandardName AS EmployeeDesignation,
		//                          GRM.StandardName AS Reason, EGP.Remark, EGP.SecurityRemark, EGP.WorkAffected, EGP.AddedBy, u.fullname as Approvedby,
		//                          CONVERT(varchar(19), EGP.AddedDate, 120) AS GatepassDate,
		//                          CONVERT(varchar(5), P.FromTime, 108) AS FromTime,
		//                          CONVERT(varchar(5), P.ToTime, 108) AS ToTime,
		//                          CONVERT(varchar(19), EGP.ActualOutTime, 120) AS ActualOutTime,
		//                          CONVERT(varchar(19), EGP.ActualInTime, 120) AS ActualInTime,
		//                          CASE WHEN EGP.ActualOutTime IS NULL THEN 'Not Exited'
		//                               WHEN EGP.ActualInTime IS NULL THEN 'Outside'
		//                               ELSE 'Returned' END AS GatepassStatus,
		//                          DATEDIFF(MINUTE, P.FromTime, P.ToTime) AS PlannedMinutes,
		//                          DATEDIFF(MINUTE, EGP.ActualOutTime, EGP.ActualInTime) AS OutsideMinutes
		//                   FROM [MST].[EmployeeGatePass] EGP
		//                   CROSS APPLY (SELECT TRY_CONVERT(time, NULLIF(LTRIM(RTRIM(CONVERT(varchar(30), EGP.[From]))), '')) AS FromTime,
		//                                       TRY_CONVERT(time, NULLIF(LTRIM(RTRIM(CONVERT(varchar(30), EGP.[To]))), '')) AS ToTime) P
		//                   LEFT JOIN EmployeeInformation EI ON EI.SystemId = EGP.EmployeeId
		//                   LEFT JOIN [HKP].[GatePassReasonMaster] GRM ON GRM.Id = EGP.GatePassReasonMasterId
		//                   LEFT JOIN [MST].[ManpowerBudget] MB ON MB.Id = EI.BudgetCode
		//                   LEFT JOIN [ORG].[Position] PT ON PT.Id = MB.PositionId
		//                   LEFT JOIN [MST].[DesignationMaster] DM ON DM.DesignationId = PT.DesignationId
		//                   LEFT JOIN [HKP].[EmployeeCategory] EC ON EC.Id = DM.EmployeeCategoryId
		//                   left join [SEC].[User] u on ec.AddedBy = u.UserId
		//                   WHERE " + GatePassDateFilter(from, to) + @"
		//                   ORDER BY EGP.AddedDate, EGP.Id";
		//}

		//// From - To ফিল্টার, গেট পাস তৈরির তারিখ (AddedDate) ধরে, To Date-এর পুরো দিনসহ
		//private static string GatePassDateFilter(DateTime from, DateTime to)
		//{
		//	var c = System.Globalization.CultureInfo.InvariantCulture;
		//	return "EGP.AddedDate >= '" + from.ToString("yyyyMMdd", c) + "' AND EGP.AddedDate < '" + to.AddDays(1).ToString("yyyyMMdd", c) + "'";
		//}
		//#endregion
		#region Gate Pass Dashboard
		// =====================================================================================
		//  সার্ভিস ক্লাস (_HRDashboardService): এই পুরো region টা বসাও (Grievance region এর নিচে দিলেই হবে)।
		//  আগে থেকে লাগবে: _sqlRepository (GetDataTable)
		//  using: System, System.Data, System.Collections.Generic
		//
		//  _HRDashboardService ইন্টারফেস টাইপের হলে ইন্টারফেসে এই ২টা যোগ করো:
		//    List<Dictionary<string, object>> GetGatePassList(DateTime from, DateTime to);
		//    string GetGatePassVersion(DateTime from, DateTime to);
		// =====================================================================================

		public List<Dictionary<string, object>> GetGatePassList(DateTime from, DateTime to)
		{
			var rows = new List<Dictionary<string, object>>();
			DataTable dt = _sqlRepository.GetDataTable(GetGatePassSql(from, to));
			if (dt == null) return rows;
			foreach (DataRow dr in dt.Rows)
			{
				var row = new Dictionary<string, object>();
				foreach (DataColumn c in dt.Columns)
					row[c.ColumnName] = dr[c] == DBNull.Value ? null : dr[c];
				rows.Add(row);
			}
			return rows;
		}

		// Auto Refresh : ডাটা বদলেছে কি না দেখার ছোট কোয়েরি।
		// নতুন গেট পাস, এডিট, বের হওয়া বা ফেরত আসা হলে এই লেখাটা বদলে যায়, তখনই পুরো ডাটা আনা হয়।
		public string GetGatePassVersion(DateTime from, DateTime to)
		{
			DataTable dt = _sqlRepository.GetDataTable(@"SELECT CONCAT(COUNT(*), '|', COUNT(EGP.ActualOutTime), '|', COUNT(EGP.ActualInTime), '|',
                            CHECKSUM_AGG(BINARY_CHECKSUM(EGP.Id, EGP.EmployeeId, EGP.GatePassReasonMasterId, EGP.[From], EGP.[To],
                                EGP.ActualOutTime, EGP.ActualInTime, EGP.Remark, EGP.SecurityRemark, EGP.WorkAffected, EGP.UpdateDate))) AS DataVersion
                     FROM [MST].[EmployeeGatePass] EGP
                     WHERE " + GatePassDateFilter(from, to));
			return dt == null || dt.Rows.Count == 0 ? "" : Convert.ToString(dt.Rows[0][0]);
		}

		// Power BI-এর কোয়েরি + তার হিসাবের কলামগুলি
		//  - GatepassStatus : বের হয়নি = Not Exited, বের হয়ে ফেরেনি = Outside, ফিরেছে = Returned
		//  - Approvedby     : যিনি গেট পাস দিয়েছেন তার পুরো নাম (ইউজার না পেলে AddedBy)
		//  - PlannedMinutes : From থেকে To
		//  - OutsideMinutes : ActualOutTime থেকে ActualInTime (না ফিরলে খালি)
		public string GetGatePassSql(DateTime from, DateTime to)
		{
			return @"SELECT EGP.Id, EGP.EmployeeId, EI.EmployeeCode, EI.EmployeeName, EC.StandardName AS EmployeeDesignation,
                            GRM.StandardName AS Reason, EGP.Remark, EGP.SecurityRemark, EGP.WorkAffected, EGP.AddedBy,
                            ISNULL(U.FullName, EGP.AddedBy) AS Approvedby,
                            CONVERT(varchar(19), EGP.AddedDate, 120) AS GatepassDate,
                            CONVERT(varchar(5), P.FromTime, 108) AS FromTime,
                            CONVERT(varchar(5), P.ToTime, 108) AS ToTime,
                            CONVERT(varchar(19), EGP.ActualOutTime, 120) AS ActualOutTime,
                            CONVERT(varchar(19), EGP.ActualInTime, 120) AS ActualInTime,
                            CASE WHEN EGP.ActualOutTime IS NULL THEN 'Not Exited'
                                 WHEN EGP.ActualInTime IS NULL THEN 'Outside'
                                 ELSE 'Returned' END AS GatepassStatus,
                            DATEDIFF(MINUTE, P.FromTime, P.ToTime) AS PlannedMinutes,
                            DATEDIFF(MINUTE, EGP.ActualOutTime, EGP.ActualInTime) AS OutsideMinutes
                     FROM [MST].[EmployeeGatePass] EGP
                     CROSS APPLY (SELECT TRY_CONVERT(time, NULLIF(LTRIM(RTRIM(CONVERT(varchar(30), EGP.[From]))), '')) AS FromTime,
                                         TRY_CONVERT(time, NULLIF(LTRIM(RTRIM(CONVERT(varchar(30), EGP.[To]))), '')) AS ToTime) P
                     LEFT JOIN EmployeeInformation EI ON EI.SystemId = EGP.EmployeeId
                     LEFT JOIN [HKP].[GatePassReasonMaster] GRM ON GRM.Id = EGP.GatePassReasonMasterId
                     LEFT JOIN [MST].[ManpowerBudget] MB ON MB.Id = EI.BudgetCode
                     LEFT JOIN [ORG].[Position] PT ON PT.Id = MB.PositionId
                     LEFT JOIN [MST].[DesignationMaster] DM ON DM.DesignationId = PT.DesignationId
                     LEFT JOIN [HKP].[EmployeeCategory] EC ON EC.Id = DM.EmployeeCategoryId
                     LEFT JOIN [SEC].[User] U ON U.UserId = EGP.AddedBy
                     WHERE " + GatePassDateFilter(from, to) + @"
                     ORDER BY EGP.AddedDate, EGP.Id";
		}

		// From - To ফিল্টার, গেট পাস তৈরির তারিখ (AddedDate) ধরে, To Date-এর পুরো দিনসহ
		private static string GatePassDateFilter(DateTime from, DateTime to)
		{
			var c = System.Globalization.CultureInfo.InvariantCulture;
			return "EGP.AddedDate >= '" + from.ToString("yyyyMMdd", c) + "' AND EGP.AddedDate < '" + to.AddDays(1).ToString("yyyyMMdd", c) + "'";
		}
		#endregion


	}
}
