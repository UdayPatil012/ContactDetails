using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactDetails
{
    internal class UserOperation
    {
        public static void OperationOnUser()
        {
            do
            {
                Console.WriteLine("1.Add User");
                Console.WriteLine("2.View Users");
                Console.WriteLine("3.Update User");
                Console.WriteLine("4.Delete User");
                Console.WriteLine("5.Exit");

                Console.WriteLine("Enter Your Choice");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        UserAdd.AddUser();
                        break;
                    case 2:
                        UserAdd.ViewUser();
                        break;
                    case 3:
                        UserAdd.UpdateUser();
                        break;
                    case 4:
                        UserAdd.DeleteUser();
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
