namespace SistemaApicolaRoles
{
    partial class FrmMenuPrincipal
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
            lblUsuario = new Label();
            lblRol = new Label();
            btnCosechas = new Button();
            btnEnvasado = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(140, 33);
            label1.Name = "label1";
            label1.Size = new Size(174, 20);
            label1.TabIndex = 0;
            label1.Text = "COLMENARES LA PERLA ";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(41, 78);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(66, 20);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario: ";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(48, 128);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(34, 20);
            lblRol.TabIndex = 2;
            lblRol.Text = "Rol:";
            // 
            // btnCosechas
            // 
            btnCosechas.Location = new Point(35, 201);
            btnCosechas.Name = "btnCosechas";
            btnCosechas.Size = new Size(210, 29);
            btnCosechas.TabIndex = 3;
            btnCosechas.Text = "Gestion de Cosechas";
            btnCosechas.UseVisualStyleBackColor = true;
            btnCosechas.Click += btnCosechas_Click;
            // 
            // btnEnvasado
            // 
            btnEnvasado.Location = new Point(41, 254);
            btnEnvasado.Name = "btnEnvasado";
            btnEnvasado.Size = new Size(204, 29);
            btnEnvasado.TabIndex = 4;
            btnEnvasado.Text = "Gestion de Envasados";
            btnEnvasado.UseVisualStyleBackColor = true;
            btnEnvasado.Click += btnEnvasado_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(88, 314);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Cerrar Sesion ";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnEnvasado);
            Controls.Add(btnCosechas);
            Controls.Add(lblRol);
            Controls.Add(lblUsuario);
            Controls.Add(label1);
            Name = "FrmMenuPrincipal";
            Text = "FrmMenuPrincipal";
            Load += FrmMenuPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblUsuario;
        private Label lblRol;
        private Button btnCosechas;
        private Button btnEnvasado;
        private Button btnSalir;
    }
}