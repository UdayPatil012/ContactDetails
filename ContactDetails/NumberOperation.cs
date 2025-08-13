using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactDetails
{
    internal class NumberOperation
    {
        public static void OperationOnNumber()
        {
            do
            {
                Console.WriteLine("1.Add Contact");
                Console.WriteLine("2.View Contact");
                Console.WriteLine("3.Update Contact");
                Console.WriteLine("4.Delete Contact");

                Console.WriteLine("Enter A Choice");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        NumberAdd.AddNumber();
                        break;
                    case 2:
                        NumberAdd.ViewNumber();
                        break;
                    case 3:
                        NumberAdd.UpdateNumber();
                        break;
                    case 4:
                        NumberAdd.DeleteContact();
                        break;
                    case 5:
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
