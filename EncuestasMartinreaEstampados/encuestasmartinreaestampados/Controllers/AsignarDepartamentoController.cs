using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
    public class AsignarDepartamentoController : Controller
    {
    private List <PreguntaEncuestas> preguntas;
    // GET: AsignarDepartamento
    public ActionResult Asignar()
        {
            return View();
        }


    public ActionResult AsignarTabla(string NombreEncuesta)
    {



      if (ModelState.IsValid)
      {


        preguntas = new List<PreguntaEncuestas>();
        DataSet GetValor = null;
        GetValor = GetInfoEncuesta.ObtenerPregunta(NombreEncuesta);

        if (GetValor != null)
        {
          if (GetValor.Tables.Count > 0)
          {
            if (GetValor.Tables[0].Rows.Count > 0)
            {
              
              foreach (DataRow row in GetValor.Tables[0].Rows)
              {
                string pregunta = @row["Pregunta"].ToString();

                string mes = @row["Fecha_Alta"].ToString();

                string nombreEncuesta = @row["NombreEncuesta"].ToString();

               
                preguntas.Add(
                     new PreguntaEncuestas()
                     {    
                       Id = nombreEncuesta,
                       Pregunta = pregunta,
                       Mes = mes
                     });




              }
              return View(preguntas);

            }

          }

        }
        else
        {

          ViewBag.Message = "Recurso No Disponible";

        }

      }
      return RedirectToAction("AsignarTabla", "AsignarDepartamento");

    }
  }
}
