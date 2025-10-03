using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EncuestasMartinreaEstampados.Models
{
  public class SurveyAnswer
  {
    public string Label { get; set; }
    public decimal Count { get; set; } // Cambiar a decimal para manejar porcentajes
    public decimal Percentage { get; set; } // Nueva propiedad para porcentaje
    public string Color { get; set; }
  }
}
