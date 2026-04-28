using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CapaDatos
{
    public class CD_Usuario
    {
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return lista;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = "SELECT IdUsuario, Nombre, Apellido, Correo, Rol, Reestablecer, Activo, FechaRegistro FROM USUARIO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = string.Empty,
                                Rol = dr["Rol"].ToString(),
                                Reestablecer = Convert.ToBoolean(dr["Reestablecer"]),
                                Activo = Convert.ToBoolean(dr["Activo"]),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch
            {
                lista = new List<Usuario>();
            }

            return lista;
        }

        public Usuario Validar(string correo, string clave)
        {
            Usuario usuario = null;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return usuario;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = @"
                        SELECT IdUsuario, Nombre, Apellido, Correo, Rol, Reestablecer, Activo, FechaRegistro
                        FROM USUARIO
                        WHERE Correo = @Correo AND Clave = @Clave AND Activo = 1";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Clave", CrearHashSha256(clave));

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = string.Empty,
                                Rol = dr["Rol"].ToString(),
                                Reestablecer = Convert.ToBoolean(dr["Reestablecer"]),
                                Activo = Convert.ToBoolean(dr["Activo"]),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            };
                        }
                    }
                }
            }
            catch
            {
                usuario = null;
            }

            return usuario;
        }

        public int Registrar(Usuario obj, out string mensaje)
        {
            int idGenerado = 0;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO USUARIO(Nombre, Apellido, Correo, Clave, Rol, Reestablecer, Activo) 
                                                       VALUES (@Nombre, @Apellido, @Correo, @Clave, @Rol, @Reestablecer, @Activo);
                                                       SELECT SCOPE_IDENTITY();", oconexion);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", obj.Apellido);
                    cmd.Parameters.AddWithValue("@Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@Clave", CrearHashSha256(obj.Clave));
                    cmd.Parameters.AddWithValue("@Rol", obj.Rol);
                    cmd.Parameters.AddWithValue("@Reestablecer", obj.Reestablecer);
                    cmd.Parameters.AddWithValue("@Activo", obj.Activo);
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

        public bool Editar(Usuario obj, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = string.IsNullOrWhiteSpace(obj.Clave)
                        ? @"UPDATE USUARIO 
                            SET Nombre = @Nombre,
                                Apellido = @Apellido,
                                Correo = @Correo,
                                Rol = @Rol,
                                Reestablecer = @Reestablecer,
                                Activo = @Activo
                            WHERE IdUsuario = @IdUsuario"
                        : @"UPDATE USUARIO 
                            SET Nombre = @Nombre,
                                Apellido = @Apellido,
                                Correo = @Correo,
                                Clave = @Clave,
                                Rol = @Rol,
                                Reestablecer = @Reestablecer,
                                Activo = @Activo
                            WHERE IdUsuario = @IdUsuario";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@IdUsuario", obj.IdUsuario);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", obj.Apellido);
                    cmd.Parameters.AddWithValue("@Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@Rol", obj.Rol);
                    cmd.Parameters.AddWithValue("@Reestablecer", obj.Reestablecer);
                    cmd.Parameters.AddWithValue("@Activo", obj.Activo);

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

        public bool Eliminar(int idUsuario, out string mensaje)
        {
            bool resultado = false;
            mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM USUARIO WHERE IdUsuario = @IdUsuario", oconexion);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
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

        public Usuario ObtenerPorId(int idUsuario)
        {
            Usuario usuario = null;

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return usuario;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    string query = "SELECT IdUsuario, Nombre, Apellido, Correo, Clave, Rol, Reestablecer, Activo, FechaRegistro FROM USUARIO WHERE IdUsuario = @IdUsuario";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.CommandType = System.Data.CommandType.Text;

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = dr["Clave"].ToString(),
                                Rol = dr["Rol"].ToString(),
                                Reestablecer = Convert.ToBoolean(dr["Reestablecer"]),
                                Activo = Convert.ToBoolean(dr["Activo"]),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            };
                        }
                    }
                }
            }
            catch
            {
                usuario = null;
            }

            return usuario;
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