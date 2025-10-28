namespace TPpresentar
{
    partial class CargarP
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.brnG = new System.Windows.Forms.Button();
            this.btnM = new System.Windows.Forms.Button();
            this.btnE = new System.Windows.Forms.Button();
            this.dgvPaciente = new System.Windows.Forms.DataGridView();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.nEdad = new System.Windows.Forms.NumericUpDown();
            this.nTelefono = new System.Windows.Forms.NumericUpDown();
            this.nDNI = new System.Windows.Forms.NumericUpDown();
            this.btnFichaMedica = new System.Windows.Forms.Button();
            this.dgvSolicitudes = new System.Windows.Forms.DataGridView();
            this.lblSolicitudes = new System.Windows.Forms.Label();
            this.btnAprobarSolicitud = new System.Windows.Forms.Button();
            this.btnCargarDesdeSolicitud = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaciente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nEdad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nTelefono)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nDNI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "DNI:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Apellido:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(41, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Edad:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(41, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Telefono:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(41, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "Correo Electronico:";
            // 
            // brnG
            // 
            this.brnG.Location = new System.Drawing.Point(31, 319);
            this.brnG.Name = "brnG";
            this.brnG.Size = new System.Drawing.Size(75, 45);
            this.brnG.TabIndex = 6;
            this.brnG.Text = "Guardar Paciente";
            this.brnG.UseVisualStyleBackColor = true;
            this.brnG.Click += new System.EventHandler(this.brnG_Click);
            // 
            // btnM
            // 
            this.btnM.Location = new System.Drawing.Point(123, 319);
            this.btnM.Name = "btnM";
            this.btnM.Size = new System.Drawing.Size(90, 45);
            this.btnM.TabIndex = 7;
            this.btnM.Text = "Modificar Paciente";
            this.btnM.UseVisualStyleBackColor = true;
            this.btnM.Click += new System.EventHandler(this.btnM_Click);
            // 
            // btnE
            // 
            this.btnE.Location = new System.Drawing.Point(229, 319);
            this.btnE.Name = "btnE";
            this.btnE.Size = new System.Drawing.Size(75, 45);
            this.btnE.TabIndex = 8;
            this.btnE.Text = "Eliminar Paciente";
            this.btnE.UseVisualStyleBackColor = true;
            this.btnE.Click += new System.EventHandler(this.button3_Click);
            // 
            // dgvPaciente
            // 
            this.dgvPaciente.AllowUserToAddRows = false;
            this.dgvPaciente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaciente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaciente.Location = new System.Drawing.Point(338, 23);
            this.dgvPaciente.Name = "dgvPaciente";
            this.dgvPaciente.ReadOnly = true;
            this.dgvPaciente.RowHeadersVisible = false;
            this.dgvPaciente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaciente.Size = new System.Drawing.Size(709, 263);
            this.dgvPaciente.TabIndex = 9;
            this.dgvPaciente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPaciente_CellContentClick);
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(204, 113);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(120, 24);
            this.txtApellido.TabIndex = 10;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(204, 65);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(120, 24);
            this.txtNombre.TabIndex = 11;
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(204, 246);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(120, 24);
            this.txtCorreo.TabIndex = 12;
            // 
            // nEdad
            // 
            this.nEdad.Location = new System.Drawing.Point(204, 161);
            this.nEdad.Name = "nEdad";
            this.nEdad.Size = new System.Drawing.Size(120, 24);
            this.nEdad.TabIndex = 13;
            // 
            // nTelefono
            // 
            this.nTelefono.Location = new System.Drawing.Point(204, 206);
            this.nTelefono.Maximum = new decimal(new int[] {
            1410065408,
            2,
            0,
            0});
            this.nTelefono.Name = "nTelefono";
            this.nTelefono.Size = new System.Drawing.Size(120, 24);
            this.nTelefono.TabIndex = 14;
            // 
            // nDNI
            // 
            this.nDNI.Location = new System.Drawing.Point(204, 23);
            this.nDNI.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nDNI.Name = "nDNI";
            this.nDNI.Size = new System.Drawing.Size(120, 24);
            this.nDNI.TabIndex = 15;
            // 
            // btnFichaMedica
            // 
            this.btnFichaMedica.Location = new System.Drawing.Point(374, 319);
            this.btnFichaMedica.Name = "btnFichaMedica";
            this.btnFichaMedica.Size = new System.Drawing.Size(75, 45);
            this.btnFichaMedica.TabIndex = 16;
            this.btnFichaMedica.Text = "Ver Ficha Medica";
            this.btnFichaMedica.UseVisualStyleBackColor = true;
            this.btnFichaMedica.Click += new System.EventHandler(this.btnFichaMedica_Click);
            // 
            // dgvSolicitudes
            // 
            this.dgvSolicitudes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSolicitudes.Location = new System.Drawing.Point(338, 404);
            this.dgvSolicitudes.Name = "dgvSolicitudes";
            this.dgvSolicitudes.Size = new System.Drawing.Size(709, 150);
            this.dgvSolicitudes.TabIndex = 17;
            // 
            // lblSolicitudes
            // 
            this.lblSolicitudes.AutoSize = true;
            this.lblSolicitudes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSolicitudes.Location = new System.Drawing.Point(605, 368);
            this.lblSolicitudes.Name = "lblSolicitudes";
            this.lblSolicitudes.Size = new System.Drawing.Size(183, 18);
            this.lblSolicitudes.TabIndex = 18;
            this.lblSolicitudes.Text = "Solicitudes de Registro";
            // 
            // btnAprobarSolicitud
            // 
            this.btnAprobarSolicitud.Location = new System.Drawing.Point(73, 438);
            this.btnAprobarSolicitud.Name = "btnAprobarSolicitud";
            this.btnAprobarSolicitud.Size = new System.Drawing.Size(163, 54);
            this.btnAprobarSolicitud.TabIndex = 19;
            this.btnAprobarSolicitud.Text = "Aprobar Solicitud Seleccionada";
            this.btnAprobarSolicitud.UseVisualStyleBackColor = true;
            this.btnAprobarSolicitud.Click += new System.EventHandler(this.btnAprobarSolicitud_Click);
            // 
            // btnCargarDesdeSolicitud
            // 
            this.btnCargarDesdeSolicitud.Location = new System.Drawing.Point(73, 500);
            this.btnCargarDesdeSolicitud.Name = "btnCargarDesdeSolicitud";
            this.btnCargarDesdeSolicitud.Size = new System.Drawing.Size(163, 54);
            this.btnCargarDesdeSolicitud.TabIndex = 20;
            this.btnCargarDesdeSolicitud.Text = "Cargar Datos desde la Solictud";
            this.btnCargarDesdeSolicitud.UseVisualStyleBackColor = true;
            this.btnCargarDesdeSolicitud.Click += new System.EventHandler(this.btnCargarDesdeSolicitud_Click);
            // 
            // CargarP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(1059, 607);
            this.Controls.Add(this.btnCargarDesdeSolicitud);
            this.Controls.Add(this.btnAprobarSolicitud);
            this.Controls.Add(this.lblSolicitudes);
            this.Controls.Add(this.dgvSolicitudes);
            this.Controls.Add(this.btnFichaMedica);
            this.Controls.Add(this.nDNI);
            this.Controls.Add(this.nTelefono);
            this.Controls.Add(this.nEdad);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.dgvPaciente);
            this.Controls.Add(this.btnE);
            this.Controls.Add(this.btnM);
            this.Controls.Add(this.brnG);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "CargarP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cargar_Paciente";
            this.Load += new System.EventHandler(this.CargarP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaciente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nEdad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nTelefono)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nDNI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSolicitudes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button brnG;
        private System.Windows.Forms.Button btnM;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.DataGridView dgvPaciente;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.NumericUpDown nEdad;
        private System.Windows.Forms.NumericUpDown nTelefono;
        private System.Windows.Forms.NumericUpDown nDNI;
        private System.Windows.Forms.Button btnFichaMedica;
        private System.Windows.Forms.DataGridView dgvSolicitudes;
        private System.Windows.Forms.Label lblSolicitudes;
        private System.Windows.Forms.Button btnAprobarSolicitud;
        private System.Windows.Forms.Button btnCargarDesdeSolicitud;
    }
}