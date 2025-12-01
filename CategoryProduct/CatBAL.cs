using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
namespace CategoryProduct
{
    public class CatBAL
    {
        public int Insert(CatSchema objschema)
        {
            try
            {
                CatDAL objDAL = new CatDAL();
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
                CatDAL objDAL = new CatDAL();
                return objDAL.BindGrid();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        public DataTable Getbyid(int cid)
        {
            try
            {
                CatDAL objDAL = new CatDAL();
                return objDAL.Getbyid(cid);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
         public int UpdateData(int cid,CatSchema cschema)
        {
            try
            {
                CatDAL objDAL = new CatDAL();
                return objDAL.UpdateData(cid, cschema);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteData(int cid)

        {
            try
            {
                CatDAL objDAL = new CatDAL();
                return objDAL.DeleteData(cid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}