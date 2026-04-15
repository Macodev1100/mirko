using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;
using System.Web.Security;
using TiendaSanchezCalidad.Models;

namespace TiendaSanchezCalidad.Controllers
{
    public class AccesoController : Controller
    {
        [AllowAnonymous]
        public ActionResult Login()
        {
            if (Session["UsuarioCorreo"] != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Usuario usuario = new CN_Usuario().IniciarSesion(model.Correo, model.Clave);

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales inválidas o usuario inactivo.";
                return View(model);
            }

            Session.Clear();
            FormsAuthentication.SetAuthCookie(usuario.Correo, false);
            Session["UsuarioId"] = usuario.IdUsuario;
            Session["UsuarioNombre"] = usuario.Nombre + " " + usuario.Apellido;
            Session["UsuarioCorreo"] = usuario.Correo;
            Session["UsuarioRol"] = usuario.Rol;

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Acceso");
        }
    }
}