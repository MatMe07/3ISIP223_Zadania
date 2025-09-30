using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace _3ISIP223_Zadania
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bufsize = 1000;
            Stream stream = Console.OpenStandardInput(bufsize);
            TextReader inReader = (stream == Stream.Null) ?
                        StreamReader.Null :
                        TextReader.Synchronized(
                            new StreamReader(stream, Console.InputEncoding, false, bufsize, true));
            Console.SetIn(inReader);
            string d = Console.ReadLine();
        }


        class BankAccount
        {
            private static int NextId = 0;
            public int Id { get; set; }
            public string Name { get; set; }
            public double Balance { get; private set; }
            public double LimitDebitOperation { get; private set; }
            public bool IsDebit { get; private set; }

            public BankAccount(string name,  double balance, double limt)
            {
                Id = NextId++;
                Name = name;
                Balance = balance;
                LimitDebitOperation = limt;
                IsDebit = true;
            }

            public bool TopUpBalance(double value)
            {
                if (!IsDebit) return false;
                if (value > 0) { Balance += value; return true; }
                return false;
            }

            public bool TopDownBalance(double value) {
                if (!IsDebit) return false;
                if (value < 0 || value > LimitDebitOperation || value > Balance) { return false; }
                Balance -= value;
                return true;
            }

            public bool ChangeLimit(double limit)
            {
                if (!IsDebit) return false;
                if (limit > 0 ) return false;
                LimitDebitOperation = limit; 
                return true;
            }

            public bool ChangeName(string newName)
            {
                if (!IsDebit) return false;
                if (newName.Length == 0) return false;
                Name = newName;
                return true;    
            }

            public void Info()
            {
                Console.WriteLine($"номер: {Id} | владелец: {Name} | баланс: {Balance} |  лимит: {LimitDebitOperation} |  статус: {IsDebit}");
            }

            



        }
            
    }
}
