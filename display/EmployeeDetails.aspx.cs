using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class EmployeeDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            lblid.Text = "Employee ID:" + txtid.Text;
            lblid.ForeColor = System.Drawing.Color.OrangeRed;
            lblname.Text = "Employee Name:" + txtname.Text;
            lblname.ForeColor = System.Drawing.Color.OrangeRed;
            lblmail.Text = "Employee E-Mail:" + txtemai.Text;
            lblmail.ForeColor = System.Drawing.Color.OrangeRed;
            lblphno.Text = "Employee Mobile Number:" + txtphno.Text;
            lblphno.ForeColor = System.Drawing.Color.OrangeRed;
            lbldepartment.Text = "Employee Department:" + txtdepartment.Text;
            lbldepartment.ForeColor = System.Drawing.Color.OrangeRed;
            lbldesignation.Text = "Employee Designation:" + txtdesignation.Text;
            lbldesignation.ForeColor = System.Drawing.Color.OrangeRed;
            lblsalary.Text = "Employee Salary:" + txtsalary.Text;
            lblsalary.ForeColor = System.Drawing.Color.OrangeRed;
            //if (rbtmale.Checked == true)
            //{
            //    lblradiobutton.Text = "You Selected" + rbtmale.Text;
            //}
            //else if (rbtfemale.Checked == true)
            //{
            //    lblradiobutton.Text = "You Selecred" + rbtfemale.Text;
            //}
        }

        protected void rbtmale_CheckedChanged(object sender, EventArgs e)
        {
            /*
             * Checked Changed Event is the default event for the Radio Buttuon
             * This event will fire (or) invoke when user selects the particular Radio button
             */
            if(rbtmale.Checked == true)
            {
                lblradiobutton.Text = "You Selected" +" "+ rbtmale.Text;
            }

        }

        protected void rbtfemale_CheckedChanged(object sender, EventArgs e)
        {
            if(rbtfemale.Checked == true)
            {
                lblradiobutton.Text = "You Selected" +" "+ rbtfemale.Text;
            }
        }

        protected void rbtindia_CheckedChanged(object sender, EventArgs e)
        {
            if(rbtindia.Checked == true)
            {
                lbleecountry.Text = "You Selected" + " " + rbtindia.Text;
            }
        }

        protected void rbtaustralia_CheckedChanged(object sender, EventArgs e)
        {
            if(rbtaustralia.Checked == true)
            {
                lbleecountry.Text = "You Seleeted" +" " +rbtaustralia.Text;
            }
        }

        protected void rbtnewzealand_CheckedChanged(object sender, EventArgs e)
        {
            if(rbtnewzealand.Checked == true)
            {
                lbleecountry.Text = "You Selected" + " " + rbtnewzealand.Text;
            }
        }
    }
}