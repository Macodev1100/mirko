using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CapaNegocio
{
    public class CN_Cliente
    {
        private readonly CD_Cliente _objCapaDato = new CD_Cliente();

        public List<Cliente> Listar()
        {
            return _objCapaDato.Listar();
        }

        public int Registrar(Cliente obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || string.IsNullOrWhiteSpace(obj.Nombre) || string.IsNullOrWhiteSpace(obj.Correo) || string.IsNullOrWhiteSpace(obj.Clave))
            {
                mensaje = "Los datos del cliente son obligatorios.";
                return 0;
            }

            if (!Regex.IsMatch(obj.Correo ?? string.Empty, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensaje = "El correo del cliente no tiene un formato válido.";
                return 0;
            }

            if ((obj.Clave ?? string.Empty).Length < 8)
            {
                mensaje = "La clave del cliente debe tener al menos 8 caracteres.";
                return 0;
            }

            return _objCapaDato.Registrar(obj, out mensaje);
        }

        public bool Editar(Cliente obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj == null || obj.IdCliente <= 0 || string.IsNullOrWhiteSpace(obj.Nombre) || string.IsNullOrWhiteSpace(obj.Correo))
            {
                mensaje = "El cliente no es válido.";
                return false;
            }

            if (!Regex.IsMatch(obj.Correo ?? string.Empty, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensaje = "El correo del cliente no tiene un formato válido.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(obj.Clave) && (obj.Clave ?? string.Empty).Length < 8)
            {
                mensaje = "La clave del cliente debe tener al menos 8 caracteres.";
                return false;
            }

            return _objCapaDato.Editar(obj, out mensaje);
        }

        public bool Eliminar(int idCliente, out string mensaje)
        {
            mensaje = string.Empty;
            if (idCliente <= 0)
            {
                mensaje = "El identificador del cliente no es válido.";
                return false;
            }

            return _objCapaDato.Eliminar(idCliente, out mensaje);
        }
    }
}