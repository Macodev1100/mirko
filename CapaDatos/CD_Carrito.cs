using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class CD_Carrito
    {
        public List<Carrito> Listar()
        {
            List<Carrito> lista = new List<Carrito>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        SELECT ca.IdCarrito, ca.Cantidad,
                               cl.IdCliente, cl.Nombre, cl.Apellido, cl.Correo,
                               p.IdProducto, p.Nombre AS NombreProducto, p.Precio
                        FROM CARRITO ca
                        INNER JOIN CLIENTE cl ON cl.IdCliente = ca.IdCliente
                        INNER JOIN PRODUCTO p ON p.IdProducto = ca.IdProducto";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int cantidad = Convert.ToInt32(dr["Cantidad"]);
                            decimal precio = Convert.ToDecimal(dr["Precio"]);

                            lista.Add(new Carrito
                            {
                                IdCarrito = Convert.ToInt32(dr["IdCarrito"]),
                                Cantidad = cantidad,
                                PrecioTotal = precio * cantidad,
                                Cliente = new Cliente
                                {
                                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                    Nombre = dr["Nombre"].ToString(),
                                    Apellido = dr["Apellido"].ToString(),
                                    Correo = dr["Correo"].ToString()
                                },
                                Producto = new Producto
                                {
                                    IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                    Nombre = dr["NombreProducto"].ToString(),
                                    Precio = precio
                                }
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<Carrito>();
            }

            return lista;
        }
    }
}