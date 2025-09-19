


using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace All_Opertaion
{
    public partial class Loginaspx : System.Web.UI.Page
    {
        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string fnm;
        int i;

        protected void Page_Load(object sender, EventArgs e)
        {
            GetCon();
        }

        // Keep your original method inside Page_Load removed
        void GetCon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (txtnum.Text != null && txtpwd.Text != null)
            {
                GetCon();

                // Fixed SQL command string
                cmd = new SqlCommand("SELECT COUNT(*) FROM emp_tbl WHERE Email='" + txtnum.Text.Trim() + "' AND Password='" + txtpwd.Text.Trim() + "'", con);

                i = Convert.ToInt32(cmd.ExecuteScalar());

                if (i > 0)
                {
                    Session["admin"] = txtnum.Text.Trim();
                    Response.Redirect("AddCompany.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Invalid User')</script>");
                }

                con.Close();
            }
            else
            {
                Response.Write("<script>alert('Please enter Username and Password')</script>");
            }
        }
    }
}
