using Microsoft.Data.Sqlite;
using SwiftMT103Parser.Models;

namespace SwiftMT103Parser.Data
{
	public class Repository
	{
		private readonly string connectionString;

		public Repository(string _connectionString)
		{
			connectionString = _connectionString;
		}

		public void InitializeDatabase()
		{
			using var connection = new SqliteConnection(connectionString);
			connection.Open();

			SqliteCommand command = connection.CreateCommand();
			command.CommandText = @"
						CREATE TABLE IF NOT EXISTS Messages (
								Id INTEGER PRIMARY KEY AUTOINCREMENT,
								TransactionReference TEXT,
								BankOperationCode TEXT,
								Date TEXT,
								Currency TEXT,
								Amount REAL,
								OriginalCurrency TEXT,
								OriginalAmount REAL,
								OrderingCustomerAccount TEXT,
								OrderingCustomerName TEXT,
								InstitutionAccount TEXT,
								BeneficiaryAccount TEXT,
								BeneficiaryName TEXT,
								BeneficiaryAddress TEXT,
								RemittanceInfo TEXT,
								Charges TEXT,
								CreatedAt TEXT
						)";

			command.ExecuteNonQuery();
		}

		public void Save(MT103Message message)
		{
			using var connection = new SqliteConnection(connectionString);
			connection.Open();

			SqliteCommand command = connection.CreateCommand();
			command.CommandText = @"INSERT INTO Messages (TransactionReference, BankOperationCode, Date, Currency, Amount, OriginalCurrency, OriginalAmount, OrderingCustomerAccount, OrderingCustomerName, InstitutionAccount, BeneficiaryAccount, BeneficiaryName, BeneficiaryAddress, RemittanceInfo, Charges, CreatedAt)
			  VALUES($transactionReference, $bankOperationCode, $date, $currency, $amount, $originalCurrency, $originalAmount, $orderingCustomerAccount, $orderingCustomerName, $institutionAccount, $beneficiaryAccount, $beneficiaryName, $beneficiaryAddress, $remittanceInfo, $charges, $createdAt)";

			command.Parameters.AddWithValue("$transactionReference", message.TransactionReference);
			command.Parameters.AddWithValue("$bankOperationCode", message.BankOperationCode);
			command.Parameters.AddWithValue("$date", message.Date);
			command.Parameters.AddWithValue("$currency", message.Currency);
			command.Parameters.AddWithValue("$amount", message.Amount);
			command.Parameters.AddWithValue("$originalCurrency", message.OriginalCurrency);
			command.Parameters.AddWithValue("$originalAmount", message.OriginalAmount);
			command.Parameters.AddWithValue("$orderingCustomerAccount", message.OrderingCustomerAccount);
			command.Parameters.AddWithValue("$orderingCustomerName", message.OrderingCustomerName);
			command.Parameters.AddWithValue("$institutionAccount", message.InstitutionAccount);
			command.Parameters.AddWithValue("$beneficiaryAccount", message.BeneficiaryAccount);
			command.Parameters.AddWithValue("$beneficiaryName", message.BeneficiaryName);
			command.Parameters.AddWithValue("$beneficiaryAddress", message.BeneficiaryAddress);
			command.Parameters.AddWithValue("$remittanceInfo", message.RemittanceInfo);
			command.Parameters.AddWithValue("$charges", message.Charges);
			command.Parameters.AddWithValue("$createdAt", message.CreatedAt);

			command.ExecuteNonQuery();
		}
	}
}
