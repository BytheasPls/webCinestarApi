using System.Data;
using Microsoft.Data.SqlClient;

namespace webCineStarApi.Data
{
    public class clsDB
    {
        SqlConnection cn = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;

        public clsDB(string connectionString)
        {
            cn = new SqlConnection(connectionString);
            cmd = new SqlCommand("", cn);
            da = new SqlDataAdapter(cmd);
        }

        public string[] getRegistro(string SQL)
        {
            try
            {
                cmd.CommandText = SQL;
                DataTable dt = getDataTable();
                if (dt == null || dt.Rows.Count == 0) return null;
                return Array.ConvertAll(dt.Rows[0].ItemArray, x => x.ToString().Trim());
            }
            catch (Exception) { return null; }
        }

        public string[][] getRegistros(string SQL)
        {
            try
            {
                cmd.CommandText = SQL;
                DataTable dt = getDataTable();
                if (dt == null || dt.Rows.Count == 0) return null;

                int i = 0;
                string[][] mRegistros = new string[dt.Rows.Count][];
                foreach (DataRow dr in dt.Rows)
                {
                    mRegistros[i++] = Array.ConvertAll(dr.ItemArray, x => x.ToString().Trim());
                }
                return mRegistros;
            }
            catch (Exception) { return null; }
        }


        public void Sentencia(string SQL)
        {
            try
            {
                cmd.CommandText = SQL;
                cmd.Parameters.Clear();

                if (cn.State == ConnectionState.Closed) cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar sentencia: " + ex.Message);
            }
            finally
            {
                if (cn.State == ConnectionState.Open) cn.Close();
            }

        }

        public DataTable getDataTable()
        {
            DataTable dt = new DataTable();
            try
            {
                da.Fill(dt);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en getDataTable: " + ex.Message);
            }
            return dt;
        }
    }
}
