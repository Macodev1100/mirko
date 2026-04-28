using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Estadisticas
    {
        private readonly CD_Estadisticas _objCapaDato = new CD_Estadisticas();

        public DashboardStats ObtenerEstadisticasDashboard()
        {
            return _objCapaDato.ObtenerEstadisticasDashboard();
        }
    }
}
