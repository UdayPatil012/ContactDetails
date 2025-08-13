using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ContactDetails
{
    internal class NumberAdd
    {
        public static void AddNumber()
        {

            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter The ContactId");
            int contactId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Name");
            string name = Console.ReadLine();

            Console.WriteLine("Enter MobNumber");
            int mobile = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter User Id");
            int id = int.Parse(Console.ReadLine());

            string insertdata = "Insert into Contacts Values (@ContactId,@ContactName,@MobNum,@Id)";
            SqlCommand command = new SqlCommand(insertdata, connect);
            SqlParameter idparam = new SqlParameter("@id", id);
            SqlParameter ctparam = new SqlParameter("@ContactId", contactId);
            SqlParameter namepara = new SqlParameter("@Contactname", name);
            SqlParameter mobilepara = new SqlParameter("@MobNum", mobile);
            command.Parameters.Add(idparam);
            command.Parameters.Add(ctparam);
            command.Parameters.Add(namepara);
            command.Parameters.Add(mobilepara);
            command.ExecuteNonQuery();

            Console.WriteLine("Data Added Successfully");

        }

        public static void ViewNumber()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            string data = "Select * from Contacts";
            SqlCommand fetchdata= new SqlCommand(data, connect);
            
            SqlDataReader read= fetchdata.ExecuteReader();

            while (read.Read())
            {
                Console.WriteLine($"Contact Id: {read.GetInt32(0)}, Contact Name: {read.GetString(1)}, Contact Number: {read.GetInt32(2)}, ID: {read.GetInt32(3)}");
            }
        }
        public static void UpdateNumber()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter Contact Id");
            int id= int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Mobile Number");
            int number= int.Parse(Console.ReadLine());

            string changenumber = "Update  Contacts set MobNum=@MobNum where ContactId=@ContactId";
            SqlCommand updatedata = new SqlCommand(changenumber, connect);
            SqlParameter idparam = new SqlParameter("@ContactId", id);
            SqlParameter numberparam= new SqlParameter("@MobNum", number);
            updatedata.Parameters.Add(idparam);
            updatedata.Parameters.Add(numberparam);

            updatedata.ExecuteNonQuery();
            Console.WriteLine("The Data Has Been Updated");
        }

        public static void DeleteContact()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter Contact Id");
            int id = int.Parse(Console.ReadLine());

            string delete = "Delete from Contacts Where ContactId=@ContactId";
            SqlCommand deletedata= new SqlCommand (delete, connect);
            SqlParameter idparam= new SqlParameter("@ContactId",id);
            deletedata.Parameters.Add(idparam);
            deletedata.ExecuteNonQuery();

            Console.WriteLine("The Data Has Been Deleted");

        }
    }
}
