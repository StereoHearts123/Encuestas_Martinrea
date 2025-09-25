using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EncuestasMartinreaEstampados.Models;
namespace EncuestasMartinreaEstampados.Controllers
{
  public class EncuestaController : Controller
  {
    // GET: Encuesta
    public ActionResult Getpreguntas(string Id_dpto)
    {
      items item = new items();
      ViewBag.IdDpto = Id_dpto;
      Session["Id_Dpto"] = Id_dpto;

 List<IdDep> InfoDep = new List<IdDep>();

      InfoDep.Add(new IdDep
        {
          id= Id_dpto
        });

      return View(InfoDep);


      
      TempData["Id_dpto"] = Id_dpto;
      TempData["Id_DptoReporte"] = Id_dpto;
      return View();
    }


  }
}
