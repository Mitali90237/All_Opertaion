using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace All_Opertaion
{
    public partial class ShowProduct : System.Web.UI.Page
    {
        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string fnm;

        PagedDataSource pg;
        int row, p;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["pid"] = 0;
                fillList();
            }
        }
        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        void fillList()
        {
            getcon();
            da = new SqlDataAdapter("select *from Add_Prod", con);
            ds=new DataSet();
            da.Fill(ds);


            row = ds.Tables[0].Rows.Count;
            pg=new PagedDataSource();

            pg.AllowPaging = true;
            pg.PageSize = 3;
            pg.CurrentPageIndex = Convert.ToInt32(ViewState["pid"]);


            pg.DataSource = ds.Tables [0].DefaultView;

            // enable /disable navigation buttons
            LinkButton2.Enabled = !pg.IsFirstPage;
            LinkButton1.Enabled = !pg.IsLastPage;
            DataList1.DataSource = pg;
            DataList1.DataBind();
            

        }

        protected void DataList1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void LinkButton2_Click(object sender, EventArgs e) // previous
        {
            //p += Convert.ToInt32(ViewState["pid"]) -1;
            //ViewState["pid"] = Convert.ToInt32(p);
            //int temp = row / pg.PageSize;

            //if (p == temp)
            //{
            //    LinkButton1.Enabled = true;

            //}
            //fillList();
            int curentPage = Convert.ToInt32(ViewState["pid"]);
            curentPage--;
            ViewState["pid"] = curentPage;
            fillList();
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if(e.CommandName =="cmd-view")
            {
                int id=Convert.ToInt16(e.CommandArgument);
                Response.Redirect("ViewDetail.aspx?id= +id);");
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e) //next
        {
            //LinkButton1.Enabled=true;  //Previous
            //p += Convert.ToInt32(ViewState["pid"]) + 1;
            //ViewState["pid"] = Convert.ToInt32(p);
            //int temp = row / pg.PageSize;

            //if (p == temp)
            //{
            //    LinkButton1.Enabled = false;

            //}
            //fillList();
            int curentPage = Convert.ToInt32(ViewState["pid"]);
            curentPage++;
            ViewState["pid"]=curentPage;
            fillList();
        }


    }
}