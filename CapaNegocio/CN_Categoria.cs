using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Categoria
    {
        private readonly CD_Categoria _objCapaDato = new CD_Categoria();

        public List<Categoria> Listar()
        {
            return _objCapaDato.Listar();
        }

        public int Registrar(Categoria obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || string.IsNullOrWhiteSpace(obj.Descripcion))
            {
                mensaje = "La descripción de la categoría es obligatoria.";
                return 0;
            }

            return _objCapaDato.Registrar(obj, out mensaje);
        }

        public bool Editar(Categoria obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || obj.IdCategoria <= 0 || string.IsNullOrWhiteSpace(obj.Descripcion))
            {
                mensaje = "La categoría no es válida.";
                return false;
            }

            return _objCapaDato.Editar(obj, out mensaje);
        }

        public bool Eliminar(int idCategoria, out string mensaje)
        {
            mensaje = string.Empty;
            if (idCategoria <= 0)
            {
                mensaje = "El identificador de categoría no es válido.";
                return false;
            }

            return _objCapaDato.Eliminar(idCategoria, out mensaje);
        }
    }
}