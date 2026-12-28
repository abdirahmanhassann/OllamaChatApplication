using System;
using System.Data;

namespace AiChatApplication.Model
{

	public class Model
	{
		public class Invoice
		{
			public int? Id;
			public DateTime Date;
			public string CostCentre;
			public string Description;
			public string SupplierName;
			public double PaymentNumber;
			public decimal Amount;

		}
		public class GenericResponseNoData
		{
			public string? error;
		}
        public class GenericResponseData
        {
            public string? error;
			public string response;
        }
    }

}