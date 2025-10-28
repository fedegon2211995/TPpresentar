namespace TPpresentar
{
    partial class Turnos_Pacientes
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
            this.groupGestion = new System.Windows.Forms.GroupBox();
            this.btnCancelarTurno = new System.Windows.Forms.Button();
            this.btnSolicitarTurno = new System.Windows.Forms.Button();
            this.dtpFechaHora = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.cmbMedico = new System.Windows.Forms.ComboBox();
            this.lblMedico = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nDNI = new System.Windows.Forms.NumericUpDown();
            this.btnBuscarPaciente = new System.Windows.Forms.Button();
            this.lblNombrePaciente = new System.Windows.Forms.Label();
            this.dgvTurnos = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnImprimirComprobante = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupGestion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nDNI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnos)).BeginInit();
            this.SuspendLayout();
            // 
            // groupGestion
            // 
            this.groupGestion.BackColor = System.Drawing.Color.PaleTurquoise;
            this.groupGestion.Controls.Add(this.btnCancelarTurno);
            this.groupGestion.Controls.Add(this.btnSolicitarTurno);
            this.groupGestion.Controls.Add(this.dtpFechaHora);
            this.groupGestion.Controls.Add(this.lblFecha);
            this.groupGestion.Controls.Add(this.cmbMedico);
            this.groupGestion.Controls.Add(this.lblMedico);
            this.groupGestion.Enabled = false;
            this.groupGestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupGestion.Location = new System.Drawing.Point(12, 160);
            this.groupGestion.Name = "groupGestion";
            this.groupGestion.Size = new System.Drawing.Size(383, 253);
            this.groupGestion.TabIndex = 0;
            this.groupGestion.TabStop = false;
            this.groupGestion.Text = "Gestion de Turnos";
            // 
            // btnCancelarTurno
            // 
            this.btnCancelarTurno.Location = new System.Drawing.Point(113, 171);
            this.btnCancelarTurno.Name = "btnCancelarTurno";
            this.btnCancelarTurno.Size = new System.Drawing.Size(88, 63);
            this.btnCancelarTurno.TabIndex = 4;
            this.btnCancelarTurno.Text = "Cancelar  Turno";
            this.btnCancelarTurno.UseVisualStyleBackColor = true;
            this.btnCancelarTurno.Click += new System.EventHandler(this.btnCancelarTurno_Click);
            // 
            // btnSolicitarTurno
            // 
            this.btnSolicitarTurno.Location = new System.Drawing.Point(25, 171);
            this.btnSolicitarTurno.Name = "btnSolicitarTurno";
            this.btnSolicitarTurno.Size = new System.Drawing.Size(82, 63);
            this.btnSolicitarTurno.TabIndex = 3;
            this.btnSolicitarTurno.Text = "Solicitar Turno";
            this.btnSolicitarTurno.UseVisualStyleBackColor = true;
            this.btnSolicitarTurno.Click += new System.EventHandler(this.btnSolicitarTurno_Click);
            // 
            // dtpFechaHora
            // 
            this.dtpFechaHora.Location = new System.Drawing.Point(113, 82);
            this.dtpFechaHora.Name = "dtpFechaHora";
            this.dtpFechaHora.Size = new System.Drawing.Size(256, 22);
            this.dtpFechaHora.TabIndex = 2;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(7, 87);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(100, 16);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha y Hora";
            // 
            // cmbMedico
            // 
            this.cmbMedico.FormattingEnabled = true;
            this.cmbMedico.Location = new System.Drawing.Point(113, 33);
            this.cmbMedico.Name = "cmbMedico";
            this.cmbMedico.Size = new System.Drawing.Size(121, 24);
            this.cmbMedico.TabIndex = 1;
            // 
            // lblMedico
            // 
            this.lblMedico.AutoSize = true;
            this.lblMedico.Location = new System.Drawing.Point(7, 41);
            this.lblMedico.Name = "lblMedico";
            this.lblMedico.Size = new System.Drawing.Size(62, 16);
            this.lblMedico.TabIndex = 0;
            this.lblMedico.Text = "Medico:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "ingrese su DNI:";
            // 
            // nDNI
            // 
            this.nDNI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nDNI.Location = new System.Drawing.Point(143, 23);
            this.nDNI.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nDNI.Name = "nDNI";
            this.nDNI.Size = new System.Drawing.Size(120, 22);
            this.nDNI.TabIndex = 2;
            this.nDNI.ValueChanged += new System.EventHandler(this.nDNI_ValueChanged);
            // 
            // btnBuscarPaciente
            // 
            this.btnBuscarPaciente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarPaciente.Location = new System.Drawing.Point(40, 81);
            this.btnBuscarPaciente.Name = "btnBuscarPaciente";
            this.btnBuscarPaciente.Size = new System.Drawing.Size(92, 56);
            this.btnBuscarPaciente.TabIndex = 3;
            this.btnBuscarPaciente.Text = "Buscar Paciente";
            this.btnBuscarPaciente.UseVisualStyleBackColor = true;
            this.btnBuscarPaciente.Click += new System.EventHandler(this.btnBuscarPaciente_Click);
            // 
            // lblNombrePaciente
            // 
            this.lblNombrePaciente.AutoSize = true;
            this.lblNombrePaciente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombrePaciente.Location = new System.Drawing.Point(148, 101);
            this.lblNombrePaciente.Name = "lblNombrePaciente";
            this.lblNombrePaciente.Size = new System.Drawing.Size(24, 16);
            this.lblNombrePaciente.TabIndex = 4;
            this.lblNombrePaciente.Text = "“—”";
            this.lblNombrePaciente.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvTurnos
            // 
            this.dgvTurnos.AllowUserToAddRows = false;
            this.dgvTurnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurnos.Location = new System.Drawing.Point(401, 81);
            this.dgvTurnos.Name = "dgvTurnos";
            this.dgvTurnos.ReadOnly = true;
            this.dgvTurnos.RowHeadersVisible = false;
            this.dgvTurnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullColumnSelect;
            this.dgvTurnos.Size = new System.Drawing.Size(901, 375);
            this.dgvTurnos.TabIndex = 5;
            this.dgvTurnos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTurnos_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(546, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(270, 24);
            this.label2.TabIndex = 6;
            this.label2.Text = "Bienvenido Señor Paciente ";
            // 
            // btnImprimirComprobante
            // 
            this.btnImprimirComprobante.Location = new System.Drawing.Point(277, 19);
            this.btnImprimirComprobante.Name = "btnImprimirComprobante";
            this.btnImprimirComprobante.Size = new System.Drawing.Size(112, 63);
            this.btnImprimirComprobante.TabIndex = 5;
            this.btnImprimirComprobante.Text = "Imprimir comprobante";
            this.btnImprimirComprobante.UseVisualStyleBackColor = true;
            this.btnImprimirComprobante.Click += new System.EventHandler(this.btnImprimirComprobante_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(84, 423);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(258, 37);
            this.button1.TabIndex = 7;
            this.button1.Text = "Registrarme a System Medic Simoca";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Turnos_Pacientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1355, 468);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnImprimirComprobante);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvTurnos);
            this.Controls.Add(this.lblNombrePaciente);
            this.Controls.Add(this.btnBuscarPaciente);
            this.Controls.Add(this.nDNI);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupGestion);
            this.Name = "Turnos_Pacientes";
            this.Text = "Turnos_Pacientes";
            this.Load += new System.EventHandler(this.lblNombrePaciente_Load);
            this.groupGestion.ResumeLayout(false);
            this.groupGestion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nDNI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupGestion;
        private System.Windows.Forms.Label lblMedico;
        private System.Windows.Forms.Button btnCancelarTurno;
        private System.Windows.Forms.Button btnSolicitarTurno;
        private System.Windows.Forms.DateTimePicker dtpFechaHora;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ComboBox cmbMedico;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nDNI;
        private System.Windows.Forms.Button btnBuscarPaciente;
        private System.Windows.Forms.Label lblNombrePaciente;
        private System.Windows.Forms.DataGridView dgvTurnos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnImprimirComprobante;
        private System.Windows.Forms.Button button1;
    }
}