//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace All_Opertaion
//{
//    public partial class AddCompany : System.Web.UI.Page
//    {
//        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
//        SqlConnection con;
//        SqlCommand cmd;
//        SqlDataAdapter da;
//        DataSet ds;
//        string fnm;
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            {
//                GetCon();
//            }

//            void GetCon()
//            {
//                con = new SqlConnection(s);
//                con.Open();
//            }
//        }

//        protected void Button1_Click(object sender, EventArgs e)
//        {

//        }
//    }
//}

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace All_Opertaion
{
    public partial class AddCompany : System.Web.UI.Page
    {
        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con;
        SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {
            GetCon();
        }

        void GetCon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TextBox1.Text.Trim()))
            {
                GetCon();
                string query = "INSERT INTO add_Comp (Name) VALUES ('" + TextBox1.Text.Trim() + "')";
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                // Optional: Clear the textbox after saving
                TextBox1.Text = "";
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Company added successfully');", true);
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a company name');", true);
            }
        }
    }
}
