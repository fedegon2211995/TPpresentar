namespace TPpresentar
{
    partial class FichaMedicaForm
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
            this.lblPaciente = new System.Windows.Forms.Label();
            this.dgvConsultas = new System.Windows.Forms.DataGridView();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.txtPrescripcion = new System.Windows.Forms.TextBox();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.btnAgregarConsulta = new System.Windows.Forms.Button();
            this.btnModificarConsulta = new System.Windows.Forms.Button();
            this.btnEliminarConsulta = new System.Windows.Forms.Button();
            this.btnGuardarFicha = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblMedico = new System.Windows.Forms.Label();
            this.lblDiagnostico = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPaciente
            // 
            this.lblPaciente.AutoSize = true;
            this.lblPaciente.Location = new System.Drawing.Point(29, 25);
            this.lblPaciente.Name = "lblPaciente";
            this.lblPaciente.Size = new System.Drawing.Size(53, 13);
            this.lblPaciente.TabIndex = 0;
            this.lblPaciente.Text = "\"............\"";
            this.lblPaciente.Click += new System.EventHandler(this.lblPaciente_Click);
            // 
            // dgvConsultas
            // 
            this.dgvConsultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsultas.Location = new System.Drawing.Point(44, 89);
            this.dgvConsultas.Name = "dgvConsultas";
            this.dgvConsultas.Size = new System.Drawing.Size(1006, 278);
            this.dgvConsultas.TabIndex = 1;
            this.dgvConsultas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvConsultas_CellContentClick);
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(342, 47);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 20);
            this.dtpFecha.TabIndex = 2;
            // 
            // txtDiagnostico
            // 
            this.txtDiagnostico.Location = new System.Drawing.Point(425, 12);
            this.txtDiagnostico.Multiline = true;
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(100, 20);
            this.txtDiagnostico.TabIndex = 4;
            // 
            // txtPrescripcion
            // 
            this.txtPrescripcion.Location = new System.Drawing.Point(809, 12);
            this.txtPrescripcion.Multiline = true;
            this.txtPrescripcion.Name = "txtPrescripcion";
            this.txtPrescripcion.Size = new System.Drawing.Size(100, 20);
            this.txtPrescripcion.TabIndex = 5;
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(809, 47);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(100, 20);
            this.txtObservaciones.TabIndex = 6;
            // 
            // btnAgregarConsulta
            // 
            this.btnAgregarConsulta.Location = new System.Drawing.Point(12, 385);
            this.btnAgregarConsulta.Name = "btnAgregarConsulta";
            this.btnAgregarConsulta.Size = new System.Drawing.Size(75, 53);
            this.btnAgregarConsulta.TabIndex = 7;
            this.btnAgregarConsulta.Text = "Agregar Consulta";
            this.btnAgregarConsulta.UseVisualStyleBackColor = true;
            this.btnAgregarConsulta.Click += new System.EventHandler(this.btnAgregarConsulta_Click);
            // 
            // btnModificarConsulta
            // 
            this.btnModificarConsulta.Location = new System.Drawing.Point(93, 385);
            this.btnModificarConsulta.Name = "btnModificarConsulta";
            this.btnModificarConsulta.Size = new System.Drawing.Size(75, 53);
            this.btnModificarConsulta.TabIndex = 8;
            this.btnModificarConsulta.Text = "Modificar Consulta";
            this.btnModificarConsulta.UseVisualStyleBackColor = true;
            this.btnModificarConsulta.Click += new System.EventHandler(this.btnModificarConsulta_Click);
            // 
            // btnEliminarConsulta
            // 
            this.btnEliminarConsulta.Location = new System.Drawing.Point(174, 385);
            this.btnEliminarConsulta.Name = "btnEliminarConsulta";
            this.btnEliminarConsulta.Size = new System.Drawing.Size(75, 45);
            this.btnEliminarConsulta.TabIndex = 9;
            this.btnEliminarConsulta.Text = "Eliminar Consulta";
            this.btnEliminarConsulta.UseVisualStyleBackColor = true;
            this.btnEliminarConsulta.Click += new System.EventHandler(this.btnEliminarConsulta_Click);
            // 
            // btnGuardarFicha
            // 
            this.btnGuardarFicha.Location = new System.Drawing.Point(255, 385);
            this.btnGuardarFicha.Name = "btnGuardarFicha";
            this.btnGuardarFicha.Size = new System.Drawing.Size(75, 45);
            this.btnGuardarFicha.TabIndex = 10;
            this.btnGuardarFicha.Text = "Guardar Cambios";
            this.btnGuardarFicha.UseVisualStyleBackColor = true;
            this.btnGuardarFicha.Click += new System.EventHandler(this.btnGuardarFicha_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(342, 385);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 11;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // lblMedico
            // 
            this.lblMedico.AutoSize = true;
            this.lblMedico.Location = new System.Drawing.Point(29, 54);
            this.lblMedico.Name = "lblMedico";
            this.lblMedico.Size = new System.Drawing.Size(53, 13);
            this.lblMedico.TabIndex = 12;
            this.lblMedico.Text = "\"............\"";
            // 
            // lblDiagnostico
            // 
            this.lblDiagnostico.AutoSize = true;
            this.lblDiagnostico.Location = new System.Drawing.Point(339, 15);
            this.lblDiagnostico.Name = "lblDiagnostico";
            this.lblDiagnostico.Size = new System.Drawing.Size(66, 13);
            this.lblDiagnostico.TabIndex = 13;
            this.lblDiagnostico.Text = "Diagnostico:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(735, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Prescripcion:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(735, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Observacion:";
            // 
            // FichaMedicaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDiagnostico);
            this.Controls.Add(this.lblMedico);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGuardarFicha);
            this.Controls.Add(this.btnEliminarConsulta);
            this.Controls.Add(this.btnModificarConsulta);
            this.Controls.Add(this.btnAgregarConsulta);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.txtPrescripcion);
            this.Controls.Add(this.txtDiagnostico);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.dgvConsultas);
            this.Controls.Add(this.lblPaciente);
            this.Name = "FichaMedicaForm";
            this.Text = "FichaMedicaForm";
            this.Load += new System.EventHandler(this.FichaMedicaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPaciente;
        private System.Windows.Forms.DataGridView dgvConsultas;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.TextBox txtPrescripcion;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Button btnAgregarConsulta;
        private System.Windows.Forms.Button btnModificarConsulta;
        private System.Windows.Forms.Button btnEliminarConsulta;
        private System.Windows.Forms.Button btnGuardarFicha;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblMedico;
        private System.Windows.Forms.Label lblDiagnostico;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}