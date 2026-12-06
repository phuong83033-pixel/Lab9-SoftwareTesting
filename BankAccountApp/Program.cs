using BankAccountApp;

var account = new BankAccount("Trung Pham", 1000);
account.Debit(200);
account.Credit(50);
Console.WriteLine($"{account.CustomerName}: balance = {account.Balance}");
