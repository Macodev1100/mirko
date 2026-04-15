using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaNegocio
{
    public class CN_Venta
    {
        private readonly CD_Venta _objCapaDato = new CD_Venta();

        public List<Venta> Listar()
        {
            return _objCapaDato.Listar();
        }

        public List<Venta> Listar(DateTime? fechaInicio, DateTime? fechaFin, string textoBusqueda)
        {
            List<Venta> lista = _objCapaDato.Listar();

            if (fechaInicio.HasValue)
            {
                lista = lista.Where(x => x.FechaVenta.Date >= fechaInicio.Value.Date).ToList();
            }

            if (fechaFin.HasValue)
            {
                lista = lista.Where(x => x.FechaVenta.Date <= fechaFin.Value.Date).ToList();
            }

            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                string filtro = textoBusqueda.Trim().ToLower();
                lista = lista.Where(x =>
                    (x.IdTransaccion ?? string.Empty).ToLower().Contains(filtro) ||
                    (x.Contacto ?? string.Empty).ToLower().Contains(filtro) ||
                    (x.Cliente != null ? (x.Cliente.Nombre + " " + x.Cliente.Apellido).ToLower() : string.Empty).Contains(filtro)
                ).ToList();
            }

            return lista.OrderByDescending(x => x.FechaVenta).ToList();
        }

        public List<DetalleVenta> ObtenerDetalle(int idVenta)
        {
            if (idVenta <= 0)
            {
                return new List<DetalleVenta>();
            }

            return _objCapaDato.ObtenerDetalle(idVenta);
        }
    }
}