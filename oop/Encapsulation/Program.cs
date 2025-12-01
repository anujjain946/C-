/*
*Wrapping data + methods into a single unit and controlling access using private, public,
*/

using System;

BankAccount  obj = new BankAccount();

Console.WriteLine("Balance is: " + obj.getBalance());
obj.Deposit(500000);
Console.WriteLine("After Deposit Balance: " + obj.getBalance());




class BankAccount
{
	private double balance = 1000000;

	public void Deposit(double amount)
	{
		balance +=amount;
	}

	public double getBalance(){
		return balance;
	}
}