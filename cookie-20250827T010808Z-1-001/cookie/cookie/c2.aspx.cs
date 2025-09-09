using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace cookie
{
    public partial class c2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            HttpCookie nm = Request.Cookies.Get("nm");
            HttpCookie eno = Request.Cookies.Get("eno");
            lblnm.Text = nm.Value;
            lbleno.Text = eno.Value;
        }
    }
}