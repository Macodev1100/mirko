using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Marca
    {
        private readonly CD_Marca _objCapaDato = new CD_Marca();

        public List<Marca> Listar()
        {
            return _objCapaDato.Listar();
        }

        public int Registrar(Marca obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || string.IsNullOrWhiteSpace(obj.Descripcion))
            {
                mensaje = "La descripción de la marca es obligatoria.";
                return 0;
            }

            return _objCapaDato.Registrar(obj, out mensaje);
        }

        public bool Editar(Marca obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || obj.IdMarca <= 0 || string.IsNullOrWhiteSpace(obj.Descripcion))
            {
                mensaje = "La marca no es válida.";
                return false;
            }

            return _objCapaDato.Editar(obj, out mensaje);
        }

        public bool Eliminar(int idMarca, out string mensaje)
        {
            mensaje = string.Empty;
            if (idMarca <= 0)
            {
                mensaje = "El identificador de marca no es válido.";
                return false;
            }

            return _objCapaDato.Eliminar(idMarca, out mensaje);
        }
    }
}