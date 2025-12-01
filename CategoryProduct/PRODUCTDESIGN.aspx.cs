using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CategoryProduct
{
    public partial class PRODUCTDESIGN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            
            if (!IsPostBack)
            {
                BindGrid();
                DataBind();
            }

        }
        public void BindGrid()
        {
            
            

                ProBAL objBAL = new ProBAL();
                GridView1.DataSource = objBAL.DataGrid();
                GridView1.DataBind();
            
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

        }
        public void InsertData()
        {
            ProSchema objschema = new ProSchema();
            int pid = Convert.ToInt32(Session["pid"]);
            objschema.PNAME = txtPNAME.Text;
            objschema.CID = Convert.ToInt32(DropDownList1.SelectedValue);

            ProBAL objBAL = new ProBAL();
            objBAL.Insert(objschema);
        }
        public void UpdateData()
        {
            ProSchema objschema = new ProSchema();
            objschema.PNAME = txtPNAME.Text;
            objschema.CID = Convert.ToInt32(DropDownList1.SelectedValue);
            int pid = Convert.ToInt32(Session["pid"]);
            ProBAL objBAL = new ProBAL();
            objBAL.UpdateData(pid, objschema);
        }
        public void DataBind()
        {
            ProBAL objBAL = new ProBAL();
            DataTable dt = objBAL.DataBind();
            DropDownList1.DataSource = dt;
            DropDownList1.DataTextField = "CNAME";
            DropDownList1.DataValueField = "CID";
            DropDownList1.DataBind();
        }
        public void DataGrid()
        {
            try
            {

                ProBAL objBAL = new ProBAL();
                GridView1.DataSource = objBAL.DataGrid();
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnPSUBMIT_Click(object sender, EventArgs e)
        {
            if (btnPSUBMIT.Text == "SUBMIT")
            {
                InsertData();
            }
            else
            {
                UpdateData();
                btnPSUBMIT.Text = "SUBMIT";
            }
            BindGrid();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            try
            {
                int PID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["PID"] = PID;

                ProBAL objBAL = new ProBAL();
                DataTable dt = new DataTable();
                dt = objBAL.Getbyid(PID);
                if (dt.Rows.Count > 0)
                {
                    txtPNAME.Text = dt.Rows[0][1].ToString();

                }
                btnPSUBMIT.Text = "update";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            try
            {
                int PID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["PID"] = PID;
                ProBAL objBAL = new ProBAL();
                int result = objBAL.DeleteData(PID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            BindGrid();
        }
    }
}