using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class MarcasController : Controller
    {
        private readonly CN_Marca _marca = new CN_Marca();

        private ActionResult ValidarSesion()
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            if ((Session["UsuarioRol"] ?? string.Empty).ToString() != "Administrador")
            {
                TempData["MensajeError"] = "No tienes permisos de administrador para entrar a este módulo.";
                return RedirectToAction("Index", "Home");
            }

            return null;
        }

        public ActionResult Index()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            return View(_marca.Listar());
        }

        public ActionResult Crear()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string descripcion, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            int id = _marca.Registrar(new Marca { Descripcion = descripcion, Activo = activo }, out mensaje);
            if (id > 0)
            {
                TempData["MensajeOk"] = "Marca registrada correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo registrar la marca." : mensaje;
            return View();
        }

        public ActionResult Editar(int id)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            Marca marca = _marca.Listar().Find(x => x.IdMarca == id);
            if (marca == null)
            {
                return RedirectToAction("Index");
            }

            return View(marca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int idMarca, string descripcion, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool ok = _marca.Editar(new Marca { IdMarca = idMarca, Descripcion = descripcion, Activo = activo }, out mensaje);
            if (ok)
            {
                TempData["MensajeOk"] = "Marca actualizada correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo actualizar la marca." : mensaje;
            return View(new Marca { IdMarca = idMarca, Descripcion = descripcion, Activo = activo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int idMarca)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool ok = _marca.Eliminar(idMarca, out mensaje);
            TempData[ok ? "MensajeOk" : "MensajeError"] = ok ? "Marca eliminada correctamente." : (string.IsNullOrWhiteSpace(mensaje) ? "No se pudo eliminar la marca." : mensaje);
            return RedirectToAction("Index");
        }
    }
}