using EncuestasMartinreaEstampados.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EncuestasMartinreaEstampados.Models;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class EspecificReportController : Controller
  {
    // GET: EspecificReport

    private List<items> emp;



    public ActionResult ReporteEspecifico()
    {

      return View();
    }

    public ActionResult Tabla(string IdDpto)
    {



      if (ModelState.IsValid)
      {

        DataSet GetValor = null;
        GetValor = GetInfoEncuesta.GetPregunta(IdDpto);

        if (GetValor != null)
        {
          if (GetValor.Tables.Count > 0)
          {
            if (GetValor.Tables[0].Rows.Count > 0)
            {
              emp = new List<items>();
              foreach (DataRow row in GetValor.Tables[0].Rows)
              {
                string id = @row["Id_Encuesta"].ToString();

                string Desc = @row["Pregunta"].ToString();


                DataSet GetValorReporte = null;
                GetValorReporte = GetInfoEncuesta.GetReporte(IdDpto, id);

                try
                {
                  if (GetValorReporte != null)
                  {
                    if (GetValorReporte.Tables.Count > 0)
                    {
                      if (GetValorReporte.Tables[0].Rows.Count > 0)
                      {



                        foreach (DataRow rowRe in GetValorReporte.Tables[0].Rows)
                        {
                          string Pregunta = @rowRe["Pregunta"].ToString();
                          string Positivo = @rowRe["Positivo"].ToString();
                          string MuyDeAcuerdo = @rowRe["MuyDeAcuerdo"].ToString();
                          string DeAcuerdo = @rowRe["DeAcuerdo"].ToString();
                          string EnDesacuerdo = @rowRe["EnDesacuerdo"].ToString();
                          string MuyEnDesacuerdo = @rowRe["MuyEnDesacuerdo"].ToString();


                          emp.Add(
                        new items()
                        {
                          Pregunta = Pregunta,
                          Positivo = Positivo,
                          MuyDeAcuerdo = MuyDeAcuerdo,
                          DeAcuerdo = DeAcuerdo,
                          EnDesacuerdo = EnDesacuerdo,
                          MuyEnDesacuerdo= MuyEnDesacuerdo,
                          
                        });

                        }

                      }
                    }

                  }
                  else
                  {

                    ViewBag.Message = "Recurso No Disponible";

                  }
                }
                catch
                {

                }


              }
              return View(emp);

            }

          }

        }
        else
        {

          ViewBag.Message = "Recurso No Disponible";

        }

      }
      return RedirectToAction("ReporteEspecifico", "EspecificReport");

    }
  }
}


