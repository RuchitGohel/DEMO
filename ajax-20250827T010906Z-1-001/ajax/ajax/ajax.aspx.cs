using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ajax
{
    public partial class ajax : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\92300527188\Documents\studentdata.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into student (email,password,name) values (@email,@password,@name)",con);
            con.Open();
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("email", txt1.Text);
            cmd.Parameters.AddWithValue("password", txt2.Text);
            cmd.Parameters.AddWithValue("name", txt3.Text);
            cmd.ExecuteNonQuery();
            lbl.Text = "Record Saved!";
        }
    }
}