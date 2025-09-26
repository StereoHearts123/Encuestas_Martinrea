using System;
using System.Data;
using System.Web.Mvc;
using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;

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
            model.Name = row["NOMBRE"].ToString();  // "Empleado" o "Administrador"

            Session["NameUser"] = model.Name;
            Session["PswUser"] = model.Password;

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

    public ActionResult LogOff()
    {
      Session.Clear();
      Session.Abandon();
      return RedirectToAction("Authentication", "Login");
    }
  }
}
