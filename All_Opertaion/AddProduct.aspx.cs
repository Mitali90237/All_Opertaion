//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//namespace all_opertaion
//{



//    public partial class addproduct : System.Web.UI.Page
//    {
//        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
//        SqlConnection con;
//        SqlCommand cmd;
//        SqlDataAdapter da;
//        DataSet ds;
//        String fnm;
//        protected void page_load(object sender, EventArgs e)
//        {
//            {
//                getcon();

//            }
//            void getcon()
//            {
//                con = new SqlConnection(s);

//                con.Open();
//            }
//            void fillcobo()
//            {
//                getcon();
//                da = new SqlDataAdapter("select * from add_comp", con);
//                ds =fill(ds);
//                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
//                {
//                    drpcat.items.add(ds.Tables[0].Rows[i][1].Tostring());
//                }

//                void imgupload()
//                {
//                    if (flimg.Hasfile)
//                    {
//                        fnm = "~/prod_image2/" + flpimg.filename;
//                        flpimg.saveas(Server.MapPath(fnm));
//                    }
//                }
//            }
//        }

//        protected void unnamed1_selectedindexchanged(object sender, eventargs e)
//        {
//            getcon();
//            da = new SqlDataAdapter("select id from add_com where +"name = '"+drpcat.selectedvalue.tostring()+"'",con);

//            ds = new DataSet();
//            da.fill(ds);
//            ViewState["id"] = ds.Tables[0]Rows[0][0].tostring();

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
    public partial class AddProduct : System.Web.UI.Page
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
                FillCobo();
                filllist();
            }
        }

        void GetCon()
        {
            con = new SqlConnection(s);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        void filllist()
        {
            da=new SqlDataAdapter("select * from Add_Prod",con);
            ds=new DataSet();
            da.Fill(ds);
           
        }


        void FillCobo()
        {
            GetCon();
            da = new SqlDataAdapter("SELECT * FROM add_comp", con);
            ds = new DataSet();
            da.Fill(ds);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                drpcat.Items.Add(ds.Tables[0].Rows[i][1].ToString());
            }
        }

        void ImgUpload()
        {
            if (flimg.HasFile)
            {
                fnm = "~/prod_image/" + flimg.FileName;
                flimg.SaveAs(Server.MapPath(fnm));
            }
        }
        void clear()
        {
            txtpronm.Text = string.Empty;
            txtprodcode.Text = string.Empty;
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            GetCon();
            ImgUpload();
            cmd = new SqlCommand("INSERT INTO Add_Prod (Prod_Comp_Id, Prod_Name, Prod_Code, Prod_Image) VALUES ('" + ViewState["Id"] + "','" +txtpronm.Text + "','" + txtprodcode.Text + "','" + fnm + "')", con);
            cmd.ExecuteNonQuery();
            clear();
            Response.Redirect(Request.RawUrl);
        }

        protected void drpcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetCon();
            da = new SqlDataAdapter("select Id from add_Comp where Name='"+drpcat.Text+"' ",con);
            ds = new DataSet();
            da.Fill(ds);
            ViewState["Id"] = ds.Tables[0].Rows[0][0].ToString();
        }
    }
}

