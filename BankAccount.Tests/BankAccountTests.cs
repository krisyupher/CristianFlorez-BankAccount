using System;
using Xunit;
using BankAccount.Core;

namespace BankAccount.Tests;

public class BankAccountTests
{
    [Theory]
    [InlineData(50)]
    [InlineData(100)]
    [InlineData(250.75)]
    public void Deposit_ValidAmount_IncreasesBalance(decimal amount)
    {
        var account = new BankAccount.Core.BankAccount();

        account.Deposit(amount);

        Assert.Equal(amount, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(-100.5)]
    public void Deposit_InvalidAmount_ThrowsException(decimal amount)
    {
        var account = new BankAccount.Core.BankAccount();

        Assert.Throws<ArgumentException>(() => account.Deposit(amount));
    }

    [Fact]
    public void Withdraw_MoreThanBalance_ThrowsException()
    {
        var account = new BankAccount.Core.BankAccount();
        account.Deposit(50);

        Assert.Throws<InvalidOperationException>(() => account.Withdraw(100));
    }

    [Fact]
    public void Balance_StartsAtZero()
    {
        var account = new BankAccount.Core.BankAccount();

        Assert.Equal(0, account.Balance);
    }
}