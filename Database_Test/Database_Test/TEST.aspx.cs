using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;

namespace Database_Test
{
    public partial class TEST : System.Web.UI.Page
    {
        int ans = 1;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Btn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\gohel\OneDrive\Documents\CRUD.mdf; Integrated Security = True; Connect Timeout = 30");
            con.Open();

            SqlCommand cmd = new SqlCommand("insert into info (name, city) values (@name, @city)", con);
            cmd.CommandType = CommandType.Text;

            // setting the values
            cmd.Parameters.AddWithValue("name", TextBox1.Text);
            cmd.Parameters.AddWithValue("city", TextBox2.Text);

            int ans = cmd.ExecuteNonQuery();
            if (ans != 0)
            {
                MsgLbl.Text = "Record saved.";
            }
            else
            {
                MsgLbl.Text = "Record was not saved.";
            }
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            MsgLbl.Text = " ";
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            MsgLbl.Text = " ";
        }
    }
}