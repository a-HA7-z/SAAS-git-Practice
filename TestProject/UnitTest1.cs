namespace TestProject;
using Xunit;
using Bank_System;

public class AccountTests
{
    private Account savingAccount = new("default1","1234","here" ,"1",1000,Account.Account_Type.SAVING_ACC);
    private Account salaryAccount = new("default2","1234", "here" ,"1",1000,Account.Account_Type.SALARY_ACC);
    private Account nriAccount = new("default3","1234", "here" ,"1",1,Account.Account_Type.NRI);

    [Fact]
    public void CheckBalance_notEnoughBalanceCheck()
    {
        //Arrange
        
        //input (nriAccount balance) = 1
        string expected = "You are Very Poor";
        
        //Act
        string actual = nriAccount.CheckAccountBalance();
        
        //Assert
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void CheckBalance_ShouldReturnBalanceMinusFee()
    {
        //Arrange
        
        //input (salaryAccount balance) = 1000
        string expected = "Your bank account balance : 998";

        int expectedScore = 10;
        
        //Act
        string actual = salaryAccount.CheckAccountBalance();
        
        //Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expectedScore, salaryAccount.Score);
    }

    [Fact]
    public void WithdrawTest_MaxLimitError()
    {
        double input = 10001;
        
        string expected = "The Withdrawal Limit is $10000";
        
        string actual = savingAccount.Withdraw(input);
        
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void WithdrawTest_notEnoughBalance()
    {
        double input = 1001;
        
        string expected = "Your Account Balance is NOT Enough";
        
        string actual = savingAccount.Withdraw(input);
        
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void WithdrawTest_Success()
    {
        //Assert
        double input = 500;
        
        string expected = "Withdrawal Completed Successfully";
        
        double expectedBalance = 500;

        int expectedScore = 20;
        
        //Act
        string actual = savingAccount.Withdraw(input);
        
        //Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expectedBalance, savingAccount.Balance);
        Assert.Equal(expectedScore, savingAccount.Score);
    }

    [Fact]
    public void DepositTest_MaxLimitError()
    {
        //Arrange
        double input = 1001;
        
        string expectedMessage = "The Deposit Limit is $1000";

        double expectedBalance = 990;
        
        //Act
        (double actualBalance, string actualMessage) = savingAccount.Deposit(input);
        
        //Assert
        Assert.Equal(expectedBalance, actualBalance);
        Assert.Equal(expectedMessage, actualMessage);
    }

    [Fact]
    public void DepositTest_Success()
    {
        double input = 500;
        
        string expectedMessage = "Deposit was Made Successfully";
        double expectedBalance = 1500;
        int expectedScore = 30;
        
        (double actualBalance, string actualMessage) = savingAccount.Deposit(input);
        
        Assert.Equal(expectedBalance, actualBalance);
        Assert.Equal(expectedMessage, actualMessage);
        Assert.Equal(expectedScore,savingAccount.Score);
    }
    
    [Fact]
    public void ProfitCalculation_SAVING_ACC()
    {
        double expected = 100;
        
        double actual = savingAccount.ProfitCalculation();
        
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void ProfitCalculation_SALARY_and_NRI_ACC()
    {
        double expected = 20;
        
        double actual = salaryAccount.ProfitCalculation();
        
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void LoanRequest_AccountNotFound()
    {
        string nameInput = "name";
        
        string nationalNumberInput = "Number";
        
        double amountInput = 500;
        
        string expected = "Account Not Found";
        
        string Actual = savingAccount.LoanRequest(nameInput, nationalNumberInput, amountInput);
        
        Assert.Equal(expected, Actual);
    }
    
    [Fact]
    public void LoanRequest_MaxLimitError()
    {
        string nameInput = "default1";
        
        string nationalNumberInput = "1234";
        
        double amountInput = 501;
        
        string expected = "The Loan Request Limit is $500 (for SAVING and SALARY ACC)";
        
        string Actual = savingAccount.LoanRequest(nameInput, nationalNumberInput, amountInput);
        
        Assert.Equal(expected, Actual);
    }
    
    [Fact]
    public void LoanRequest_NotEnoughCreditError()
    {
        string nameInput = "default3";
        
        string nationalNumberInput = "1234";
        
        double amountInput = 4;
        
        string expected = "Your Credit is not Enough for This Loan";
        
        string Actual = nriAccount.LoanRequest(nameInput, nationalNumberInput, amountInput);
        
        Assert.Equal(expected, Actual);
    }
    
    [Fact]
    public void LoanRequest_NotEnoughScoreError()
    {
        string nameInput = "default1";
        
        string nationalNumberInput = "1234";
        
        double amountInput = 100;
        
        string expected = "You don't Have Enough Score";
        
        string Actual = savingAccount.LoanRequest(nameInput, nationalNumberInput, amountInput);
        
        Assert.Equal(expected, Actual);
    }
    
    [Fact]
    public void LoanRequest2_AccountNotFound()
    {
        string nameInput = "name";
        
        string nationalNumberInput = "Number";
        
        Loan type = Loan.BUSINESS;
        
        string expected = "Account Not Found";
        
        string Actual = savingAccount.LoanRequest(nameInput, nationalNumberInput, type);
        
        Assert.Equal(expected, Actual);
    }
    
    [Fact]
    public void LoanRequest2_Success()
    {
        //Arrange
        string nameInput = "default1";
        
        string nationalNumberInput = "1234";
        
        Loan type = Loan.BUSINESS; //value = 7000
        
        string expectedMessage = "Loan Application Applied Successfully";
        
        int expectedBalance = 8000;
        
        string Actual = savingAccount.LoanRequest(nameInput, nationalNumberInput, type);
        
        Assert.Equal(expectedMessage, Actual);
        Assert.Equal(expectedBalance,savingAccount.Balance);
    }
}