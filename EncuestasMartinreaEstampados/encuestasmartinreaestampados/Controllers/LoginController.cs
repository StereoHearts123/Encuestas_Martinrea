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
    public ActionResult Authentication(String returnUrl)
    {
      ViewBag.ReturnUrl = returnUrl;
      return View();

      //8681
    }
    [HttpPost]
    [AllowAnonymous]

    [Authorize]
    public ActionResult Authentication(User model, string returnUrl)
    {
      if (ModelState.IsValid)
      {
        try
        {
          DataSet GetPassword = null;
          GetPassword = GetInfoPassword.GetCargaPsw(model.Password.ToString());

          if (GetPassword != null)
          {
            if (GetPassword.Tables.Count > 0)
            {
              if (GetPassword.Tables[0].Rows.Count > 0)
              {

                foreach (DataRow row in GetPassword.Tables[0].Rows)
                {

                  model.Password = row["CB_CODIGO"].ToString();
                  model.Name = row["NOMBRE"].ToString();
                  Session["NameUser"] = model.Name;
                  TempData["Psw"] = model.Password;
                  Session["PswUser"] = model.Password;

                  DataSet adminusers = GetInfoEncuesta.GetAllUsersAdmin(model.Password);
               
                  if (adminusers.Tables[0].Rows.Count > 0)
                  {
                    foreach (DataRow adminrow in adminusers.Tables[0].Rows)
                    {

                      string num_emp = adminrow["Num_Emp"].ToString();

                      if (model.Password == num_emp)
                      {
                        return RedirectToAction("Administrator", "Dashboard");
                      }
                     

                    }
                  }
                  else
                  {                  
                      return RedirectToAction("User", "Dashboard");              
                  }


                }
              }
            }

          }
          else
          {

            ViewBag.Message = "Recurso No Disponible";

          }
        }
        catch (Exception ex)
        {
          //lst_destino.Visible = false;
          //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
        }


      }
      // if we got this far, something failed, redisplay form
      return View(model);
    }

    
    public ActionResult LogOff()
    {
      Session["NameUser"] = null;
      Session.Clear();
      Session.Abandon();
      //FormsAuthentication.SignOut();

      return RedirectToAction("Authentication", "Login");
    }
  }
}
