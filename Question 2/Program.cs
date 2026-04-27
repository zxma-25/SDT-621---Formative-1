using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

// This code implements a simple ATM system that allows users to withdraw money from their account and updates the account balance accordingly. It also displays the transaction status and time.
void atm()
{
    Console.WriteLine("---- SIMPLE ATM SYSTEM ----");
    Console.WriteLine("Please enter your name: ");
    string name = Console.ReadLine();
    Console.WriteLine($"\nWelcome {name}.");
    Console.WriteLine("Enter account balance: ");
    double balance = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Enter an amount to withdraw:");
    double withdraw = Convert.ToDouble(Console.ReadLine());

   

    double difference = balance - withdraw;
    accountUpdate(difference);

}
// This method updates the account balance and displays the transaction status and time.
void accountUpdate(double dif) { 
    DateTime now = DateTime.Now;
    var time = now.ToString("hh:mm:ss tt");
    var date = now.ToString("D");

    if (dif >= 0)
    {
        Console.WriteLine("\n------------------------\nTransanction Successful!");
        Console.WriteLine($"Updated Account Balance: {dif}");
        Console.WriteLine($"Transaction Time: {date} {time}");
    }
    else
    {
        Console.WriteLine("Transanction Unsuccessful! Insufficient funds.");
        Console.WriteLine("Enter a number to select an option:\n1.Restart System\n2.Quit System");
        int option = Int32.Parse(Console.ReadLine());
        if (option == 1)
        {
            atm();
        }
        else if (option == 2)
        { }
    }
}
// Start the ATM system.
atm();