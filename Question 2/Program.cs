using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;


void atm()
{
    Console.WriteLine("---- SIMPLE ATM SYSTEM ----");
    Console.WriteLine("Please enter your name: ");
    string name = Console.ReadLine();
    Console.WriteLine($"\nWelcome {name}.");
    Console.WriteLine("Enter account balance: ");
    int balance = Int32.Parse(Console.ReadLine());
    Console.WriteLine("Enter an amount to withdraw:");
    int withdraw = Int32.Parse(Console.ReadLine());

   

    double difference = balance - withdraw;
    accountUpdate(difference);

}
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
        Console.WriteLine("Transanction Unsuccessful!");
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
atm();