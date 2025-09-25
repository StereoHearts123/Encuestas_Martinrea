using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace EncuestasMartinreaEstampados.Class
{
  public class GetInfoEncuesta
  {

    public static DataSet GetCargaDpto()//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure

        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "SP_GetDpto");
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static DataSet GetLog(string NumEmp)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@NumEmpleado", NumEmp);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "[dbo].[GetLog]", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static DataSet GetRespuesta()//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure

        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "GetRespuesta");
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static DataSet GetPregunta(string Id_dpto)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;

      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@Id_Dpto", Id_dpto);

        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "GetPregunta", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }


    public static DataSet GetPreguntaInfo(string Id_dpto)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;

      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@Id_Dpto", Id_dpto);


        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "GetInfoPregunta", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }
    public static DataSet GetReporte(string Id_dpto, string Id_Pregunta)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[2];
        parameter[0] = new SqlParameter("@Id_Dpto", Id_dpto);
        parameter[1] = new SqlParameter("@Id_Pregunta", Id_Pregunta);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "ReporteNew", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static DataSet GetInfoEncuestas(string Id_dpto, string Id_Mes)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[2];
        parameter[0] = new SqlParameter("@Id_Dpto", Id_dpto);
        parameter[1] = new SqlParameter("@Fecha_Alta", Id_Mes);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "SP_SelectEncuesta", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }

    public static DataSet GetStatus(string Status)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure
        SqlParameter[] parameter = new SqlParameter[1];
        parameter[0] = new SqlParameter("@NumEmplado", Status);
        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "SP_GetStatus", parameter);
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }


    public static DataSet GetNombreEncuesta()//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {
        //Parametros para Store Procedure

        //Peticion de datos a Store procedure
        ds = SqlHelper.ExecuteDataset(conn, "GetNombreEncuesta");
      }
      catch (Exception ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      conn.Close();
      return ds;

    }


    public static DataSet ObtenerPregunta(String id)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {

        //MessageBox.Show(id);
        SqlParameter[] parameter = new SqlParameter[1];

        parameter[0] = new SqlParameter("@Nombre", id);
        ds = SqlHelper.ExecuteDataset(conn, "GetPreguntaTemp", parameter);


      }
      catch (ExecutionEngineException ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }

      conn.Close();
      return ds;

    }



    public static DataSet GetAllUsersAdmin(string num_emp)//D2XX
    {
      //Creacion de instacia de conexion
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString);
      DataSet ds = null;
      try
      {

        //MessageBox.Show(id);
        SqlParameter[] parameters = new SqlParameter[1];
        parameters[0] = new SqlParameter("@Num_Emp", num_emp);
        ds = SqlHelper.ExecuteDataset(conn, "GetAllUsersAdmin", parameters);


      }
      catch (ExecutionEngineException ex)
      {
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "CL_proc.ReadData.GetDestinos-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }

      conn.Close();
      return ds;

    }


  }
}
