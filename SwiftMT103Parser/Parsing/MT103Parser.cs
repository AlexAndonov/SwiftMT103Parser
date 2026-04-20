using SwiftMT103Parser.Models;
using System.Text.RegularExpressions;

namespace SwiftMT103Parser.Parsing
{
	public class MT103Parser
	{
		public MT103Message Parse(string rawMessage)
		{
			Dictionary<string, string> fields = new Dictionary<string, string>();
			MT103Message message = new MT103Message();

			int start = rawMessage.IndexOf("{4:\r\n");
			int end = rawMessage.IndexOf("-}");
			string content = rawMessage.Substring(start + 5, end - start - 5);

			Regex pattern = new Regex(@":[A-Z0-9]{1,3}[A-Z]?:");

			MatchCollection matches = pattern.Matches(content);

			for (int i = 0; i < matches.Count; i++)
			{
				string tag = matches[i].Value;
				int valueStart = matches[i].Index + matches[i].Length;
				int valueEnd = i + 1 < matches.Count
					? matches[i + 1].Index
					: content.Length;

				string value = content.Substring(valueStart, valueEnd - valueStart);
				string fieldTag = tag.Trim(':');

				if (!fields.ContainsKey(fieldTag))
				{
					fields.Add(fieldTag, value);
				}
			}

			foreach (var field in fields)
			{
				switch (field.Key)
				{
					case "20":
						message.TransactionReference = field.Value.Trim();
						break;
					case "23B":
						message.BankOperationCode = field.Value.Trim();
						break;
					case "32A":
						Parse32A(field.Value.Trim(), message);
						break;
					case "33B":
						Parse33B(field.Value.Trim(), message);
						break;
					case "50K":
						Parse50K(field.Value.Trim(), message);
						break;
					case "57A":
						message.InstitutionAccount = field.Value.Trim();
						break;
					case "59":
						Parse59(field.Value.Trim(), message);
						break;
					case "70":
						message.RemittanceInfo = field.Value.Trim();
						break;
					case "71A":
						message.Charges = field.Value.Trim();
						break;
				}
			}

			return message;
		}

		private void Parse32A(string value, MT103Message message)
		{
			string date = value.Substring(0, 6);
			string currency = value.Substring(6, 3);
			decimal amount = decimal.Parse(value.Substring(9).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

			message.Date = date;
			message.Currency = currency;
			message.Amount = amount;
		}

		private void Parse33B(string value, MT103Message message)
		{
			string originalCurrency = value.Substring(0, 3);
			decimal originalAmount = decimal.Parse(value.Substring(3).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

			message.OriginalCurrency = originalCurrency;
			message.OriginalAmount = originalAmount;
		}

		private void Parse50K(string value, MT103Message message)
		{
			string[] tokens = value.Split("\r\n");
			string account = tokens[0].TrimStart('/');
			string customer = string.Join(", ", tokens.Skip(1));

			message.OrderingCustomerAccount = account;
			message.OrderingCustomerName = customer;
		}

		private void Parse59(string value, MT103Message message)
		{
			string[] tokens = value.Split("\r\n");
			string account = tokens[0].TrimStart('/');
			string customer = tokens[1];
			string address = tokens[2];

			message.BeneficiaryAccount = account;
			message.BeneficiaryName = customer;
			message.BeneficiaryAddress = address;
		}
	}
}
