using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace CategoryProduct
{
    public class StockBAL
    {
        public int Insert(StockSchema objschema)
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.InsertData(objschema);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public DataTable BindGrid()
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.BindGrid();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        public DataTable Getbyid(int sid)
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.Getbyid(sid);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateData(int sid, StockSchema sschema)
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.UpdateData(sid, sschema);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteData(int sid)
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.DeleteData(sid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable DataBind()
        {
            try
            {
                StockDAL objDAL = new StockDAL();
                return objDAL.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
