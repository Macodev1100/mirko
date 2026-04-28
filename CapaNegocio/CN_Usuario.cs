using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CapaNegocio
{
    public class CN_Usuario
    {
        private readonly CD_Usuario _objCapaDato = new CD_Usuario();

        public List<Usuario> Listar()
        {
            return _objCapaDato.Listar();
        }

        public Usuario IniciarSesion(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave))
            {
                return null;
            }

            return _objCapaDato.Validar(correo.Trim(), clave.Trim());
        }

        public int Registrar(Usuario obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || string.IsNullOrWhiteSpace(obj.Nombre) || string.IsNullOrWhiteSpace(obj.Correo) || string.IsNullOrWhiteSpace(obj.Clave))
            {
                mensaje = "Los datos del usuario son obligatorios.";
                return 0;
            }

            if (!Regex.IsMatch(obj.Correo ?? string.Empty, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensaje = "El correo del usuario no tiene un formato válido.";
                return 0;
            }

            if ((obj.Clave ?? string.Empty).Length < 8)
            {
                mensaje = "La clave del usuario debe tener al menos 8 caracteres.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(obj.Rol))
            {
                obj.Rol = "Vendedor";
            }

            return _objCapaDato.Registrar(obj, out mensaje);
        }

        public bool Editar(Usuario obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || obj.IdUsuario <= 0 || string.IsNullOrWhiteSpace(obj.Nombre) || string.IsNullOrWhiteSpace(obj.Correo))
            {
                mensaje = "El usuario no es válido.";
                return false;
            }

            if (!Regex.IsMatch(obj.Correo ?? string.Empty, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensaje = "El correo del usuario no tiene un formato válido.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(obj.Clave) && (obj.Clave ?? string.Empty).Length < 8)
            {
                mensaje = "La clave del usuario debe tener al menos 8 caracteres.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.Rol))
            {
                obj.Rol = "Vendedor";
            }

            return _objCapaDato.Editar(obj, out mensaje);
        }

        public bool Eliminar(int idUsuario, out string mensaje)
        {
            mensaje = string.Empty;
            if (idUsuario <= 0)
            {
                mensaje = "El identificador del usuario no es válido.";
                return false;
            }

            return _objCapaDato.Eliminar(idUsuario, out mensaje);
        }

        public Usuario ObtenerPorId(int idUsuario)
        {
            return _objCapaDato.ObtenerPorId(idUsuario);
        }
    }
}