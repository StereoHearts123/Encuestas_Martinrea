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
  public class SetPreguntasController : Controller
  {
    // GET: SetPreguntas


    [HttpPost]
    public ActionResult SetData(FormCollection formCollection)
    {

      try
      {
        //DataSet GetValor1 = null;
        //GetValor1 = GetInfoEncuesta.GetStatus(Session["PswUser"].ToString());

        //if (GetValor1 != null)
        //{
        //  if (GetValor1.Tables.Count > 0)
        //  {
        //    if (GetValor1.Tables[0].Rows.Count > 0)
        //    {
        //      foreach (DataRow row1 in GetValor1.Tables[0].Rows)
        //      {
        //        String Status = @row1["Status"].ToString();


        //        if (Status != "1")
        //        {



        //        }
        //        else
        //        {
        //          ViewBag.Error1 = "Lo Sentimos Ya realizaste Esta Encuesta";

        //          return RedirectToAction("User", "Dashboard");


        //        }
        //      }

        //    }
        //  }

        //}




        string _IdRespuesta = formCollection["Id_respuesta"];
        string Encuesta = (formCollection["Name"] ?? "").Split(',').FirstOrDefault()?.Trim() ?? "";
        string Fecha = (formCollection["Fecha"] ?? "").Split(',').FirstOrDefault()?.Trim() ?? "";
        
        String Sesion = Session["PswUser"].ToString();
        string Id_DptoOk = Session["Id_Dpto"].ToString();
        int Id_dptoLog = Int32.Parse(Id_DptoOk);
        int StatusOk = 1;


        try
        {

          String SetDatos1 = "";
          SetDatos1 = WriteDatas.InsertStatus(Sesion, StatusOk,Encuesta,Fecha, Id_dptoLog);

          if (SetDatos1 != null)
          {
            try
            {
              DataSet GetValor = null;
             
              GetValor = GetInfoEncuesta.GetPregunta(Id_DptoOk.ToString());

              if (GetValor != null)
              {
                if (GetValor.Tables.Count > 0)
                {
                  if (GetValor.Tables[0].Rows.Count > 0)
                  {



                    foreach (DataRow row in GetValor.Tables[0].Rows)
                    {
                      string _IdPregunta = @row["Id_Encuesta"].ToString();

                      try
                      {
                        String SetDatos = "";
                        SetDatos = WriteDatas.InsertValores(_IdPregunta, Id_DptoOk.ToString());


                      }
                      catch (Exception ex)
                      {
                        //lst_destino.Visible = false;
                        //CL_proc.WriteData.Create_Error(ex.Message.ToString().Trim(), "ImprimirEtiquetaM.cmb.NumerosdeParte-" + ex.Source.ToString().Trim(), System.Net.Dns.GetHostName().ToString().Trim(), CL_proc.ReadData.GetUsername(System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString()));
                      }


                    }

                    foreach (var IdResultado in _IdRespuesta.Split(','))
                    {
                      try
                      {
                        String SetDatos = "";
                        SetDatos = WriteDatas.InsertarResultado(IdResultado, Id_DptoOk.ToString());

                      }
                      catch
                      {

                      }
                    }




                  }
                }
              }


            }
            catch
            {

            }

          }
        }
        catch
        {

        }


      }
      catch
      {


      }
      string idsession = Session["PswUser"].ToString();
      if (idsession  == "8681" || idsession == "13468")
      {
        return RedirectToAction("Administrator", "Dashboard", new {Exito = 2 });
      }
      else
      {
        return RedirectToAction("User", "Dashboard", new { Exito = 2 });
      }
      

    }
  }
}
