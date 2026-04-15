using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Carrito
    {
        private readonly CD_Carrito _objCapaDato = new CD_Carrito();

        public List<Carrito> Listar()
        {
            return _objCapaDato.Listar();
        }
    }
}