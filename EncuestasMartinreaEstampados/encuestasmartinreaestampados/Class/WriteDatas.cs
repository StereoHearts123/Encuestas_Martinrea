using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EncuestasMartinreaEstampados.Models;

namespace EncuestasMartinreaEstampados.Class
{
  public class WriteDatas
  {
    public static String InsertStatus(String NumEmpleado, int Status, String Encuesta, string Mes, int dpto)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[5];
        parameter[0] = new SqlParameter("@NumEmplado", NumEmpleado);
        parameter[1] = new SqlParameter("@Status", Status);
        parameter[2] = new SqlParameter("@Mes", Mes);
        parameter[3] = new SqlParameter("@Encuesta", Encuesta);
        parameter[4] = new SqlParameter("@Id_Dpto", dpto);

        ds = SqlHelper.ExecuteScalar(conn, "SP_InsertStatus", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertStatus: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    public static String InsertDatas(String NombreEncuesta, String Pregunta, String Fecha)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[3];
        parameter[0] = new SqlParameter("@NombreEncuesta", NombreEncuesta);
        parameter[1] = new SqlParameter("@Pregunta", Pregunta);
        parameter[2] = new SqlParameter("@Fecha", Fecha);

        ds = SqlHelper.ExecuteScalar(conn, "SP_InsertEncuesta", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertDatas: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    public static String Update(String _Idencuesta, String _Dpto, String _Name, String _Date, String _Pregunta)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[5];
        parameter[0] = new SqlParameter("@Id_Encuesta", _Idencuesta);
        parameter[1] = new SqlParameter("@Pregunta", _Pregunta);
        parameter[2] = new SqlParameter("@Nombre", _Name);
        parameter[3] = new SqlParameter("@Fecha_Alta", _Date);
        parameter[4] = new SqlParameter("@Id_Dpto", _Dpto);
        ds = SqlHelper.ExecuteScalar(conn, "SP_Update", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en Update: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    public static String InsertValores(String _IdPregunta, String _IDdpto)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[2];
        parameter[0] = new SqlParameter("@Id_Pregunta", _IdPregunta);
        parameter[1] = new SqlParameter("@Id_Dpto", _IDdpto);
        ds = SqlHelper.ExecuteScalar(conn, "SP_SetValores", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertValores: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    public static String InsertarResultado(String IdResultado, String Dpto)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[2];
        parameter[0] = new SqlParameter("@Valor", IdResultado);
        parameter[1] = new SqlParameter("@Dpto", Dpto);
        ds = SqlHelper.ExecuteScalar(conn, "SP_ValorResultado", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertarResultado: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    public static String Eliminar(String id)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@Id_Dpto", id);
        ds = SqlHelper.ExecuteScalar(conn, "SP_Eliminar", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en Eliminar: {ex.Message}");
      }
      conn.Close();
      return ds;
    }

    // ============================================================
    // MÉTODO CORREGIDO PARA REGISTRAR PREGUNTAS POR DEPARTAMENTO
    // ============================================================
    public static string MetodoAutoRegistroPreguntas(String Nombre, String Fecha, string ID)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      string ds = "0";

      try
      {
        // Obtener preguntas de Encuesta_Temp
        DataSet getpreguntas = GetInfoEncuesta.ObtenerPreguntasDeEncuestaTemp(Nombre, Fecha);

        if (getpreguntas == null || getpreguntas.Tables.Count == 0 || getpreguntas.Tables[0].Rows.Count == 0)
        {
          System.Diagnostics.Debug.WriteLine($"No hay preguntas para la encuesta: {Nombre}");
          conn.Close();
          return "0";
        }

        int registrosInsertados = 0;
        int registrosExistentes = 0;

        foreach (DataRow dr in getpreguntas.Tables[0].Rows)
        {
          string pregunta = dr[0].ToString();

          // Verificar si ya existe esta pregunta para este departamento
          string checkQuery = @"SELECT COUNT(1) FROM Preguntas 
                                         WHERE Pregunta = @Pregunta 
                                         AND Nombre = @Nombre 
                                         AND Id_Dpto = @Id_Dpto 
                                         AND UPPER(Fecha_Alta) = UPPER(@Fecha)";

          SqlParameter[] checkParams = new SqlParameter[4];
          checkParams[0] = new SqlParameter("@Pregunta", pregunta);
          checkParams[1] = new SqlParameter("@Nombre", Nombre);
          checkParams[2] = new SqlParameter("@Id_Dpto", Convert.ToInt32(ID));
          checkParams[3] = new SqlParameter("@Fecha", Fecha);

          int existe = Convert.ToInt32(SqlHelper.ExecuteScalar(conn, CommandType.Text, checkQuery, checkParams));

          if (existe == 0)
          {
            // Insertar usando consulta directa
            string insertQuery = @"INSERT INTO Preguntas (Pregunta, Nombre, Fecha_Alta, Id_Dpto) 
                                               VALUES (@Pregunta, @Nombre, @Fecha, @Id_Dpto)";

            SqlParameter[] insertParams = new SqlParameter[4];
            insertParams[0] = new SqlParameter("@Pregunta", pregunta);
            insertParams[1] = new SqlParameter("@Nombre", Nombre);
            insertParams[2] = new SqlParameter("@Fecha", Fecha);
            insertParams[3] = new SqlParameter("@Id_Dpto", Convert.ToInt32(ID));

            int resultado = SqlHelper.ExecuteNonQuery(conn, CommandType.Text, insertQuery, insertParams);
            registrosInsertados += resultado;
          }
          else
          {
            registrosExistentes++;
          }
        }

        conn.Close();
        ds = (registrosInsertados > 0 || registrosExistentes > 0) ? "1" : "0";

        System.Diagnostics.Debug.WriteLine($"Registros insertados para departamento {ID}: {registrosInsertados}. Ya existentes: {registrosExistentes}");
        return ds;
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en MetodoAutoRegistroPreguntas: {ex.Message}");
        conn.Close();
        return "0";
      }
    }

    // ============================================================
    // MÉTODO PRINCIPAL PARA ASIGNAR ENCUESTAS A DEPARTAMENTOS
    // ============================================================
    public static String InsertQuestionsFinal(
        String NombreEncuesta,
        String Fecha,
        String ModulosCalidadIngenieria,
        String ModulosProduccion,
        String ModulosSCO,
        String ModulosMantenimiento,
        String ModulosGerencia,
        String IndustrialCalidad,
        String IndustrialIngenieria,
        String IndustrialMantenimiento,
        String IndustrialToolRoom,
        String IndustrialSCO,
        String IndustrialProduccion,
        String IndustrialGerencia,
        String IndustrialRH,
        String GeneralFinanzas,
        String GeneralGerencia,
        String GeneralRH,
        String GeneralSistemas)
    {
      try
      {
        List<string> departamentos = new List<string>();

        // MÓDULOS (IDs 1-5)
        if (ModulosCalidadIngenieria == "1") departamentos.Add("1");
        if (ModulosProduccion == "1") departamentos.Add("2");
        if (ModulosSCO == "1") departamentos.Add("3");
        if (ModulosMantenimiento == "1") departamentos.Add("4");
        if (ModulosGerencia == "1") departamentos.Add("5");

        // INDUSTRIAL (IDs 6-13)
        if (IndustrialCalidad == "1") departamentos.Add("6");
        if (IndustrialIngenieria == "1") departamentos.Add("7");
        if (IndustrialMantenimiento == "1") departamentos.Add("8");
        if (IndustrialToolRoom == "1") departamentos.Add("9");
        if (IndustrialSCO == "1") departamentos.Add("10");
        if (IndustrialProduccion == "1") departamentos.Add("11");
        if (IndustrialGerencia == "1") departamentos.Add("12");
        if (IndustrialRH == "1") departamentos.Add("13");

        // GENERALES (IDs 14-17)
        if (GeneralFinanzas == "1") departamentos.Add("14");
        if (GeneralGerencia == "1") departamentos.Add("15");
        if (GeneralRH == "1") departamentos.Add("16");
        if (GeneralSistemas == "1") departamentos.Add("17");

        if (departamentos.Count == 0)
        {
          System.Diagnostics.Debug.WriteLine("No hay departamentos seleccionados");
          return "0";
        }

        int totalExitosos = 0;

        foreach (string idDpto in departamentos)
        {
          string resultado = MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, idDpto);
          if (resultado == "1")
          {
            totalExitosos++;
          }
        }

        return totalExitosos > 0 ? "1" : "0";
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertQuestionsFinal: {ex.Message}");
        return "0";
      }
    }

    public static string AsignarEncuestaConPermisos(string nombreEncuesta, string mes, IEnumerable<string> departamentosIds, string numeroEmpleadoAdmin)
    {
      try
      {
        string ids = string.Join(",", departamentosIds.Where(id => !string.IsNullOrWhiteSpace(id)));

        if (string.IsNullOrWhiteSpace(nombreEncuesta) || string.IsNullOrWhiteSpace(mes) || string.IsNullOrWhiteSpace(ids))
        {
          return "0";
        }

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString))
        {
          SqlParameter[] parameters = new SqlParameter[4];
          parameters[0] = new SqlParameter("@NombreEncuesta", nombreEncuesta);
          parameters[1] = new SqlParameter("@Mes", mes);
          parameters[2] = new SqlParameter("@DepartamentosIds", ids);
          parameters[3] = new SqlParameter("@NumeroEmpleadoAdmin", string.IsNullOrWhiteSpace(numeroEmpleadoAdmin) ? DBNull.Value : (object)numeroEmpleadoAdmin);

          object result = SqlHelper.ExecuteScalar(conn, "SP_AsignarEncuestaConPermisos", parameters);
          return result == null ? "1" : result.ToString();
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en AsignarEncuestaConPermisos: {ex.Message}");
        return "0";
      }
    }

    public static string AsignarEncuestaDirecta(string nombreEncuesta, string mes, IEnumerable<string> departamentosIds)
    {
      try
      {
        int totalExitosos = 0;

        foreach (string idDpto in departamentosIds.Where(id => !string.IsNullOrWhiteSpace(id)))
        {
          string resultado = MetodoAutoRegistroPreguntas(nombreEncuesta, mes, idDpto);
          if (resultado == "1")
          {
            totalExitosos++;
          }
        }

        return totalExitosos > 0 ? "1" : "0";
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en AsignarEncuestaDirecta: {ex.Message}");
        return "0";
      }
    }

    // ============================================================
    // MÉTODO PARA OBTENER DEPARTAMENTOS ASIGNADOS
    // ============================================================
    public static List<int> ObtenerDepartamentosAsignados(string nombreEncuesta, string mes)
    {
      List<int> departamentos = new List<int>();

      try
      {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);

        string query = @"SELECT DISTINCT Id_Dpto 
                                FROM Preguntas 
                                WHERE Nombre = @Nombre 
                                AND UPPER(Fecha_Alta) = UPPER(@Mes)";

        SqlParameter[] parameters = new SqlParameter[2];
        parameters[0] = new SqlParameter("@Nombre", nombreEncuesta);
        parameters[1] = new SqlParameter("@Mes", mes);

        DataSet ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, query, parameters);

        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
          foreach (DataRow row in ds.Tables[0].Rows)
          {
            departamentos.Add(Convert.ToInt32(row["Id_Dpto"]));
          }
        }

        conn.Close();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en ObtenerDepartamentosAsignados: {ex.Message}");
      }

      return departamentos;
    }

    // ============================================================
    // MÉTODO DUPLICADO PARA COMPATIBILIDAD
    // ============================================================
    public static String InsertDatas2(String _Dpto, String _Name, String _Date, String _Pregunta)
    {
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        SqlParameter[] parameter = new SqlParameter[4];
        parameter[0] = new SqlParameter("@Pregunta", _Pregunta);
        parameter[1] = new SqlParameter("@Nombre", _Name);
        parameter[2] = new SqlParameter("@Fecha", _Date);
        parameter[3] = new SqlParameter("@Id_Dpto", _Dpto);
        ds = SqlHelper.ExecuteScalar(conn, "SP_SetEncuesta", parameter).ToString();
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertDatas2: {ex.Message}");
      }
      conn.Close();
      return ds;
    }
  }
}
