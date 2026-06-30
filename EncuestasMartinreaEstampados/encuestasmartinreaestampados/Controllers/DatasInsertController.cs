using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class DatasInsertController : Controller
  {
    private List<Consulta> dato;

    [HttpPost]
    public ActionResult SetData(System.Web.Mvc.FormCollection formCollection)
    {
      string _Dpto = formCollection["Id_Dpto"];
      string _Name = formCollection["NameEncuesta"];
      string _Date = formCollection["Mes"];
      string _Pregunta = formCollection["Pregunta"];

      try
      {
        String SetDatos = WriteDatas.InsertDatas(_Name, _Pregunta, _Date);

        if (SetDatos != null)
        {
          TempData["Success"] = "Registro Exitoso";
        }
        else
        {
          ViewBag.Error = "Recurso No Disponible";
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en SetData: {ex.Message}");
      }
      return RedirectToAction("Crud", "Dashboard", new { Nombre = _Name, Mes = _Date });
    }

    [HttpPost]
    public ActionResult SelectData(FormCollection formCollection)
    {
      string _Dpto = formCollection["Id_Dpto"];
      string _Date = formCollection["Mes"];

      try
      {
        DataSet SetDatos = GetInfoEncuesta.GetInfoEncuestas(_Dpto, _Date);

        if (ModelState.IsValid)
        {
          if (SetDatos != null && SetDatos.Tables.Count > 0 && SetDatos.Tables[0].Rows.Count > 0)
          {
            dato = new List<Consulta>();
            foreach (DataRow rowRe in SetDatos.Tables[0].Rows)
            {
              dato.Add(new Consulta()
              {
                IdEncuesta = rowRe["Id_Encuesta"].ToString(),
                Pregunta = rowRe["Pregunta"].ToString(),
                Nombre = rowRe["Nombre"].ToString(),
                Mes = rowRe["Fecha_Alta"].ToString(),
                IdDepartamento = rowRe["Id_Dpto"].ToString()
              });
            }
            return View(dato);
          }
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en SelectData: {ex.Message}");
      }
      return RedirectToAction("Crud", "Dashboard");
    }

    public ActionResult Eliminar(string id)
    {
      try
      {
        String SetDatos = WriteDatas.Eliminar(id);
        if (SetDatos != null)
        {
          TempData["Success"] = "Registro Exitoso";
        }
        else
        {
          ViewBag.Error = "Recurso No Disponible";
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en Eliminar: {ex.Message}");
      }
      return RedirectToAction("Crud", "Dashboard");
    }

    public ActionResult Editar(string id)
    {
      TempData["Editar"] = id;
      return View();
    }

    public ActionResult EditarOK(FormCollection formCollection)
    {
      string _IdEncuesta = formCollection["Id_Encuesta"];
      string _Dpto = formCollection["Id_Dpto"];
      string _Name = formCollection["NameEncuesta"];
      string _Date = formCollection["Mes"];
      string _Pregunta = formCollection["Pregunta"];

      try
      {
        String SetDatos = WriteDatas.Update(_IdEncuesta, _Dpto, _Name, _Date, _Pregunta);
        if (SetDatos != null)
        {
          TempData["Success"] = "Registro Exitoso";
        }
        else
        {
          ViewBag.Error = "Recurso No Disponible";
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en EditarOK: {ex.Message}");
      }
      return RedirectToAction("Crud", "Dashboard");
    }

    // ============================================================
    // MÉTODO SETENCUESTA CORREGIDO
    // ============================================================
    [HttpPost]
    public ActionResult SetEncuesta(FormCollection formCollection)
    {
      try
      {
        string NombreEncuesta = formCollection["NombreEn"];
        string Mes = formCollection["Mes"];

        if (string.IsNullOrEmpty(NombreEncuesta) || string.IsNullOrEmpty(Mes))
        {
          TempData["Error"] = "❌ Falta información de la encuesta";
          return RedirectToAction("Asignar", "AsignarDepartamento");
        }

        var departamentosSeleccionados = formCollection.GetValues("DepartamentosSeleccionados");

        if (departamentosSeleccionados == null || !departamentosSeleccionados.Any())
        {
          TempData["Error"] = "❌ Debe seleccionar al menos un departamento";
          return RedirectToAction("Asignar", "AsignarDepartamento");
        }

        string numeroEmpleadoAdmin = Session["PswUser"]?.ToString() ?? "";
        string resultado = WriteDatas.AsignarEncuestaConPermisos(NombreEncuesta, Mes, departamentosSeleccionados, numeroEmpleadoAdmin);

        if (resultado == "0" || !GetInfoEncuesta.TienePreguntasAsignadas(NombreEncuesta, Mes, departamentosSeleccionados))
        {
          System.Diagnostics.Debug.WriteLine("No se encontraron preguntas en Preguntas después de asignar. Intentando asignación directa desde Encuesta_Temp.");
          resultado = WriteDatas.AsignarEncuestaDirecta(NombreEncuesta, Mes, departamentosSeleccionados);
        }

        if (resultado != "0" && GetInfoEncuesta.TienePreguntasAsignadas(NombreEncuesta, Mes, departamentosSeleccionados))
        {
          TempData["Success"] = $"✅ ¡Asignación exitosa! {departamentosSeleccionados.Length} departamento(s) asignados.";
        }
        else
        {
          TempData["Error"] = "❌ Error al asignar departamentos. Verifica que la encuesta tenga preguntas en Encuesta_Temp.";
        }

        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en SetEncuesta: {ex.Message}");
        TempData["Error"] = $"❌ Error: {ex.Message}";
        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
    }
  }
}
