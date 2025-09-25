using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EncuestasMartinreaEstampados.Models
{
  public class items
  {
    public string idPregunta { get; set; }
    public string Pregunta { get; set; }
    public string Positivo { get; set; }
    public string MuyDeAcuerdo { get; set; }
    public string DeAcuerdo { get; set; }
    public string EnDesacuerdo { get; set; }
    public string MuyEnDesacuerdo { get; set; }
    public int Total { get; set; }


  }

}
