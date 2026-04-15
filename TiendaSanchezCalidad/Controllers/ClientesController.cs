using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class ClientesController : Controller
    {
        private readonly CN_Cliente _cliente = new CN_Cliente();

        private ActionResult ValidarSesion()
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            return null;
        }

        public ActionResult Index()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            return View(_cliente.Listar());
        }

        public ActionResult Crear()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string nombre, string apellido, string correo, string clave, bool reestablecer = false)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Cliente obj = new Cliente { Nombre = nombre, Apellido = apellido, Correo = correo, Clave = clave, Reestablecer = reestablecer };
            string mensaje;
            int id = _cliente.Registrar(obj, out mensaje);

            if (id > 0)
            {
                TempData["MensajeOk"] = "Cliente registrado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo registrar el cliente." : mensaje;
            return View(obj);
        }

        public ActionResult Editar(int id)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            Cliente cliente = _cliente.Listar().Find(x => x.IdCliente == id);
            if (cliente == null)
            {
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int idCliente, string nombre, string apellido, string correo, string clave, bool reestablecer = false)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Cliente obj = new Cliente { IdCliente = idCliente, Nombre = nombre, Apellido = apellido, Correo = correo, Clave = clave, Reestablecer = reestablecer };
            string mensaje;
            bool ok = _cliente.Editar(obj, out mensaje);

            if (ok)
            {
                TempData["MensajeOk"] = "Cliente actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo actualizar el cliente." : mensaje;
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int idCliente)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            string mensaje;
            bool ok = _cliente.Eliminar(idCliente, out mensaje);
            TempData[ok ? "MensajeOk" : "MensajeError"] = ok ? "Cliente eliminado correctamente." : (string.IsNullOrWhiteSpace(mensaje) ? "No se pudo eliminar el cliente." : mensaje);
            return RedirectToAction("Index");
        }
    }
}