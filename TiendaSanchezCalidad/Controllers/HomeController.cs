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
                ViewBag.TotalProductos = new CN_Producto().Listar().Count;
                ViewBag.TotalCategorias = new CN_Categoria().Listar().Count;
                ViewBag.TotalMarcas = new CN_Marca().Listar().Count;
                ViewBag.TotalUsuarios = new CN_Usuario().Listar().Count;
                ViewBag.TotalClientes = new CN_Cliente().Listar().Count;
                ViewBag.TotalVentas = new CN_Venta().Listar().Count;
                var ventas = new CN_Venta().Listar();
                ViewBag.TotalCarrito = new CN_Carrito().Listar().Sum(x => x.Cantidad);
                ViewBag.MontoVendido = ventas.Sum(x => x.MontoTotal);
                ViewBag.ChartLabels = JsonConvert.SerializeObject(new[] { "Productos", "Clientes", "Ventas", "Usuarios" });
                ViewBag.ChartValues = JsonConvert.SerializeObject(new[] { ViewBag.TotalProductos, ViewBag.TotalClientes, ViewBag.TotalVentas, ViewBag.TotalUsuarios });
                ViewBag.ChartVentasLabels = JsonConvert.SerializeObject(ventas.Take(5).Select(x => x.IdTransaccion).ToArray());
                ViewBag.ChartVentasValues = JsonConvert.SerializeObject(ventas.Take(5).Select(x => x.MontoTotal).ToArray());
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