using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class CD_Producto
    {
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        SELECT p.IdProducto, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.RutaImagen,
                               p.NombreImagen, p.Activo, p.FechaRegistro,
                               m.IdMarca, m.Descripcion AS DescripcionMarca,
                               c.IdCategoria, c.Descripcion AS DescripcionCategoria
                        FROM PRODUCTO p
                        INNER JOIN MARCA m ON m.IdMarca = p.IdMarca
                        INNER JOIN CATEGORIA c ON c.IdCategoria = p.IdCategoria";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = System.Data.CommandType.Text;

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Producto
                            {
                                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Marca = new Marca
                                {
                                    IdMarca = Convert.ToInt32(dr["IdMarca"]),
                                    Descripcion = dr["DescripcionMarca"].ToString()
                                },
                                Categoria = new Categoria
                                {
                                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                                    Descripcion = dr["DescripcionCategoria"].ToString()
                                },
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Stock = Convert.ToInt32(dr["Stock"]),
                                RutaImagen = dr["RutaImagen"] == DBNull.Value ? string.Empty : dr["RutaImagen"].ToString(),
                                NombreImagen = dr["NombreImagen"] == DBNull.Value ? string.Empty : dr["NombreImagen"].ToString(),
                                Activo = Convert.ToBoolean(dr["Activo"]),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<Producto>();
            }

            return lista;
        }

        public int Registrar(Producto obj, out string mensaje)
        {
            int idAutogenerado = 0;
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                mensaje = "No se encontró la cadena de conexión.";
                return idAutogenerado;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        INSERT INTO PRODUCTO(Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, RutaImagen, NombreImagen, Activo)
                        VALUES(@Nombre, @Descripcion, @IdMarca, @IdCategoria, @Precio, @Stock, @RutaImagen, @NombreImagen, @Activo);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                    cmd.Parameters.AddWithValue("@IdMarca", obj.Marca.IdMarca);
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.Categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("@Precio", obj.Precio);
                    cmd.Parameters.AddWithValue("@Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("@RutaImagen", string.IsNullOrWhiteSpace(obj.RutaImagen) ? (object)DBNull.Value : obj.RutaImagen);
                    cmd.Parameters.AddWithValue("@NombreImagen", string.IsNullOrWhiteSpace(obj.NombreImagen) ? (object)DBNull.Value : obj.NombreImagen);
                    cmd.Parameters.AddWithValue("@Activo", obj.Activo);

                    oconexion.Open();
                    idAutogenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                idAutogenerado = 0;
                mensaje = ex.Message;
            }

            return idAutogenerado;
        }

        public bool Editar(Producto obj, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                mensaje = "No se encontró la cadena de conexión.";
                return resultado;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        UPDATE PRODUCTO
                        SET Nombre = @Nombre,
                            Descripcion = @Descripcion,
                            IdMarca = @IdMarca,
                            IdCategoria = @IdCategoria,
                            Precio = @Precio,
                            Stock = @Stock,
                            RutaImagen = @RutaImagen,
                            NombreImagen = @NombreImagen,
                            Activo = @Activo
                        WHERE IdProducto = @IdProducto";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@IdProducto", obj.IdProducto);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                    cmd.Parameters.AddWithValue("@IdMarca", obj.Marca.IdMarca);
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.Categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("@Precio", obj.Precio);
                    cmd.Parameters.AddWithValue("@Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("@RutaImagen", string.IsNullOrWhiteSpace(obj.RutaImagen) ? (object)DBNull.Value : obj.RutaImagen);
                    cmd.Parameters.AddWithValue("@NombreImagen", string.IsNullOrWhiteSpace(obj.NombreImagen) ? (object)DBNull.Value : obj.NombreImagen);
                    cmd.Parameters.AddWithValue("@Activo", obj.Activo);

                    oconexion.Open();
                    resultado = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                resultado = false;
                mensaje = ex.Message;
            }

            return resultado;
        }

        public bool Eliminar(int idProducto, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                mensaje = "No se encontró la cadena de conexión.";
                return resultado;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM PRODUCTO WHERE IdProducto = @IdProducto", oconexion);
                    cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                    oconexion.Open();
                    resultado = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                resultado = false;
                mensaje = ex.Message;
            }

            return resultado;
        }

        public int Contar()
        {
            int total = 0;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return total;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PRODUCTO", oconexion);
                    cmd.CommandType = System.Data.CommandType.Text;

                    oconexion.Open();
                    total = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                total = 0;
            }

            return total;
        }
    }
}