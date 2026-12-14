using MySql.Data.MySqlClient;
using SistemaApicolaRoles.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Security.Cryptography;


namespace SistemaApicolaRoles.Servicios
{
    internal class AuthService
    {
        public bool IniciarSesion(
           string usuario,
           string clave,
           out int idUsuario,
           out string nombres,
           out int idRol,
           out string nombreRol)
        {
            idUsuario = 0;
            nombres = "";
            idRol = 0;
            nombreRol = "";

            string hash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(clave))
            ).ToLowerInvariant();

            string sql = @"
                SELECT u.id_usuario, u.nombres, u.id_rol, r.nombre_rol
                FROM usuarios u
                INNER JOIN roles r ON u.id_rol = r.id_rol
                WHERE u.usuario_login = @usuario
                  AND u.clave_hash = @hash
                  AND u.estado = 'ACTIVO'
                LIMIT 1;";

            try
            {
                ConexionBD conexion = new ConexionBD();

                using (var cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@hash", hash);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                idUsuario = Convert.ToInt32(reader["id_usuario"]);
                                nombres = reader["nombres"].ToString()!;
                                idRol = Convert.ToInt32(reader["id_rol"]);
                                nombreRol = reader["nombre_rol"].ToString()!;

                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al iniciar sesión: " + ex.Message);
            }

            return false;
        }
    }
}
