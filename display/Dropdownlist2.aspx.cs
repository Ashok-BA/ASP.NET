using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    public partial class Dropdownlist2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                ddlcountry.Items.Add(new ListItem("Select Country"));
                ddlcountry.Items.Add(new ListItem("India","01"));
                ddlcountry.Items.Add(new ListItem("Australia", "02"));
                ddlcountry.Items.Add(new ListItem("NewZealand", "03"));
                
            }

        }
        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlstates.Items.Clear();

            if (ddlcountry.SelectedValue == "01")
            {
                ddlstates.Items.Add(new ListItem("Select State"));
                ddlstates.Items.Add(new ListItem("Andhra Pradesh", "1"));
                ddlstates.Items.Add(new ListItem("Telangana", "2"));
                ddlstates.Items.Add(new ListItem("Tamil Naidu", "3"));
                ddlstates.Items.Add(new ListItem("Uttar Pradesh", "4"));
                ddlstates.Items.Add(new ListItem("karnataka", "5"));
            }
            else if (ddlcountry.SelectedValue == "02")
            {
                ddlstates.Items.Add(new ListItem("Select State"));
                ddlstates.Items.Add(new ListItem("victoria", "6"));
                ddlstates.Items.Add(new ListItem("Tasmania", "7"));
                ddlstates.Items.Add(new ListItem("Queensland", "8"));
                ddlstates.Items.Add(new ListItem("Western Australia", "9"));
                ddlstates.Items.Add(new ListItem("South Australia", "10"));
            }
            else if (ddlcountry.SelectedValue == "03")
            {
                ddlstates.Items.Add(new ListItem("Select State"));
                ddlstates.Items.Add(new ListItem("Auckland", "11"));
                ddlstates.Items.Add(new ListItem("Hamilton", "12"));
                ddlstates.Items.Add(new ListItem("Strafford", "13"));
                ddlstates.Items.Add(new ListItem("Hauraki", "14"));
                ddlstates.Items.Add(new ListItem("kaipara", "15"));
            }

        }

        protected void ddlstates_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlcities.Items.Clear();
            //India
            if (ddlstates.SelectedValue == "1")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Vizag", "01"));
                ddlcities.Items.Add(new ListItem("Anakapalli", "02"));
                ddlcities.Items.Add(new ListItem("Vijayawada", "03"));
            }
            else if (ddlstates.SelectedValue == "2")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Hyderabad", "01"));
                ddlcities.Items.Add(new ListItem("Karimnagar", "02"));
                ddlcities.Items.Add(new ListItem("Warangal", "03"));
            }
            else if (ddlstates.SelectedValue == "3")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Coimbatore", "01"));
                ddlcities.Items.Add(new ListItem("Thanjavur", "02"));
                ddlcities.Items.Add(new ListItem("vellore", "03"));
            }
            else if (ddlstates.SelectedValue == "4")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Agra", "01"));
                ddlcities.Items.Add(new ListItem("Aligarh", "02"));
                ddlcities.Items.Add(new ListItem("Amethi", "03"));

            }
            else if (ddlstates.SelectedValue == "5")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Banglore", "01"));
                ddlcities.Items.Add(new ListItem("Kolar", "02"));
                ddlcities.Items.Add(new ListItem("Mysore", "03"));

            }
            //Australia
            if (ddlstates.SelectedValue == "6")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Melbourne", "01"));
                ddlcities.Items.Add(new ListItem("Geelong", "02"));
                ddlcities.Items.Add(new ListItem("Melbourne", "03"));
            }
            else if (ddlstates.SelectedValue == "7")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Hobart", "01"));
                ddlcities.Items.Add(new ListItem("Devonport", "02"));
                ddlcities.Items.Add(new ListItem("Burnie", "03"));
            }
            else if (ddlstates.SelectedValue == "8")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Brisbane", "01"));
                ddlcities.Items.Add(new ListItem("carins", "02"));
                ddlcities.Items.Add(new ListItem("Townsville", "03"));
            }
            else if (ddlstates.SelectedValue == "9")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Perth", "01"));
                ddlcities.Items.Add(new ListItem("Bunbury", "02"));
                ddlcities.Items.Add(new ListItem("Geraldton"));

            }
            else if (ddlstates.SelectedValue == "10")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Adelaide", "01"));
                ddlcities.Items.Add(new ListItem("Bagot well", "02"));
                ddlcities.Items.Add(new ListItem("mitcham", "03"));

            }

            //NewZealand
            if (ddlstates.SelectedValue == "11")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Glenfield", "01"));
                ddlcities.Items.Add(new ListItem("Awaroa", "02"));
                ddlcities.Items.Add(new ListItem("Belmont", "03"));
            }
            else if (ddlstates.SelectedValue == "12")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Anacster", "01"));
                ddlcities.Items.Add(new ListItem("Binbrook", "02"));
                ddlcities.Items.Add(new ListItem("carlisile", "03"));
            }
            else if (ddlstates.SelectedValue == "13")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Dover", "01"));
                ddlcities.Items.Add(new ListItem("Rochester", "02"));
                ddlcities.Items.Add(new ListItem("Somersworth", "03"));
            }
            else if (ddlstates.SelectedValue == "14")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Plains Ward", "01"));
                ddlcities.Items.Add(new ListItem("Paeroa Ward", "02"));
                ddlcities.Items.Add(new ListItem("Waihi Ward", "03"));

            }
            else if (ddlstates.SelectedValue == "15")
            {
                ddlcities.Items.Add(new ListItem("Select City"));
                ddlcities.Items.Add(new ListItem("Dargaville", "01"));
                ddlcities.Items.Add(new ListItem("Ruawai", "02"));
                ddlcities.Items.Add(new ListItem("Maungaturoto", "03"));

            }
        }

        protected void ddlcities_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        
    }
}