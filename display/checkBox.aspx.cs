using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    /*
     * CheckBox:-
     *          Whenever we have multiple items to select then we will go for CheckBox.
     *     Properities:-
     *          Checked: It is a boolean property.
     * 
     * 
     * 
     */
    public partial class checkBox : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            string result = "";
            int fee = 0;
            

            if (chkc.Checked)
            {
                result += "C ";
                fee += 10000;
            }
            if (chkcpp.Checked)
            {

                result += " CPP";
                fee += 15000;
            }
            if (chkjava.Checked)
            {
                result += " Java";
                fee += 20000;
            }
            if(chkdotnet.Checked)
            {
                result += " Dot-Net ";
                fee += 25000;
            }


            txtresult.Text = "Selected courses:" + result + "and Fee:"+ fee;
            txtresult.ForeColor = System.Drawing.Color.Green;


            //lblcourses.Text = "Your Selected Courses are:" + " " + result+ " and Fee is:"+" "+fee;
            //lblcourses.Text = "Your Selected Courses are:" + " " + result;
        }
    }
}