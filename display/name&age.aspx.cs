using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class name_age : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //btnsubmit.Enabled = false;

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            txtname.Text = "Ashok";
            txtage.Text = "24";

        }

        protected void txtage_TextChanged(object sender, EventArgs e)
        {
            //if (txtage.Text.Length > 0)
            //{
            //    btnsubmit.Enabled = true;
            //}
        }
           
    }
}