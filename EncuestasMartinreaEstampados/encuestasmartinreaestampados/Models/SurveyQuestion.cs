using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EncuestasMartinreaEstampados.Models
{
  public class SurveyQuestion
  {
    public string Question { get; set; }
    public List<SurveyAnswer> Answers { get; set; }
  }
}
