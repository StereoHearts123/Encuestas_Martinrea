using DocumentFormat.OpenXml.Office2013.Excel;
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

        if (GetValor != null && GetValor.Tables.Count > 0 && GetValor.Tables[0].Rows.Count > 0)
        {
          emp = new List<items>();
          var surveyDataForCharts = new List<SurveyQuestion>();

          foreach (DataRow row in GetValor.Tables[0].Rows)
          {
            string id = row["Id_Encuesta"].ToString();
            string Desc = row["Pregunta"].ToString();

            DataSet GetValorReporte = null;
            GetValorReporte = GetInfoEncuesta.GetReporte(IdDpto, id);

            try
            {
              if (GetValorReporte != null && GetValorReporte.Tables.Count > 0 && GetValorReporte.Tables[0].Rows.Count > 0)
              {
                var chartQuestion = new SurveyQuestion
                {
                  Question = Desc,
                  Answers = new List<SurveyAnswer>()
                };

                foreach (DataRow rowRe in GetValorReporte.Tables[0].Rows)
                {
                  string Pregunta = rowRe["Pregunta"].ToString();
                  string Positivo = rowRe["Positivo"].ToString().Replace("%", "");
                  string MuyDeAcuerdo = rowRe["MuyDeAcuerdo"].ToString().Replace("%", "");
                  string DeAcuerdo = rowRe["DeAcuerdo"].ToString().Replace("%", "");
                  string EnDesacuerdo = rowRe["EnDesacuerdo"].ToString().Replace("%", "");
                  string MuyEnDesacuerdo = rowRe["MuyEnDesacuerdo"].ToString().Replace("%", "");

                  // Agregar a la tabla
                  emp.Add(new items()
                  {
                    Pregunta = Pregunta,
                    Positivo = Positivo + "%",
                    MuyDeAcuerdo = MuyDeAcuerdo + "%",
                    DeAcuerdo = DeAcuerdo + "%",
                    EnDesacuerdo = EnDesacuerdo + "%",
                    MuyEnDesacuerdo = MuyEnDesacuerdo + "%",
                  });

                  // MEJORA: Usar decimal para manejar porcentajes con precisión
                  // Agregar datos para gráficos - convertir porcentajes a números decimales
                  if (!string.IsNullOrEmpty(Positivo) && decimal.TryParse(Positivo, out decimal positivoValue) && positivoValue > 0)
                  {
                    chartQuestion.Answers.Add(new SurveyAnswer
                    {
                      Label = "Positivo",
                      Count = positivoValue, // Cambiar a decimal si es necesario
                      Percentage = positivoValue, // Agregar propiedad para porcentaje
                      Color = "#4CAF50"
                    });
                  }
                  if (!string.IsNullOrEmpty(MuyDeAcuerdo) && decimal.TryParse(MuyDeAcuerdo, out decimal muyDeAcuerdoValue) && muyDeAcuerdoValue > 0)
                  {
                    chartQuestion.Answers.Add(new SurveyAnswer
                    {
                      Label = "Muy de Acuerdo",
                      Count = muyDeAcuerdoValue,
                      Percentage = muyDeAcuerdoValue,
                      Color = "#8BC34A"
                    });
                  }
                  if (!string.IsNullOrEmpty(DeAcuerdo) && decimal.TryParse(DeAcuerdo, out decimal deAcuerdoValue) && deAcuerdoValue > 0)
                  {
                    chartQuestion.Answers.Add(new SurveyAnswer
                    {
                      Label = "De Acuerdo",
                      Count = deAcuerdoValue,
                      Percentage = deAcuerdoValue,
                      Color = "#CDDC39"
                    });
                  }
                  if (!string.IsNullOrEmpty(EnDesacuerdo) && decimal.TryParse(EnDesacuerdo, out decimal enDesacuerdoValue) && enDesacuerdoValue > 0)
                  {
                    chartQuestion.Answers.Add(new SurveyAnswer
                    {
                      Label = "En Desacuerdo",
                      Count = enDesacuerdoValue,
                      Percentage = enDesacuerdoValue,
                      Color = "#FFC107"
                    });
                  }
                  if (!string.IsNullOrEmpty(MuyEnDesacuerdo) && decimal.TryParse(MuyEnDesacuerdo, out decimal muyEnDesacuerdoValue) && muyEnDesacuerdoValue > 0)
                  {
                    chartQuestion.Answers.Add(new SurveyAnswer
                    {
                      Label = "Muy en Desacuerdo",
                      Count = muyEnDesacuerdoValue,
                      Percentage = muyEnDesacuerdoValue,
                      Color = "#F44336"
                    });
                  }

                  // MEJORA: Verificar que los porcentajes sumen aproximadamente 100%
                  var totalPercentage = chartQuestion.Answers.Sum(a => a.Percentage);
                  if (Math.Abs(totalPercentage - 100) > 1) // Permitir pequeñas diferencias por redondeo
                  {
                    // Normalizar los porcentajes para que sumen 100%
                    foreach (var answer in chartQuestion.Answers)
                    {
                      answer.Percentage = Math.Round((answer.Percentage / totalPercentage) * 100, 1);
                    }
                  }
                }

                // Solo agregar la pregunta si tiene respuestas para gráficos
                if (chartQuestion.Answers.Count > 0)
                {
                  surveyDataForCharts.Add(chartQuestion);
                }
              }
            }
            catch (Exception ex)
            {
              System.Diagnostics.Debug.WriteLine($"Error procesando pregunta {id}: {ex.Message}");
            }
          }

          ViewBag.SurveyDataForCharts = Newtonsoft.Json.JsonConvert.SerializeObject(surveyDataForCharts);
          ViewBag.DepartmentId = IdDpto;
          return View(emp);
        }
      }
      return RedirectToAction("ReporteEspecifico", "EspecificReport");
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
        // Obtener las preguntas para el departamento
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

            // Obtener las respuestas para esta pregunta
            var answersDataSet = GetInfoEncuesta.GetAnswersForQuestion(questionId, departmentId);

            if (answersDataSet != null && answersDataSet.Tables.Count > 0 && answersDataSet.Tables[0].Rows.Count > 0)
            {
              foreach (DataRow answerRow in answersDataSet.Tables[0].Rows)
              {
                // Verificar que las columnas existan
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

            // Solo agregar la pregunta si tiene respuestas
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
        // Puedes manejar el error como prefieras
      }

      return questions;
    }
    private string GetColorForAnswer(string answer)
    {
      // Mapeo de colores basado en el tipo de respuesta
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
        { "Totalmente en desacuerdo", "#F44336" }
    };

      // Buscar coincidencia exacta primero
      if (colorMap.ContainsKey(answer))
        return colorMap[answer];

      // Buscar coincidencia parcial (case insensitive)
      foreach (var key in colorMap.Keys)
      {
        if (answer.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
          return colorMap[key];
      }

      // Colores por defecto para respuestas no mapeadas
      string[] defaultColors = {
        "#4CAF50", "#2196F3", "#FFC107", "#FF9800", "#F44336",
        "#9C27B0", "#673AB7", "#3F51B5", "#009688", "#795548"
    };

      // Generar color basado en el hash de la respuesta para consistencia
      int hash = Math.Abs(answer.GetHashCode());
      return defaultColors[hash % defaultColors.Length];
    }
  }
}


