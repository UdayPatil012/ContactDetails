using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ContactDetails
{
    internal class Details
    {
        public static void GetDetails()
        {
            do
            {
                Console.WriteLine("1.Operation On User");
                Console.WriteLine("2.Operation On Contact");
                Console.WriteLine("3.Operation On ContactDetails");
                Console.WriteLine("4.Exit");

                Console.WriteLine("Enter Your Choice");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        UserOperation.OperationOnUser();
                        break;
                    case 2:
                        NumberOperation.OperationOnNumber();
                        break;
                    case 3:
                        ContactData.GetData();
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Enter A Valid Choice");
                        break;
                }
            }
            while (true);
        }
    }
}
