using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Web.WebPages;
using System.Xml.Linq;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class DatasInsertController : Controller
  {
    private List<Consulta> dato;

    // GET: DatesInsert
    [HttpPost]
    public ActionResult SetData(System.Web.Mvc.FormCollection formCollection)
    {
      string _Dpto = formCollection["Id_Dpto"];
      string _Name = formCollection["NameEncuesta"];
      string _Date = formCollection["Mes"];
      string _Pregunta = formCollection["Pregunta"];

      try
      {
        String SetDatos = "";
        SetDatos = WriteDatas.InsertDatas(_Name, _Pregunta, _Date);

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
        DataSet SetDatos = null;
        SetDatos = GetInfoEncuesta.GetInfoEncuestas(_Dpto, _Date);

        if (ModelState.IsValid)
        {
          if (SetDatos != null && SetDatos.Tables.Count > 0 && SetDatos.Tables[0].Rows.Count > 0)
          {
            dato = new List<Consulta>();
            foreach (DataRow rowRe in SetDatos.Tables[0].Rows)
            {
              string IdEncuesta = rowRe["Id_Encuesta"].ToString();
              string Pregunta = rowRe["Pregunta"].ToString();
              string Nombre = rowRe["Nombre"].ToString();
              string Mes = rowRe["Fecha_Alta"].ToString();
              string IdDepartamento = rowRe["Id_Dpto"].ToString();

              dato.Add(new Consulta()
              {
                IdEncuesta = IdEncuesta,
                Pregunta = Pregunta,
                Nombre = Nombre,
                Mes = Mes,
                IdDepartamento = IdDepartamento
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

    // ============ MÉTODO SETENCUESTA ACTUALIZADO CON TODOS LOS DEPARTAMENTOS ============
    [HttpPost]
    public ActionResult SetEncuesta(FormCollection formCollection)
    {
      try
      {
        string NombreEncuesta = formCollection["NombreEn"];
        string Mes = formCollection["Mes"];

        if (string.IsNullOrEmpty(NombreEncuesta) || string.IsNullOrEmpty(Mes))
        {
          TempData["Error"] = "Falta información de la encuesta";
          return RedirectToAction("Asignar", "AsignarDepartamento");
        }

        var departamentosSeleccionados = formCollection.GetValues("DepartamentosSeleccionados");

        if (departamentosSeleccionados == null || !departamentosSeleccionados.Any())
        {
          TempData["Error"] = "Debe seleccionar al menos un departamento";
          return RedirectToAction("Asignar", "AsignarDepartamento");
        }

        // Mapeo de IDs a los parámetros correctos
        var parametros = new Dictionary<string, string>
        {
            // Módulos
            { "ModulosCalidadIngenieria", "0" },  // ID 1
            { "ModulosProduccion", "0" },          // ID 2
            { "ModulosSCO", "0" },                 // ID 3
            { "ModulosMantenimiento", "0" },       // ID 4
            { "ModulosGerencia", "0" },            // ID 5
            // Industrial
            { "IndustrialCalidad", "0" },          // ID 6
            { "IndustrialIngenieria", "0" },       // ID 7
            { "IndustrialMantenimiento", "0" },    // ID 8
            { "IndustrialToolRoom", "0" },         // ID 9
            { "IndustrialSCO", "0" },              // ID 10
            { "IndustrialProduccion", "0" },       // ID 11
            { "IndustrialGerencia", "0" },         // ID 12
            { "IndustrialRH", "0" },               // ID 13
            // Generales
            { "GeneralFinanzas", "0" },            // ID 14
            { "GeneralGerencia", "0" },            // ID 15
            { "GeneralRH", "0" },                  // ID 16
            { "GeneralSistemas", "0" }             // ID 17
        };

        var mapeoDepartamentos = new Dictionary<string, string>
        {
            { "1", "ModulosCalidadIngenieria" },
            { "2", "ModulosProduccion" },
            { "3", "ModulosSCO" },
            { "4", "ModulosMantenimiento" },
            { "5", "ModulosGerencia" },
            { "6", "IndustrialCalidad" },
            { "7", "IndustrialIngenieria" },
            { "8", "IndustrialMantenimiento" },
            { "9", "IndustrialToolRoom" },
            { "10", "IndustrialSCO" },
            { "11", "IndustrialProduccion" },
            { "12", "IndustrialGerencia" },
            { "13", "IndustrialRH" },
            { "14", "GeneralFinanzas" },
            { "15", "GeneralGerencia" },
            { "16", "GeneralRH" },
            { "17", "GeneralSistemas" }
        };

        foreach (string deptoId in departamentosSeleccionados)
        {
          if (mapeoDepartamentos.ContainsKey(deptoId))
          {
            parametros[mapeoDepartamentos[deptoId]] = "1";
          }
        }

        String SetDatos = WriteDatas.InsertQuestionsFinal(
            NombreEncuesta, Mes,
            parametros["ModulosCalidadIngenieria"],
            parametros["ModulosProduccion"],
            parametros["ModulosSCO"],
            parametros["ModulosMantenimiento"],
            parametros["ModulosGerencia"],
            parametros["IndustrialCalidad"],
            parametros["IndustrialIngenieria"],
            parametros["IndustrialMantenimiento"],
            parametros["IndustrialToolRoom"],
            parametros["IndustrialSCO"],
            parametros["IndustrialProduccion"],
            parametros["IndustrialGerencia"],
            parametros["IndustrialRH"],
            parametros["GeneralFinanzas"],
            parametros["GeneralGerencia"],
            parametros["GeneralRH"],
            parametros["GeneralSistemas"]
        );

        if (SetDatos == "1")
        {
          TempData["Success"] = $"Encuesta asignada exitosamente a {departamentosSeleccionados.Length} departamento(s)";
        }
        else
        {
          TempData["Error"] = "Error al guardar las asignaciones";
        }

        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
      catch (Exception ex)
      {
        TempData["Error"] = "Error al asignar encuestas: " + ex.Message;
        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
    }
  }
}
