using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class display : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtdisplay.Text = "Welcome to the ASP.NET";
           // txtname1.Visible = false;
            
           txtname2.Visible = false;
            //btnsubmit.Visible = false;
            btnsubmit.Enabled = false;

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            txtdisplay.Text = "Welcome to ASPX page";
            //txtname1.Text = "Welcome to .CS page";
            txtname2.Visible = true;
            
        }

        protected void txtname1_TextChanged(object sender, EventArgs e)
        {
            if(txtname1.Text.Length>0)
            {
                // btnsubmit.Visible = true;
                btnsubmit.Enabled = true;
            }

        }
    }
}