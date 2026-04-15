using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CapaDatos
{
    public class CD_Cliente
    {
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = "SELECT IdCliente, Nombre, Apellido, Correo, Reestablecer, FechaRegistro FROM CLIENTE";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = string.Empty,
                                Reestablecer = Convert.ToBoolean(dr["Reestablecer"]),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<Cliente>();
            }

            return lista;
        }

        public int Registrar(Cliente obj, out string mensaje)
        {
            int idGenerado = 0;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO CLIENTE(Nombre, Apellido, Correo, Clave, Reestablecer)
                                                       VALUES (@Nombre, @Apellido, @Correo, @Clave, @Reestablecer);
                                                       SELECT SCOPE_IDENTITY();", oconexion);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", obj.Apellido);
                    cmd.Parameters.AddWithValue("@Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@Clave", CrearHashSha256(obj.Clave));
                    cmd.Parameters.AddWithValue("@Reestablecer", obj.Reestablecer);
                    oconexion.Open();
                    idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }

            return idGenerado;
        }

        public bool Editar(Cliente obj, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = string.IsNullOrWhiteSpace(obj.Clave)
                        ? @"UPDATE CLIENTE
                            SET Nombre = @Nombre,
                                Apellido = @Apellido,
                                Correo = @Correo,
                                Reestablecer = @Reestablecer
                            WHERE IdCliente = @IdCliente"
                        : @"UPDATE CLIENTE
                            SET Nombre = @Nombre,
                                Apellido = @Apellido,
                                Correo = @Correo,
                                Clave = @Clave,
                                Reestablecer = @Reestablecer
                            WHERE IdCliente = @IdCliente";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@IdCliente", obj.IdCliente);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", obj.Apellido);
                    cmd.Parameters.AddWithValue("@Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@Reestablecer", obj.Reestablecer);

                    if (!string.IsNullOrWhiteSpace(obj.Clave))
                    {
                        cmd.Parameters.AddWithValue("@Clave", CrearHashSha256(obj.Clave));
                    }

                    oconexion.Open();
                    resultado = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }

            return resultado;
        }

        public bool Eliminar(int idCliente, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM CLIENTE WHERE IdCliente = @IdCliente", oconexion);
                    cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                    oconexion.Open();
                    resultado = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }

            return resultado;
        }

        private string CrearHashSha256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto ?? string.Empty));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}