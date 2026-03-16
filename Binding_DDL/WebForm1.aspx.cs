using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
namespace Binding_DDL
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        String cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                BindCountryDDL();
            }

        }

        void BindCountryDDL()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from country";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable data = new DataTable(); 
            sda.Fill(data);
            CountryDropDownList.DataSource = data;

            CountryDropDownList.DataTextField = "country_name";
            CountryDropDownList.DataValueField = "country_id";

            CountryDropDownList.DataBind();

            ListItem selectItem = new ListItem("Select Country","Select Country");
            selectItem.Selected = true;
            CountryDropDownList.Items.Insert(0,selectItem);
        }

        void BindCityDDL(int country_id)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from city where c_id =  @country_id";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@country_id", country_id);
            DataTable data = new DataTable();
            sda.Fill(data);
            CityDropDownList.DataSource = data;

            CityDropDownList.DataTextField = "city_name";
            CityDropDownList.DataValueField = "country_id";

            CityDropDownList.DataBind();

            ListItem selectItem = new ListItem("Select City", "Select city");
            selectItem.Selected = true;
            CityDropDownList.Items.Insert(0, selectItem);
        }

        protected void CountryDropDownList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int country_id = Convert.ToInt32(CountryDropDownList.SelectedValue);
            BindCityDDL(country_id);
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }
    }
}