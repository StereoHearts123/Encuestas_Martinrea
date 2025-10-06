using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EncuestasMartinreaEstampados.Class
{
  public class GetInfoEncuesta
  {
    public static DataSet GetCargaDpto()
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          ds = SqlHelper.ExecuteDataset(conn, "SP_GetDpto");
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetCargaDpto: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetLog(string NumEmp)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NumEmpleado", NumEmp);
          ds = SqlHelper.ExecuteDataset(conn, "[dbo].[GetLog]", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetLog: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetRespuesta()
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          ds = SqlHelper.ExecuteDataset(conn, "GetRespuesta");
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetRespuesta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetPregunta(string Id_dpto)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@Id_Dpto", Id_dpto);
          ds = SqlHelper.ExecuteDataset(conn, "GetPregunta", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPregunta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetPreguntaInfo(string Id_dpto)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@Id_Dpto", Id_dpto);
          ds = SqlHelper.ExecuteDataset(conn, "GetInfoPregunta", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPreguntaInfo: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetReporte(string Id_dpto, string Id_Pregunta)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Id_dpto);
          parameters[1] = new SqlParameter("@Id_Pregunta", Id_Pregunta);
          ds = SqlHelper.ExecuteDataset(conn, "ReporteNew", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetReporte: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetInfoEncuestas(string Id_dpto, string Id_Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Id_dpto);
          parameters[1] = new SqlParameter("@Fecha_Alta", Id_Mes);
          ds = SqlHelper.ExecuteDataset(conn, "SP_SelectEncuesta", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetInfoEncuestas: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetStatus(string Status)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NumEmplado", Status);
          ds = SqlHelper.ExecuteDataset(conn, "SP_GetStatus", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetStatus: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetNombreEncuesta()
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          ds = SqlHelper.ExecuteDataset(conn, "GetNombreEncuesta");
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetNombreEncuesta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet ObtenerPregunta(string id)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@Nombre", id);
          ds = SqlHelper.ExecuteDataset(conn, "GetPreguntaTemp", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en ObtenerPregunta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetAllUsersAdmin(string num_emp)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          // Query simplificado - solo verificar existencia
          string query = "SELECT Num_Emp FROM AdminUsers WHERE Num_Emp = @Num_Emp";

          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@Num_Emp", num_emp);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
              da.Fill(ds);
            }
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetAllUsersAdmin: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetEncuestasTempPendientes(string nombreEncuesta, string mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"SELECT DISTINCT NombreEncuesta, Fecha_Alta 
                           FROM Encuesta_Temp 
                           WHERE Estatus = 'Not Assigned' 
                           ORDER BY Fecha_Alta DESC, NombreEncuesta";

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetEncuestasTempPendientes: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetPreguntasDeEncuestaTemp(string nombreEncuesta, string mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"SELECT Pregunta, NombreEncuesta, Fecha_Alta 
                           FROM Encuesta_Temp 
                           WHERE NombreEncuesta = @NombreEncuesta 
                           AND Fecha_Alta = @Mes
                           AND Estatus = 'Not Assigned'";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@NombreEncuesta", nombreEncuesta);
          parameters[1] = new SqlParameter("@Mes", mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPreguntasDeEncuestaTemp: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetSurveyByDepartment(string departmentId)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          // Usamos el stored procedure GetPreguntaInfo para obtener las preguntas del departamento
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@Id_Dpto", departmentId);
          ds = SqlHelper.ExecuteDataset(conn, "GetInfoPregunta", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetSurveyByDepartment: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetAnswersForQuestion(string questionId, string departmentId)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          // Usamos el stored procedure ReporteNew para obtener las respuestas
          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", departmentId);
          parameters[1] = new SqlParameter("@Id_Pregunta", questionId);
          ds = SqlHelper.ExecuteDataset(conn, "ReporteNew", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetAnswersForQuestion: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    // MÉTODO NUEVO AGREGADO - Borrar todas las preguntas
    public static bool BorrarTodasLasPreguntas()
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          conn.Open();

          // Intentar TRUNCATE TABLE primero (más eficiente)
          string truncateQuery = "TRUNCATE TABLE Preguntas";

          using (SqlCommand command = new SqlCommand(truncateQuery, conn))
          {
            command.ExecuteNonQuery();
          }

          System.Diagnostics.Debug.WriteLine("Todas las preguntas han sido borradas exitosamente usando TRUNCATE TABLE");
          return true;
        }
        catch (SqlException sqlEx)
        {
          // Si TRUNCATE falla por claves foráneas, intentar con DELETE
          if (sqlEx.Message.Contains("FOREIGN KEY"))
          {
            try
            {
              string deleteQuery = "DELETE FROM Preguntas";

              using (SqlCommand command = new SqlCommand(deleteQuery, conn))
              {
                command.ExecuteNonQuery();
              }

              System.Diagnostics.Debug.WriteLine("Todas las preguntas han sido borradas exitosamente usando DELETE");
              return true;
            }
            catch (Exception ex)
            {
              System.Diagnostics.Debug.WriteLine($"Error al borrar preguntas con DELETE: {ex.Message}");
              return false;
            }
          }
          else
          {
            System.Diagnostics.Debug.WriteLine($"Error al borrar preguntas con TRUNCATE: {sqlEx.Message}");
            return false;
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error general al borrar preguntas: {ex.Message}");
          return false;
        }
      }
    }

    // Método para obtener departamentos asignados a una encuesta
    public static DataSet GetDepartamentosAsignados(string nombreEncuesta)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          // Query CORREGIDO - usando la columna "Nombre" en lugar de "NombreEncuesta"
          string query = @"SELECT DISTINCT Id_Dpto 
                           FROM Preguntas 
                           WHERE Nombre = @NombreEncuesta";

          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NombreEncuesta", nombreEncuesta);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetDepartamentosAsignados: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    // Método para desasignar departamentos
    public static bool DesasignarDepartamento(string nombreEncuesta, int idDepartamento)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          // Query CORREGIDO - usando la columna "Nombre"
          string query = @"DELETE FROM Preguntas 
                           WHERE Nombre = @NombreEncuesta 
                           AND Id_Dpto = @IdDepartamento";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@NombreEncuesta", nombreEncuesta);
          parameters[1] = new SqlParameter("@IdDepartamento", idDepartamento);

          SqlHelper.ExecuteNonQuery(conn, CommandType.Text, query, parameters);
          return true;
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en DesasignarDepartamento: {ex.Message}");
          return false;
        }
      }
    }
  }
}

