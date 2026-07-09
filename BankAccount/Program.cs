using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{

    class BankAccount
    {
        private long Account_Number;
        private string Account_Holder_Name;
        private long Phone_Number;
        private string Email_Address;
        private decimal Account_Balance;


        // encapsulatipon

        public long account_number
        {
            get
            {
                return Account_Number;
            }
            set
            {
                if (value.ToString().Length == 15)
                {
                    Account_Number = value;
                }
                else
                {
                    Console.WriteLine("Account number must be 15 digits.");
                }
            }
        }

        public string Acc_holder_name
        {
            get
            {
                return Account_Holder_Name;
            }

            set
            {
                if (string.IsNullOrEmpty(value))
                {

                    Console.WriteLine("Account holder name cannot be empty.");
                }

                else
                {
                    Account_Holder_Name = value;
                }
            }
        }

        public long phone_number
        {
            get
            {
                return Phone_Number;
            }
            set
            {
                if (value.ToString().Length == 11)
                {
                    Phone_Number = value;
                }
                else
                {
                    Console.WriteLine("Phone number must be 11 digits.");
                }
            }
        }

        public string emal
        {
            get
            {
                return Email_Address;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || !value.Contains("@"))
                {
                    Console.WriteLine("Invalid email address.");
                }
                else
                {
                    Email_Address = value;
                }
            }
        }

        public decimal account_balance
        {
            get
            {
                return Account_Balance;
            }
            set
            {
                if (value >= 0)
                {
                    Account_Balance = value;
                }
                else
                {
                    Console.WriteLine("Account balance cannot be negative.");
                }
            }
        }


        //constructor
        public BankAccount(long account_number, string acc_holder_name, long phone_number, string emal, decimal account_balance)
        {
            this.account_number = account_number;
            this.Acc_holder_name = acc_holder_name;
            this.phone_number = phone_number;
            this.emal = emal;
            this.account_balance = account_balance;
        }

        public void deposit(decimal amount)
        {

            if (amount > 0)
            {
                Account_Balance += amount;
                Console.WriteLine($"Mr/Madam {Account_Holder_Name} Amount {amount} Deposit successful. New balance: {Account_Balance}");
            }
            else
            {
                Console.WriteLine("Deposit failed. Amount must be positive.");
            }
        }

        public void withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Account_Balance)
            {
                Account_Balance -= amount;
                Console.WriteLine($"Mr/Madam {Account_Holder_Name} Amount {amount} Withdraw successful. New balance: {Account_Balance}");
            }
            else
            {
                Console.WriteLine("Withdraw failed. Insufficient balance.");
            }
        }


        // display 
        public void displayAccountInfo()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Account Information: {Account_Holder_Name}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Account Number: {Account_Number}");
            Console.WriteLine($"Account Holder Name: {Account_Holder_Name}");
            Console.WriteLine($"Phone Number: {Phone_Number}");
            Console.WriteLine($"Email Address: {Email_Address}");
            Console.WriteLine($"Account Balance: {Account_Balance}");
        }

        public void cehckBalance()
        {
            Console.WriteLine($"MRS {Account_Holder_Name} Account Balance: {Account_Balance}");
        }

        public void ChangeAccountNumber()
        {
            Console.WriteLine("Enter Your Old Account Number:");
            long oldAccount = long.Parse(Console.ReadLine());

            if (oldAccount == Account_Number)
            {
                Console.WriteLine("Enter New Account Number:");
                long newAccount = long.Parse(Console.ReadLine());

                if (newAccount.ToString().Length == 15)
                {
                    Account_Number = newAccount;
                    Console.WriteLine("Account Number Changed Successfully.");
                }
                else
                {
                    Console.WriteLine("Account Number must be 15 digits.");
                }
            }
            else
            {
                Console.WriteLine("Old Account Number is incorrect.");
            }
        }

        public void ChangeAccountHolderName()
        {
            Console.WriteLine("Enter Your Old Account Name:");
            string oldAccountName = Console.ReadLine();

            if (oldAccountName == Account_Holder_Name)
            {
                Console.WriteLine("Enter New Account Name:");
                string newAccountName = Console.ReadLine();

                if (!string.IsNullOrEmpty(newAccountName))
                {
                    Account_Holder_Name = newAccountName;
                    Console.WriteLine("Account Holder Name Changed Successfully.");
                }
                else
                {
                    Console.WriteLine("Account Name cannot be empty.");
                }
            }
            else
            {
                Console.WriteLine("Old Account Name is incorrect.");
            }
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {

            BankAccount newAccount = null;
            bool exit = true;

            while (exit)
            {
                Console.WriteLine("\n");
                Console.WriteLine("What Do You Want To Do?");
                Console.WriteLine("1. Create Account : 2. Display Account Info : 3. Check Balance : 4. Deposit : 5. Withdraw 6. Change Pin 7. Change Account Holder Name 8. Exit");
                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        
                        Console.WriteLine("-----complet the form-----");
                        Console.WriteLine("Enter Your Account Number Must Be 15 digit: ");
                        long account_number = long.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Your Account Name:");
                        string acc_holder_name = Console.ReadLine();
                        Console.WriteLine("Enter Your Phone Number ");
                        long phone_number = long.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Your Email Address:");
                        string emal = Console.ReadLine();
                        Console.WriteLine("Enter Your Account Balance:");
                        decimal account_balance = decimal.Parse(Console.ReadLine());
                        newAccount = new BankAccount(account_number, acc_holder_name, phone_number, emal, account_balance);
                        Console.WriteLine($"Account created successfully! {newAccount.Acc_holder_name}");
                        Console.Clear();
                        newAccount.displayAccountInfo();
                        break;

                    case "2":
                        if (newAccount != null)
                        {
                            Console.WriteLine("Enter Your Acoount Number");
                            long accnumber = long.Parse(Console.ReadLine());

                            if (accnumber == newAccount.account_number)
                            {
                                //Console.WriteLine($"{newAccount.Acc_holder_name} Yor Account Information");
                                newAccount.displayAccountInfo();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("-----Your Account Number Is Invalid-----");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        break;
                    case "3":
                        if (newAccount != null)
                        {
                            Console.WriteLine("Enter Your Acoount Number");
                            long accnumber = long.Parse(Console.ReadLine());

                            if(accnumber == newAccount.account_number)
                            {
                                
                                newAccount.cehckBalance();
                            }
                            else
                            {
                                Console.WriteLine("Inavlid Account Number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        
                        break;

                    case "4":
                        if (newAccount != null)
                        {
                            Console.WriteLine("Enter Your Acoount Number");
                            long accnumber = long.Parse(Console.ReadLine());

                            if (accnumber == newAccount.account_number)
                            {
                                Console.WriteLine("Enter Deposit Amount");
                                decimal depost_amount = Convert.ToDecimal(Console.ReadLine());
                                newAccount.deposit(depost_amount);
                                
                            }
                            else
                            {
                                Console.WriteLine("Inavlid Account Number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        break;
                    case "5":
                        if (newAccount != null)
                        {
                            Console.WriteLine("Enter Your Acoount Number");
                            long accnumber = long.Parse(Console.ReadLine());

                            if (accnumber == newAccount.account_number)
                            {
                                Console.WriteLine("Enter Withdrawal Amount");
                                decimal withrawal_amount = Convert.ToDecimal(Console.ReadLine());
                                newAccount.withdraw(withrawal_amount);

                            }
                            else
                            {
                                Console.WriteLine("Inavlid Account Number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        
                       
                        break;

                    case "6":
                   
                        if (newAccount != null)
                        {
                            newAccount.ChangeAccountNumber();
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        break;


                     case "7":
                        if (newAccount != null)
                        {
                            newAccount.ChangeAccountHolderName();
                        }
                        else
                        {
                            Console.WriteLine("Create Account First");
                        }
                        break;

                    case "8":
                        Console.WriteLine("Rate the given service?");
                        string rating = Console.ReadLine();

                        Console.WriteLine("Thank you for your feedback!");
                        exit = false;
                        break;

                }
                
            }
        }
    }
}
