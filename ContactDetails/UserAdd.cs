using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactDetails
{
    internal class UserAdd
    {
        
        public static void AddUser()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Connection Eastablished");

            Console.WriteLine("Enter The  Id");
            int id=int.Parse(Console.ReadLine());

            Console.WriteLine("Enter User Name");
            string name= Console.ReadLine();

            Console.WriteLine("Is Admin ");
            int admin= int.Parse(Console.ReadLine());

            Console.WriteLine("Is Admin Active");
            int active= int.Parse(Console.ReadLine());

            string insertuser = "Insert Into Users Values (@Id,@Name,@IsAdmin,@IsActive)";
            SqlCommand command = new SqlCommand(insertuser, connect);
            SqlParameter idparam = new SqlParameter("@Id", id);
            SqlParameter nameparam = new SqlParameter("@Name", name);
            SqlParameter adminparam = new SqlParameter("@IsAdmin", admin);
            SqlParameter activeparam = new SqlParameter("@IsActive", active);
            command.Parameters.Add(idparam);
            command.Parameters.Add(nameparam);
            command.Parameters.Add(adminparam);
            command.Parameters.Add(activeparam);

            command.ExecuteNonQuery();
            Console.WriteLine("The Data Has Been Added");
        }

        public static void ViewUser()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();
            Console.WriteLine("Connection Eastablished");

            string viewuser = "Select * from Users";
            SqlCommand view= new SqlCommand(viewuser, connect);

            view.ExecuteNonQuery();
            SqlDataReader read= view .ExecuteReader();  

            while(read.Read())
            {
                Console.WriteLine($"Id: {read.GetInt32(0)}, Name: {read.GetString(1)}, IsAdmin: {read.GetInt32(2)}, IsActive: {read.GetInt32(3)}");
            }
        }

        public static void UpdateUser()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();
            Console.WriteLine("Connection Eastablished");

            Console.WriteLine("Enter Id");
            int id= int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Name");
            string name= Console.ReadLine();

            string update = "Update  Users set Name=@Name where Id=@Id";
            SqlCommand updatedata= new SqlCommand (update, connect);
            SqlParameter idparam= new SqlParameter("@Id", id);
            SqlParameter nameparam= new SqlParameter ("@name", name);
            updatedata.Parameters.Add(idparam);
            updatedata.Parameters.Add(nameparam);

            updatedata.ExecuteNonQuery ();
            Console.WriteLine("The data has been updated");
        }

        public static void DeleteUser()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();
            Console.WriteLine("Connection Eastablished");

            Console.WriteLine("Enter Id");
            int id= int.Parse(Console.ReadLine());

            string deleteuser = "Delete from Users Where Id=@Id";
            SqlCommand delete= new SqlCommand(deleteuser, connect);
            SqlParameter idparam = new SqlParameter("@Id",id);
            delete.Parameters.Add(idparam); 

            delete.ExecuteNonQuery ();
            Console.WriteLine("The User Has Been Deleted.");
        }
    }
}
