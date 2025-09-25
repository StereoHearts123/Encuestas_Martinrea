using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class CopieEncuestaController : Controller
  {
    public string mesUpdate { get; private set; }

    public string DptoUpdate { get; private set; }

    // GET: CopieEncuesta
  
   
    public ActionResult Copiar(string Id, string Fecha)
    {
      String _Mes = this.mesUpdate;
      string _Dpto = this.DptoUpdate;

      DataSet SetDatos = null;
      SetDatos = GetInfoEncuesta.GetInfoEncuestas(Id, Fecha);

      if (ModelState.IsValid)
      {
        if (SetDatos != null)
        {

          if (SetDatos.Tables.Count > 0)
          {
            if (SetDatos.Tables[0].Rows.Count > 0)
            {


              List<Consulta> dato = new List<Consulta>();
              foreach (DataRow rowRe in SetDatos.Tables[0].Rows)
              {


                string Pregunta = @rowRe["Pregunta"].ToString();


                dato.Add(
              new Consulta()
              {

                Pregunta = Pregunta

              });

              }
              return View(dato);
            }
          }

        }
        else
        {

          ViewBag.Error1 = "Recurso No Disponible";

        }


      }



      return RedirectToAction("Crud", "Dashboard");
    }
  }
}

