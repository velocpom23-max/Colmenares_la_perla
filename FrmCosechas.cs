using MySql.Data.MySqlClient;
using SistemaApicolaRoles.Datos;
using SistemaApicolaRoles.Servicios;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;



namespace SistemaApicolaRoles
{
    public partial class FrmCosechas : Form
    {
        private readonly ConexionBD conexion = new ConexionBD();

        private int idCosecha = 0;
        private int idUsuario;
        private int idRol;
        private readonly IAuthorizationService autorizacion =
            new AuthorizationService();
      
        public FrmCosechas(int idUsuario, int idRol)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.idRol = idRol;

            Load += FrmCosechas_Load;
        }

        private void FrmCosechas_Load(object sender, EventArgs e)
        {
            if (!autorizacion.TienePermiso(idRol, "Cosechas"))
            {
                autorizacion.RegistrarAccesoDenegado(
                    idUsuario, "Cosechas");

                MessageBox.Show(
                    "No tienes permiso para acceder a Cosechas.");

                Close();
                return;
            }

            CargarLotes();
            CargarUsuarios();
            CargarEstados();
            CargarCosechas();

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvCosechas.CellClick += dgvCosechas_CellContentClick;
        }
        private void CargarLotes()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = "SELECT id_lote_apiario, codigo_sector FROM lotes_apiario";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbLoteApiario.DataSource = dt;
                cmbLoteApiario.DisplayMember = "codigo_sector";
                cmbLoteApiario.ValueMember = "id_lote_apiario";
                cmbLoteApiario.SelectedIndex = -1;
            }
        }
        private void CargarUsuarios()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT id_usuario, nombres
                               FROM usuarios
                               WHERE id_rol = 1
                               AND estado = 'ACTIVO'";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUsuarioCampo.DataSource = dt;
                cmbUsuarioCampo.DisplayMember = "nombres";
                cmbUsuarioCampo.ValueMember = "id_usuario";
                cmbUsuarioCampo.SelectedIndex = -1;
            }
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("PENDIENTE");
            cmbEstado.Items.Add("EN_PROCESO");
            cmbEstado.Items.Add("FILTRADO");
            cmbEstado.SelectedIndex = -1;
        }

        private void CargarCosechas()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT
                    c.id_cosecha,
                    c.codigo_cosecha,
                    l.codigo_sector,
                    u.nombres,
                    c.fecha_cosecha,
                    c.peso_kilos_bruto,
                    c.litros_disponibles,
                    c.tachos_20l_usados,
                    c.tipo_floracion,
                    c.estado_filtrado
                    FROM cosechas c
                    INNER JOIN lotes_apiario l
                    ON c.id_lote_apiario = l.id_lote_apiario
                    INNER JOIN usuarios u
                    ON c.id_usuario_campo = u.id_usuario";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCosechas.DataSource = dt;
            }
        }
      

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"INSERT INTO cosechas
                    (codigo_cosecha, id_lote_apiario, id_usuario_campo,
                    fecha_cosecha, peso_kilos_bruto, litros_disponibles,
                    tachos_20l_usados, tipo_floracion, estado_filtrado)
                    VALUES
                    (@codigo, @lote, @usuario, @fecha, @peso,
                    @litros, @tachos, @floracion, @estado)";

                MySqlCommand cmd = new MySqlCommand(sql, cn);

                AgregarParametros(cmd);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cosecha guardada correctamente.");
            CargarCosechas();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCosecha == 0)
            {
                MessageBox.Show("Selecciona una cosecha de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar esta cosecha?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string sql = "DELETE FROM cosechas WHERE id_cosecha = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@id", idCosecha);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cosecha eliminada correctamente.");
                CargarCosechas();
                Limpiar();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCosecha == 0)
            {
                MessageBox.Show("Selecciona una cosecha de la tabla.");
                return;
            }

            if (!ValidarDatos())
                return;

            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"UPDATE cosechas SET
                    codigo_cosecha = @codigo,
                    id_lote_apiario = @lote,
                    id_usuario_campo = @usuario,
                    fecha_cosecha = @fecha,
                    peso_kilos_bruto = @peso,
                    litros_disponibles = @litros,
                    tachos_20l_usados = @tachos,
                    tipo_floracion = @floracion,
                    estado_filtrado = @estado
                    WHERE id_cosecha = @id";

                MySqlCommand cmd = new MySqlCommand(sql, cn);

                AgregarParametros(cmd);
                cmd.Parameters.AddWithValue("@id", idCosecha);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cosecha actualizada correctamente.");
            CargarCosechas();
            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idCosecha = 0;

            txtCodigo.Clear();
            cmbLoteApiario.SelectedIndex = -1;
            cmbUsuarioCampo.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtPeso.Clear();
            txtLitros.Clear();
            txtTachos.Clear();
            txtFloracion.Clear();
            cmbEstado.SelectedIndex = -1;

            dgvCosechas.ClearSelection();
        }

        private void dgvCosechas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvCosechas.Rows[e.RowIndex];

            idCosecha = Convert.ToInt32(fila.Cells["id_cosecha"].Value);

            txtCodigo.Text = fila.Cells["codigo_cosecha"].Value.ToString();

            cmbLoteApiario.Text = fila.Cells["codigo_sector"].Value.ToString();
            cmbUsuarioCampo.Text = fila.Cells["nombres"].Value.ToString();

            dtpFecha.Value = Convert.ToDateTime(fila.Cells["fecha_cosecha"].Value);

            txtPeso.Text = fila.Cells["peso_kilos_bruto"].Value.ToString();
            txtLitros.Text = fila.Cells["litros_disponibles"].Value.ToString();
            txtTachos.Text = fila.Cells["tachos_20l_usados"].Value.ToString();
            txtFloracion.Text = fila.Cells["tipo_floracion"].Value.ToString();

            cmbEstado.Text = fila.Cells["estado_filtrado"].Value.ToString();
        }

        private void AgregarParametros(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
            cmd.Parameters.AddWithValue("@lote", cmbLoteApiario.SelectedValue);
            cmd.Parameters.AddWithValue("@usuario", cmbUsuarioCampo.SelectedValue);
            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);
            cmd.Parameters.AddWithValue("@peso", decimal.Parse(txtPeso.Text));
            cmd.Parameters.AddWithValue("@litros", decimal.Parse(txtLitros.Text));
            cmd.Parameters.AddWithValue("@tachos", int.Parse(txtTachos.Text));
            cmd.Parameters.AddWithValue("@floracion", txtFloracion.Text.Trim());
            cmd.Parameters.AddWithValue("@estado", cmbEstado.Text);
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                cmbLoteApiario.SelectedIndex == -1 ||
                cmbUsuarioCampo.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtPeso.Text) ||
                string.IsNullOrWhiteSpace(txtLitros.Text) ||
                string.IsNullOrWhiteSpace(txtTachos.Text) ||
                string.IsNullOrWhiteSpace(txtFloracion.Text) ||
                cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Completa todos los campos.");
                return false;
            }

            if (!decimal.TryParse(txtPeso.Text, out decimal peso) ||
                !decimal.TryParse(txtLitros.Text, out decimal litros) ||
                !int.TryParse(txtTachos.Text, out int tachos) ||
                peso <= 0 || litros < 0 || tachos < 0)
            {
                MessageBox.Show("Revisa los valores numéricos ingresados.");
                return false;
            }

            return true;
        }
    }
}
