using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly CN_Categoria _categoria = new CN_Categoria();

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
            return View(_categoria.Listar());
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
            int id = _categoria.Registrar(new Categoria { Descripcion = descripcion, Activo = activo }, out mensaje);
            if (id > 0)
            {
                TempData["MensajeOk"] = "Categoría registrada correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo registrar la categoría." : mensaje;
            return View();
        }

        public ActionResult Editar(int id)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            Categoria categoria = _categoria.Listar().Find(x => x.IdCategoria == id);
            if (categoria == null)
            {
                return RedirectToAction("Index");
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int idCategoria, string descripcion, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool ok = _categoria.Editar(new Categoria { IdCategoria = idCategoria, Descripcion = descripcion, Activo = activo }, out mensaje);
            if (ok)
            {
                TempData["MensajeOk"] = "Categoría actualizada correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo actualizar la categoría." : mensaje;
            return View(new Categoria { IdCategoria = idCategoria, Descripcion = descripcion, Activo = activo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int idCategoria)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool ok = _categoria.Eliminar(idCategoria, out mensaje);
            TempData[ok ? "MensajeOk" : "MensajeError"] = ok ? "Categoría eliminada correctamente." : (string.IsNullOrWhiteSpace(mensaje) ? "No se pudo eliminar la categoría." : mensaje);
            return RedirectToAction("Index");
        }
    }
}