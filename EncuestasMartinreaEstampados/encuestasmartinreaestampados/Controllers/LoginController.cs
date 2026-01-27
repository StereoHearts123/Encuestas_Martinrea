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
                    return Json(new { 
                        success = false, 
                        message = "Número de empleado requerido" 
                    });
                }

                // Verificar si el usuario existe en el sistema general
                DataSet GetPassword = GetInfoPassword.GetCargaPsw(numeroEmpleado);

                if (GetPassword != null && GetPassword.Tables.Count > 0 && GetPassword.Tables[0].Rows.Count > 0)
                {
                    DataRow row = GetPassword.Tables[0].Rows[0];

                    // Verificar si no fue encontrado
                    if (row["CB_CODIGO"] == DBNull.Value)
                    {
                        return Json(new { 
                            success = false, 
                            message = "Número de empleado no válido" 
                        });
                    }

                    string nombreUsuario = row["NOMBRE"].ToString();
                    
                    // Verificar si es administrador
                    bool esAdmin = EsUsuarioAdministrador(numeroEmpleado);

                    return Json(new { 
                        success = true, 
                        esAdmin = esAdmin, 
                        nombre = nombreUsuario 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = "Usuario no encontrado en el sistema" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Error en el sistema. Contacte al administrador." 
                });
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
                    // Primero verificar si la tabla tiene columna Password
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
                    
                    // Si la tabla tiene columna Password, verificar si el usuario existe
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
                    else
                    {
                        // Si no tiene columna Password, la tabla no está configurada para admin
                        return false;
                    }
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

                    // Verificar usuario en el sistema general
                    DataSet GetPassword = GetInfoPassword.GetCargaPsw(model.Password);

                    if (GetPassword != null && GetPassword.Tables.Count > 0 && GetPassword.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = GetPassword.Tables[0].Rows[0];

                        // Verificar si no fue encontrado
                        if (row["CB_CODIGO"] == DBNull.Value)
                        {
                            ModelState.AddModelError("", "Número de empleado no válido");
                            return View(model);
                        }

                        string numeroEmpleado = row["CB_CODIGO"].ToString();
                        string nombreUsuario = row["NOMBRE"].ToString();
                        
                        // Verificar si es administrador
                        bool esAdmin = EsUsuarioAdministrador(numeroEmpleado);

                        // Si es administrador, validar contraseña desde la tabla
                        if (esAdmin)
                        {
                            if (!ValidarContraseñaAdminDesdeTabla(numeroEmpleado, AdminPassword))
                            {
                                TempData["Error"] = "Contraseña de administrador incorrecta";
                                return View(model);
                            }
                        }

                        // Obtener información adicional del usuario
                        var userInfo = GetUserAdditionalInfo(numeroEmpleado, esAdmin);

                        // Guardar en sesión
                        Session["NameUser"] = userInfo.NombreCompleto ?? nombreUsuario;
                        Session["PswUser"] = numeroEmpleado;
                        Session["UserDepartamento"] = userInfo.Departamento;
                        Session["UserDepartamentoId"] = userInfo.DepartamentoId;
                        Session["EsAdmin"] = esAdmin;
                        Session["AdminAutenticado"] = esAdmin ? "true" : "false";

                        // Redireccionar según tipo de usuario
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
                catch (System.Data.SqlClient.SqlException sqlEx)
                {
                    ModelState.AddModelError("", $"Error de conexión con la base de datos. Código: {sqlEx.Number}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error en el sistema: {ex.Message}");
                }
            }

            return View(model);
        }

        // Método para validar contraseña de administrador DESDE LA TABLA
        private bool ValidarContraseñaAdminDesdeTabla(string numeroEmpleado, string password)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ConexionEncuesta"].ConnectionString;
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // Verificar si existe la columna Password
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
                            // Si no tiene columna Password, no se puede validar
                            TempData["Error"] = "La tabla de administradores no está configurada correctamente";
                            return false;
                        }
                    }
                    
                    // Buscar la contraseña en la tabla
                    string query = @"SELECT Password FROM AdminUsers 
                                    WHERE Num_Emp = @NumEmpleado";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NumEmpleado", numeroEmpleado);
                        
                        var result = cmd.ExecuteScalar();
                        
                        if (result == null || result == DBNull.Value)
                        {
                            // Usuario admin no encontrado o sin contraseña
                            return false;
                        }
                        
                        string storedPassword = result.ToString();
                        
                        // Comparar contraseñas (case-sensitive)
                        return password == storedPassword;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al validar contraseña desde tabla: {ex.Message}");
                    return false;
                }
            }
        }

        // Método para obtener información adicional del usuario
        private (string NombreCompleto, string Departamento, string DepartamentoId)
            GetUserAdditionalInfo(string numeroEmpleado, bool esAdmin)
        {
            if (esAdmin)
            {
                return ("Administrador", "Administración", "0");
            }

            DataSet ds = new DataSet();
            string connectionString = ConfigurationManager.ConnectionStrings["ConexionUser"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@NumEmpleado", numeroEmpleado);

                    ds = SqlHelper.ExecuteDataset(conn, "SP_GetUserDepartment", parameters);

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables[0].Rows[0];
                        string nombre = row["NombreEmpleado"] != DBNull.Value ?
                            row["NombreEmpleado"].ToString() : null;
                        string depto = row["Departamento"] != DBNull.Value ?
                            row["Departamento"].ToString() : "Sin Departamento";
                        string deptoId = row["Id_Dpto"] != DBNull.Value ?
                            row["Id_Dpto"].ToString() : "0";

                        return (nombre, depto, deptoId);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error en GetUserAdditionalInfo: {ex.Message}");
                }
            }

            return (null, "Sin Departamento", "0");
        }

        public ActionResult LogOff()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Authentication", "Login");
        }
    }
}
