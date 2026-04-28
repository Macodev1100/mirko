using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Producto
    {
        private readonly CD_Producto _objCapaDato = new CD_Producto();

        public List<Producto> Listar()
        {
            return _objCapaDato.Listar();
        }

        public int Registrar(Producto obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "El producto es requerido.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(obj.Nombre))
            {
                mensaje = "El nombre del producto es obligatorio.";
                return 0;
            }

            if (obj.Marca == null || obj.Marca.IdMarca <= 0)
            {
                mensaje = "La marca del producto es obligatoria.";
                return 0;
            }

            if (obj.Categoria == null || obj.Categoria.IdCategoria <= 0)
            {
                mensaje = "La categoría del producto es obligatoria.";
                return 0;
            }

            if (obj.Precio < 0)
            {
                mensaje = "El precio no puede ser negativo.";
                return 0;
            }

            if (obj.Stock < 0)
            {
                mensaje = "El stock no puede ser negativo.";
                return 0;
            }

            return _objCapaDato.Registrar(obj, out mensaje);
        }

        public bool Editar(Producto obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null || obj.IdProducto <= 0)
            {
                mensaje = "El producto a editar no es válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.Nombre))
            {
                mensaje = "El nombre del producto es obligatorio.";
                return false;
            }

            if (obj.Marca == null || obj.Marca.IdMarca <= 0)
            {
                mensaje = "La marca del producto es obligatoria.";
                return false;
            }

            if (obj.Categoria == null || obj.Categoria.IdCategoria <= 0)
            {
                mensaje = "La categoría del producto es obligatoria.";
                return false;
            }

            if (obj.Precio < 0)
            {
                mensaje = "El precio no puede ser negativo.";
                return false;
            }

            if (obj.Stock < 0)
            {
                mensaje = "El stock no puede ser negativo.";
                return false;
            }

            return _objCapaDato.Editar(obj, out mensaje);
        }

        public bool Eliminar(int idProducto, out string mensaje)
        {
            mensaje = string.Empty;

            if (idProducto <= 0)
            {
                mensaje = "El identificador del producto no es válido.";
                return false;
            }

            return _objCapaDato.Eliminar(idProducto, out mensaje);
        }

        public int Contar()
        {
            return _objCapaDato.Contar();
        }
    }
}