using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactDetails
{
    internal class ContactData
    {
        public static void GetData()
        {
            do
            {
                Console.WriteLine("1.Add Contact Details");
                Console.WriteLine("2.View Contact Details");
                Console.WriteLine("3.Update Contact Details");
                Console.WriteLine("4.Delete Contact Details");
                Console.WriteLine("5.Exit");

                Console.WriteLine("Enter Your Choice");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ContactDetails.DetailContact();
                        break;
                    case 2:
                        ContactDetails.ViewDetails();
                        break;
                    case 3:
                        ContactDetails.UpdateDetails();
                        break;
                    case 4:
                        ContactDetails.DeleteDetails();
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
