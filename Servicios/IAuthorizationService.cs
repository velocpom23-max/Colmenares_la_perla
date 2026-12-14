using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaApicolaRoles.Servicios
{
    internal interface IAuthorizationService
    {
        bool TienePermiso(int idRol, string modulo);

        void RegistrarAccesoDenegado(
            int idUsuario,
            string modulo
        );
    }
}
