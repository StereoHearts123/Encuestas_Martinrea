using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EncuestasMartinreaEstampados.Class
{
  public class GetInfoPassword
  {
    public static DataSet GetCargaPsw(string Psw)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionUser"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@CB_CODIGO", Psw);
          ds = SqlHelper.ExecuteDataset(conn, "SP_GetPassword", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetCargaPsw: {ex.Message}");
          throw;
        }
      }
      return ds;
    }
  }
}
