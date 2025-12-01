using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace CategoryProduct
{
    public class ProBAL
    {
        public int Insert(ProSchema objschema)
        {
            try
            {
                ProDAL objDAL = new ProDAL();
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
                ProDAL objDAL = new ProDAL();
                return objDAL.BindGrid();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        public DataTable Getbyid(int pid)
        {
            try
            {
                ProDAL objDAL = new ProDAL();
                return objDAL.Getbyid(pid);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateData(int pid, ProSchema pschema)
        {
            try
            {
                ProDAL objDAL = new ProDAL();
                return objDAL.UpdateData(pid, pschema);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteData(int pid)

        {
            try
            {
                ProDAL objDAL = new ProDAL();
                return objDAL.DeleteData(pid);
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
                ProDAL objDAL = new ProDAL();
                return objDAL.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable DataGrid()
        {
            try
            {
                ProDAL objDAL = new ProDAL();
                return objDAL.DataGrid();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
    
