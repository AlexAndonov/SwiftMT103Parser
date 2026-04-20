using System.Reflection.Metadata.Ecma335;

namespace SwiftMT103Parser.Models
{
	public class MT103Message
	{
		public int Id { get; set; }

		//20
		public string TransactionReference { get; set; } = string.Empty;

		//23B
		public string BankOperationCode { get; set; } = string.Empty;

		//32A
		public string Date { get; set; } = string.Empty;
		public string Currency { get; set; } = string.Empty;
		public decimal Amount { get; set; }

		//33B
		public string OriginalCurrency { get; set; } = string.Empty;
		public decimal OriginalAmount{ get; set; }

		//50K
		public string OrderingCustomerAccount { get; set; } = string.Empty;
		public string OrderingCustomerName { get; set; } = string.Empty;

		//57A
		public string InstitutionAccount { get; set; } = string.Empty;

		//59
		public string BeneficiaryAccount { get; set; } = string.Empty;
		public string BeneficiaryName { get; set; } = string.Empty;
		public string BeneficiaryAddress { get; set; } = string.Empty;

		//70
		public string RemittanceInfo { get; set; } = string.Empty;

		//71A
		public string Charges { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	}
}
