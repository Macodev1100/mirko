using CapaEntidad;
using System;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class CD_Estadisticas
    {
        public DashboardStats ObtenerEstadisticasDashboard()
        {
            var stats = new DashboardStats();

            if (string.IsNullOrWhiteSpace(Conexion.CN))
            {
                return stats;
            }

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
                {
                    // UNA SOLA CONSULTA que obtiene todos los conteos
                    string query = @"
                        SELECT 
                            (SELECT COUNT(*) FROM PRODUCTO) AS TotalProductos,
                            (SELECT COUNT(*) FROM CATEGORIA) AS TotalCategorias,
                            (SELECT COUNT(*) FROM MARCA) AS TotalMarcas,
                            (SELECT COUNT(*) FROM USUARIO) AS TotalUsuarios,
                            (SELECT COUNT(*) FROM CLIENTE) AS TotalClientes,
                            (SELECT COUNT(*) FROM VENTA) AS TotalVentas,
                            (SELECT ISNULL(SUM(Cantidad), 0) FROM CARRITO) AS TotalCarrito,
                            (SELECT ISNULL(SUM(MontoTotal), 0) FROM VENTA) AS MontoTotalVendido";

                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandTimeout = 30;

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            stats.TotalProductos = Convert.ToInt32(dr["TotalProductos"]);
                            stats.TotalCategorias = Convert.ToInt32(dr["TotalCategorias"]);
                            stats.TotalMarcas = Convert.ToInt32(dr["TotalMarcas"]);
                            stats.TotalUsuarios = Convert.ToInt32(dr["TotalUsuarios"]);
                            stats.TotalClientes = Convert.ToInt32(dr["TotalClientes"]);
                            stats.TotalVentas = Convert.ToInt32(dr["TotalVentas"]);
                            stats.TotalCarrito = Convert.ToInt32(dr["TotalCarrito"]);
                            stats.MontoTotalVendido = Convert.ToDecimal(dr["MontoTotalVendido"]);
                        }
                    }
                }
            }
            catch
            {
                // Retorna valores por defecto en caso de error
            }

            return stats;
        }
    }
}
