using AiChatApplication.Database;
using AiChatApplication.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static AiChatApplication.Model.Model;

namespace AiChatApplication
{
    public class Processor
    {
        DatabaseConnectivity _db = new ("Data Source=ABDI\\SQLEXPRESS01; Initial Catalog = GovSpend;User Id =AIAPPLICATION;Password =abdirahman123; Integrated Security = false; Persist Security Info=False;TrustServerCertificate=True;");
        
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

        public string GetProcurementData(string query)
        {
            DataTable response = _db.ExecuteRawSQLAsDataTable(query);
            List<Invoice> Invoices = new List<Invoice>();
            string resString;
            foreach(DataRow rows in response.Rows)
            {
                Invoice invoice = new();
                invoice.Id = rows.Field<int>("Id")!;
                invoice.Date = rows.Field<DateTime>("Date")!;
                invoice.CostCentre = rows.Field<string>("Description")!;
                invoice.SupplierName = rows.Field<string>("SupplierName")!;
                invoice.PaymentNumber = rows.Field<Int64>("PaymentNumber")!;
                invoice.Amount = rows.Field<decimal>("Amount");

                Invoices.Add(invoice);
            }
            resString = JsonConvert.SerializeObject(Invoices);
            return resString;
        }

        public string[] GetSuppliers()
        {
            DataTable suppliersDT = _db.ExecuteStoredProcedureAsDataTable("GetSuppliers",null);
            List<string> suppliers = [];
            foreach (DataRow i in suppliersDT.Rows)
            {
                string supplierName = i.Field<string>("SupplierName")!;
                if (!string.IsNullOrEmpty(supplierName))
                {
                    suppliers.Add(supplierName);
                }
            }
            return suppliers.ToArray();
        }
    }
}