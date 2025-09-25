using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EncuestasMartinreaEstampados.Class
{
    public class GetInfoPassword
    {
        public static DataSet GetCargaPsw(String Psw)//D2XX
        {
            //Creacion de instacia de conexion
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionUser"].ConnectionString);
            DataSet ds = null;
            try
            {
                //Parametros para Store Procedure
                SqlParameter[] parameter = new SqlParameter[1];
                parameter[0] = new SqlParameter("CB_CODIGO", Psw);
                //Peticion de datos a Store procedure
                ds = SqlHelper.ExecuteDataset(conn, "SP_GetPassword", parameter);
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