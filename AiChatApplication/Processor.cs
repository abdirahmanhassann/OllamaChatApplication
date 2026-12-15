using AiChatApplication.Database;
using AiChatApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;
using static AiChatApplication.Model.Model;

namespace AiChatApplication
{
    public class Processor
    {
        DatabaseConnectivity _db = new ("Data Source=ABDI\\SQLEXPRESS01;Initial Catalog = GovSpend; Integrated Security = True; Persist Security Info=False;TrustServerCertificate=True;");
        
        public GenericResponseNoData InsertProcurementRequest(Invoice i)
        {
            GenericResponseNoData genericResponseNoData = new();
            if (i.Amount == 0)
            {
                genericResponseNoData.error += "Ammount Less Than 0.";
            }

            if ( i.CostCentre.Trim().Length < 1)
            {
                genericResponseNoData.error += "Cost Centre Cannot be null";
            }

            if(genericResponseNoData.error == null)
            {
                _db.ExecuteRawSQLNoReturn($"insert into invoice (Date,CostCentre,Description,SupplierName,PaymentNumber,Amount) values ('{$"{i.Date.Year.ToString()}-{i.Date.Month.ToString()}-{i.Date.Day.ToString()} 00:00:00"}','{i.CostCentre}','{i.Description}','{i.SupplierName}',{i.PaymentNumber},{i.Amount})");
            }
            return genericResponseNoData;
        }
    }
}