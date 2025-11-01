namespace CpParcial2ASCC
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvProgramas = new DataGridView();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            txtDuracion = new TextBox();
            lblDuracion = new Label();
            lblProductor = new Label();
            txtProductor = new TextBox();
            lblFecha = new Label();
            dtpFechaEstreno = new DateTimePicker();
            lblCanal = new Label();
            cmbCanal = new ComboBox();
            chkEstado = new CheckBox();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProgramas).BeginInit();
            SuspendLayout();
            // 
            // dgvProgramas
            // 
            dgvProgramas.AllowUserToAddRows = false;
            dgvProgramas.AllowUserToDeleteRows = false;
            dgvProgramas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramas.Location = new Point(36, 111);
            dgvProgramas.Name = "dgvProgramas";
            dgvProgramas.ReadOnly = true;
            dgvProgramas.Size = new Size(700, 250);
            dgvProgramas.TabIndex = 0;
            dgvProgramas.SelectionChanged += dgvProgramas_SelectionChanged_1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 21);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(37, 15);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Título";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(129, 21);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(12, 78);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(129, 70);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(100, 23);
            txtDescripcion.TabIndex = 4;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(101, 377);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(100, 23);
            txtDuracion.TabIndex = 5;
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(26, 381);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(55, 15);
            lblDuracion.TabIndex = 6;
            lblDuracion.Text = "Duración";
            // 
            // lblProductor
            // 
            lblProductor.AutoSize = true;
            lblProductor.Location = new Point(26, 415);
            lblProductor.Name = "lblProductor";
            lblProductor.Size = new Size(60, 15);
            lblProductor.TabIndex = 7;
            lblProductor.Text = "Productor";
            // 
            // txtProductor
            // 
            txtProductor.Location = new Point(101, 409);
            txtProductor.Name = "txtProductor";
            txtProductor.Size = new Size(100, 23);
            txtProductor.TabIndex = 8;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(537, 27);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 9;
            lblFecha.Text = "Fecha";
            // 
            // dtpFechaEstreno
            // 
            dtpFechaEstreno.Location = new Point(588, 21);
            dtpFechaEstreno.Name = "dtpFechaEstreno";
            dtpFechaEstreno.Size = new Size(200, 23);
            dtpFechaEstreno.TabIndex = 10;
            // 
            // lblCanal
            // 
            lblCanal.AutoSize = true;
            lblCanal.Location = new Point(602, 78);
            lblCanal.Name = "lblCanal";
            lblCanal.Size = new Size(37, 15);
            lblCanal.TabIndex = 11;
            lblCanal.Text = "Canal";
            // 
            // cmbCanal
            // 
            cmbCanal.FormattingEnabled = true;
            cmbCanal.Location = new Point(667, 70);
            cmbCanal.Name = "cmbCanal";
            cmbCanal.Size = new Size(121, 23);
            cmbCanal.TabIndex = 12;
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Location = new Point(236, 407);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(60, 19);
            chkEstado.TabIndex = 13;
            chkEstado.Text = "Activo";
            chkEstado.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Image = Properties.Resources.Añadir_especialidad;
            btnAgregar.ImageAlign = ContentAlignment.BottomLeft;
            btnAgregar.Location = new Point(345, 381);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(92, 57);
            btnAgregar.TabIndex = 14;
            btnAgregar.Text = "Agregar";
            btnAgregar.TextAlign = ContentAlignment.MiddleRight;
            btnAgregar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(661, 407);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Image = Properties.Resources.Eliminar1;
            btnEliminar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEliminar.Location = new Point(461, 381);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(97, 57);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.TextAlign = ContentAlignment.MiddleRight;
            btnEliminar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(564, 407);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(75, 23);
            btnCargar.TabIndex = 17;
            btnCargar.Text = "Cargar Datos";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnCargar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(chkEstado);
            Controls.Add(cmbCanal);
            Controls.Add(lblCanal);
            Controls.Add(dtpFechaEstreno);
            Controls.Add(lblFecha);
            Controls.Add(txtProductor);
            Controls.Add(lblProductor);
            Controls.Add(lblDuracion);
            Controls.Add(txtDuracion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(txtTitulo);
            Controls.Add(lblTitulo);
            Controls.Add(dgvProgramas);
            Name = "Form1";
            Text = "Gestión de Programas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProgramas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProgramas;
        private Label lblTitulo;
        private TextBox txtTitulo;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private TextBox txtDuracion;
        private Label lblDuracion;
        private Label lblProductor;
        private TextBox txtProductor;
        private Label lblFecha;
        private DateTimePicker dtpFechaEstreno;
        private Label lblCanal;
        private ComboBox cmbCanal;
        private CheckBox chkEstado;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCargar;
    }
}
