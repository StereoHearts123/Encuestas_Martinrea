using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using static EncuestasMartinreaEstampados.Models.SurveyQuestion;
using SurveyAnswer = EncuestasMartinreaEstampados.Models.SurveyAnswer;
using SurveyQuestion = EncuestasMartinreaEstampados.Models.SurveyQuestion;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class EspecificReportController : Controller
  {
    private List<items> emp;

    public ActionResult ReporteEspecifico()
    {
      return View();
    }

    // ============================================================
    // TABLA - MODIFICADO
    // ============================================================
    public ActionResult Tabla(string IdDpto = null, string Mes = null, string NombreEncuesta = null)
    {
      // Siempre pasar los filtros a la vista
      ViewBag.IdDpto = IdDpto;
      ViewBag.Mes = Mes;
      ViewBag.NombreEncuesta = NombreEncuesta;

      // Validaciones iniciales
      if (string.IsNullOrEmpty(IdDpto) || string.IsNullOrEmpty(Mes))
      {
        ViewBag.Message = "Seleccione un departamento y mes para consultar.";
        return View(new List<items>());
      }

      if (string.IsNullOrEmpty(NombreEncuesta))
      {
        ViewBag.Message = "Seleccione una encuesta para ver los resultados.";
        return View(new List<items>());
      }

      try
      {
        DataSet dsProgreso = GetInfoEncuesta.GetPorcentajeContestacion(IdDpto, NombreEncuesta, Mes);
        if (dsProgreso == null || dsProgreso.Tables.Count == 0 || dsProgreso.Tables[0].Rows.Count == 0)
        {
          dsProgreso = GetInfoEncuesta.GetProgresoPorDepartamento(NombreEncuesta, Mes);
        }
        if (dsProgreso == null || dsProgreso.Tables.Count == 0 || dsProgreso.Tables[0].Rows.Count == 0)
        {
          dsProgreso = GetInfoEncuesta.GetProgresoEncuesta(IdDpto, Mes);
        }

        if (dsProgreso != null && dsProgreso.Tables.Count > 0)
        {
          ViewBag.ProgresoContestacion = dsProgreso.Tables[0];
        }

        // Obtener el reporte completo usando el nuevo método
        DataSet dsReporte = GetInfoEncuesta.GetReporteCompleto(IdDpto, NombreEncuesta, Mes);

        if (dsReporte == null || dsReporte.Tables.Count == 0 || dsReporte.Tables[0].Rows.Count == 0)
        {
          ViewBag.Message = $"No hay respuestas para la encuesta '{NombreEncuesta}' en el mes {Mes}.";
          return View(new List<items>());
        }

        var itemsList = new List<items>();
        var surveyDataForCharts = new List<SurveyQuestion>();
        var chartQuestion = new SurveyQuestion
        {
          Question = NombreEncuesta,
          Answers = new List<SurveyAnswer>()
        };

        // Procesar cada fila (cada pregunta)
        foreach (DataRow row in dsReporte.Tables[0].Rows)
        {
          string pregunta = row["Pregunta"]?.ToString() ?? "Sin descripción";
          string muyDeAcuerdo = row["MuyDeAcuerdo"]?.ToString() ?? "0";
          string deAcuerdo = row["DeAcuerdo"]?.ToString() ?? "0";
          string enDesacuerdo = row["EnDesacuerdo"]?.ToString() ?? "0";
          string muyEnDesacuerdo = row["MuyEnDesacuerdo"]?.ToString() ?? "0";

          itemsList.Add(new items()
          {
            Pregunta = pregunta,
            MuyDeAcuerdo = muyDeAcuerdo + "%",
            DeAcuerdo = deAcuerdo + "%",
            EnDesacuerdo = enDesacuerdo + "%",
            MuyEnDesacuerdo = muyEnDesacuerdo + "%"
          });

          // Acumular para gráficos (sumar porcentajes de todas las preguntas)
          if (decimal.TryParse(muyDeAcuerdo, out decimal mda))
            chartQuestion.Answers.Add(new SurveyAnswer { Label = "Muy de Acuerdo", Count = mda, Percentage = mda, Color = "#8BC34A" });
          if (decimal.TryParse(deAcuerdo, out decimal da))
            chartQuestion.Answers.Add(new SurveyAnswer { Label = "De Acuerdo", Count = da, Percentage = da, Color = "#CDDC39" });
          if (decimal.TryParse(enDesacuerdo, out decimal ed))
            chartQuestion.Answers.Add(new SurveyAnswer { Label = "En Desacuerdo", Count = ed, Percentage = ed, Color = "#FFC107" });
          if (decimal.TryParse(muyEnDesacuerdo, out decimal med))
            chartQuestion.Answers.Add(new SurveyAnswer { Label = "Muy en Desacuerdo", Count = med, Percentage = med, Color = "#F44336" });
        }

        // Preparar datos para gráficos
        if (chartQuestion.Answers.Count > 0)
        {
          surveyDataForCharts.Add(chartQuestion);
        }

        ViewBag.SurveyDataForCharts = Newtonsoft.Json.JsonConvert.SerializeObject(surveyDataForCharts);
        return View(itemsList);
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en Tabla: {ex.Message}");
        ViewBag.ErrorMessage = "Error al cargar los datos: " + ex.Message;
        return View(new List<items>());
      }
    }

    // ============================================================
    // GET ENCUESTAS DISPONIBLES (AJAX) - NUEVO MÉTODO
    // ============================================================
    public JsonResult GetEncuestasDisponibles(string IdDpto, string Mes)
    {
      try
      {
        if (string.IsNullOrEmpty(IdDpto) || string.IsNullOrEmpty(Mes))
          return Json(new { success = false, message = "Faltan parámetros" }, JsonRequestBehavior.AllowGet);

        DataSet ds = GetInfoEncuesta.GetEncuestasAsignadas(IdDpto, Mes);
        var encuestas = new List<object>();

        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
          foreach (DataRow row in ds.Tables[0].Rows)
          {
            encuestas.Add(new
            {
              NombreEncuesta = row["NombreEncuesta"].ToString(),
              TotalEmpleados = row.Table.Columns.Contains("TotalEmpleados") && row["TotalEmpleados"] != DBNull.Value ? Convert.ToInt32(row["TotalEmpleados"]) : 0,
              TotalPreguntas = row.Table.Columns.Contains("TotalPreguntas") && row["TotalPreguntas"] != DBNull.Value ? Convert.ToInt32(row["TotalPreguntas"]) : 0
            });
          }
        }

        return Json(new { success = true, data = encuestas }, JsonRequestBehavior.AllowGet);
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en GetEncuestasDisponibles: {ex.Message}");
        return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
      }
    }

    public JsonResult GetSurveyData(string departmentId, string departmentName)
    {
      try
      {
        var surveyData = GetSurveyDataFromDatabase(departmentId);

        if (surveyData == null || surveyData.Count == 0)
        {
          return Json(new
          {
            success = false,
            message = "No hay datos disponibles para este departamento"
          }, JsonRequestBehavior.AllowGet);
        }

        return Json(new
        {
          success = true,
          data = surveyData,
          departmentName = departmentName,
          totalQuestions = surveyData.Count
        }, JsonRequestBehavior.AllowGet);
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en GetSurveyData: {ex.Message}");
        return Json(new
        {
          success = false,
          message = "Error al cargar los datos: " + ex.Message
        }, JsonRequestBehavior.AllowGet);
      }
    }

    private List<SurveyQuestion> GetSurveyDataFromDatabase(string departmentId)
    {
      var questions = new List<SurveyQuestion>();

      try
      {
        var dt = GetInfoEncuesta.GetSurveyByDepartment(departmentId);

        if (dt != null && dt.Tables.Count > 0 && dt.Tables[0].Rows.Count > 0)
        {
          foreach (DataRow row in dt.Tables[0].Rows)
          {
            string questionId = row["Id_Pregunta"].ToString();
            string pregunta = row["Pregunta"].ToString();

            var question = new SurveyQuestion
            {
              Question = pregunta,
              Answers = new List<SurveyAnswer>()
            };

            var answersDataSet = GetInfoEncuesta.GetAnswersForQuestion(questionId, departmentId);

            if (answersDataSet != null && answersDataSet.Tables.Count > 0 && answersDataSet.Tables[0].Rows.Count > 0)
            {
              foreach (DataRow answerRow in answersDataSet.Tables[0].Rows)
              {
                if (answerRow.Table.Columns.Contains("Respuesta") && answerRow.Table.Columns.Contains("Cantidad"))
                {
                  var answer = new SurveyAnswer
                  {
                    Label = answerRow["Respuesta"]?.ToString() ?? "Sin respuesta",
                    Count = answerRow["Cantidad"] != DBNull.Value ? Convert.ToInt32(answerRow["Cantidad"]) : 0,
                    Color = GetColorForAnswer(answerRow["Respuesta"]?.ToString() ?? "")
                  };
                  question.Answers.Add(answer);
                }
              }
            }

            if (question.Answers.Count > 0)
            {
              questions.Add(question);
            }
          }
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Error en GetSurveyDataFromDatabase: {ex.Message}");
      }

      return questions;
    }

    private string GetColorForAnswer(string answer)
    {
      var colorMap = new Dictionary<string, string>
            {
                { "Excelente", "#4CAF50" },
                { "Muy Bueno", "#8BC34A" },
                { "Bueno", "#CDDC39" },
                { "Regular", "#FFC107" },
                { "Malo", "#FF9800" },
                { "Muy Malo", "#F44336" },
                { "Sí", "#4CAF50" },
                { "No", "#F44336" },
                { "A veces", "#FFC107" },
                { "Siempre", "#4CAF50" },
                { "Casi siempre", "#8BC34A" },
                { "Ocasionalmente", "#FFC107" },
                { "Nunca", "#F44336" },
                { "Totalmente de acuerdo", "#4CAF50" },
                { "De acuerdo", "#8BC34A" },
                { "Neutral", "#FFC107" },
                { "En desacuerdo", "#FF9800" },
                { "Totalmente en desacuerdo", "#F44336" },
                { "Muy de Acuerdo", "#8BC34A" },
                { "De Acuerdo", "#CDDC39" },
                { "En Desacuerdo", "#FFC107" },
                { "Muy en Desacuerdo", "#F44336" }
            };

      if (colorMap.ContainsKey(answer))
        return colorMap[answer];

      foreach (var key in colorMap.Keys)
      {
        if (answer.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
          return colorMap[key];
      }

      string[] defaultColors = {
                "#4CAF50", "#2196F3", "#FFC107", "#FF9800", "#F44336",
                "#9C27B0", "#673AB7", "#3F51B5", "#009688", "#795548"
            };

      int hash = Math.Abs(answer.GetHashCode());
      return defaultColors[hash % defaultColors.Length];
    }
  }
}
