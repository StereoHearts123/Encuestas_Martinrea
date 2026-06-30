using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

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

    public static DataSet GetPregunta(string Id_dpto, string Mes = null)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"SELECT Id_Encuesta, Pregunta, Nombre, Fecha_Alta, Id_Dpto
                           FROM Preguntas
                           WHERE Id_Dpto = @Id_Dpto
                           AND (@Mes IS NULL OR UPPER(Fecha_Alta) = UPPER(@Mes))
                           ORDER BY Id_Encuesta";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@Mes", string.IsNullOrWhiteSpace(Mes) ? DBNull.Value : (object)Mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPregunta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetReporte(string Id_dpto, string Id_Pregunta, string Mes = null)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          using (SqlCommand cmd = new SqlCommand("ReporteNew", conn))
          {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_Dpto", Convert.ToInt32(Id_dpto));
            cmd.Parameters.AddWithValue("@Id_Pregunta", Convert.ToInt32(Id_Pregunta));

            if (string.IsNullOrEmpty(Mes))
            {
              cmd.Parameters.AddWithValue("@Mes", DBNull.Value);
            }
            else
            {
              cmd.Parameters.AddWithValue("@Mes", Mes);
            }

            conn.Open();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
              da.Fill(ds);
            }
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetReporte: {ex.Message}");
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
          string query = @"SELECT TOP 1 Nombre, Fecha_Alta
                           FROM Preguntas
                           WHERE Id_Dpto = @Id_Dpto
                           ORDER BY Id_Encuesta DESC";

          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPreguntaInfo: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static bool TienePreguntasAsignadas(string nombreEncuesta, string mes, IEnumerable<string> departamentosIds)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string ids = string.Join(",", departamentosIds.Where(id => !string.IsNullOrWhiteSpace(id)));
          if (string.IsNullOrWhiteSpace(ids))
          {
            return false;
          }

          string query = @"SELECT COUNT(1)
                           FROM Preguntas
                           WHERE Nombre = @Nombre
                           AND UPPER(Fecha_Alta) = UPPER(@Mes)
                           AND Id_Dpto IN (SELECT TRY_CONVERT(int, value) FROM STRING_SPLIT(@Ids, ','))";

          SqlParameter[] parameters = new SqlParameter[3];
          parameters[0] = new SqlParameter("@Nombre", nombreEncuesta);
          parameters[1] = new SqlParameter("@Mes", mes);
          parameters[2] = new SqlParameter("@Ids", ids);

          int count = Convert.ToInt32(SqlHelper.ExecuteScalar(conn, CommandType.Text, query, parameters));
          return count > 0;
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en TienePreguntasAsignadas: {ex.Message}");
          return false;
        }
      }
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

    public static bool BorrarTodasLasPreguntas()
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          conn.Open();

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

    public static DataSet GetDepartamentosAsignados(string nombreEncuesta)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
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

    public static bool DesasignarDepartamento(string nombreEncuesta, int idDepartamento)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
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

    // ============================================================
    // OBTENER ENCUESTAS DISPONIBLES POR DEPARTAMENTO Y MES
    // ============================================================
    public static DataSet GetEncuestasDisponibles(string Id_dpto, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                        SELECT DISTINCT 
                            L.Encuesta AS NombreEncuesta,
                            COUNT(DISTINCT L.NumEmpleado) AS TotalEmpleados
                        FROM Log_Status L
                        WHERE L.Id_Dpto = @Id_Dpto
                          AND UPPER(L.Mes) = UPPER(@Mes)
                        GROUP BY L.Encuesta
                        ORDER BY L.Encuesta";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@Mes", Mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetEncuestasDisponibles: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetEncuestasAsignadas(string Id_dpto, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                        SELECT
                            P.Nombre AS NombreEncuesta,
                            COUNT(DISTINCT P.Id_Encuesta) AS TotalPreguntas,
                            COUNT(DISTINCT U.NumEmpleado) AS TotalEmpleados
                        FROM Preguntas P
                        LEFT JOIN Usuarios U ON U.Id_Dpto = P.Id_Dpto
                        WHERE P.Id_Dpto = @Id_Dpto
                          AND UPPER(P.Fecha_Alta) = UPPER(@Mes)
                        GROUP BY P.Nombre
                        ORDER BY P.Nombre";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@Mes", Mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetEncuestasAsignadas: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetProgresoEncuesta(string Id_dpto, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@Mes", Mes);

          ds = SqlHelper.ExecuteDataset(conn, "SP_GetProgresoEncuesta", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetProgresoEncuesta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetProgresoPorDepartamento(string NombreEncuesta, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@NombreEncuesta", NombreEncuesta);
          parameters[1] = new SqlParameter("@Mes", Mes);

          ds = SqlHelper.ExecuteDataset(conn, "SP_GetProgresoPorDepartamento", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetProgresoPorDepartamento: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public static DataSet GetPorcentajeContestacion(string Id_dpto, string NombreEncuesta, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                        SELECT
                          D.Departamento,
                          @NombreEncuesta AS Encuesta,
                          @Mes AS Mes,
                          COUNT(DISTINCT U.NumEmpleado) AS TotalEmpleados,
                          COUNT(DISTINCT CASE WHEN L.Status = 1 THEN L.NumEmpleado END) AS TotalContestadas,
                          COUNT(DISTINCT U.NumEmpleado) - COUNT(DISTINCT CASE WHEN L.Status = 1 THEN L.NumEmpleado END) AS TotalPendientes,
                          CAST(
                            CASE
                              WHEN COUNT(DISTINCT U.NumEmpleado) = 0 THEN 0
                              ELSE (COUNT(DISTINCT CASE WHEN L.Status = 1 THEN L.NumEmpleado END) * 100.0 / COUNT(DISTINCT U.NumEmpleado))
                            END AS decimal(10,2)
                          ) AS PorcentajeContestacion
                        FROM Departamento D
                        LEFT JOIN Usuarios U ON U.Id_Dpto = D.Id_Dpto
                        LEFT JOIN Log_Status L ON L.Id_Dpto = D.Id_Dpto
                          AND L.NumEmpleado = U.NumEmpleado
                          AND UPPER(L.Encuesta) = UPPER(@NombreEncuesta)
                          AND UPPER(L.Mes) = UPPER(@Mes)
                        WHERE D.Id_Dpto = @Id_Dpto
                        GROUP BY D.Departamento";

          SqlParameter[] parameters = new SqlParameter[3];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@NombreEncuesta", NombreEncuesta);
          parameters[2] = new SqlParameter("@Mes", Mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPorcentajeContestacion: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    // ============================================================
    // OBTENER PREGUNTAS POR DEPARTAMENTO, MES Y ENCUESTA
    // ============================================================
    public static DataSet GetPreguntasPorEncuesta(string Id_dpto, string Mes, string NombreEncuesta)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                        SELECT DISTINCT 
                            P.Id_Encuesta,
                            P.Pregunta
                        FROM Preguntas P
                        WHERE P.Id_Dpto = @Id_Dpto
                          AND UPPER(P.Fecha_Alta) = UPPER(@Mes)
                          AND UPPER(P.Nombre) = UPPER(@NombreEncuesta)
                        ORDER BY P.Id_Encuesta";

          SqlParameter[] parameters = new SqlParameter[3];
          parameters[0] = new SqlParameter("@Id_Dpto", Convert.ToInt32(Id_dpto));
          parameters[1] = new SqlParameter("@Mes", Mes);
          parameters[2] = new SqlParameter("@NombreEncuesta", NombreEncuesta);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetPreguntasPorEncuesta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    // ============================================================
    // OBTENER REPORTE POR DEPARTAMENTO, MES Y ENCUESTA
    // ============================================================
    public static DataSet GetReportePorEncuesta(string Id_dpto, string Mes, string NombreEncuesta)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          using (SqlCommand cmd = new SqlCommand("ReporteNew", conn))
          {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_Dpto", Convert.ToInt32(Id_dpto));
            cmd.Parameters.AddWithValue("@NombreEncuesta", NombreEncuesta);
            cmd.Parameters.AddWithValue("@Mes", Mes);

            conn.Open();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
              da.Fill(ds);
            }
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetReportePorEncuesta: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    // ============================================================
    // OBTENER REPORTE COMPLETO POR DEPARTAMENTO, ENCUESTA Y MES
    // ============================================================
    public static DataSet GetReporteCompleto(string Id_dpto, string NombreEncuesta, string Mes)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          using (SqlCommand cmd = new SqlCommand("ReporteNew", conn))
          {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_Dpto", Convert.ToInt32(Id_dpto));
            cmd.Parameters.AddWithValue("@NombreEncuesta", NombreEncuesta);
            cmd.Parameters.AddWithValue("@Mes", Mes ?? (object)DBNull.Value);

            conn.Open();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
              da.Fill(ds);
            }
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetReporteCompleto: {ex.Message}");
          throw;
        }
      }
      return ds;
    }


    // ============================================================
    // OBTENER PREGUNTAS DE ENCUESTA_TEMP (PARA ASIGNACIÓN)
    // ============================================================
    public static DataSet ObtenerPreguntasDeEncuestaTemp(string nombre, string mes = null)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"SELECT Pregunta 
                            FROM Encuesta_Temp 
                            WHERE NombreEncuesta = @Nombre
                            AND (@Mes IS NULL OR UPPER(Fecha_Alta) = UPPER(@Mes))
                            ORDER BY Id_Encuesta";

          SqlParameter[] parameters = new SqlParameter[2];
          parameters[0] = new SqlParameter("@Nombre", nombre);
          parameters[1] = new SqlParameter("@Mes", string.IsNullOrWhiteSpace(mes) ? DBNull.Value : (object)mes);

          ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);

          // --- AGREGAR ESTO PARA DEBUG ---
          System.Diagnostics.Debug.WriteLine($"Consulta ejecutada: {query}");
          System.Diagnostics.Debug.WriteLine($"Nombre buscado: {nombre}");
          System.Diagnostics.Debug.WriteLine($"Mes buscado: {mes}");
          if (ds != null && ds.Tables.Count > 0)
          {
            System.Diagnostics.Debug.WriteLine($"Filas encontradas: {ds.Tables[0].Rows.Count}");
          }
          // --- FIN DEBUG ---
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en ObtenerPreguntasDeEncuestaTemp: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

  }
}
