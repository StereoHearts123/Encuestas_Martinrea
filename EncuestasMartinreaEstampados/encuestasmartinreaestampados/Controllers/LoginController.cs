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

            string numeroEmpleado = row["CB_CODIGO"].ToString();
            string nombreUsuario = row["NOMBRE"].ToString();
            bool esAdmin = row["ES_ADMIN"] != DBNull.Value && Convert.ToInt32(row["ES_ADMIN"]) == 1;

            // Obtener información adicional del usuario desde Usuarios
            var userInfo = GetUserAdditionalInfo(numeroEmpleado, esAdmin);

            // Guardar en sesión
            Session["NameUser"] = userInfo.NombreCompleto ?? nombreUsuario;
            Session["PswUser"] = numeroEmpleado;
            Session["UserDepartamento"] = userInfo.Departamento;
            Session["UserDepartamentoId"] = userInfo.DepartamentoId;
            Session["EsAdmin"] = esAdmin;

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

    // Método para obtener información adicional del usuario
    private (string NombreCompleto, string Departamento, string DepartamentoId)
        GetUserAdditionalInfo(string numeroEmpleado, bool esAdmin)
    {
      if (esAdmin)
      {
        // Para admin, usar valores por defecto
        return ("Administrador", "Administración", "0");
      }

      DataSet ds = new DataSet();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionUser"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          SqlParameter[] parameters = new SqlParameter[1];
          parameters[0] = new SqlParameter("@NumEmpleado", numeroEmpleado);

          ds = SqlHelper.ExecuteDataset(conn, "SP_GetUserDepartment", parameters);

          if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
          {
            DataRow row = ds.Tables[0].Rows[0];
            string nombre = row["NombreEmpleado"] != DBNull.Value ?
                row["NombreEmpleado"].ToString() : null;
            string depto = row["Departamento"] != DBNull.Value ?
                row["Departamento"].ToString() : "Sin Departamento";
            string deptoId = row["Id_Dpto"] != DBNull.Value ?
                row["Id_Dpto"].ToString() : "0";

            return (nombre, depto, deptoId);
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetUserAdditionalInfo: {ex.Message}");
          // En caso de error, retornar valores por defecto
        }
      }

      return (null, "Sin Departamento", "0");
    }

    public ActionResult LogOff()
    {
      Session.Clear();
      Session.Abandon();
      return RedirectToAction("Authentication", "Login");
    }
  }
}
