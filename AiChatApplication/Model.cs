using System;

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
			public int PaymentNumber;
			public decimal Amount;

		}
		public class GenericResponseNoData
		{
			public string? error;
		}
	}

}