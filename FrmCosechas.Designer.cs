namespace SistemaApicolaRoles
{
    partial class FrmCosechas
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
            label1 = new Label();
            txtCodigo = new TextBox();
            cmbLoteApiario = new ComboBox();
            cmbUsuarioCampo = new ComboBox();
            dtpFecha = new DateTimePicker();
            txtPeso = new TextBox();
            txtLitros = new TextBox();
            txtTachos = new TextBox();
            txtFloracion = new TextBox();
            dgvCosechas = new DataGridView();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnLimpiar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            cmbEstado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvCosechas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(192, 20);
            label1.Name = "label1";
            label1.Size = new Size(174, 20);
            label1.TabIndex = 0;
            label1.Text = "GESTION DE COSECHAS ";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(172, 67);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 1;
            // 
            // cmbLoteApiario
            // 
            cmbLoteApiario.FormattingEnabled = true;
            cmbLoteApiario.Location = new Point(172, 130);
            cmbLoteApiario.Name = "cmbLoteApiario";
            cmbLoteApiario.Size = new Size(151, 28);
            cmbLoteApiario.TabIndex = 2;
            // 
            // cmbUsuarioCampo
            // 
            cmbUsuarioCampo.FormattingEnabled = true;
            cmbUsuarioCampo.Location = new Point(172, 177);
            cmbUsuarioCampo.Name = "cmbUsuarioCampo";
            cmbUsuarioCampo.Size = new Size(151, 28);
            cmbUsuarioCampo.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(36, 248);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(250, 27);
            dtpFecha.TabIndex = 4;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(198, 307);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(125, 27);
            txtPeso.TabIndex = 5;
            // 
            // txtLitros
            // 
            txtLitros.Location = new Point(198, 352);
            txtLitros.Name = "txtLitros";
            txtLitros.Size = new Size(125, 27);
            txtLitros.TabIndex = 6;
            // 
            // txtTachos
            // 
            txtTachos.Location = new Point(198, 405);
            txtTachos.Name = "txtTachos";
            txtTachos.Size = new Size(125, 27);
            txtTachos.TabIndex = 7;
            // 
            // txtFloracion
            // 
            txtFloracion.Location = new Point(198, 456);
            txtFloracion.Name = "txtFloracion";
            txtFloracion.Size = new Size(125, 27);
            txtFloracion.TabIndex = 8;
            // 
            // dgvCosechas
            // 
            dgvCosechas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCosechas.Location = new Point(345, 67);
            dgvCosechas.Name = "dgvCosechas";
            dgvCosechas.RowHeadersWidth = 51;
            dgvCosechas.Size = new Size(424, 220);
            dgvCosechas.TabIndex = 9;
            dgvCosechas.CellContentClick += dgvCosechas_CellContentClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(360, 326);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(501, 396);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(501, 326);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(370, 396);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 71);
            label2.Name = "label2";
            label2.Size = new Size(136, 20);
            label2.TabIndex = 14;
            label2.Text = "Codigo de cosecha";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(37, 132);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 15;
            label3.Text = "lote de Apiario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 185);
            label4.Name = "label4";
            label4.Size = new Size(132, 20);
            label4.TabIndex = 16;
            label4.Text = "Usuario de Campo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 310);
            label5.Name = "label5";
            label5.Size = new Size(109, 20);
            label5.TabIndex = 17;
            label5.Text = "Peso bruto (kg)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(43, 412);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 18;
            label6.Text = "Tachos ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(43, 463);
            label7.Name = "label7";
            label7.Size = new Size(127, 20);
            label7.TabIndex = 19;
            label7.Text = "Tipo de floracion ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(474, 456);
            label8.Name = "label8";
            label8.Size = new Size(132, 20);
            label8.TabIndex = 20;
            label8.Text = "Estado de filtrado ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(44, 360);
            label9.Name = "label9";
            label9.Size = new Size(42, 20);
            label9.TabIndex = 21;
            label9.Text = "litros";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(625, 456);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 22;
            // 
            // FrmCosechas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 495);
            Controls.Add(cmbEstado);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvCosechas);
            Controls.Add(txtFloracion);
            Controls.Add(txtTachos);
            Controls.Add(txtLitros);
            Controls.Add(txtPeso);
            Controls.Add(dtpFecha);
            Controls.Add(cmbUsuarioCampo);
            Controls.Add(cmbLoteApiario);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "FrmCosechas";
            Text = "FrmCosechas";
            Load += FrmCosechas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCosechas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCodigo;
        private ComboBox cmbLoteApiario;
        private ComboBox cmbUsuarioCampo;
        private DateTimePicker dtpFecha;
        private TextBox txtPeso;
        private TextBox txtLitros;
        private TextBox txtTachos;
        private TextBox txtFloracion;
        private DataGridView dgvCosechas;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnLimpiar;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private ComboBox cmbEstado;
    }
}