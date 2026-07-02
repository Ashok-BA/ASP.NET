using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class Dropdownlist3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddldate.Items.Add(new ListItem("Select Date", ""));

                for (int date = 1; date <= 31; date++)
                {
                    ddldate.Items.Add(new ListItem(date.ToString(), date.ToString()));
                }

                //ddlmonth.Visible = false;
                //ddlyear.Visible = false;
            }
        }

        protected void ddldate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddldate.SelectedIndex > 0)
            {
               // ddlmonth.Visible = true;

                ddlmonth.Items.Clear();

                ddlmonth.Items.Add(new ListItem("Select Month", ""));

                string[] months =
                {
                    "January","February","March","April","May","June",
                    "July","August","September","October","November","December"
                };

                for (int month = 0; month < months.Length; month++)
                {
                    ddlmonth.Items.Add(new ListItem(months[month], (month + 1).ToString()));
                }
            }
        }
        

        protected void ddlmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlmonth.SelectedIndex > 0)
            {
                //ddlyear.Visible = true;

                ddlyear.Items.Clear();

                ddlyear.Items.Add(new ListItem("Select Year", ""));

                for (int year = 1990; year <= DateTime.Now.Year; year++)
                {
                    ddlyear.Items.Add(new ListItem(year.ToString(), year.ToString()));
                }
            }
        }

        protected void ddlyear_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }
    }
}