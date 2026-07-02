using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class StudentDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            lblid.Text = "Student ID is:" + txtsid.Text;
            lblname.Text = "Student Name is:" + txtsname.Text;
            lblage.Text = "Student Age is:" + txtage.Text;
            lblcollege.Text = "Student College is:" + txtcollege.Text;
            lblemail.Text = "student E-Mail ID is:" + txtemail.Text;
            lblphonenumber.Text = "Student Mobile NUmber is:" + txtphno.Text;
        }
    }
}