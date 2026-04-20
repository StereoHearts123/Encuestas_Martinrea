using EncuestasMartinreaEstampados.Class;
using EncuestasMartinreaEstampados.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace EncuestasMartinreaEstampados.Controllers
{
  public class LoginController : Controller
  {
    // GET: Login
    public ActionResult Authentication(string returnUrl)
    {
      ViewBag.ReturnUrl = returnUrl;
      return View();
    }

    // Método AJAX para verificar usuario
    [HttpPost]
    public JsonResult VerificarUsuario(string numeroEmpleado)
    {
      try
      {
        if (string.IsNullOrEmpty(numeroEmpleado))
        {
          return Json(new
          {
            success = false,
            message = "Número de empleado requerido"
          });
        }

        // Verificar si el usuario existe en la tabla Colabora de EMPLEADOS
        var userData = GetUserFromEmpleados(numeroEmpleado);

        if (userData != null && userData.Existe)
        {
          // Verificar si es administrador
          bool esAdmin = EsUsuarioAdministrador(numeroEmpleado);

          return Json(new
          {
            success = true,
            esAdmin = esAdmin,
            nombre = userData.NombreCompleto
          });
        }
        else
        {
          return Json(new
          {
            success = false,
            message = "Número de empleado no válido"
          });
        }
      }
      catch (Exception ex)
      {
        return Json(new
        {
          success = false,
          message = "Error en el sistema. Contacte al administrador."
        });
      }
    }

    // Método para obtener usuario de la tabla Colabora
    private UserEmpleadosData GetUserFromEmpleados(string numeroEmpleado)
    {
      var result = new UserEmpleadosData();
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEmpleados"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                        SELECT 
                            CB_CODIGO,
                            CB_NOMBRES,
                            CB_APE_PAT,
                            CB_APE_MAT,
                            DEPTO1,
                            DEPTO2
                        FROM Colabora 
                        WHERE CB_CODIGO = @NumEmpleado";

          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@NumEmpleado", numeroEmpleado);
            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
              if (reader.Read())
              {
                result.Existe = true;
                result.NumeroEmpleado = reader["CB_CODIGO"].ToString();

                string nombre = reader["CB_NOMBRES"] != DBNull.Value ? reader["CB_NOMBRES"].ToString() : "";
                string apellidoPaterno = reader["CB_APE_PAT"] != DBNull.Value ? reader["CB_APE_PAT"].ToString() : "";
                string apellidoMaterno = reader["CB_APE_MAT"] != DBNull.Value ? reader["CB_APE_MAT"].ToString() : "";

                result.NombreCompleto = $"{nombre} {apellidoPaterno} {apellidoMaterno}".Trim();
                result.Departamento1 = reader["DEPTO1"] != DBNull.Value ? reader["DEPTO1"].ToString() : "";
                result.Departamento2 = reader["DEPTO2"] != DBNull.Value ? reader["DEPTO2"].ToString() : "";

                // Obtener el Id_Dpto desde la tabla Departamento de EncuestasMrea
                result.Id_Dpto = GetDepartamentoId(result.Departamento1, result.Departamento2);
                result.NombreDepartamento = GetDepartamentoNombre(result.Id_Dpto);
              }
            }
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetUserFromEmpleados: {ex.Message}");
          result.Existe = false;
        }
      }

      return result;
    }

    // Método para obtener el Id_Dpto basado en DEPTO1 y DEPTO2
    private string GetDepartamentoId(string depto1, string depto2)
    {
      string deptoCompleto = $"{depto1} {depto2}".ToUpper().Trim();

      // ============ NUEVO MAPEO SIMPLIFICADO ============

      // Primero, verificar si es INDUSTRIAL (MJ MANUFACTURING)
      bool esIndustrial = depto1.ToUpper().Contains("MJ MANUFACTURING");

      // ============ DEPARTAMENTOS GENERALES (no dependen de Módulos/Industrial) ============
      if (deptoCompleto.Contains("FINANZAS") || deptoCompleto.Contains("FINANCE"))
        return "14"; // GENERAL - FINANZAS

      if (deptoCompleto.Contains("SISTEMAS") || deptoCompleto.Contains("IT") || deptoCompleto.Contains("INFORMATION TECHNOLOGY"))
        return "17"; // GENERAL - SISTEMAS

      if (deptoCompleto.Contains("RECURSOS HUMANOS") || deptoCompleto.Contains("RH"))
        return "16"; // GENERAL - RECURSOS HUMANOS

      if (deptoCompleto.Contains("GERENCIA GENERAL"))
        return "15"; // GENERAL - GERENCIA

      // ============ SI ES MÓDULOS ============
      if (!esIndustrial && deptoCompleto.Contains("MODULOS"))
      {
        // Módulos - Calidad/Ingenieria
        if (deptoCompleto.Contains("CALIDAD") || deptoCompleto.Contains("INGENIERIA"))
          return "1"; // MODULOS - CALIDAD/INGENIERIA

        // Módulos - Produccion (break corner, c1, horizontal, rs, vertical)
        if (deptoCompleto.Contains("BREAK CORNER") || deptoCompleto.Contains("C1") ||
            deptoCompleto.Contains("HORIZONTAL") || deptoCompleto.Contains("RS") ||
            deptoCompleto.Contains("VERTICAL") || deptoCompleto.Contains("PRODUCCION"))
          return "2"; // MODULOS - PRODUCCION

        // Módulos - SCO
        if (deptoCompleto.Contains("SCO"))
          return "3"; // MODULOS - SCO

        // Módulos - Mantenimiento
        if (deptoCompleto.Contains("MANTENIMIENTO"))
          return "4"; // MODULOS - MANTENIMIENTO

        // Módulos - Gerencia (por defecto)
        return "5"; // MODULOS - GERENCIA
      }

      // ============ SI ES INDUSTRIAL ============
      if (esIndustrial)
      {
        // Industrial - Calidad
        if (deptoCompleto.Contains("CALIDAD") || deptoCompleto.Contains("QUALITY"))
          return "6"; // INDUSTRIAL - CALIDAD

        // Industrial - Ingenieria
        if (deptoCompleto.Contains("INGENIERIA"))
          return "7"; // INDUSTRIAL - INGENIERIA

        // Industrial - Mantenimiento
        if (deptoCompleto.Contains("MANTENIMIENTO"))
          return "8"; // INDUSTRIAL - MANTENIMIENTO

        // Industrial - Tool Room
        if (deptoCompleto.Contains("TOOL ROOM"))
          return "9"; // INDUSTRIAL - TOOL ROOM

        // Industrial - SCO
        if (deptoCompleto.Contains("SCO") || deptoCompleto.Contains("PURCHASING"))
          return "10"; // INDUSTRIAL - SCO

        // Industrial - Gerencia
        if (deptoCompleto.Contains("GERENCIA"))
          return "12"; // INDUSTRIAL - GERENCIA

        // Industrial - Recursos Humanos
        if (deptoCompleto.Contains("RECURSOS HUMANOS") || deptoCompleto.Contains("RH"))
          return "13"; // INDUSTRIAL - RECURSOS HUMANOS

        // Industrial - Produccion (float arms, jcb, laser placa, nuevos ingresos, pintura, prensas, primarios, soldadura, thk)
        if (deptoCompleto.Contains("FLOAT ARMS") || deptoCompleto.Contains("JCB") ||
            deptoCompleto.Contains("LASER PLACA") || deptoCompleto.Contains("NUEVOS INGRESOS") ||
            deptoCompleto.Contains("PINTURA") || deptoCompleto.Contains("PRENSAS") ||
            deptoCompleto.Contains("PRIMARIOS") || deptoCompleto.Contains("SOLDADURA") ||
            deptoCompleto.Contains("THK") || deptoCompleto.Contains("PRODUCCION"))
          return "11"; // INDUSTRIAL - PRODUCCION

        // Por defecto para Industrial
        return "11"; // INDUSTRIAL - PRODUCCION
      }

      // ============ VALORES POR DEFECTO ============
      // Si no encuentra coincidencia, asignar a GENERAL - GERENCIA
      return "15";
    }

    // Método para buscar en la base de datos
    private string GetDepartamentoIdFromDatabase(string depto1, string depto2)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = @"
                SELECT TOP 1 Id_Dpto 
                FROM Departamento 
                WHERE @Depto1 LIKE '%' + Departamento + '%' 
                   OR @Depto2 LIKE '%' + Departamento + '%'
                   OR Departamento LIKE '%' + @Depto1 + '%'
                   OR Departamento LIKE '%' + @Depto2 + '%'
                ORDER BY Id_Dpto";

          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@Depto1", depto1 ?? "");
            cmd.Parameters.AddWithValue("@Depto2", depto2 ?? "");
            conn.Open();

            var result = cmd.ExecuteScalar();
            if (result != null)
            {
              return result.ToString();
            }
          }

          return "0"; // Sin departamento
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error en GetDepartamentoIdFromDatabase: {ex.Message}");
          return "0";
        }
      }
    }

    // Método alternativo para mapear por palabras clave
    private string GetDepartamentoIdByKeyword(string depto1, string depto2)
    {
      string deptoCompleto = $"{depto1} {depto2}".ToUpper();

      // Mapeo directo según tus datos
      if (deptoCompleto.Contains("MODULOS")) return "13"; // PRODUCCION MODULOS
      if (deptoCompleto.Contains("MJ MANUFACTURING")) return "4"; // PRODUCCION
      if (deptoCompleto.Contains("QUALITY")) return "7"; // CALIDAD
      if (deptoCompleto.Contains("FINANCE")) return "11"; // FINANZAS
      if (deptoCompleto.Contains("FLUIDS")) return "4"; // PRODUCCION
      if (deptoCompleto.Contains("METALLIC")) return "4"; // PRODUCCION
      if (deptoCompleto.Contains("INTERNAL AUDIT")) return "11"; // FINANZAS
      if (deptoCompleto.Contains("INFORMATION TECHNOLOGY")) return "9"; // SISTEMAS
      if (deptoCompleto.Contains("PURCHASING")) return "14"; // SCO
      if (deptoCompleto.Contains("SALES")) return "8"; // NUEVOS NEGOCIOS

      return "0"; // Default
    }

    // Método para obtener el nombre del departamento
    private string GetDepartamentoNombre(string idDpto)
    {
      if (idDpto == "0") return "Sin Departamento";

      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string query = "SELECT Departamento FROM Departamento WHERE Id_Dpto = @Id_Dpto";
          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@Id_Dpto", idDpto);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? "Sin Departamento";
          }
        }
        catch
        {
          return "Sin Departamento";
        }
      }
    }

    // Método para verificar si el usuario está en la tabla AdminUsers
    private bool EsUsuarioAdministrador(string numeroEmpleado)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string checkColumnQuery = @"
                        IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                                  WHERE TABLE_NAME = 'AdminUsers' 
                                  AND COLUMN_NAME = 'Password')
                            SELECT 1
                        ELSE
                            SELECT 0";

          bool tieneColumnaPassword = false;

          using (SqlCommand cmd = new SqlCommand(checkColumnQuery, conn))
          {
            conn.Open();
            var result = cmd.ExecuteScalar();
            tieneColumnaPassword = (result != null && Convert.ToInt32(result) == 1);
          }

          if (tieneColumnaPassword)
          {
            string query = "SELECT COUNT(*) FROM AdminUsers WHERE Num_Emp = @NumEmpleado";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
              cmd.Parameters.AddWithValue("@NumEmpleado", numeroEmpleado);
              int count = (int)cmd.ExecuteScalar();
              return count > 0;
            }
          }
          return false;
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error al verificar admin: {ex.Message}");
          return false;
        }
      }
    }

    [HttpPost]
    [AllowAnonymous]
    public ActionResult Authentication(User model, string AdminPassword = "")
    {
      if (ModelState.IsValid)
      {
        try
        {
          if (string.IsNullOrEmpty(model.Password))
          {
            ModelState.AddModelError("", "El número de empleado es requerido");
            return View(model);
          }

          var userData = GetUserFromEmpleados(model.Password);

          if (userData != null && userData.Existe)
          {
            string numeroEmpleado = userData.NumeroEmpleado;
            string nombreUsuario = userData.NombreCompleto;
            string idDpto = userData.Id_Dpto;
            string nombreDpto = userData.NombreDepartamento;

            bool esAdmin = EsUsuarioAdministrador(numeroEmpleado);

            if (esAdmin)
            {
              if (!ValidarContraseñaAdminDesdeTabla(numeroEmpleado, AdminPassword))
              {
                TempData["Error"] = "Contraseña de administrador incorrecta";
                return View(model);
              }
            }

            // Guardar en sesión - MANTENIENDO LA MISMA ESTRUCTURA ORIGINAL
            Session["NameUser"] = nombreUsuario;
            Session["PswUser"] = numeroEmpleado;
            Session["UserDepartamento"] = nombreDpto;
            Session["UserDepartamentoId"] = idDpto;
            Session["Id_Dpto"] = idDpto; // ← IMPORTANTE: Esto es lo que usa Getpreguntas.cshtml
            Session["EsAdmin"] = esAdmin;
            Session["AdminAutenticado"] = esAdmin ? "true" : "false";

            if (esAdmin)
            {
              return RedirectToAction("Administrator", "Dashboard");
            }
            else
            {
              return RedirectToAction("User", "Dashboard");
            }
          }
          else
          {
            ModelState.AddModelError("", "Número de empleado no válido");
          }
        }
        catch (Exception ex)
        {
          ModelState.AddModelError("", $"Error en el sistema: {ex.Message}");
        }
      }

      return View(model);
    }

    private bool ValidarContraseñaAdminDesdeTabla(string numeroEmpleado, string password)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;

      using (SqlConnection conn = new SqlConnection(connectionString))
      {
        try
        {
          string checkColumnQuery = @"
                        IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                                  WHERE TABLE_NAME = 'AdminUsers' 
                                  AND COLUMN_NAME = 'Password')
                            SELECT 1
                        ELSE
                            SELECT 0";

          using (SqlCommand cmd = new SqlCommand(checkColumnQuery, conn))
          {
            conn.Open();
            var result = cmd.ExecuteScalar();
            bool tieneColumnaPassword = (result != null && Convert.ToInt32(result) == 1);

            if (!tieneColumnaPassword)
            {
              return false;
            }
          }

          string query = @"SELECT Password FROM AdminUsers WHERE Num_Emp = @NumEmpleado";
          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@NumEmpleado", numeroEmpleado);
            var result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
            {
              return false;
            }

            return password == result.ToString();
          }
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine($"Error al validar contraseña: {ex.Message}");
          return false;
        }
      }
    }

    public ActionResult LogOff()
    {
      Session.Clear();
      Session.Abandon();
      return RedirectToAction("Authentication", "Login");
    }
  }

  // Clase auxiliar
  public class UserEmpleadosData
  {
    public bool Existe { get; set; }
    public string NumeroEmpleado { get; set; }
    public string NombreCompleto { get; set; }
    public string Departamento1 { get; set; }
    public string Departamento2 { get; set; }
    public string Id_Dpto { get; set; }
    public string NombreDepartamento { get; set; }
  }
}
