using System.Reflection.Metadata;
using Bank_System;

class program
{
    public static void Main()
    {
        Console.Write("---Welcome to the Bank System!---");
        
        while (true)
        {
            Console.WriteLine("\n1_Add Account\n\n0_Exit");

            string act = Console.ReadLine();

            if(act == "0") { return; }
            
            
            Console.WriteLine("Enter your Name:");
                
            string name = Console.ReadLine();
                
            Console.WriteLine("Enter your National Number:");
                
            string nationalNumber = Console.ReadLine();
                
            Console.WriteLine("Enter your City Name:");
                
            string cityName = Console.ReadLine();
                
            Console.WriteLine("Enter the number of the Bank:");
                
            string bank = Console.ReadLine();

            Console.WriteLine("Enter the Balance:");
                
            string balance = Console.ReadLine();
                
            int firstBalance = int.Parse(balance);

            Console.WriteLine("Enter the Type of Account: (enter the number of desired row)");
            Console.WriteLine("1_SAVING ACC\n2_SALARY ACC\n3_NRI");

            string accountType = Console.ReadLine();
                
            Account.Account_Type type;
                
            switch (accountType)
            {
                case "1":
                    type = Account.Account_Type.SAVING_ACC;
                    break;

                case "2":
                    type = Account.Account_Type.SALARY_ACC;
                    break;

                case "3":
                    type = Account.Account_Type.NRI;
                    break;

                default:
                    Console.WriteLine("Invalid input! Defaulting to SAVING_ACC.");
                    type = Account.Account_Type.SAVING_ACC;
                    break;
            }
                
            Account User = new Account(name, nationalNumber, cityName, bank, firstBalance, type);
            
            while (true)
            {
                Console.WriteLine("\n1_Check Balance\n2_Withdraw\n3_Deposit\n4_Profit Calculation\n" +
                                  "5_Loan Request with amount\n6_Loan Request with a loan type\n\n9_Log out\n0_Exit");
                
                string act2 = Console.ReadLine();

                if(act2 == "9") { break; }
                
                switch (act2)
                {
                    case "0": return;

                    case "1": 
                        string outPut = User.CheckAccountBalance();
                    
                        Console.WriteLine(outPut);
                    
                        break;
                
                    case "2":
                        Console.WriteLine("Enter the amount:");

                        string input = Console.ReadLine();
                        double amount = double.Parse(input);
                    
                        outPut = User.Withdraw(amount);
                    
                        Console.WriteLine(outPut);
                        break;
                    
                    case "3":
                        Console.WriteLine("Enter the amount:");

                        input = Console.ReadLine();
                        amount = double.Parse(input);
                    
                        (double newBalance, string message) =  User.Deposit(amount);
                    
                        Console.WriteLine(message);
                        Console.WriteLine("Account Balance: " + newBalance);
                        break;
                    
                    case "4":
                        
                        double profit = User.ProfitCalculation();
                        
                        Console.WriteLine("Your Profit: " + profit);
                        break;
                    
                    case "5":
                        
                        Console.WriteLine("Enter Your name:");
                        string userName = Console.ReadLine();
                        
                        Console.WriteLine("Enter Your National Number:");
                        string userNationalNumber = Console.ReadLine();

                        Console.WriteLine("Enter the amount:");
                        string loanAmountInput = Console.ReadLine();
                        double loanAmount = double.Parse(loanAmountInput);
                        
                        outPut = User.LoanRequest(userName, userNationalNumber, loanAmount);

                        Console.WriteLine(outPut);
                        break;
                    
                    case "6":
                        
                        Console.WriteLine("Enter Your name:");
                        userName = Console.ReadLine();
                        
                        Console.WriteLine("Enter Your National Number:");
                        userNationalNumber = Console.ReadLine();

                        Console.WriteLine("Select the type of Loan:\n1_BUSINESS\n2_STUDENT\n3_MORTGAGE\n4_MARRIAGE");
                        string loanType = Console.ReadLine();

                        Loan userLoan = (Loan)0;
                        
                        switch (loanType)
                        {
                            case "1":
                                userLoan = Loan.BUSINESS;
                                break;
                            case "2": 
                                userLoan = Loan.STUDENT;
                                break;
                            case "3":
                                userLoan = Loan.MORTGAGE;
                                break;
                            case "4":
                                userLoan = Loan.MARRIAGE;
                                break;
                        }
                        
                        outPut = User.LoanRequest(userName, userNationalNumber, userLoan);

                        Console.WriteLine(outPut);
                        break;
                }
            }
        }
        
        
        
        
    }
}