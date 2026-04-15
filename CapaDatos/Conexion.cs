using System.Configuration;

namespace CapaDatos
{
    public static class Conexion
    {
        public static string CN
        {
            get
            {
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["cn"];
                return setting != null ? setting.ConnectionString : string.Empty;
            }
        }
    }
}