using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class LoginController : Controller
  {
    // GET: Login
    public ActionResult Authentication(string returnUrl)
    {
      ViewBag.ReturnUrl = returnUrl;
      return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public ActionResult Authentication(User model, string returnUrl)
    {
      if (ModelState.IsValid)
      {
        try
        {
          if (string.IsNullOrEmpty(model.Password))
          {
            ModelState.AddModelError("", "El número de empleado es requerido");
            return View(model);
          }

          DataSet GetPassword = GetInfoPassword.GetCargaPsw(model.Password);

          if (GetPassword != null && GetPassword.Tables.Count > 0 && GetPassword.Tables[0].Rows.Count > 0)
          {
            DataRow row = GetPassword.Tables[0].Rows[0];

            // Verificar si no fue encontrado
            if (row["CB_CODIGO"] == DBNull.Value)
            {
              ModelState.AddModelError("", "Número de empleado no válido");
              return View(model);
            }

            model.Password = row["CB_CODIGO"].ToString();

            // Obtener información del departamento y nombre desde Log_Status
            string departamento = "";
            string idDepartamento = "";
            string nombreDepartamento = "";
            string nombreEmpleado = "";

            DataSet GetUserDepto = GetUserDepartmentInfo(model.Password);
            if (GetUserDepto != null && GetUserDepto.Tables.Count > 0 && GetUserDepto.Tables[0].Rows.Count > 0)
            {
              DataRow deptoRow = GetUserDepto.Tables[0].Rows[0];
              idDepartamento = deptoRow["Id_Dpto"].ToString();
              nombreDepartamento = deptoRow["Departamento"].ToString();

              // OBTENER EL NOMBRE DESDE LOG_STATUS
              if (deptoRow["NombreEmpleado"] != DBNull.Value)
              {
                nombreEmpleado = deptoRow["NombreEmpleado"].ToString();
              }
              else
              {
                // Si no hay nombre en Log_Status, usar el de la tabla de usuarios
                nombreEmpleado = row["NOMBRE"].ToString();
              }
            }
            else
            {
              // Si no encuentra en Log_Status, usar el nombre de la tabla de usuarios
              nombreEmpleado = row["NOMBRE"].ToString();
            }

            // Guardar en sesión - USAR EL NOMBRE DE LOG_STATUS
            Session["NameUser"] = nombreEmpleado;  // Este es el nombre completo
            Session["PswUser"] = model.Password;
            Session["UserDepartamento"] = nombreDepartamento;
            Session["UserDepartamentoId"] = idDepartamento;

            // Verificar si es admin
            bool esAdmin = false;
            if (row["ES_ADMIN"] != DBNull.Value)
            {
              esAdmin = Convert.ToInt32(row["ES_ADMIN"]) == 1;
            }

            if (esAdmin)
            {
              return RedirectToAction("Administrator", "Dashboard");
            }
            else
            {
              return RedirectToAction("User", "Dashboard");
            }
          }
          else
          {
            ModelState.AddModelError("", "Número de empleado no válido");
          }
        }
        catch (System.Data.SqlClient.SqlException sqlEx)
        {
          ModelState.AddModelError("", $"Error de base de datos: {sqlEx.Message}");
        }
        catch (Exception ex)
        {
          ModelState.AddModelError("", $"Error: {ex.Message}");
        }
      }

      return View(model);
    }

    // Nuevo método para obtener información del departamento del usuario
    private DataSet GetUserDepartmentInfo(string numeroEmpleado)
    {
      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionUser"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NumEmpleado", numeroEmpleado);
          ds = SqlHelper.ExecuteDataset(conn, "SP_GetUserDepartment", parameters);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetUserDepartmentInfo: {ex.Message}");
          throw;
        }
      }
      return ds;
    }

    public ActionResult LogOff()
    {
      Session.Clear();
      Session.Abandon();
      return RedirectToAction("Authentication", "Login");
    }
  }
}
