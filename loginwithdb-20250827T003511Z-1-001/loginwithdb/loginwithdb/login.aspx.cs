using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace loginwithdb
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\92300527188\Documents\studentdata.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cmd = new SqlCommand("select name from student where email=@email and password=@password",con);
            cmd.Parameters.AddWithValue("email",tb1.Text);
            cmd.Parameters.AddWithValue("password",tb2.Text);
            string nm = (string) cmd.ExecuteScalar();
            if (nm != null)
            {
                Session["name"] = nm;
                Response.Redirect("home");
            }
            else
            { 
                lbl.Text = "Invalid Credentials!";
            }
        }
    }
}