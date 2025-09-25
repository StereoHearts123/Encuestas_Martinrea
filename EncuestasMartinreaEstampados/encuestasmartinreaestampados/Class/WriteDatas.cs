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
    public static String InsertQuestions(String Nombre, /*String Pregunta*/ String Fecha, /*int ciclo*/ String IT, String Ingenieria, String HR, String MttoPrensas, String Cadena, String Proyectos, String Calidad, String ToolRoom, String Finanzas, String Gerencia, String IngenieriaHS, String NuevosNegocios, String Ensamble1, String Ensamble2, String Ensamble3, String PrensasChicas, String PrensasGrandes, String HotStamping, String MttoHS, String MttoEnsamble, String General, string IngenieriaPrensas, string Planta2)
    {

      String resultado = "";
      //Creacion de instacia de conexion

      try
      {
      

        //Parametros para Store Procedure

        if (IT.Equals("1"))
        {
          
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, IT);
        }

        
        if (Ingenieria.Equals("2"))
        {
        
           resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Ingenieria);
        }
        if (Ensamble1.Equals("3"))
        {
          
            resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Ensamble1);
        }
        
         if (HR.Equals("4"))
        {
         
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, HR);
        }
          if (MttoPrensas.Equals("5"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, MttoPrensas);
        }
         if (Cadena.Equals("22"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Cadena);
        }
         if (Proyectos.Equals("7"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Proyectos);
        }
        if (Calidad.Equals("9"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Calidad);
        } 
         if (ToolRoom.Equals("10"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, ToolRoom);
        }
        if (Finanzas.Equals("11"))
        { 
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Finanzas);
        }
         if (Gerencia.Equals("12"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Gerencia);
        }
         if (IngenieriaHS.Equals("13"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, IngenieriaHS);
        }
        if (NuevosNegocios.Equals("14"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, NuevosNegocios);
        }
         if (Ensamble2.Equals("15"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Ensamble2);
        }
         if (Ensamble3.Equals("16"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Ensamble3);
        }
         if (PrensasChicas.Equals("17"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, PrensasChicas);
        }
         if (PrensasGrandes.Equals("18"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, PrensasGrandes);
        }
         if (HotStamping.Equals("19"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, HotStamping);
        }
         if (MttoHS.Equals("20"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, MttoHS);
        }
         if (MttoEnsamble.Equals("21"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, MttoEnsamble);
        }
         if (General.Equals("23"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, General);
        }
        if (IngenieriaPrensas.Equals("24"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, IngenieriaPrensas);
        }
        if (Planta2.Equals("25"))
        {
          resultado = MetodoAutoRegistroPreguntas(Nombre, Fecha, Planta2);
        }

      }
      

        //Peticion de datos a Store procedure
     
      catch (Exception ex)
      {
       
      }

      return resultado;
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
