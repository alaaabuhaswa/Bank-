using System;
using System.Collections.Generic;
using System.Linq;

namespace BankSystem
{
	class Program
	{
		static void Main(string[] args)
		{
			Bank bank = new Bank("My Bank", "001");

			while (true)
			{
				Console.WriteLine("\n--- Bank System ---");
				Console.WriteLine("1. Add Customer");
				Console.WriteLine("2. Update Customer");
				Console.WriteLine("3. Remove Customer");
				Console.WriteLine("4. Search Customer");
				Console.WriteLine("5. Add Account");
				Console.WriteLine("6. Deposit");
				Console.WriteLine("7. Withdraw");
				Console.WriteLine("8. Transfer");
				Console.WriteLine("9. Bank Report");
				Console.WriteLine("0. Exit");
				Console.Write("Choose: ");

				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						bank.AddCustomerMenu();
						break;
					case "2":
						bank.UpdateCustomerMenu();
						break;
					case "3":
						bank.RemoveCustomerMenu();
						break;
					case "4":
						bank.SearchCustomerMenu();
						break;
					case "5":
						bank.AddAccountMenu();
						break;
					case "6":
						bank.DepositMenu();
						break;
					case "7":
						bank.WithdrawMenu();
						break;
					case "8":
						bank.TransferMenu();
						break;
					case "9":
						bank.BankReport();
						break;
					case "0":
						return;
					default:
						Console.WriteLine("Invalid choice!");
						break;
				}
			}
		}
	}

	class Bank
	{
		public string Name { get; set; }
		public string BranchCode { get; set; }
		public List<Customer> Customers { get; set; } = new List<Customer>();

		public Bank(string name, string branchCode)
		{
			Name = name;
			BranchCode = branchCode;
		}

		public void AddCustomerMenu()
		{
			Console.Write("Full Name: ");
			string name = Console.ReadLine();
			Console.Write("National ID: ");
			string nid = Console.ReadLine();
			Console.Write("Date of Birth (yyyy-mm-dd): ");
			DateTime dob = DateTime.Parse(Console.ReadLine());

			Customers.Add(new Customer(name, nid, dob));
			Console.WriteLine("Customer added successfully!");
		}

		public void UpdateCustomerMenu()
		{
			Console.Write("Enter Customer ID: ");
			int id = int.Parse(Console.ReadLine());
			Customer c = Customers.FirstOrDefault(x => x.CustomerID == id);
			if (c != null)
			{
				Console.Write("New Name: ");
				c.FullName = Console.ReadLine();
				Console.Write("New Date of Birth (yyyy-mm-dd): ");
				c.DateOfBirth = DateTime.Parse(Console.ReadLine());
				Console.WriteLine("Customer updated.");
			}
			else
			{
				Console.WriteLine("Customer not found.");
			}
		}

		public void RemoveCustomerMenu()
		{
			Console.Write("Enter Customer ID: ");
			int id = int.Parse(Console.ReadLine());
			Customer c = Customers.FirstOrDefault(x => x.CustomerID == id);
			if (c != null)
			{
				if (c.GetTotalBalance() == 0)
				{
					Customers.Remove(c);
					Console.WriteLine("Customer removed.");
				}
				else
				{
					Console.WriteLine("Cannot remove. Accounts have balance.");
				}
			}
		}

		public void SearchCustomerMenu()
		{
			Console.Write("Search by (1) Name or (2) National ID: ");
			string opt = Console.ReadLine();
			if (opt == "1")
			{
				Console.Write("Name: ");
				string name = Console.ReadLine();
				var list = Customers.Where(c => c.FullName.Contains(name)).ToList();
				ShowCustomers(list);
			}
			else if (opt == "2")
			{
				Console.Write("National ID: ");
				string nid = Console.ReadLine();
				var list = Customers.Where(c => c.NationalID == nid).ToList();
				ShowCustomers(list);
			}
		}

		private void ShowCustomers(List<Customer> list)
		{
			foreach (var c in list)
				Console.WriteLine($"ID: {c.CustomerID}, Name: {c.FullName}, DOB: {c.DateOfBirth.ToShortDateString()}");
		}

		public void AddAccountMenu()
		{
			Console.Write("Customer ID: ");
			int id = int.Parse(Console.ReadLine());
			Customer c = Customers.FirstOrDefault(x => x.CustomerID == id);
			if (c != null)
			{
				Console.Write("Type (1) Savings or (2) Current: ");
				string type = Console.ReadLine();
				if (type == "1")
				{
					Console.Write("Interest Rate: ");
					decimal rate = decimal.Parse(Console.ReadLine());
					c.Accounts.Add(new SavingsAccount(rate));
				}
				else
				{
					Console.Write("Overdraft Limit: ");
					decimal limit = decimal.Parse(Console.ReadLine());
					c.Accounts.Add(new CurrentAccount(limit));
				}
				Console.WriteLine("Account added.");
			}
		}

		public void DepositMenu()
		{
			Console.Write("Customer ID: ");
			int cid = int.Parse(Console.ReadLine());
			Console.Write("Account Number: ");
			int accNum = int.Parse(Console.ReadLine());
			Console.Write("Amount: ");
			decimal amt = decimal.Parse(Console.ReadLine());

			var acc = GetAccount(cid, accNum);
			if (acc != null)
			{
				acc.Deposit(amt);
				Console.WriteLine("Deposit done.");
			}
		}

		public void WithdrawMenu()
		{
			Console.Write("Customer ID: ");
			int cid = int.Parse(Console.ReadLine());
			Console.Write("Account Number: ");
			int accNum = int.Parse(Console.ReadLine());
			Console.Write("Amount: ");
			decimal amt = decimal.Parse(Console.ReadLine());

			var acc = GetAccount(cid, accNum);
			if (acc != null)
			{
				if (acc.Withdraw(amt))
					Console.WriteLine("Withdraw done.");
				else
					Console.WriteLine("Not enough balance.");
			}
		}

		public void TransferMenu()
		{
			Console.Write("From Customer ID: ");
			int cid1 = int.Parse(Console.ReadLine());
			Console.Write("From Account Number: ");
			int acc1 = int.Parse(Console.ReadLine());
			Console.Write("To Customer ID: ");
			int cid2 = int.Parse(Console.ReadLine());
			Console.Write("To Account Number: ");
			int acc2 = int.Parse(Console.ReadLine());
			Console.Write("Amount: ");
			decimal amt = decimal.Parse(Console.ReadLine());

			var a1 = GetAccount(cid1, acc1);
			var a2 = GetAccount(cid2, acc2);

			if (a1 != null && a2 != null)
			{
				if (a1.Transfer(a2, amt))
					Console.WriteLine("Transfer done.");
				else
					Console.WriteLine("Failed transfer.");
			}
		}

		public void BankReport()
		{
			Console.WriteLine("\n--- Bank Report ---");
			foreach (var c in Customers)
			{
				Console.WriteLine($"Customer: {c.FullName}, Total Balance: {c.GetTotalBalance()}");
				foreach (var acc in c.Accounts)
				{
					Console.WriteLine($"   Account #{acc.AccountNumber} - Balance: {acc.Balance}");
				}
			}
		}

		private Account GetAccount(int customerId, int accountNum)
		{
			var c = Customers.FirstOrDefault(x => x.CustomerID == customerId);
			return c?.Accounts.FirstOrDefault(a => a.AccountNumber == accountNum);
		}
	}

	class Customer
	{
		private static int counter = 1;
		public int CustomerID { get; private set; }
		public string FullName { get; set; }
		public string NationalID { get; set; }
		public DateTime DateOfBirth { get; set; }
		public List<Account> Accounts { get; set; } = new List<Account>();

		public Customer(string name, string nid, DateTime dob)
		{
			CustomerID = counter++;
			FullName = name;
			NationalID = nid;
			DateOfBirth = dob;
		}

		public decimal GetTotalBalance()
		{
			return Accounts.Sum(a => a.Balance);
		}
	}

	abstract class Account
	{
		private static int accCounter = 1000;
		public int AccountNumber { get; private set; }
		public decimal Balance { get; protected set; }
		public DateTime DateOpened { get; private set; }
		public List<Transaction> Transactions { get; set; } = new List<Transaction>();

		public Account()
		{
			AccountNumber = accCounter++;
			DateOpened = DateTime.Now;
		}

		public void Deposit(decimal amount)
		{
			Balance += amount;
			Transactions.Add(new Transaction(DateTime.Now, amount, "Deposit"));
		}

		public virtual bool Withdraw(decimal amount)
		{
			if (Balance >= amount)
			{
				Balance -= amount;
				Transactions.Add(new Transaction(DateTime.Now, amount, "Withdraw"));
				return true;
			}
			return false;
		}

		public bool Transfer(Account target, decimal amount)
		{
			if (Withdraw(amount))
			{
				target.Deposit(amount);
				Transactions.Add(new Transaction(DateTime.Now, amount, $"Transfer to {target.AccountNumber}"));
				return true;
			}
			return false;
		}
	}

	class SavingsAccount : Account
	{
		public decimal InterestRate { get; set; }
		public SavingsAccount(decimal rate) { InterestRate = rate; }
	}

	class CurrentAccount : Account
	{
		public decimal OverdraftLimit { get; set; }
		public CurrentAccount(decimal limit) { OverdraftLimit = limit; }

		public override bool Withdraw(decimal amount)
		{
			if (Balance + OverdraftLimit >= amount)
			{
				Balance -= amount;
				Transactions.Add(new Transaction(DateTime.Now, amount, "Withdraw"));
				return true;
			}
			return false;
		}
	}

	class Transaction
	{
		public DateTime Date { get; set; }
		public decimal Amount { get; set; }
		public string Type { get; set; }

		public Transaction(DateTime date, decimal amount, string type)
		{
			Date = date;
			Amount = amount;
			Type = type;
		}
	}
}
