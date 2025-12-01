using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Xml.Schema;

namespace CategoryProduct
{
    public class CatDAL
    {
        SqlConnection con = new SqlConnection("Data Source=DILNA\\SQLEXPRESS;Initial Catalog=CATEGORYPRODUCT_DB;Integrated Security=True;TrustServerCertificate=True");
        SqlCommand cmd;
        DataTable dt;

        public int InsertData(CatSchema cschema)
        {
            try
            {
                using (cmd = new SqlCommand("category_stored", con)) ;
                {
                    cmd = new SqlCommand("category_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@cid", cschema.CID);
                    cmd.Parameters.AddWithValue("@cname", cschema.CNAME);
                    cmd.Parameters.AddWithValue("@Para", "ADD");
                    if (con.State.Equals(ConnectionState.Closed))
                        con.Open();
                    int result = cmd.ExecuteNonQuery();
                    con.Close();
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
            }
        }



        public DataTable BindGrid()
        {
            using (cmd = new SqlCommand("category_stored", con))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "Get_For_Grid");
                    if (con.State.Equals(ConnectionState.Closed))
                        con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    da.Fill(dt);
                    con.Close();
                    return dt;

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable Getbyid(int cid)
        {
            using (cmd = new SqlCommand("category_stored", con))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "GetById");
                    cmd.Parameters.AddWithValue("@CID", cid);
                    if (con.State.Equals(ConnectionState.Closed)) con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    da.Fill(dt);
                    con.Close();
                    return dt;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public int UpdateData(int cid, CatSchema objschema)
        {
            try
            {
                using (cmd = new SqlCommand("category_stored", con))
                {
                    cmd = new SqlCommand("category_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@cname", objschema.CNAME);
                    cmd.Parameters.AddWithValue("@Para", "UPDATE");

                    if (con.State.Equals(ConnectionState.Closed))
                        con.Open();
                    int result = cmd.ExecuteNonQuery();
                    con.Close();
                    return result;


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
            }
        }

        public int DeleteData(int cid)
        {
            try
            {
                using (cmd = new SqlCommand("category_stored", con))
                {
                    cmd = new SqlCommand("category_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@Para", "DELETE");
                    if (con.State.Equals(ConnectionState.Closed))
                        con.Open();
                    int result = cmd.ExecuteNonQuery();
                    con.Close();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
            }

        }
    }
}