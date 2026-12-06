using System.Globalization;
using BankAccountApp;
using CsvHelper;
using CsvHelper.Configuration;
using Xunit;

namespace BankAccountTests
{
    public class BankAccountCsvTests
    {
        public static IEnumerable<object[]> GetTestData()
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim().ToLower(),
                TrimOptions = CsvHelper.Configuration.TrimOptions.Trim
            };
            using var reader = new StreamReader("BankAccountTestData.csv");
            using var csv = new CsvReader(reader, config);
            foreach (var r in csv.GetRecords<TestData>())
                yield return new object[] { r.CustomerName, r.InitialBalance, r.DebitAmount, r.ExpectedBalance };
        }

        [Theory]
        [MemberData(nameof(GetTestData))]
        public void Debit_CsvData_UpdatesBalance(string name, decimal initial, decimal debit, string expected)
        {
            var account = new BankAccount(name, initial);

            if (expected == "Insufficient funds")
            {
                Assert.Throws<InvalidOperationException>(() => account.Debit(debit));
            }
            else
            {
                account.Debit(debit);
                Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), account.Balance);
            }
        }

        public class TestData
        {
            public string CustomerName { get; set; } = "";
            public decimal InitialBalance { get; set; }
            public decimal DebitAmount { get; set; }
            public string ExpectedBalance { get; set; } = "";
        }
    }
}
