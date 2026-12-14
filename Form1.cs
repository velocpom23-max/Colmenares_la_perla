using SistemaApicolaRoles.Servicios;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;


namespace SistemaApicolaRoles
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            PruebaConexion prueba = new PruebaConexion();

            if (prueba.Probar())
            {
                MessageBox.Show("Conexion con MySQL exitosa",
                    "Correcto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se pudo conectar con MySQL",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            string clave = "Campo123";

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
                string hash = BitConverter.ToString(bytes).Replace("-", "").ToLower();

                MessageBox.Show(hash);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña");
                return;
            }

            try
            {
                AuthService servicio = new AuthService();

                int idUsuario;
                int idRol;
                string nombres;
                string nombreRol;

                bool correcto = servicio.IniciarSesion(
                    usuario,
                    clave,
                    out idUsuario,
                    out nombres,
                    out idRol,
                    out nombreRol
                );

                if (correcto)
                {
                    MessageBox.Show("Bienvenido " + nombres);

                    FrmMenuPrincipal menu = new FrmMenuPrincipal(
                    idUsuario, nombres, idRol, nombreRol);

                    menu.Show();
                    this.Hide();

                    menu.FormClosed += (s, args) =>
                    {
                        this.Show();
                    };
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
