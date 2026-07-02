using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace display
{
    /*
     * DropDown List:-
     *                  Dropdown list is a control which is used to display the list of items in th form of dropdown.
     *                  It is used to select the single item from the list of items.
     *                  It is also called as combo box.
     *                  It is used to save the space on the web page.
     *                  It is used to display the list of items in the from of dropdown.
     *                  It is used to select the single item from the list of items.
     *                  Default Event of dropdown list is selected index changed event.
     *                  It is fired when user selects the item from the dropdown list.
     *      AutoPostback:-
     *                  Autopostback property of dropdown list is used to post the page to the server when user selects the item from the dropdown
     *                  list.
     *                  Autoppostback property is set to true to post the page to the server when user selects the item from the dropdwn list.
     *                  
     *     Text:-
     *           Text property of dropdown list is used to get the selected item text from the dropdown list.
     *           
     *     value:-
     *            value property of dropdown list is used to get the seleceted item from the dropdown list.
     * 
     *
     * 
     */
    public partial class DropDownList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           

           
        }

        protected void ddlstates_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblselectedstate.Text = "your Selected State is" + ddlstates.Text;
           
        }
    }
}