using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SistemaApicolaRoles.Datos
{
    internal class ConexionBD
    {
        private readonly string cadenaConexion =
           "Server=localhost;Port=3306;Database=db_colmenares_la_perla;Uid=root;Pwd=;";

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}
