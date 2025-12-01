using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
    

namespace CategoryProduct
{
    public class StockDAL
    {
        SqlConnection con = new SqlConnection("Data Source=DILNA\\SQLEXPRESS;Initial Catalog=CATEGORYPRODUCT_DB;Integrated Security=True;TrustServerCertificate=True");
        SqlCommand cmd;
        DataTable dt;

        public int InsertData(StockSchema sschema)
        {
            try
            {
                using (cmd = new SqlCommand("stock_stored", con)) ;
                {
                    cmd = new SqlCommand("stock_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sid", sschema.SID);
                    cmd.Parameters.AddWithValue("@pid", sschema.PID);
                    cmd.Parameters.AddWithValue("@Stock", sschema.STOCK);
                  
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
            using (cmd = new SqlCommand("stock_stored", con))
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
        public DataTable Getbyid(int sid)
        {
            using (cmd = new SqlCommand("stock_stored", con))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "GetById");
                    cmd.Parameters.AddWithValue("@SID", sid);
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

        public int UpdateData(int sid, StockSchema objschema)
        {
            try
            {
                using (cmd = new SqlCommand("stock_stored", con))
                {
                    cmd = new SqlCommand("stock_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sid", sid);
                    cmd.Parameters.AddWithValue("@pid", objschema.PID);
                    cmd.Parameters.AddWithValue("@Stock", objschema.STOCK);
                   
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

        public int DeleteData(int sid)
        {
            try
            {
                using (cmd = new SqlCommand("stock_stored", con))
                {
                    cmd = new SqlCommand("stock_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sid", sid);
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
        public DataTable DataBind()
        {
            try
            {

                using (cmd = new SqlCommand("stock_stored", con))
                {
                    cmd = new SqlCommand("stock_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "DataList");
                    if (con.State.Equals(ConnectionState.Closed)) con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    da.Fill(dt);
                    con.Close();
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}