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
    public static String InsertQuestions(
    String NombreEncuesta,
    String Fecha,
    String Sistemas,
    String Ingenieria,
    String RecursosHumanos,
    String Mantenimiento,
    String Produccion,
    String Proyectos,
    String Calidad,
    String ToolRoom,
    String Finanzas,
    String Gerencia,
    String IngenieriaHS,
    String NuevosNegocios,
    String LaserPlaca,
    String Pintura,
    String ProduccionModulos,
    String SCO,
    String MejoraContinua,
    String LaboratorioMedicion,
    String MttoHS,
    String MttoEnsamble,
    String GerenciaGeneral,
    string IngenieriaPrensas,
    string Planta2)
    {
      List<string> resultados = new List<string>();

      try
      {
        // MAPEO ACTUALIZADO CON NOMBRES CLAROS
        if (Sistemas.Equals("1")) // SISTEMAS - ID 9
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "9"));
        }

        if (Ingenieria.Equals("1")) // INGENIERIA - ID 5
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "5"));
        }

        if (RecursosHumanos.Equals("1")) // RECURSOS HUMANOS - ID 18
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "18"));
        }

        if (Mantenimiento.Equals("1")) // MANTENIMIENTO - ID 1
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "1"));
        }

        if (Produccion.Equals("1")) // PRODUCCION - ID 4
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "4"));
        }

        if (Proyectos.Equals("1")) // PROYECTOS - ID 17
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "17"));
        }

        if (Calidad.Equals("1")) // CALIDAD - ID 7
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "7"));
        }

        if (ToolRoom.Equals("1")) // TOOL ROOM - ID 2
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "2"));
        }

        if (Finanzas.Equals("1")) // FINANZAS - ID 11
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "11"));
        }

        if (Gerencia.Equals("1")) // GERENCIA - ID 12
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "12"));
        }

        if (NuevosNegocios.Equals("1")) // NUEVOS NEGOCIOS - ID 8
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "8"));
        }

        if (GerenciaGeneral.Equals("1")) // GERENCIA GENERAL - ID 3
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "3"));
        }

        if (LaserPlaca.Equals("1")) // LASER PLACA - ID 6
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "6"));
        }

        if (Pintura.Equals("1")) // PINTURA - ID 10
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "10"));
        }

        if (ProduccionModulos.Equals("1")) // PRODUCCION MODULOS - ID 13
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "13"));
        }

        if (SCO.Equals("1")) // SCO - ID 14
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "14"));
        }

        if (MejoraContinua.Equals("1")) // MEJORA CONTINUA - ID 15
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "15"));
        }

        if (LaboratorioMedicion.Equals("1")) // LABORATORIO DE MEDICION - ID 16
        {
          resultados.Add(MetodoAutoRegistroPreguntas(NombreEncuesta, Fecha, "16"));
        }

        // Verificar si al menos una operación fue exitosa
        if (resultados.Any(r => r == "1"))
        {
          return "1";
        }
        else
        {
          return "0";
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en InsertQuestions: {ex.Message}");
        return "0";
      }
    }
    

    // MÉTODO NUEVO - Específico para asignar departamentos usando Id_Opto
    public static string AsignarEncuestaADepartamentos(string nombreEncuesta, string mes, string[] idOptosSeleccionados)
    {
      try
      {
        // 1. Obtener el ID de la encuesta
        int idEncuesta = ObtenerIdEncuestaPorNombreYMes(nombreEncuesta, mes);

        if (idEncuesta == 0)
        {
          return "Error: No se encontró la encuesta";
        }

        // 2. Asignar cada departamento seleccionado
        int asignacionesExitosas = 0;
        foreach (string idOptoStr in idOptosSeleccionados)
        {
          int idOpto = int.Parse(idOptoStr);

          // Verificar si ya existe la asignación
          if (!ExisteAsignacion(idEncuesta, idOpto))
          {
            // Insertar nueva asignación
            if (InsertarAsignacion(idEncuesta, idOpto, mes))
            {
              asignacionesExitosas++;
            }
          }
        }

        return asignacionesExitosas > 0 ? "OK" : "Error: No se pudieron realizar las asignaciones";
      }
      catch (Exception ex)
      {
        return $"Error: {ex.Message}";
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
