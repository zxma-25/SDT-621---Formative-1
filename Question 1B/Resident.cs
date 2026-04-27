using System;
using System.Collections.Generic;
using System.Text;

    namespace EmfuleniMunicipality
    {
        
        // Store information about a municipality resident.
        
        public class Resident
        {
            public string Name { get; set; }
            public string Address { get; set; }
            public string AccountNumber { get; set; }
            public double MonthlyUtilityUsage { get; set; }   // in kWh / kilolitres

            public Resident(string name, string address, string accountNumber, double monthlyUtilityUsage)
            {
                Name = name;
                Address = address;
                AccountNumber = accountNumber;
                MonthlyUtilityUsage = monthlyUtilityUsage;
            }

            public override string ToString()
            {
                return $"  Name            : {Name}\n" +
                       $"  Address         : {Address}\n" +
                       $"  Account Number  : {AccountNumber}\n" +
                       $"  Monthly Usage   : {MonthlyUtilityUsage} units";
            }
        }
    }

