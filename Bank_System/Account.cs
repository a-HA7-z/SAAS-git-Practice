namespace Bank_System;

public enum Loan
{
    BUSINESS = 7000,
    STUDENT = 2000,
    MORTGAGE = 5000,
    MARRIAGE = 4000
}

public class Account
{
    private string name;
    
    private string nationalNumber;
    
    private string city;
    
    private string bankNumber;
    
    private double balance;

    public double Balance
    {
        get { return balance; }   //read only property
    }

    private int accountScore;
    
    public int Score => accountScore; //read only property
    
    public enum Account_Type
    {
        SAVING_ACC ,
        SALARY_ACC ,
        NRI 
    }
    
    public Account_Type Type { get; set; }
    
    public Loan loan { get; set; }
    
    public Account(string name, string nationalNumber, string city, string bankNumber, double balance, Account_Type type)
    {
        this.name = name;
        this.nationalNumber = nationalNumber;
        this.city = city;
        this.bankNumber = bankNumber;
        this.balance = balance;
        Type = type;
        accountScore = 0;
    }

    public string CheckAccountBalance()
    {
        double fee;
        
        fee = Type == Account_Type.SAVING_ACC ? 1 : 2;

        if (balance < fee)
        {
            balance = 0;
            return "You are Very Poor";
        }

        accountScore += 10;

        balance -= fee;
        
        string totalBalance = balance.ToString();
        
        return "Your bank account balance : " + totalBalance;
    }

    public string Withdraw(double amount)
    {
        if (amount > 10000)
        {
            return "The Withdrawal Limit is $10000";
        }

        if (balance < amount)
        {
            return "Your Account Balance is NOT Enough";
        }
        
        accountScore += 20;
        
        balance -= amount;
        
        return "Withdrawal Completed Successfully";
    }

    public (double newBalance, string message) Deposit(double amount)
    {
        if (amount > 1000)
        {
            balance -= balance * 0.01; 
            return (balance,"The Deposit Limit is $1000");
        }

        accountScore += 30;
        
        balance += amount;
        
        return (balance,"Deposit was Made Successfully");
    }

    public double ProfitCalculation()
    {
        return Type == Account_Type.SAVING_ACC ? balance * 0.1 : balance * 0.02;   
    }

    public string LoanRequest(string user_Name, string user_NationalCode , double amount)
    {
        if (user_Name != name || user_NationalCode != nationalNumber)
        {
            return "Account Not Found";
        }
        
        if ((Type == Account_Type.SAVING_ACC || Type == Account_Type.SALARY_ACC) && amount > 500)
        {
            return "The Loan Request Limit is $500 (for SAVING and SALARY ACC)";
        }
        
        if (amount/2 > balance)
        {
            return "Your Credit is not Enough for This Loan";
        }

        if (accountScore < 100)
        {
            return "You don't Have Enough Score";
        }
        
        balance += amount;
        
        return "Loan Application Applied Successfully";
    }
    
    public string LoanRequest(string userName, string userNationalCode, Loan loanType)
    {
        if (userName != name || userNationalCode != nationalNumber)
        {
            return "Account Not Found";
        }
        
        balance += (int)loanType;
        
        return "Loan Application Applied Successfully";
    }
}