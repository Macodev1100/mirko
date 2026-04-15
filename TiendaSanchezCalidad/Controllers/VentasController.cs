using CapaNegocio;
using System;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class VentasController : Controller
    {
        private readonly CN_Venta _venta = new CN_Venta();

        public ActionResult Index(DateTime? fechaInicio, DateTime? fechaFin, string buscar)
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            var lista = _venta.Listar(fechaInicio, fechaFin, buscar);
            ViewBag.FechaInicio = fechaInicio.HasValue ? fechaInicio.Value.ToString("yyyy-MM-dd") : string.Empty;
            ViewBag.FechaFin = fechaFin.HasValue ? fechaFin.Value.ToString("yyyy-MM-dd") : string.Empty;
            ViewBag.Buscar = buscar;
            ViewBag.TotalFiltrado = lista.Count;
            ViewBag.MontoFiltrado = lista.Sum(x => x.MontoTotal);

            return View(lista);
        }

        public FileResult ExportarCsv(DateTime? fechaInicio, DateTime? fechaFin, string buscar)
        {
            var lista = _venta.Listar(fechaInicio, fechaFin, buscar);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("IdVenta,Cliente,MontoTotal,IdTransaccion,FechaVenta");

            foreach (var item in lista)
            {
                string cliente = item.Cliente != null ? (item.Cliente.Nombre + " " + item.Cliente.Apellido) : string.Empty;
                sb.AppendLine(string.Format("{0},\"{1}\",{2},\"{3}\",\"{4}\"", item.IdVenta, cliente, item.MontoTotal, item.IdTransaccion, item.FechaTexto));
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "reporte_ventas.csv");
        }

        public ActionResult Detalle(int id)
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            ViewBag.IdVenta = id;
            return View(_venta.ObtenerDetalle(id));
        }

        public ActionResult Imprimir(int id)
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            ViewBag.IdVenta = id;
            return View(_venta.ObtenerDetalle(id));
        }
    }
}