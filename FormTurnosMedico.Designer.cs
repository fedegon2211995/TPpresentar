namespace TPpresentar
{
    partial class FormTurnosMedico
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMedico = new System.Windows.Forms.Label();
            this.dgvTurnosMedico = new System.Windows.Forms.DataGridView();
            this.btnConfirmarTurno = new System.Windows.Forms.Button();
            this.btnFinalizarTurno = new System.Windows.Forms.Button();
            this.btnVerInforme = new System.Windows.Forms.Button();
            this.btnFicha = new System.Windows.Forms.Button();
            this.NumMatricula = new System.Windows.Forms.NumericUpDown();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblMatricula = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnosMedico)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumMatricula)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(266, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(293, 24);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Turnos del Médico";
            // 
            // lblMedico
            // 
            this.lblMedico.AutoSize = true;
            this.lblMedico.Location = new System.Drawing.Point(27, 41);
            this.lblMedico.Name = "lblMedico";
            this.lblMedico.Size = new System.Drawing.Size(102, 13);
            this.lblMedico.TabIndex = 1;
            this.lblMedico.Text = "Ingrese su Matricula";
            this.lblMedico.Click += new System.EventHandler(this.lblMedico_Click);
            // 
            // dgvTurnosMedico
            // 
            this.dgvTurnosMedico.AllowUserToAddRows = false;
            this.dgvTurnosMedico.AllowUserToDeleteRows = false;
            this.dgvTurnosMedico.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTurnosMedico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurnosMedico.Location = new System.Drawing.Point(12, 112);
            this.dgvTurnosMedico.Name = "dgvTurnosMedico";
            this.dgvTurnosMedico.ReadOnly = true;
            this.dgvTurnosMedico.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTurnosMedico.Size = new System.Drawing.Size(776, 227);
            this.dgvTurnosMedico.TabIndex = 3;
            this.dgvTurnosMedico.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTurnosMedico_CellContentClick);
            // 
            // btnConfirmarTurno
            // 
            this.btnConfirmarTurno.Location = new System.Drawing.Point(301, 54);
            this.btnConfirmarTurno.Name = "btnConfirmarTurno";
            this.btnConfirmarTurno.Size = new System.Drawing.Size(75, 52);
            this.btnConfirmarTurno.TabIndex = 4;
            this.btnConfirmarTurno.Text = "Confirmar Turno";
            this.btnConfirmarTurno.UseVisualStyleBackColor = true;
            this.btnConfirmarTurno.Click += new System.EventHandler(this.btnConfirmarTurno_Click);
            // 
            // btnFinalizarTurno
            // 
            this.btnFinalizarTurno.Location = new System.Drawing.Point(382, 54);
            this.btnFinalizarTurno.Name = "btnFinalizarTurno";
            this.btnFinalizarTurno.Size = new System.Drawing.Size(75, 52);
            this.btnFinalizarTurno.TabIndex = 5;
            this.btnFinalizarTurno.Text = "Finalizar Turno";
            this.btnFinalizarTurno.UseVisualStyleBackColor = true;
            this.btnFinalizarTurno.Click += new System.EventHandler(this.btnFinalizarTurno_Click);
            // 
            // btnVerInforme
            // 
            this.btnVerInforme.Location = new System.Drawing.Point(463, 54);
            this.btnVerInforme.Name = "btnVerInforme";
            this.btnVerInforme.Size = new System.Drawing.Size(75, 52);
            this.btnVerInforme.TabIndex = 6;
            this.btnVerInforme.Text = "Ver / Escribir Informe";
            this.btnVerInforme.UseVisualStyleBackColor = true;
            this.btnVerInforme.Click += new System.EventHandler(this.btnVerInforme_Click);
            // 
            // btnFicha
            // 
            this.btnFicha.Location = new System.Drawing.Point(601, 50);
            this.btnFicha.Name = "btnFicha";
            this.btnFicha.Size = new System.Drawing.Size(75, 23);
            this.btnFicha.TabIndex = 7;
            this.btnFicha.Text = "Ficha Medica";
            this.btnFicha.UseVisualStyleBackColor = true;
            this.btnFicha.Click += new System.EventHandler(this.btnFicha_Click);
            // 
            // NumMatricula
            // 
            this.NumMatricula.Location = new System.Drawing.Point(135, 41);
            this.NumMatricula.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumMatricula.Name = "NumMatricula";
            this.NumMatricula.Size = new System.Drawing.Size(120, 20);
            this.NumMatricula.TabIndex = 8;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(12, 66);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 40);
            this.btnBuscar.TabIndex = 9;
            this.btnBuscar.Text = "Buscar Matricula";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Location = new System.Drawing.Point(117, 82);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(35, 13);
            this.lblMatricula.TabIndex = 10;
            this.lblMatricula.Text = "\"___\"";
            // 
            // FormTurnosMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMatricula);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.NumMatricula);
            this.Controls.Add(this.btnFicha);
            this.Controls.Add(this.btnVerInforme);
            this.Controls.Add(this.btnFinalizarTurno);
            this.Controls.Add(this.btnConfirmarTurno);
            this.Controls.Add(this.dgvTurnosMedico);
            this.Controls.Add(this.lblMedico);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormTurnosMedico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Turnos - Médico";
            this.Load += new System.EventHandler(this.FormTurnosMedico_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnosMedico)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumMatricula)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMedico;
        private System.Windows.Forms.DataGridView dgvTurnosMedico;
        private System.Windows.Forms.Button btnConfirmarTurno;
        private System.Windows.Forms.Button btnFinalizarTurno;
        private System.Windows.Forms.Button btnVerInforme;
        private System.Windows.Forms.Button btnFicha;
        private System.Windows.Forms.NumericUpDown NumMatricula;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblMatricula;
    }
}