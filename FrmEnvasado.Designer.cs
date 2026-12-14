namespace SistemaApicolaRoles
{
    partial class FrmEnvasado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbUsuario = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnLimpiar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            dgvEnvasado = new DataGridView();
            txtStockActual = new TextBox();
            txtCantidadEnvasada = new TextBox();
            txtEnvasesDesinfectados = new TextBox();
            dtpFechaEnvasado = new DateTimePicker();
            cmbPresentacion = new ComboBox();
            cmbCosecha = new ComboBox();
            txtCodigoSanitario = new TextBox();
            label1 = new Label();
            dtpFechaCaducidad = new DateTimePicker();
            label7 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEnvasado).BeginInit();
            SuspendLayout();
            // 
            // cmbUsuario
            // 
            cmbUsuario.FormattingEnabled = true;
            cmbUsuario.Location = new Point(589, 457);
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(151, 28);
            cmbUsuario.TabIndex = 45;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(39, 405);
            label9.Name = "label9";
            label9.Size = new Size(135, 20);
            label9.TabIndex = 44;
            label9.Text = "Cantidad Envasada";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(402, 457);
            label8.Name = "label8";
            label8.Size = new Size(134, 20);
            label8.TabIndex = 43;
            label8.Text = "Usuario encargado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 457);
            label6.Name = "label6";
            label6.Size = new Size(91, 20);
            label6.TabIndex = 41;
            label6.Text = "Stock Actual";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 355);
            label5.Name = "label5";
            label5.Size = new Size(148, 20);
            label5.TabIndex = 40;
            label5.Text = "Envases desifectados";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 175);
            label4.Name = "label4";
            label4.Size = new Size(151, 20);
            label4.TabIndex = 39;
            label4.Text = "Presentacion de miel ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 122);
            label3.Name = "label3";
            label3.Size = new Size(144, 20);
            label3.TabIndex = 38;
            label3.Text = "Seleccionar Cosecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 61);
            label2.Name = "label2";
            label2.Size = new Size(109, 20);
            label2.TabIndex = 37;
            label2.Text = "Codigo de lote";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(375, 389);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 36;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(506, 319);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 35;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(506, 389);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 34;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(365, 319);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 33;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvEnvasado
            // 
            dgvEnvasado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnvasado.Location = new Point(402, 61);
            dgvEnvasado.Name = "dgvEnvasado";
            dgvEnvasado.RowHeadersWidth = 51;
            dgvEnvasado.Size = new Size(424, 220);
            dgvEnvasado.TabIndex = 32;
            dgvEnvasado.CellContentClick += dgvEnvasado_CellContentClick;
            // 
            // txtStockActual
            // 
            txtStockActual.Location = new Point(193, 450);
            txtStockActual.Name = "txtStockActual";
            txtStockActual.Size = new Size(125, 27);
            txtStockActual.TabIndex = 30;
            // 
            // txtCantidadEnvasada
            // 
            txtCantidadEnvasada.Location = new Point(193, 397);
            txtCantidadEnvasada.Name = "txtCantidadEnvasada";
            txtCantidadEnvasada.Size = new Size(125, 27);
            txtCantidadEnvasada.TabIndex = 29;
            // 
            // txtEnvasesDesinfectados
            // 
            txtEnvasesDesinfectados.Location = new Point(193, 352);
            txtEnvasesDesinfectados.Name = "txtEnvasesDesinfectados";
            txtEnvasesDesinfectados.Size = new Size(125, 27);
            txtEnvasesDesinfectados.TabIndex = 28;
            // 
            // dtpFechaEnvasado
            // 
            dtpFechaEnvasado.Location = new Point(42, 244);
            dtpFechaEnvasado.Name = "dtpFechaEnvasado";
            dtpFechaEnvasado.Size = new Size(250, 27);
            dtpFechaEnvasado.TabIndex = 27;
            // 
            // cmbPresentacion
            // 
            cmbPresentacion.FormattingEnabled = true;
            cmbPresentacion.Location = new Point(194, 172);
            cmbPresentacion.Name = "cmbPresentacion";
            cmbPresentacion.Size = new Size(151, 28);
            cmbPresentacion.TabIndex = 26;
            // 
            // cmbCosecha
            // 
            cmbCosecha.FormattingEnabled = true;
            cmbCosecha.Location = new Point(193, 119);
            cmbCosecha.Name = "cmbCosecha";
            cmbCosecha.Size = new Size(151, 28);
            cmbCosecha.TabIndex = 25;
            // 
            // txtCodigoSanitario
            // 
            txtCodigoSanitario.Location = new Point(197, 61);
            txtCodigoSanitario.Name = "txtCodigoSanitario";
            txtCodigoSanitario.Size = new Size(148, 27);
            txtCodigoSanitario.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(197, 13);
            label1.Name = "label1";
            label1.Size = new Size(177, 20);
            label1.TabIndex = 23;
            label1.Text = "GESTION DE ENVASADO ";
            // 
            // dtpFechaCaducidad
            // 
            dtpFechaCaducidad.Location = new Point(39, 302);
            dtpFechaCaducidad.Name = "dtpFechaCaducidad";
            dtpFechaCaducidad.Size = new Size(250, 27);
            dtpFechaCaducidad.TabIndex = 46;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(43, 207);
            label7.Name = "label7";
            label7.Size = new Size(135, 20);
            label7.TabIndex = 47;
            label7.Text = "Fecha de Envasado";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(39, 279);
            label10.Name = "label10";
            label10.Size = new Size(143, 20);
            label10.TabIndex = 48;
            label10.Text = "Fecha de Caducidad";
            // 
            // FrmEnvasado
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(835, 515);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(dtpFechaCaducidad);
            Controls.Add(cmbUsuario);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvEnvasado);
            Controls.Add(txtStockActual);
            Controls.Add(txtCantidadEnvasada);
            Controls.Add(txtEnvasesDesinfectados);
            Controls.Add(dtpFechaEnvasado);
            Controls.Add(cmbPresentacion);
            Controls.Add(cmbCosecha);
            Controls.Add(txtCodigoSanitario);
            Controls.Add(label1);
            Name = "FrmEnvasado";
            Text = "FrmEnvasado";
            Load += FrmEnvasado_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEnvasado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbUsuario;
        private Label label9;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnLimpiar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnGuardar;
        private DataGridView dgvEnvasado;
        private TextBox txtStockActual;
        private TextBox txtCantidadEnvasada;
        private TextBox txtEnvasesDesinfectados;
        private DateTimePicker dtpFechaEnvasado;
        private ComboBox cmbPresentacion;
        private ComboBox cmbCosecha;
        private TextBox txtCodigoSanitario;
        private Label label1;
        private DateTimePicker dtpFechaCaducidad;
        private Label label7;
        private Label label10;
    }
}