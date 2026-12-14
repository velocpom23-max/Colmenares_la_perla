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
    public partial class FrmEnvasado : Form
    {
        private readonly ConexionBD conexion = new ConexionBD();
        private int idLoteEnvasado = 0;

        private int idUsuario;
        private int idRol;

        private readonly IAuthorizationService autorizacion =
            new AuthorizationService();
        public FrmEnvasado(int idUsuario, int idRol)
        {
            InitializeComponent();

            this.idUsuario = idUsuario;
            this.idRol = idRol;

            Load += FrmEnvasado_Load;
        }
        private void FrmEnvasado_Load(object sender, EventArgs e)
        {
            if (!autorizacion.TienePermiso(idRol, "Envasado"))
            {
                autorizacion.RegistrarAccesoDenegado(
                    idUsuario, "Envasado");

                MessageBox.Show(
                    "No tienes permiso para acceder a Envasado.");

                Close();
                return;
            }

            CargarCosechas();
            CargarPresentaciones();
            CargarUsuarios();
            CargarEnvasados();

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvEnvasado.CellClick += dgvEnvasado_CellContentClick;
        }
        private void CargarCosechas()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT id_cosecha, codigo_cosecha
                               FROM cosechas";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCosecha.DataSource = dt;
                cmbCosecha.DisplayMember = "codigo_cosecha";
                cmbCosecha.ValueMember = "id_cosecha";
                cmbCosecha.SelectedIndex = -1;
            }
        }

        private void CargarPresentaciones()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT id_presentacion, nombre_presentacion
                               FROM presentaciones_miel";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPresentacion.DataSource = dt;
                cmbPresentacion.DisplayMember = "nombre_presentacion";
                cmbPresentacion.ValueMember = "id_presentacion";
                cmbPresentacion.SelectedIndex = -1;
            }
        }

        private void CargarUsuarios()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT id_usuario, nombres
                               FROM usuarios
                               WHERE id_rol = 3
                               AND estado = 'ACTIVO'";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUsuario.DataSource = dt;
                cmbUsuario.DisplayMember = "nombres";
                cmbUsuario.ValueMember = "id_usuario";
                cmbUsuario.SelectedIndex = -1;
            }
        }

        private void CargarEnvasados()
        {
            using (MySqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT
                    e.id_lote_envasado,
                    e.codigo_lote_sanitario,
                    e.id_cosecha,
                    c.codigo_cosecha,
                    e.id_presentacion,
                    p.nombre_presentacion,
                    e.id_usuario_envasado,
                    u.nombres,
                    e.fecha_envasado,
                    e.fecha_caducidad,
                    e.envases_desinfectados,
                    e.cantidad_envasada,
                    e.stock_actual
                    FROM lotes_envasado e
                    INNER JOIN cosechas c
                    ON e.id_cosecha = c.id_cosecha
                    INNER JOIN presentaciones_miel p
                    ON e.id_presentacion = p.id_presentacion
                    INNER JOIN usuarios u
                    ON e.id_usuario_envasado = u.id_usuario";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvEnvasado.DataSource = dt;

                dgvEnvasado.Columns["id_lote_envasado"].Visible = false;
                dgvEnvasado.Columns["id_cosecha"].Visible = false;
                dgvEnvasado.Columns["id_presentacion"].Visible = false;
                dgvEnvasado.Columns["id_usuario_envasado"].Visible = false;

                dgvEnvasado.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
       

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string sql = @"INSERT INTO lotes_envasado
                    (
                        codigo_lote_sanitario,
                        id_cosecha,
                        id_presentacion,
                        id_usuario_envasado,
                        fecha_envasado,
                        fecha_caducidad,
                        envases_desinfectados,
                        cantidad_envasada,
                        stock_actual
                    )
                    VALUES
                    (
                        @codigo, @cosecha, @presentacion,
                        @usuario, @fecha, @caducidad,
                        @desinfectados, @cantidad, @stock
                    )";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    AgregarParametros(cmd);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lote de envasado registrado correctamente.");

                CargarEnvasados();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idLoteEnvasado == 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.");
                return;
            }

            if (!ValidarDatos())
                return;

            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string sql = @"UPDATE lotes_envasado SET
                        codigo_lote_sanitario = @codigo,
                        id_cosecha = @cosecha,
                        id_presentacion = @presentacion,
                        id_usuario_envasado = @usuario,
                        fecha_envasado = @fecha,
                        fecha_caducidad = @caducidad,
                        envases_desinfectados = @desinfectados,
                        cantidad_envasada = @cantidad,
                        stock_actual = @stock
                        WHERE id_lote_envasado = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);

                    AgregarParametros(cmd);
                    cmd.Parameters.AddWithValue("@id", idLoteEnvasado);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lote actualizado correctamente.");

                CargarEnvasados();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idLoteEnvasado == 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar este lote de envasado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection cn = conexion.ObtenerConexion())
                    {
                        cn.Open();

                        string sql = @"DELETE FROM lotes_envasado
                                       WHERE id_lote_envasado = @id";

                        MySqlCommand cmd = new MySqlCommand(sql, cn);
                        cmd.Parameters.AddWithValue("@id", idLoteEnvasado);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Lote eliminado correctamente.");

                    CargarEnvasados();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void dgvEnvasado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvEnvasado.Rows[e.RowIndex];

            idLoteEnvasado =
                Convert.ToInt32(fila.Cells["id_lote_envasado"].Value);

            txtCodigoSanitario.Text =
                fila.Cells["codigo_lote_sanitario"].Value.ToString();

            cmbCosecha.SelectedValue =
                fila.Cells["id_cosecha"].Value;

            cmbPresentacion.SelectedValue =
                fila.Cells["id_presentacion"].Value;

            cmbUsuario.SelectedValue =
                fila.Cells["id_usuario_envasado"].Value;

            dtpFechaEnvasado.Value =
                Convert.ToDateTime(fila.Cells["fecha_envasado"].Value);

            dtpFechaCaducidad.Value =
                Convert.ToDateTime(fila.Cells["fecha_caducidad"].Value);

            txtEnvasesDesinfectados.Text =
                fila.Cells["envases_desinfectados"].Value.ToString();

            txtCantidadEnvasada.Text =
                fila.Cells["cantidad_envasada"].Value.ToString();

            txtStockActual.Text =
                fila.Cells["stock_actual"].Value.ToString();
        }

        private void AgregarParametros(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue(
                "@codigo", txtCodigoSanitario.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@cosecha", cmbCosecha.SelectedValue);

            cmd.Parameters.AddWithValue(
                "@presentacion", cmbPresentacion.SelectedValue);

            cmd.Parameters.AddWithValue(
                "@usuario", cmbUsuario.SelectedValue);

            cmd.Parameters.AddWithValue(
                "@fecha", dtpFechaEnvasado.Value.Date);

            cmd.Parameters.AddWithValue(
                "@caducidad", dtpFechaCaducidad.Value.Date);

            cmd.Parameters.AddWithValue(
                "@desinfectados", int.Parse(txtEnvasesDesinfectados.Text));

            cmd.Parameters.AddWithValue(
                "@cantidad", int.Parse(txtCantidadEnvasada.Text));

            cmd.Parameters.AddWithValue(
                "@stock", int.Parse(txtStockActual.Text));
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoSanitario.Text) ||
                cmbCosecha.SelectedIndex == -1 ||
                cmbPresentacion.SelectedIndex == -1 ||
                cmbUsuario.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtEnvasesDesinfectados.Text) ||
                string.IsNullOrWhiteSpace(txtCantidadEnvasada.Text) ||
                string.IsNullOrWhiteSpace(txtStockActual.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return false;
            }

            if (!int.TryParse(txtEnvasesDesinfectados.Text, out int desinfectados) ||
                !int.TryParse(txtCantidadEnvasada.Text, out int cantidad) ||
                !int.TryParse(txtStockActual.Text, out int stock))
            {
                MessageBox.Show("Los campos numéricos deben contener números enteros.");
                return false;
            }

            if (desinfectados < 0 || cantidad <= 0 || stock < 0)
            {
                MessageBox.Show("Revisa las cantidades ingresadas.");
                return false;
            }

            if (dtpFechaCaducidad.Value.Date <= dtpFechaEnvasado.Value.Date)
            {
                MessageBox.Show("La fecha de caducidad debe ser posterior a la fecha de envasado.");
                return false;
            }

            return true;
        }

        private void Limpiar()
        {
            idLoteEnvasado = 0;

            txtCodigoSanitario.Clear();
            cmbCosecha.SelectedIndex = -1;
            cmbPresentacion.SelectedIndex = -1;
            cmbUsuario.SelectedIndex = -1;

            dtpFechaEnvasado.Value = DateTime.Today;
            dtpFechaCaducidad.Value = DateTime.Today.AddMonths(6);

            txtEnvasesDesinfectados.Clear();
            txtCantidadEnvasada.Clear();
            txtStockActual.Clear();

            dgvEnvasado.ClearSelection();
        }
    }
}
