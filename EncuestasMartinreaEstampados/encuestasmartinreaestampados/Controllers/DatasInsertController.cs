using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Web.WebPages;
using System.Xml.Linq;
using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;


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

      string NombreEncuesta = formCollection["NombreEn"];
      string Mes = formCollection["Mes"];

      string It = formCollection["IT"];
      string Ingenieria = formCollection["Ingenieria"];
      string Ensamble1 = formCollection["Ensamble1"];
      string Hr = formCollection["HR"];
      string MttoPrensas = formCollection["MttoPrensas"];
      string Cadena = formCollection["CadenaDeSuministros"];
      string Proyectos = formCollection["Proyectos"];
      string Calidad = formCollection["Calidad"];
      string Toolroom = formCollection["ToolRoom"];
      string Finanzas = formCollection["Finanzas"];
      string Gerencia = formCollection["Gerencia"];
      string IngenieriaHS = formCollection["IngenieriaHS"];
      string NuevosNegocios = formCollection["NuevosNegocios"];
      string Ensamble2 = formCollection["Ensamble2"];
      string Ensamble3 = formCollection["Ensamble3"];
      string PrensasChicas = formCollection["PrensasChicas1-7"];
      string PrensasGrandes = formCollection["PrensasGrandes8-11"];
      string HS = formCollection["HotStamping"];
      string MttoHS = formCollection["MttoHS"];
      string MttoEns = formCollection["MttoEnsamble"];
      string General = formCollection["General"];
      string IngenieriaPrensas = formCollection["IngenieriaPrensas"];
      string Planta2 = formCollection["Planta2"];


      if (It.IsEmpty()){It = "0";} if(Ingenieria.IsEmpty()){Ingenieria = "0";} if(Hr.IsEmpty()){Hr = "0";} if(MttoPrensas.IsEmpty()){MttoPrensas = "0";}
      if(Cadena.IsEmpty()){Cadena = "0";} if(Proyectos.IsEmpty()){Proyectos = "0";} if(Calidad.IsEmpty()){Calidad = "0";} if(Toolroom.IsEmpty()){Toolroom = "0";}
      if (Finanzas.IsEmpty()) { Finanzas = "0";}  if(Gerencia.IsEmpty()){Gerencia = "0";} if(IngenieriaHS.IsEmpty()){IngenieriaHS = "0";}
      if (NuevosNegocios.IsEmpty()) { NuevosNegocios = "0"; } if(Ensamble1.IsEmpty()){Ensamble1 = "0";} if(Ensamble2.IsEmpty()){Ensamble2 = "0";}
      if (Ensamble3.IsEmpty()) { Ensamble3 = "0"; } if(PrensasChicas.IsEmpty()){PrensasChicas = "0";} if(PrensasGrandes.IsEmpty()){PrensasGrandes = "0"; }
      if (HS.IsEmpty()) { HS = "0"; } if(MttoHS.IsEmpty()){MttoHS = "0";} if(MttoEns.IsEmpty()){MttoEns = "0";} if(General.IsEmpty()){General = "0";}
      if (IngenieriaPrensas.IsEmpty()) { IngenieriaPrensas = "0"; } if (Planta2.IsEmpty()) {Planta2 = "0"; }

      String SetDatos = WriteDatas.InsertQuestions(NombreEncuesta,Mes,It,Ingenieria,Hr,MttoPrensas,Cadena,Proyectos,Calidad,Toolroom,Finanzas,Gerencia,IngenieriaHS,NuevosNegocios,Ensamble1
        ,Ensamble2,Ensamble3,PrensasChicas,PrensasGrandes,HS,MttoHS,MttoEns,General,IngenieriaPrensas,Planta2);
      

      if (SetDatos != null)
      {
        TempData["Success"] = "Registro Exitoso";


      }
      else
      {

        ViewBag.Error = "Recurso No Disponible";

      }

      return RedirectToAction("Asignar", "AsignarDepartamento");
    }

  }


}
