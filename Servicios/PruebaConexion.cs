using SistemaApicolaRoles.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaApicolaRoles.Servicios
{
    internal class PruebaConexion
    {
        public bool Probar()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();

                using (var cn = conexion.ObtenerConexion())
                {
                    cn.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
