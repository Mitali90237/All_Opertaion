
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace All_Opertaion
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string fnm;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillgrid();
            }
        }

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        void fillgrid()
        {
            getcon();
            da = new SqlDataAdapter("SELECT * FROM emp_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
            con.Close();
        }

        void imgupload()
        {
            if (flpimg.HasFile)
            {
                fnm = "~/Images/" + flpimg.FileName;
                flpimg.SaveAs(Server.MapPath(fnm));
            }
        }

        void clear()
        {
            txtnm.Text = "";
            txteml.Text = "";
            txtpwd.Text = "";
            rdbgen.ClearSelection();
            drpct.SelectedIndex = 0;
        }

        void Select(int id)
        {
            getcon();
            da = new SqlDataAdapter("SELECT * FROM emp_tbl WHERE Id=" + id, con);
            ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                txtnm.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                rdbgen.SelectedValue = ds.Tables[0].Rows[0]["Gender"].ToString();
                txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtpwd.Text = ds.Tables[0].Rows[0]["Password"].ToString();
                drpct.SelectedValue = ds.Tables[0].Rows[0]["City"].ToString();
                fnm = ds.Tables[0].Rows[0]["Image"].ToString();
            }
            con.Close();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            getcon();
            imgupload();

            if (Button1.Text == "Save")
            {
                cmd = new SqlCommand("INSERT INTO emp_tbl (Name, Gender, Email, Password, City, Image) VALUES ('" + txtnm.Text + "','" + rdbgen.SelectedItem.Text + "','" + txteml.Text + "','" + txtpwd.Text + "','" + drpct.SelectedValue + "','" + fnm + "')", con);
                cmd.ExecuteNonQuery();
            }
            else if (Button1.Text == "Update")
            {
                cmd = new SqlCommand("UPDATE emp_tbl SET Name='" + txtnm.Text + "', Gender='" + rdbgen.SelectedItem.Text + "', Email='" + txteml.Text + "', Password='" + txtpwd.Text + "', City='" + drpct.SelectedValue + "', Image='" + fnm + "' WHERE Id=" + ViewState["Id"], con);
                cmd.ExecuteNonQuery();
                Button1.Text = "Save";
            }

            con.Close();
            fillgrid();
            clear();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            ViewState["Id"] = id;

            if (e.CommandName == "cmd_edt")
            {
                Button1.Text = "Update";
                Select(id);
            }
            else if (e.CommandName == "cmd_del")
            {
                getcon();
                cmd = new SqlCommand("DELETE FROM emp_tbl WHERE Id=" + id, con);
                cmd.ExecuteNonQuery();
                con.Close();
                fillgrid();
            }
        }
    }
}



