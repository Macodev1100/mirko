using CapaEntidad;
using CapaNegocio;
using System.Web.Mvc;

namespace TiendaSanchezCalidad.Controllers
{
    public class ProductosController : Controller
    {
        private readonly CN_Producto _producto = new CN_Producto();
        private readonly CN_Marca _marca = new CN_Marca();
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

            return View(_producto.Listar());
        }

        public ActionResult Crear()
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            CargarCombos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string nombre, string descripcion, int idMarca, int idCategoria, decimal precio, int stock, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Producto obj = new Producto
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Marca = new Marca { IdMarca = idMarca },
                Categoria = new Categoria { IdCategoria = idCategoria },
                Precio = precio,
                Stock = stock,
                Activo = activo
            };

            string mensaje;
            int idGenerado = _producto.Registrar(obj, out mensaje);

            if (idGenerado > 0)
            {
                TempData["MensajeOk"] = "Producto registrado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo registrar el producto." : mensaje;
            CargarCombos();
            return View();
        }

        public ActionResult Editar(int id)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Producto producto = _producto.Listar().Find(p => p.IdProducto == id);
            if (producto == null)
            {
                return RedirectToAction("Index");
            }

            CargarCombos(producto.Marca != null ? producto.Marca.IdMarca : 0, producto.Categoria != null ? producto.Categoria.IdCategoria : 0);
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int idProducto, string nombre, string descripcion, int idMarca, int idCategoria, decimal precio, int stock, bool activo = true)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            Producto obj = new Producto
            {
                IdProducto = idProducto,
                Nombre = nombre,
                Descripcion = descripcion,
                Marca = new Marca { IdMarca = idMarca },
                Categoria = new Categoria { IdCategoria = idCategoria },
                Precio = precio,
                Stock = stock,
                Activo = activo
            };

            string mensaje;
            bool resultado = _producto.Editar(obj, out mensaje);

            if (resultado)
            {
                TempData["MensajeOk"] = "Producto actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ViewBag.MensajeError = string.IsNullOrWhiteSpace(mensaje) ? "No se pudo actualizar el producto." : mensaje;
            CargarCombos(idMarca, idCategoria);
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int idProducto)
        {
            ActionResult acceso = ValidarSesion();
            if (acceso != null) return acceso;

            string mensaje;
            bool resultado = _producto.Eliminar(idProducto, out mensaje);
            TempData[resultado ? "MensajeOk" : "MensajeError"] = resultado ? "Producto eliminado correctamente." : (string.IsNullOrWhiteSpace(mensaje) ? "No se pudo eliminar el producto." : mensaje);
            return RedirectToAction("Index");
        }

        private void CargarCombos(int idMarcaSeleccionada = 0, int idCategoriaSeleccionada = 0)
        {
            ViewBag.Marcas = new SelectList(_marca.Listar(), "IdMarca", "Descripcion", idMarcaSeleccionada);
            ViewBag.Categorias = new SelectList(_categoria.Listar(), "IdCategoria", "Descripcion", idCategoriaSeleccionada);
        }
    }
}