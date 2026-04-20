using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Windows;
using EncuestasMartinreaEstampados.Models;
using System.Web.Services.Description;
using System.Windows.Forms;

namespace EncuestasMartinreaEstampados.Class
{


  public class WriteDatas
  {


    public static String InsertStatus(String NumEmpleado, int Status, String Encuesta, string Mes, int dpto)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[5];
        parameter[0] = new SqlParameter("@NumEmplado", NumEmpleado);
        parameter[1] = new SqlParameter("@Status", Status);
        parameter[2] = new SqlParameter("@Mes", Mes);
        parameter[3] = new SqlParameter("@Encuesta", Encuesta);
        parameter[4] = new SqlParameter("@Id_Dpto", dpto);


        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteScalar(conn, "SP_InsertStatus", parameter).ToString();
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static String InsertDatas(String NombreEncuesta, String Pregunta, String Fecha)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[3];
        parameter[0] = new SqlParameter("@NombreEncuesta", NombreEncuesta);
        parameter[1] = new SqlParameter("@Pregunta", Pregunta);
        parameter[2] = new SqlParameter("@Fecha", Fecha);

        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteScalar(conn, "SP_InsertEncuesta", parameter).ToString();
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static String Update(String _Idencuesta, String _Dpto, String _Name, String _Date, String _Pregunta)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[5];
        parameter[0] = new SqlParameter("@Id_Encuesta", _Idencuesta);
        parameter[1] = new SqlParameter("@Pregunta", _Pregunta);
        parameter[2] = new SqlParameter("@Nombre", _Name);
        parameter[3] = new SqlParameter("@Fecha_Alta", _Date);
        parameter[4] = new SqlParameter("@Id_Dpto", _Dpto);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteScalar(conn, "SP_Update", parameter).ToString();
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static String InsertValores(String _IdPregunta, String _IDdpto)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {


        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@Id_Pregunta", _IdPregunta);

        parameter[1] = new SqlParameter("@Id_Dpto", _IDdpto);
        ds = SqlHelper.ExecuteScalar(conn, "SP_SetValores", parameter).ToString();


      }
      catch (ExecutionEngineException ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static String InsertarResultado(String IdResultado, String Dpto)///D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {


        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@Valor", IdResultado);
        parameter[1] = new SqlParameter("@Dpto", Dpto);



        ds = SqlHelper.ExecuteScalar(conn, "SP_ValorResultado", parameter).ToString();


      }
      catch (ExecutionEngineException ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static String Eliminar(String id)///D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {


        SqlParameter[] parameter = new SqlParameter[1];

        parameter[0] = new SqlParameter("@Id_Dpto", id);




        ds = SqlHelper.ExecuteScalar(conn, "SP_Eliminar", parameter).ToString();


      }
      catch (ExecutionEngineException ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static string MetodoAutoRegistroPreguntas(String Nombre, String Fecha, string ID)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      string[] ArregloPreguntas;
      String ds = "";
      try
      {
        
        int e = 0;
        DataSet getpreguntas = GetInfoEncuesta.ObtenerPregunta(Nombre);
        int cantidadpreguntas = getpreguntas.Tables[0].Rows.Count;
        ArregloPreguntas = new string[cantidadpreguntas];
        

        foreach (DataRow dr in getpreguntas.Tables[0].Rows)
        {
          ArregloPreguntas[e] = dr[0].ToString();
          SqlParameter[] parameter = new SqlParameter[4];
          parameter[0] = new SqlParameter("@Pregunta", ArregloPreguntas[e]);
          parameter[1] = new SqlParameter("@Nombre", Nombre);
          parameter[2] = new SqlParameter("@Fecha", Fecha);
          parameter[3] = new SqlParameter("@Id_Dpto", ID);


          ds = SqlHelper.ExecuteNonQuery(conn, "SP_SetEncuesta", parameter).ToString();
          e++;
          
      
        }

     
        conn.Close();




      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }

      
      return ds;
    }
    ////////////////////////////////////////////
    // ============ MÉTODO INSERTQUESTIONSACTUALIZADO CON TODOS LOS DEPARTAMENTOS NUEVOS ============
    public static String InsertQuestionsFinal(
    String NombreEncuesta,
    String Fecha,
    // Módulos (IDs 1-5)
    String ModulosCalidadIngenieria,
    String ModulosProduccion,
    String ModulosSCO,
    String ModulosMantenimiento,
    String ModulosGerencia,
    // Industrial (IDs 6-13)
    String IndustrialCalidad,
    String IndustrialIngenieria,
    String IndustrialMantenimiento,
    String IndustrialToolRoom,
    String IndustrialSCO,
    String IndustrialProduccion,
    String IndustrialGerencia,
    String IndustrialRH,
    // Generales (IDs 14-17)
    String GeneralFinanzas,
    String GeneralGerencia,
    String GeneralRH,
    String GeneralSistemas)
    {
      List<string> resultados = new List<string>();

      try
      {
        // MÓDULOS
        if (ModulosCalidadIngenieria.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "1"));
        if (ModulosProduccion.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "2"));
        if (ModulosSCO.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "3"));
        if (ModulosMantenimiento.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "4"));
        if (ModulosGerencia.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "5"));

        // INDUSTRIAL
        if (IndustrialCalidad.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "6"));
        if (IndustrialIngenieria.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "7"));
        if (IndustrialMantenimiento.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "8"));
        if (IndustrialToolRoom.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "9"));
        if (IndustrialSCO.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "10"));
        if (IndustrialProduccion.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "11"));
        if (IndustrialGerencia.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "12"));
        if (IndustrialRH.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "13"));

        // GENERALES
        if (GeneralFinanzas.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "14"));
        if (GeneralGerencia.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "15"));
        if (GeneralRH.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "16"));
        if (GeneralSistemas.Equals("1")) resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "17"));

        return resultados.Any(r => r == "1") ? "1" : "0";
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertQuestionsFinal: {ex.Message}");
        return "0";
      }
    }

    private static int ObtenerIdEncuestaPorNombreYMes(string nombre, string mes)
    {
      using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
      {
        conn.Open();
        string query = "SELECT Id_Encuesta FROM Encuestas WHERE Nombre = @Nombre AND Fecha_Alta = @Mes";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
          cmd.Parameters.AddWithValue("@Nombre", nombre);
          cmd.Parameters.AddWithValue("@Mes", mes);
          object result = cmd.ExecuteScalar();
          return result != null ? Convert.ToInt32(result) : 0;
        }
      }
    }

    private static bool ExisteAsignacion(int idEncuesta, int idOpto)
    {
      using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
      {
        conn.Open();
        string query = "SELECT COUNT(1) FROM EncuestaDepartamentos WHERE Id_Encuesta = @IdEncuesta AND Id_Opto = @IdOpto";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
          cmd.Parameters.AddWithValue("@IdEncuesta", idEncuesta);
          cmd.Parameters.AddWithValue("@IdOpto", idOpto);
          return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
      }
    }

    private static bool InsertarAsignacion(int idEncuesta, int idOpto, string mes)
    {
      using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
      {
        conn.Open();
        string query = @"INSERT INTO EncuestaDepartamentos 
                       (Id_Encuesta, Id_Opto, Mes, FechaAsignacion) 
                       VALUES (@IdEncuesta, @IdOpto, @Mes, GETDATE())";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
          cmd.Parameters.AddWithValue("@IdEncuesta", idEncuesta);
          cmd.Parameters.AddWithValue("@IdOpto", idOpto);
          cmd.Parameters.AddWithValue("@Mes", mes);
          return cmd.ExecuteNonQuery() > 0;
        }
      }
    }














    //*******************************************************************
    //DUPLICATE METOD FOR INSERT DATA
    public static String InsertDatas2(String _Dpto, String _Name, String _Date, String _Pregunta)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      String ds = "";
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[4];
        parameter[0] = new SqlParameter("@Pregunta", _Pregunta);
        parameter[1] = new SqlParameter("@Nombre", _Name);
        parameter[2] = new SqlParameter("@Fecha", _Date);
        parameter[3] = new SqlParameter("@Id_Dpto", _Dpto);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteScalar(conn, "SP_SetEncuesta", parameter).ToString();
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
  }

}
