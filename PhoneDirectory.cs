using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDirectory_Project
{
    internal class PhoneDirectory
    {
        static string s1 = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=PhoneDirectory;Integrated Security=True;";
        static  SqlConnection conn = new SqlConnection(s1);

        static void Main()
        {
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine(" \n Welcome to Phone Directory");
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine(" 1. Insert        2.Update        3.Delete");
            Console.WriteLine(" 4.Show Directory       0.Exit");
            Console.WriteLine("\n Enter Your choice");
            int choice = Convert.ToInt32(Console.ReadLine());

            conn.Open();

            switch (choice)
            {
                case 1:
                    InsertData();
                    break;

                case 2:
                    Updatedata(); break;

                case 3:
                    DeleteData(); break;

                case 4:
                    Showdata(); break;
                case 5:
                    Console.WriteLine("Exiting !!!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }


            conn.Close();
        }


        static void InsertData()
        {
            string nm, ph, em;
            //inserting data in the phoneDirectory
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine(" Add new Phone Directory");
            Console.WriteLine(" Enter Name: ");
            nm = Console.ReadLine();
            Console.WriteLine(" Enter Phone number:");
            ph = Console.ReadLine();
            Console.WriteLine(" Enter Email:");
            em = Console.ReadLine();

            string insert = "insert into Directory(Ph_name,Ph_No,Email)" +
                "values('" + nm + "','" + ph + "','" + em + "')";

            SqlCommand cmd = new SqlCommand(insert, conn);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Data inserted Successfully!!!");
        }


        static void Updatedata()
        {
            string query;
            int count,id,no;


            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine("Update Menu");
            Console.WriteLine("Want to See Directory First   1.Show Directory    2.No");
            no = Convert.ToInt32(Console.ReadLine());
            switch(no)
            {
                case 1: Showdata(); break;

                default :    break;
            }

            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine(" Enter Ph_id you Want to Update: ");
            id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" Select what you want to Update: " +
                "1.Name    2.PhoneNumber  3.Email ");
            count = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" Enter New Details");
            string newvalue = Console.ReadLine();

            if(count == 1 )
            {
                query = "update Directory set Ph_name = '"+newvalue+"' where Ph_id = '"+id+"'";
            }
            else if(count == 2)
             {
                query = "update Directory set Ph_No = '" + newvalue + "' where Ph_id = '" + id + "'";
             }
            else if (count == 3)
            {
                query = "update Directory set Email = '" + newvalue + "' where Ph_id = '" + id + "'";
            }
            else
            {
                Console.WriteLine("Invalid choise");
                return;
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Data Updated successfully!!!");

        }

        static void DeleteData()
        {
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine("Delete Menu");
            Console.WriteLine("Want to See Directory First   1.Show Directory    2.No");
            int no = Convert.ToInt32(Console.ReadLine());
            switch (no)
            {
                case 1: Showdata(); break;

                default: break;
            }
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine(" Enter Ph_id You want to Delete");
            int ph = Convert.ToInt32(Console.ReadLine());
            string query = "delete from Directory where Ph_id = '" +ph+"' ";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Console.WriteLine("\n Data deleted successfully!!!");
        }

        static void Showdata()
        {
            string query;

            query = "select * from Directory";
            SqlCommand cmd  = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            Console.WriteLine("\n----------------------------------------------------");
            Console.WriteLine("Phone Directory");
            while (reader.Read())
            {
                Console.WriteLine(reader[0]+"  " + reader[1]+"  " + reader[2]+"  " + reader[3] );
            }
            reader.Close();
        }
    }
}
