using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace CategoryProduct
{
    public class ProDAL
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CATEGORYPRODUCT_DB;Integrated Security=True;TrustServerCertificate=True");
        SqlCommand cmd;
        DataTable dt;

        public int InsertData(ProSchema pschema)
        {
            try
            {
                using (cmd = new SqlCommand("product_stored", con)) ;
                {
                    cmd = new SqlCommand("product_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cid", pschema.CID);
                    cmd.Parameters.AddWithValue("@pname", pschema.PNAME);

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
            using (cmd = new SqlCommand("product_stored", con))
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
        public DataTable Getbyid(int pid)
        {
            using (cmd = new SqlCommand("product_stored", con))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "GetById");
                    cmd.Parameters.AddWithValue("@PID", pid);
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

        public int UpdateData(int pid, ProSchema objschema)
        {
            try
            {
                using (cmd = new SqlCommand("product_stored", con))
                {
                    cmd = new SqlCommand("product_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@pid", pid);
                    cmd.Parameters.AddWithValue("@pname", objschema.PNAME);
                    cmd.Parameters.AddWithValue("@cid", objschema.CID);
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

        public int DeleteData(int pid)
        {
            try
            {
                using (cmd = new SqlCommand("product_stored", con))
                {
                    cmd = new SqlCommand("product_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@pid", pid);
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
            try { 
            
                using (cmd = new SqlCommand("product_stored", con))
                {
                    cmd = new SqlCommand("product_stored", con);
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
        public DataTable DataGrid()
        {
            try
            {
                using (cmd = new SqlCommand("product_stored",con))
                {
                    cmd = new SqlCommand("product_stored", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Para", "ShowGrid");
                    if (con.State.Equals(ConnectionState.Closed)) con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    da.Fill(dt);
                    con.Close();
                    return dt;
                }
            }
            catch ( Exception ex)
            {
                throw ex;
            }
        }
           
        
    }
}
    
