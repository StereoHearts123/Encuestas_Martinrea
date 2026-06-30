using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Linq;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class AsignarDepartamentoController : Controller
  {
    private List<PreguntaEncuestas> preguntas;

    // GET: AsignarDepartamento
    public ActionResult Asignar()
    {
      return View();
    }

    public ActionResult AsignarTabla(string NombreEncuesta)
    {
      if (string.IsNullOrWhiteSpace(NombreEncuesta))
      {
        TempData["Error"] = "Seleccione una encuesta para asignar.";
        return RedirectToAction("Asignar");
      }

      if (ModelState.IsValid)
      {
        preguntas = new List<PreguntaEncuestas>();
        DataSet GetValor = null;
        GetValor = GetInfoEncuesta.ObtenerPregunta(NombreEncuesta);

        if (GetValor != null && GetValor.Tables.Count > 0 && GetValor.Tables[0].Rows.Count > 0)
        {
          foreach (DataRow row in GetValor.Tables[0].Rows)
          {
            string pregunta = row["Pregunta"].ToString();
            string mes = row["Fecha_Alta"].ToString();
            string nombreEncuesta = row["NombreEncuesta"].ToString();

            preguntas.Add(new PreguntaEncuestas()
            {
              Id = nombreEncuesta,
              Pregunta = pregunta,
              Mes = mes
            });
          }

          // Obtener departamentos asignados a esta encuesta
          DataSet departamentosAsignados = GetInfoEncuesta.GetDepartamentosAsignados(NombreEncuesta);
          List<int> departamentosIds = new List<int>();

          if (departamentosAsignados != null && departamentosAsignados.Tables.Count > 0)
          {
            departamentosIds.AddRange(collection: from DataRow row in departamentosAsignados.Tables[0].Rows
                                      select Convert.ToInt32(row["Id_Dpto"]));
          }

          ViewBag.DepartamentosAsignados = departamentosIds;
          return View(preguntas);
        }
        else
        {
          TempData["Error"] = "No se encontraron preguntas para la encuesta seleccionada.";
          return RedirectToAction("Asignar");
        }
      }
      return RedirectToAction("Asignar");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult BorrarTodasLasPreguntas()
    {
      try
      {
        // Lógica para borrar todas las preguntas usando TRUNCATE TABLE
        bool resultado = GetInfoEncuesta.BorrarTodasLasPreguntas();

        if (resultado)
        {
          TempData["Success"] = "Todas las preguntas han sido borradas exitosamente.";
        }
        else
        {
          TempData["Error"] = "No se pudieron borrar las preguntas.";
        }
      }
      catch (System.Exception ex)
      {
        TempData["Error"] = "Error al borrar las preguntas: " + ex.Message;
      }

      return RedirectToAction("Asignar");
    }

    [HttpPost]
    public JsonResult DesasignarDepartamento(string nombreEncuesta, int idDepartamento)
    {
      try
      {
        bool resultado = GetInfoEncuesta.DesasignarDepartamento(nombreEncuesta, idDepartamento);
        return Json(new { success = resultado });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, error = ex.Message });
      }
    }
  }
}
