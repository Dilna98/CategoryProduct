using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Schema;

namespace CategoryProduct
{
    public partial class CATEGORYDESIGN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }

        }
        public void BindGrid()
        {
            try
            {

                CatBAL objBAL = new CatBAL();
                GridView1.DataSource = objBAL.BindGrid();
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertData()
        {
            CatSchema objschema = new CatSchema();
            int cid = Convert.ToInt32(Session["cid"]);
            objschema.CNAME = txtCNAME.Text;
            CatBAL objBAL = new CatBAL();
            objBAL.Insert(objschema);
        }
        public void UpdateData()
        {
            CatSchema objschema = new CatSchema();
            objschema.CNAME = txtCNAME.Text;
            int cid = Convert.ToInt32(Session["cid"]);
            CatBAL objBAL = new CatBAL();
            objBAL.UpdateData(cid, objschema);
        }
        protected void btnSUBMIT_Click(object sender, EventArgs e)
        {
            if (btnSUBMIT.Text == "SUBMIT")
            {
                InsertData();
            }
            else
            {
                UpdateData();
                btnSUBMIT.Text = "SUBMIT";
            }
            BindGrid();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            try
            {
                int CID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["CID"] = CID;

                CatBAL objBAL = new CatBAL();
                DataTable dt = new DataTable();
                dt = objBAL.Getbyid(CID);
                if (dt.Rows.Count > 0)
                {
                    txtCNAME.Text = dt.Rows[0][1].ToString();

                }
                btnSUBMIT.Text = "update";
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
                int CID = Convert.ToInt32((sender as LinkButton).CommandArgument);
                Session["CID"] = CID;
                CatBAL objBAL = new CatBAL();
                int result = objBAL.DeleteData(CID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            BindGrid();
        }






        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}