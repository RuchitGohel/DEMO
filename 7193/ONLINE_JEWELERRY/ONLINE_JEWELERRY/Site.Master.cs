using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ONLINE_JEWELERRY.Models;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UpdateNavigation();
            }
        }

        private void UpdateNavigation()
        {
            if (Session["UserID"] != null)
            {
                // User is logged in
                loginNav.Visible = false;
                registerNav.Visible = false;
                userNav.Visible = true;
                logoutNav.Visible = true;

                // Check if user is admin
                if (Session["IsAdmin"] != null && Convert.ToBoolean(Session["IsAdmin"]))
                {
                    adminNav.Visible = true;
                }
            }
            else
            {
                // User is not logged in
                loginNav.Visible = true;
                registerNav.Visible = true;
                userNav.Visible = false;
                adminNav.Visible = false;
                logoutNav.Visible = false;
            }
        }
    }
}