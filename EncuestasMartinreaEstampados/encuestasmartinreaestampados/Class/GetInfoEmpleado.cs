using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;

namespace EncuestasMartinreaEstampados.Class
{
  public class GetInfoEmpleado
  {
    public static DataSet GetEmpleadoData(string NumeroEmpleado)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEmpleados"].ConnectionString;

      try
      {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NumEmpleado", NumeroEmpleado);

          ds = SqlHelper.ExecuteDataset(conn, "SP_GetEmpleadoData", parameters);
        }
      }
      catch (Exception ex)
      {
        // Loguear el error
        System.Diagnostics.Debug.WriteLine($"Error en GetEmpleadoData: {ex.Message}");
        throw; // Re-lanzar para que el controlador lo capture
      }

      return ds;
    }
  }
}
