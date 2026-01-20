using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace NewProject_MVC.Models
{
    public class STUDENTDB
    {
        public void ADDSTUDENT(student S)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\ASP.net_Bhoomi_maam\\NewProject_MVC\\App_Data\\Database1.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("INSERT INTO student VALLUES(@sname, @scity");

            cmd.Parameters.AddWithValue("@sname", S.studentname);
            cmd.Parameters.AddWithValue("@scity", S.studentage);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }
        public void UPDATESTUDENT(student S)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\ASP.net_Bhoomi_maam\\NewProject_MVC\\App_Data\\Database1.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("UPDATE student SET studentname=@sname, studentage=@sage WHERE studentid=@sid");
            cmd.Parameters.AddWithValue("@sname", S.studentname);
            cmd.Parameters.AddWithValue("@sage", S.studentage);
            cmd.Parameters.AddWithValue("@sid", S.studentid);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}