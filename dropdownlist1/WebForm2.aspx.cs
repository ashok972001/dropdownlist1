using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace dropdownlist1
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlcountry.Items.Add("---select country---");
                ddlcountry.Items.Add("USA");
                ddlcountry.Items.Add("INDIA");
                ddlcountry.Items.Add("UK");
            }
        }

        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlstate.Items.Clear();
            if(ddlcountry.SelectedValue == "USA")
            {
                ddlstate.Items.Add("---select state---");
                ddlstate.Items.Add("calforina");
                ddlstate.Items.Add("new york");
                ddlstate.Items.Add("texas");
            }
            else if(ddlcountry.SelectedValue == "INDIA")
            {
                ddlstate.Items.Add("---select state---");
                ddlstate.Items.Add("Andhra Pradesh");
                ddlstate.Items.Add("Telangana");
                ddlstate.Items.Add("tamil naidu");
            }
            else if( ddlcountry.SelectedValue == "UK")
            {
                ddlstate.Items.Add("---select state---");
                ddlstate.Items.Add("scotland");
                ddlstate.Items.Add("wales");
                ddlstate.Items.Add("ireland");
            }
        }

        protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        protected void ddlcity_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlcity.Items.Clear();
            if (ddlstate.SelectedValue == "calforina")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("los angeles");
                ddlcity.Items.Add("san diego");
                ddlcity.Items.Add("san jose");
            }
            else if (ddlstate.SelectedValue == "new york")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("ALBANY");
                ddlcity.Items.Add("GREECE");
                ddlcity.Items.Add("islip");
            }
            else if (ddlstate.SelectedValue == "texas")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("houston");
                ddlcity.Items.Add("dallas");
                ddlcity.Items.Add("austin");
            }
            else if (ddlstate.SelectedValue == "Andhra pradesh")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("vizag");
                ddlcity.Items.Add("ankapalle");
                ddlcity.Items.Add("guntur");
            }
            else if (ddlstate.SelectedValue == "telangana")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("hyd");
                ddlcity.Items.Add("karimnagar");
                ddlcity.Items.Add("mahubnagar");
            }
            else if (ddlstate.SelectedValue == "tamil naidu")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("chennai");
                ddlcity.Items.Add("madurai");
                ddlcity.Items.Add("triuppur");
            }
            else if (ddlstate.SelectedValue == "scotland")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("edinburgh");
                ddlcity.Items.Add("glasgow");
                ddlcity.Items.Add("angus");
            }
            else if (ddlstate.SelectedValue == "wales")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("swansea");
                ddlcity.Items.Add("cardiff");
                ddlcity.Items.Add("newport");
            }
            else if (ddlstate.SelectedValue == "ireland")
            {
                ddlcity.Items.Add("---selected city---");
                ddlcity.Items.Add("dublin");
                ddlcity.Items.Add("cork");
                ddlcity.Items.Add("galway");
            }
        }

       
    }
}