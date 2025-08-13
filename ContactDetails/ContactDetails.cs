using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactDetails
{
    internal class ContactDetails
    {
        public static void DetailContact()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter Id");
            int id= int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Type");
            string type = Console.ReadLine();

            Console.WriteLine("Enter Number");
            int num= int.Parse(Console.ReadLine());

            string details = "Insert Into ContactDetails values (@ContactId,@Type,@MobNum)";
            SqlCommand detailsdata = new SqlCommand(details, connect);
            SqlParameter idparam = new SqlParameter("@ContactId", id);
            SqlParameter typeparam= new SqlParameter("@Type", type);
            SqlParameter numparam = new SqlParameter("@MobNum", num);
            detailsdata.Parameters.Add(idparam);
            detailsdata.Parameters.Add (typeparam);
            detailsdata.Parameters.Add(numparam);

            detailsdata.ExecuteNonQuery();
            Console.WriteLine("The Data Has Been Added");
                 
        }
        public static void ViewDetails()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            string data = "Select * from ContactDetails";
            SqlCommand fetchdata = new SqlCommand(data, connect);

            SqlDataReader read = fetchdata.ExecuteReader();

            while (read.Read())
            {
                Console.WriteLine($"Contact Id: {read.GetInt32(0)}, Contact Name: {read.GetString(1)}, Contact Number: {read.GetInt32(2)}");
            }
        }
        public static void UpdateDetails()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter Contact Id");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Mobile Number");
            int number = int.Parse(Console.ReadLine());

            string changenumber = "Update  ContactDetails set MobNum=@MobNum where ContactId=@ContactId";
            SqlCommand updatedata = new SqlCommand(changenumber, connect);
            SqlParameter idparam = new SqlParameter("@ContactId", id);
            SqlParameter numberparam = new SqlParameter("@MobNum", number);
            updatedata.Parameters.Add(idparam);
            updatedata.Parameters.Add(numberparam);

            updatedata.ExecuteNonQuery();
            Console.WriteLine("The Data Has Been Updated");
        }

        public static void DeleteDetails()
        {
            SqlConnection sql = null;
            string connectionstring = "Data Source=(localdb)\\ProjectModels;Initial Catalog=ContactUser;Connect Timeout=30;";
            SqlConnection connect = new SqlConnection(connectionstring);
            connect.Open();

            Console.WriteLine("Enter Contact Id");
            int id = int.Parse(Console.ReadLine());

            string delete = "Delete from ContactDetails Where ContactId=@ContactId";
            SqlCommand deletedata = new SqlCommand(delete, connect);
            SqlParameter idparam = new SqlParameter("@ContactId", id);
            deletedata.Parameters.Add(idparam);
            deletedata.ExecuteNonQuery();

            Console.WriteLine("The Data Has Been Deleted");
        }
    }
}
