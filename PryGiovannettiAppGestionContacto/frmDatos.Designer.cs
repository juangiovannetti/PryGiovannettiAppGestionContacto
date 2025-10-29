namespace PryGiovannettiAppGestionContacto
{
    partial class frmVerContacto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVerContacto));
            btnAtras = new Button();
            btnSiguiente = new Button();
            lblDatos = new Label();
            dgvDatosContacto = new DataGridView();
            colNombres = new DataGridViewTextBoxColumn();
            ColTelefonos = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDatosContacto).BeginInit();
            SuspendLayout();
            // 
            // btnAtras
            // 
            btnAtras.BackColor = SystemColors.ActiveCaption;
            btnAtras.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAtras.Location = new Point(12, 204);
            btnAtras.Margin = new Padding(3, 4, 3, 4);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(152, 67);
            btnAtras.TabIndex = 0;
            btnAtras.Text = "Anterior";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = SystemColors.ActiveCaption;
            btnSiguiente.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSiguiente.Location = new Point(208, 204);
            btnSiguiente.Margin = new Padding(3, 4, 3, 4);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(152, 67);
            btnSiguiente.TabIndex = 1;
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // lblDatos
            // 
            lblDatos.BorderStyle = BorderStyle.Fixed3D;
            lblDatos.Location = new Point(34, 35);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(251, 140);
            lblDatos.TabIndex = 2;
            lblDatos.Text = "---";
            // 
            // dgvDatosContacto
            // 
            dgvDatosContacto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatosContacto.Columns.AddRange(new DataGridViewColumn[] { colNombres, ColTelefonos });
            dgvDatosContacto.Location = new Point(34, 293);
            dgvDatosContacto.Name = "dgvDatosContacto";
            dgvDatosContacto.RowHeadersWidth = 51;
            dgvDatosContacto.Size = new Size(300, 188);
            dgvDatosContacto.TabIndex = 5;
            // 
            // colNombres
            // 
            colNombres.HeaderText = "Nombre";
            colNombres.MinimumWidth = 6;
            colNombres.Name = "colNombres";
            colNombres.Width = 125;
            // 
            // ColTelefonos
            // 
            ColTelefonos.HeaderText = "Teléfono";
            ColTelefonos.MinimumWidth = 6;
            ColTelefonos.Name = "ColTelefonos";
            ColTelefonos.Width = 125;
            // 
            // frmVerContacto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 543);
            Controls.Add(dgvDatosContacto);
            Controls.Add(lblDatos);
            Controls.Add(btnSiguiente);
            Controls.Add(btnAtras);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmVerContacto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ver Contacto";
            Load += frmVerContacto_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatosContacto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAtras;
        private Button btnSiguiente;
        private Label lblDatos;
        private DataGridView dgvDatosContacto;
        private DataGridViewTextBoxColumn colNombres;
        private DataGridViewTextBoxColumn ColTelefonos;
    }
}