using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CategoryProduct
{
    public partial class STOCKDESIGN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
            DataBind();
        }

        protected void btnSTK_Click(object sender, EventArgs e)
        {
            if (btnSTK.Text == "SUBMIT")
            {
                InsertData();
            }
            else
            {
                UpdateData();
                btnSTK.Text = "SUBMIT";
            }
            BindGrid();
        }
        public void BindGrid()
        {
            StockBAL objBAL = new StockBAL();
            GridView1.DataSource = objBAL.BindGrid();
            GridView1.DataBind();

        }
        public void InsertData()
        {
            StockSchema objschema = new StockSchema();
            //int sid = Convert.ToInt32(Session["stock"]);
            objschema.STOCK = Convert.ToInt32(txtSTOCK.Text);
            objschema.PID = Convert.ToInt32(DropDownList1.SelectedValue);

            StockBAL objBAL = new StockBAL();
            objBAL.Insert(objschema);
        }
        public void UpdateData()
        {
            StockSchema objschema = new StockSchema();
            int stock = Convert.ToInt32(Session["stock"]);
            objschema.STOCK = Convert.ToInt32(txtSTOCK.Text);
            objschema.PID = Convert.ToInt32(DropDownList1.SelectedValue);

            int sid = Convert.ToInt32(Session["sid"]);
            StockBAL objBAL = new StockBAL();
            objBAL.UpdateData(sid, objschema);
        }
        public void DataBind()
        {
            StockBAL objBAL = new StockBAL();
            DataTable dt = objBAL.DataBind();
            DropDownList1.DataSource = dt;
            DropDownList1.DataTextField = "PNAME";
            DropDownList1.DataValueField = "PID";
            DropDownList1.DataBind();
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {

            try
            {
                int SID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["SID"] = SID;

                StockBAL objBAL = new StockBAL();
                DataTable dt = new DataTable();
                dt = objBAL.Getbyid(SID);
                if (dt.Rows.Count > 0)
                {
                    txtSTOCK.Text = dt.Rows[0][1].ToString();

                }
                btnSTK.Text = "update";
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            try
            {
                int SID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["SID"] = SID;
                StockBAL objBAL = new StockBAL();
                int result = objBAL.DeleteData(SID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            BindGrid();
        }
    }
}