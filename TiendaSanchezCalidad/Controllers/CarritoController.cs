using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class CarritoController : Controller
    {
        private readonly CN_Carrito _carrito = new CN_Carrito();

        public ActionResult Index()
        {
            if (Session["UsuarioCorreo"] == null)
            {
                return RedirectToAction("Login", "Acceso");
            }

            return View(_carrito.Listar());
        }
    }
}