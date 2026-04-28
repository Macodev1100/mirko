using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly CN_Usuario _usuario = new CN_Usuario();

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
            return View(_usuario.Listar());
        }

        public ActionResult Crear()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string nombre, string apellido, string correo, string clave, string rol, bool reestablecer = false, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Usuario obj = new Usuario
            {
                Nombre = nombre,
                Apellido = apellido,
                Correo = correo,
                Clave = clave,
                Rol = rol,
                Reestablecer = reestablecer,
                Activo = activo
            };

            string mensaje;
            int id = _usuario.Registrar(obj, out mensaje);
            if (id > 0)
            {
                TempData["MensajeOk"] = "Usuario registrado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo registrar el usuario." : mensaje;
            return View(obj);
        }

        public ActionResult Editar(int id)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;
            Usuario usuario = _usuario.Listar().Find(x => x.IdUsuario == id);
            if (usuario == null)
            {
                return RedirectToAction("Index");
            }

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int idUsuario, string nombre, string apellido, string correo, string clave, string rol, bool reestablecer = false)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            // Obtener el usuario actual para preservar el estado Activo (OPTIMIZADO: consulta directa)
            Usuario usuarioActual = _usuario.ObtenerPorId(idUsuario);
            if (usuarioActual == null)
            {
                TempData["MensajeError"] = "Usuario no encontrado.";
                return RedirectToAction("Index");
            }

            Usuario obj = new Usuario
            {
                IdUsuario = idUsuario,
                Nombre = nombre,
                Apellido = apellido,
                Correo = correo,
                Clave = clave,
                Rol = rol,
                Reestablecer = reestablecer,
                Activo = usuarioActual.Activo  // Preservar el estado actual
            };

            string mensaje;
            bool ok = _usuario.Editar(obj, out mensaje);
            if (ok)
            {
                TempData["MensajeOk"] = "Usuario actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo actualizar el usuario." : mensaje;
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int idUsuario)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool ok = _usuario.Eliminar(idUsuario, out mensaje);
            TempData[ok ? "MensajeOk" : "MensajeError"] = ok ? "Usuario eliminado correctamente." : (string.IsNullOrWhiteSpace(mensaje) ? "No se pudo eliminar el usuario." : mensaje);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstado(int idUsuario, bool nuevoEstado)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            // Obtener el usuario (OPTIMIZADO: consulta directa)
            Usuario usuario = _usuario.ObtenerPorId(idUsuario);
            if (usuario == null)
            {
                TempData["MensajeError"] = "Usuario no encontrado.";
                return RedirectToAction("Index");
            }

            // Actualizar solo el estado
            usuario.Activo = nuevoEstado;

            string mensaje;
            bool ok = _usuario.Editar(usuario, out mensaje);

            if (ok)
            {
                string estadoTexto = nuevoEstado ? "activado" : "desactivado";
                TempData["MensajeOk"] = $"Usuario {usuario.Nombre} {usuario.Apellido} {estadoTexto} correctamente.";
            }
            else
            {
                TempData["MensajeError"] = string.IsNullOrWhiteSpace(mensaje) 
                    ? "No se pudo cambiar el estado del usuario." 
                    : mensaje;
            }

            return RedirectToAction("Index");
        }
    }
}