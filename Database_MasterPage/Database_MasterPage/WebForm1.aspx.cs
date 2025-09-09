using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Database_MasterPage
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\gohel\OneDrive\Documents\Info.mdf; Integrated Security = True; Connect Timeout = 30");
            con.Open();

            SqlCommand cmd = new SqlCommand("insert into Stud_info (name, city) values (@name, @city)", con);
            cmd.CommandType = CommandType.Text;

            //setting the values
            cmd.Parameters.AddWithValue("name", Txtnm.Text);
            cmd.Parameters.AddWithValue("city", TxtCity.Text);

            int ans = cmd.ExecuteNonQuery();

            if (ans != 0)
            {
                MsgLbl.Text = "Record saved!";
            }
            else {
                MsgLbl.Text = "Record NOT saved!!";
            }

        }

        protected void Txtnm_TextChanged(object sender, EventArgs e)
        {
            MsgLbl.Text = "";
        }

        protected void TxtCity_TextChanged(object sender, EventArgs e)
        {
            MsgLbl.Text = "";
        }
    }
}