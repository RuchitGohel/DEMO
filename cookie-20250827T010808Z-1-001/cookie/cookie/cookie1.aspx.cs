using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace cookie
{
    public partial class cookie1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            HttpCookie nm = new HttpCookie("nm", name.Text);
            HttpCookie eno = new HttpCookie("eno", num.Text);
            Response.Cookies.Add(nm);
            Response.Cookies.Add(eno);
        }
    }
}