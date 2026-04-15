using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;

namespace TiendaSanchezCalidad.Controllers
{
    public class DatabaseController : Controller
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        // GET: Database/PoblarBD
        [HttpPost]
        public ActionResult PoblarBD()
        {
            // Verificar que solo administradores puedan ejecutar esto
            if (Session["UsuarioRol"] == null || Session["UsuarioRol"].ToString() != "Administrador")
            {
                TempData["MensajeError"] = "No tienes permisos de administrador para ejecutar esta acción.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                string scriptPath = Server.MapPath("~/App_Data/POBLACION_MASIVA_BD.sql");
                
                if (!System.IO.File.Exists(scriptPath))
                {
                    TempData["MensajeError"] = "No se encontró el script de población de BD.";
                    return RedirectToAction("Index", "Home");
                }

                string scriptContent = System.IO.File.ReadAllText(scriptPath);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Dividir el script por GO que esté en su propia línea (con regex)
                    // Esto evita dividir palabras que contengan "GO" en medio
                    string[] batches = Regex.Split(scriptContent, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                    int batchCount = 0;
                    foreach (string batch in batches)
                    {
                        // Limpiar el batch
                        string cleanBatch = batch.Trim();

                        // Remover líneas de PRINT para evitar errores
                        cleanBatch = Regex.Replace(cleanBatch, @"^\s*PRINT\s+.*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                        // Remover comentarios de línea completa
                        cleanBatch = Regex.Replace(cleanBatch, @"^\s*--.*$", "", RegexOptions.Multiline);

                        // Limpiar espacios en blanco excesivos
                        cleanBatch = cleanBatch.Trim();

                        // Solo ejecutar si hay contenido real
                        if (!string.IsNullOrWhiteSpace(cleanBatch))
                        {
                            try
                            {
                                using (SqlCommand cmd = new SqlCommand(cleanBatch, conn))
                                {
                                    cmd.CommandTimeout = 300; // 5 minutos timeout
                                    cmd.ExecuteNonQuery();
                                    batchCount++;
                                }
                            }
                            catch (Exception batchEx)
                            {
                                // Registrar qué batch falló para debugging
                                throw new Exception($"Error en batch #{batchCount + 1}: {batchEx.Message}");
                            }
                        }
                    }
                }

                TempData["MensajeOk"] = "Base de datos poblada exitosamente con datos masivos. 100 clientes, 200 productos, 50 ventas y más datos insertados.";
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = "Error al poblar la base de datos: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }

        // POST: Database/LimpiarBD
        [HttpPost]
        public ActionResult LimpiarBD()
        {
            // Verificar que solo administradores puedan ejecutar esto
            if (Session["UsuarioRol"] == null || Session["UsuarioRol"].ToString() != "Administrador")
            {
                TempData["MensajeError"] = "No tienes permisos de administrador para ejecutar esta acción.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Deshabilitar restricciones
                    string disableConstraints = @"
                        ALTER TABLE DETALLEVENTA NOCHECK CONSTRAINT ALL;
                        ALTER TABLE CARRITO NOCHECK CONSTRAINT ALL;
                        ALTER TABLE VENTA NOCHECK CONSTRAINT ALL;
                        ALTER TABLE PRODUCTO NOCHECK CONSTRAINT ALL;
                        ALTER TABLE DISTRITO NOCHECK CONSTRAINT ALL;
                        ALTER TABLE PROVINCIA NOCHECK CONSTRAINT ALL;
                    ";

                    using (SqlCommand cmd = new SqlCommand(disableConstraints, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Limpiar tablas
                    string cleanTables = @"
                        DELETE FROM DETALLEVENTA;
                        DELETE FROM CARRITO;
                        DELETE FROM VENTA;
                        DELETE FROM PRODUCTO;
                        DELETE FROM USUARIO;
                        DELETE FROM CLIENTE;
                        DELETE FROM DISTRITO;
                        DELETE FROM PROVINCIA;
                        DELETE FROM DEPARTAMENTO;
                        DELETE FROM MARCA;
                        DELETE FROM CATEGORIA;
                    ";

                    using (SqlCommand cmd = new SqlCommand(cleanTables, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Resetear identities
                    string resetIdentities = @"
                        DBCC CHECKIDENT ('DETALLEVENTA', RESEED, 0);
                        DBCC CHECKIDENT ('VENTA', RESEED, 0);
                        DBCC CHECKIDENT ('CARRITO', RESEED, 0);
                        DBCC CHECKIDENT ('PRODUCTO', RESEED, 0);
                        DBCC CHECKIDENT ('USUARIO', RESEED, 0);
                        DBCC CHECKIDENT ('CLIENTE', RESEED, 0);
                        DBCC CHECKIDENT ('MARCA', RESEED, 0);
                        DBCC CHECKIDENT ('CATEGORIA', RESEED, 0);
                    ";

                    using (SqlCommand cmd = new SqlCommand(resetIdentities, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Habilitar restricciones
                    string enableConstraints = @"
                        ALTER TABLE DETALLEVENTA CHECK CONSTRAINT ALL;
                        ALTER TABLE CARRITO CHECK CONSTRAINT ALL;
                        ALTER TABLE VENTA CHECK CONSTRAINT ALL;
                        ALTER TABLE PRODUCTO CHECK CONSTRAINT ALL;
                        ALTER TABLE DISTRITO CHECK CONSTRAINT ALL;
                        ALTER TABLE PROVINCIA CHECK CONSTRAINT ALL;
                    ";

                    using (SqlCommand cmd = new SqlCommand(enableConstraints, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Insertar usuario admin básico para no quedar sin acceso
                    string insertAdmin = @"
                        INSERT INTO DEPARTAMENTO (IdDepartamento, Descripcion) VALUES ('15', 'Lima');
                        INSERT INTO PROVINCIA (IdProvincia, Descripcion, IdDepartamento) VALUES ('1501', 'Lima', '15');
                        INSERT INTO DISTRITO (IdDistrito, Descripcion, IdProvincia, IdDepartamento) VALUES ('150101', 'Cercado de Lima', '1501', '15');
                        INSERT INTO USUARIO (Nombre, Apellido, Correo, Clave, Rol, Reestablecer, Activo)
                        VALUES ('Admin', 'Sistema', 'admin@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrador', 0, 1);
                    ";

                    using (SqlCommand cmd = new SqlCommand(insertAdmin, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["MensajeOk"] = "Base de datos limpiada exitosamente. Se ha creado un usuario administrador (admin@tienda.com / admin123).";
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = "Error al limpiar la base de datos: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }

        // POST: Database/EstadisticasBD
        [HttpPost]
        public JsonResult EstadisticasBD()
        {
            // Verificar que solo administradores puedan ejecutar esto
            if (Session["UsuarioRol"] == null || Session["UsuarioRol"].ToString() != "Administrador")
            {
                return Json(new { success = false, message = "No tienes permisos de administrador." });
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            (SELECT COUNT(*) FROM CATEGORIA) AS TotalCategorias,
                            (SELECT COUNT(*) FROM MARCA) AS TotalMarcas,
                            (SELECT COUNT(*) FROM PRODUCTO) AS TotalProductos,
                            (SELECT COUNT(*) FROM USUARIO) AS TotalUsuarios,
                            (SELECT COUNT(*) FROM CLIENTE) AS TotalClientes,
                            (SELECT COUNT(*) FROM VENTA) AS TotalVentas,
                            (SELECT COUNT(*) FROM DETALLEVENTA) AS TotalDetalles,
                            (SELECT COUNT(*) FROM CARRITO) AS TotalCarrito,
                            (SELECT COUNT(*) FROM DEPARTAMENTO) AS TotalDepartamentos,
                            (SELECT COUNT(*) FROM PROVINCIA) AS TotalProvincias,
                            (SELECT COUNT(*) FROM DISTRITO) AS TotalDistritos
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return Json(new
                                {
                                    success = true,
                                    data = new
                                    {
                                        categorias = reader.GetInt32(0),
                                        marcas = reader.GetInt32(1),
                                        productos = reader.GetInt32(2),
                                        usuarios = reader.GetInt32(3),
                                        clientes = reader.GetInt32(4),
                                        ventas = reader.GetInt32(5),
                                        detalles = reader.GetInt32(6),
                                        carrito = reader.GetInt32(7),
                                        departamentos = reader.GetInt32(8),
                                        provincias = reader.GetInt32(9),
                                        distritos = reader.GetInt32(10)
                                    }
                                });
                            }
                        }
                    }
                }

                return Json(new { success = false, message = "No se pudo obtener las estadísticas." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
