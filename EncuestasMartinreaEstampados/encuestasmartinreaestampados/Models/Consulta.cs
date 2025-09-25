using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EncuestasMartinreaEstampados.Models
{
  public class Consulta
  {
    public string IdEncuesta { get; set; }
    public string Pregunta { get; set; }
    public string Nombre { get; set; }

    public string Mes { get; set; }

    public string IdDepartamento { get; set; }
  }
}
