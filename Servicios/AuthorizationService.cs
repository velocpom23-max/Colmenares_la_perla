using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using MySql.Data.MySqlClient;
using SistemaApicolaRoles.Datos;

namespace SistemaApicolaRoles.Servicios
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly ConexionBD conexion = new ConexionBD();

        public bool TienePermiso(int idRol, string modulo)
        {
            if (modulo == "Cosechas")
                return idRol == 1 || idRol == 2;

            if (modulo == "Envasado")
                return idRol == 2 || idRol == 3;

            return false;
        }

        public void RegistrarAccesoDenegado(
            int idUsuario,
            string modulo)
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"INSERT INTO accesos_denegados
                    (id_usuario, modulo, descripcion)
                    VALUES (@usuario, @modulo, @descripcion)";

                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@usuario", idUsuario);
                    cmd.Parameters.AddWithValue("@modulo", modulo);
                    cmd.Parameters.AddWithValue(
                        "@descripcion",
                        "Intento de acceso sin autorización"
                    );

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
