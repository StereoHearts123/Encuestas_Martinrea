using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class DashboardController : Controller
  {
    // GET: Dashboard
    public ActionResult Administrator()
    {
      return View();
    }
    public ActionResult Crud(string Nombre, string Mes)
    {
      ViewBag.Nombre = Nombre;
      ViewBag.Mes = Mes;
      return View();
    }
    public ActionResult User()
    {

      return View();
    }


  }
}
