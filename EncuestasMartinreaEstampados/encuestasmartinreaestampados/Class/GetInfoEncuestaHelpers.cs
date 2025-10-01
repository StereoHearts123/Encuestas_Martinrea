using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EncuestasMartinreaEstampados.Class
{
  internal static class GetInfoEncuestaHelpers
  {
    public static DataSet GetPreguntaPorDepartamento(string idEncuesta, string idDepartamento)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      try
      {
        SqlParameter[] parameters = new SqlParameter[2];
        parameters[0] = new SqlParameter("@Id_Encuesta", idEncuesta);
        parameters[1] = new SqlParameter("@Id_Opto", idDepartamento);

        return SqlHelper.ExecuteDataset(conn, "SP_GetPreguntaPorDepartamento", parameters);
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en GetPreguntaPorDepartamento: {ex.Message}");
        return null;
      }
    }
  }
}