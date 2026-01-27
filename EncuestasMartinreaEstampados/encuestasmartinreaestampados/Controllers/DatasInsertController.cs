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
        //lst_destino.Visible = false;
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      return RedirectToAction("Crud", "Dashboard", new {Nombre = _Name , Mes = _Date});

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
          if (SetDatos != null)
          {

            if (SetDatos.Tables.Count > 0)
            {
              if (SetDatos.Tables[0].Rows.Count > 0)
              {


                dato = new List<Consulta>();
                foreach (DataRow rowRe in SetDatos.Tables[0].Rows)
                {

                  string IdEncuesta = @rowRe["Id_Encuesta"].ToString();
                  string Pregunta = @rowRe["Pregunta"].ToString();
                  string Nombre = @rowRe["Nombre"].ToString();
                  string Mes = @rowRe["Fecha_Alta"].ToString();
                  string IdDepartamento = @rowRe["Id_Dpto"].ToString();

                  dato.Add(
                new Consulta()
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
          else
          {

            ViewBag.Error1 = "Recurso No Disponible";

          }
        }
        else
        {
          return View();
        }


      }
      catch (Exception ex)
      {
        //lst_destino.Visible = false;
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }

      return RedirectToAction("Crud", "Dashboard");
    }

    public ActionResult Eliminar(string id)
    {


      try
      {

        String SetDatos = "";
        SetDatos = WriteDatas.Eliminar(id);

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
        //lst_destino.Visible = false;
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      return RedirectToAction("Crud", "Dashboard");

    }

    public ActionResult Editar(string id )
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

        String SetDatos = "";
        SetDatos = WriteDatas.Update(_IdEncuesta, _Dpto, _Name, _Date, _Pregunta);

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
        //lst_destino.Visible = false;
        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
      }
      return RedirectToAction("Crud", "Dashboard");

    }

  
    [HttpPost]
    public ActionResult SetEncuesta(FormCollection formCollection)
    {
      try
      {
        // DEBUG: Mostrar todas las claves del formCollection
        System.Diagnostics.Debug.WriteLine("=== INICIO DEBUG SETENCUESTA ===");
        foreach (string key in formCollection.AllKeys)
        {
          System.Diagnostics.Debug.WriteLine($"Key: {key}, Value: {formCollection[key]}");
        }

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

        System.Diagnostics.Debug.WriteLine($"Encuesta: {NombreEncuesta}, Mes: {Mes}");
        System.Diagnostics.Debug.WriteLine($"Departamentos seleccionados: {string.Join(", ", departamentosSeleccionados)}");

        // ========== NUEVO MAPEO CON NOMBRES ACTUALIZADOS ==========

        // Inicializar todos los departamentos en "0"
        var parametros = new Dictionary<string, string>
        {
            // NUEVOS NOMBRES - más descriptivos
            { "Sistemas", "0" },                 // ID 9
            { "Ingenieria", "0" },               // ID 5  
            { "RecursosHumanos", "0" },          // ID 18
            { "Mantenimiento", "0" },            // ID 1
            { "Produccion", "0" },               // ID 4
            { "Proyectos", "0" },                // ID 17
            { "Calidad", "0" },                  // ID 7
            { "ToolRoom", "0" },                 // ID 2
            { "Finanzas", "0" },                 // ID 11
            { "Gerencia", "0" },                 // ID 12
            { "NuevosNegocios", "0" },           // ID 8
            { "GerenciaGeneral", "0" },          // ID 3
            { "LaserPlaca", "0" },               // ID 6
            { "Pintura", "0" },                  // ID 10
            { "ProduccionModulos", "0" },        // ID 13
            { "SCO", "0" },                      // ID 14
            { "MejoraContinua", "0" },           // ID 15
            { "LaboratorioMedicion", "0" }       // ID 16
        };

        // Mapeo de ID Departamento -> Nuevo Nombre del Parámetro
        var mapeoDepartamentos = new Dictionary<string, string>
        {
            { "1", "Mantenimiento" },
            { "2", "ToolRoom" },
            { "3", "GerenciaGeneral" },
            { "4", "Produccion" },
            { "5", "Ingenieria" },
            { "6", "LaserPlaca" },
            { "7", "Calidad" },
            { "8", "NuevosNegocios" },
            { "9", "Sistemas" },
            { "10", "Pintura" },
            { "11", "Finanzas" },
            { "12", "Gerencia" },
            { "13", "ProduccionModulos" },
            { "14", "SCO" },
            { "15", "MejoraContinua" },
            { "16", "LaboratorioMedicion" },
            { "17", "Proyectos" },
            { "18", "RecursosHumanos" }
        };

        // Aplicar selecciones
        foreach (string deptoId in departamentosSeleccionados)
        {
          if (mapeoDepartamentos.ContainsKey(deptoId))
          {
            string nombreParametro = mapeoDepartamentos[deptoId];
            parametros[nombreParametro] = "1";
            System.Diagnostics.Debug.WriteLine($"Departamento {deptoId} -> {nombreParametro} = 1");
          }
        }

        // DEBUG: Ver valores finales
        System.Diagnostics.Debug.WriteLine("Valores mapeados:");
        foreach (var param in parametros)
        {
          System.Diagnostics.Debug.WriteLine($"{param.Key}: {param.Value}");
        }

        System.Diagnostics.Debug.WriteLine("Llamando a InsertQuestions...");
        String SetDatos = WriteDatas.InsertQuestions(
            NombreEncuesta,                     // 1. Nombre
            Mes,                                // 2. Fecha
            parametros["Sistemas"],             // 3. IT -> Sistemas
            parametros["Ingenieria"],           // 4. Ingenieria
            parametros["RecursosHumanos"],      // 5. HR -> RecursosHumanos
            parametros["Mantenimiento"],        // 6. MttoPrensas -> Mantenimiento
            parametros["Produccion"],           // 7. Cadena -> Produccion
            parametros["Proyectos"],            // 8. Proyectos
            parametros["Calidad"],              // 9. Calidad
            parametros["ToolRoom"],             // 10. ToolRoom
            parametros["Finanzas"],             // 11. Finanzas
            parametros["Gerencia"],             // 12. Gerencia
            "0",                                // 13. IngenieriaHS (NO EXISTE)
            parametros["NuevosNegocios"],       // 14. NuevosNegocios
            parametros["LaserPlaca"],           // 15. Ensamble1 -> LaserPlaca
            parametros["Pintura"],              // 16. Ensamble2 -> Pintura
            parametros["ProduccionModulos"],    // 17. Ensamble3 -> ProduccionModulos
            parametros["SCO"],                  // 18. PrensasChicas -> SCO
            parametros["MejoraContinua"],       // 19. PrensasGrandes -> MejoraContinua
            parametros["LaboratorioMedicion"],  // 20. HotStamping -> LaboratorioMedicion
            "0",                                // 21. MttoHS (NO EXISTE)
            "0",                                // 22. MttoEnsamble (NO EXISTE)
            parametros["GerenciaGeneral"],      // 23. General -> GerenciaGeneral
            "0",                                // 24. IngenieriaPrensas (NO EXISTE)
            "0"                                 // 25. Planta2 (NO EXISTE)
        );

        System.Diagnostics.Debug.WriteLine($"Resultado de InsertQuestions: {SetDatos}");

        if (SetDatos != null && (SetDatos == "1" || SetDatos == "0"))
        {
          TempData["Success"] = $"Encuesta asignada exitosamente a {departamentosSeleccionados.Length} departamento(s)";
          System.Diagnostics.Debug.WriteLine("ASIGNACIÓN EXITOSA - Resultado: " + SetDatos);
        }
        else
        {
          TempData["Error"] = "Error al guardar las asignaciones en la base de datos. Resultado: " + SetDatos;
          System.Diagnostics.Debug.WriteLine("ERROR EN ASIGNACIÓN - Resultado: " + SetDatos);
        }

        System.Diagnostics.Debug.WriteLine("=== FIN DEBUG SETENCUESTA ===");
        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"ERROR EXCEPCIÓN: {ex.ToString()}");
        TempData["Error"] = "Error al asignar encuestas: " + ex.Message;
        return RedirectToAction("Asignar", "AsignarDepartamento");
      }
    }
  }
  }



