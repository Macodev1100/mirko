using CapaNegocio;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            try
            {
                // UNA SOLA CONSULTA optimizada en lugar de 8 consultas separadas
                var stats = new CN_Estadisticas().ObtenerEstadisticasDashboard();

                ViewBag.TotalProductos = stats.TotalProductos;
                ViewBag.TotalCategorias = stats.TotalCategorias;
                ViewBag.TotalMarcas = stats.TotalMarcas;
                ViewBag.TotalUsuarios = stats.TotalUsuarios;
                ViewBag.TotalClientes = stats.TotalClientes;
                ViewBag.TotalVentas = stats.TotalVentas;
                ViewBag.TotalCarrito = stats.TotalCarrito;
                ViewBag.MontoVendido = stats.MontoTotalVendido;

                // Datos para gráficos
                ViewBag.ChartLabels = JsonConvert.SerializeObject(new[] { "Productos", "Clientes", "Ventas", "Usuarios" });
                ViewBag.ChartValues = JsonConvert.SerializeObject(new[] { stats.TotalProductos, stats.TotalClientes, stats.TotalVentas, stats.TotalUsuarios });

                // Solo obtener últimas 5 ventas para el gráfico (si es necesario)
                var ventasRecientes = new CN_Venta().Listar().Take(5).ToList();
                ViewBag.ChartVentasLabels = JsonConvert.SerializeObject(ventasRecientes.Select(x => x.IdTransaccion).ToArray());
                ViewBag.ChartVentasValues = JsonConvert.SerializeObject(ventasRecientes.Select(x => x.MontoTotal).ToArray());

                ViewBag.EstadoConexion = "Sistema operativo y conectado a la estructura de datos";
            }
            catch
            {
                ViewBag.TotalProductos = 0;
                ViewBag.TotalCategorias = 0;
                ViewBag.TotalMarcas = 0;
                ViewBag.TotalUsuarios = 0;
                ViewBag.TotalClientes = 0;
                ViewBag.TotalVentas = 0;
                ViewBag.TotalCarrito = 0;
                ViewBag.MontoVendido = 0;
                ViewBag.ChartLabels = "[]";
                ViewBag.ChartValues = "[]";
                ViewBag.ChartVentasLabels = "[]";
                ViewBag.ChartVentasValues = "[]";
                ViewBag.EstadoConexion = "La estructura está lista; falta validar la conexión física a SQL Server";
            }

            return View();
        }
    }
}