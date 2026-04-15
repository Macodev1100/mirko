using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class CD_Venta
    {
        public List<Venta> Listar()
        {
            List<Venta> lista = new List<Venta>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        SELECT v.IdVenta, v.IdCliente, v.TotalProducto, v.MontoTotal, v.Contacto,
                               v.IdDistrito, v.Telefono, v.Direccion, v.FechaVenta, v.IdTransaccion,
                               c.Nombre, c.Apellido, c.Correo
                        FROM VENTA v
                        INNER JOIN CLIENTE c ON c.IdCliente = v.IdCliente";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Venta
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                TotalProducto = Convert.ToInt32(dr["TotalProducto"]),
                                MontoTotal = Convert.ToDecimal(dr["MontoTotal"]),
                                Contacto = dr["Contacto"].ToString(),
                                IdDistrito = dr["IdDistrito"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Direccion = dr["Direccion"].ToString(),
                                FechaVenta = Convert.ToDateTime(dr["FechaVenta"]),
                                FechaTexto = Convert.ToDateTime(dr["FechaVenta"]).ToString("dd/MM/yyyy HH:mm"),
                                IdTransaccion = dr["IdTransaccion"].ToString(),
                                Cliente = new Cliente
                                {
                                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                    Nombre = dr["Nombre"].ToString(),
                                    Apellido = dr["Apellido"].ToString(),
                                    Correo = dr["Correo"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<Venta>();
            }

            return lista;
        }

        public List<DetalleVenta> ObtenerDetalle(int idVenta)
        {
            List<DetalleVenta> lista = new List<DetalleVenta>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        SELECT dv.IdDetalleVenta, dv.IdVenta, dv.Cantidad, dv.Total,
                               p.IdProducto, p.Nombre, p.Precio
                        FROM DETALLEVENTA dv
                        INNER JOIN PRODUCTO p ON p.IdProducto = dv.IdProducto
                        WHERE dv.IdVenta = @IdVenta";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new DetalleVenta
                            {
                                IdDetalleVenta = Convert.ToInt32(dr["IdDetalleVenta"]),
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                Cantidad = Convert.ToInt32(dr["Cantidad"]),
                                Total = Convert.ToDecimal(dr["Total"]),
                                Producto = new Producto
                                {
                                    IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                    Nombre = dr["Nombre"].ToString(),
                                    Precio = Convert.ToDecimal(dr["Precio"])
                                }
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<DetalleVenta>();
            }

            return lista;
        }
    }
}