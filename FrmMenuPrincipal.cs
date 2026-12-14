using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

namespace SistemaApicolaRoles
{
    public partial class FrmMenuPrincipal : Form
    {
        private int idUsuario;
        private int idRol;
        private string nombres;
        private string nombreRol;



        public FrmMenuPrincipal(int idUsuario, string nombres,
                           int idRol, string nombreRol)
        {
            InitializeComponent();

            this.idUsuario = idUsuario;
            this.nombres = nombres;
            this.idRol = idRol;
            this.nombreRol = nombreRol;

            lblUsuario.Text = "Usuario: " + nombres;
            lblRol.Text = "Rol: " + nombreRol;

            btnCosechas.Visible = true;
            btnEnvasado.Visible = true;
            ConfigurarPermisos();
        }
        private void ConfigurarPermisos()
        {
            // Rol 1: Campo y Cosecha
            if (idRol == 1)
            {
                btnCosechas.Visible = true;
                btnEnvasado.Visible = false;
            }

            // Rol 2: Inventario y Costos
            else if (idRol == 2)
            {
                btnCosechas.Visible = true;
                btnEnvasado.Visible = true;
            }

            // Rol 3: Elaboracion y Envasado
            else if (idRol == 3)
            {
                btnCosechas.Visible = false;
                btnEnvasado.Visible = true;
            }
        }


        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCosechas_Click(object sender, EventArgs e)
        {
            FrmCosechas formulario =
    new FrmCosechas(idUsuario, idRol);

            formulario.ShowDialog();
        }

        private void btnEnvasado_Click(object sender, EventArgs e)
        {
            FrmEnvasado formulario =
         new FrmEnvasado(idUsuario, idRol);

            formulario.ShowDialog();
        }
    }
}
