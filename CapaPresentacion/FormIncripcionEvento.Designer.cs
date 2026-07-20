namespace CapaPresentacion
{
    partial class FormIncripcionEvento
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
            this.dgEventos = new System.Windows.Forms.DataGridView();
            this.Filtros = new System.Windows.Forms.Label();
            this.chbCharla = new System.Windows.Forms.CheckBox();
            this.chbConferencias = new System.Windows.Forms.CheckBox();
            this.chbSeminarios = new System.Windows.Forms.CheckBox();
            this.btnFiltros = new System.Windows.Forms.Button();
            this.btnInscribirte = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbIdEvento = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgEventos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgEventos
            // 
            this.dgEventos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEventos.Location = new System.Drawing.Point(247, 27);
            this.dgEventos.Name = "dgEventos";
            this.dgEventos.Size = new System.Drawing.Size(488, 344);
            this.dgEventos.TabIndex = 0;
            // 
            // Filtros
            // 
            this.Filtros.AutoSize = true;
            this.Filtros.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Filtros.Location = new System.Drawing.Point(21, 50);
            this.Filtros.Name = "Filtros";
            this.Filtros.Size = new System.Drawing.Size(45, 13);
            this.Filtros.TabIndex = 1;
            this.Filtros.Text = "Filtros:";
            // 
            // chbCharla
            // 
            this.chbCharla.AutoSize = true;
            this.chbCharla.Location = new System.Drawing.Point(32, 87);
            this.chbCharla.Name = "chbCharla";
            this.chbCharla.Size = new System.Drawing.Size(61, 17);
            this.chbCharla.TabIndex = 2;
            this.chbCharla.Text = "Charlas";
            this.chbCharla.UseVisualStyleBackColor = true;
            // 
            // chbConferencias
            // 
            this.chbConferencias.AutoSize = true;
            this.chbConferencias.Location = new System.Drawing.Point(32, 152);
            this.chbConferencias.Name = "chbConferencias";
            this.chbConferencias.Size = new System.Drawing.Size(88, 17);
            this.chbConferencias.TabIndex = 3;
            this.chbConferencias.Text = "Conferencias";
            this.chbConferencias.UseVisualStyleBackColor = true;
            // 
            // chbSeminarios
            // 
            this.chbSeminarios.AutoSize = true;
            this.chbSeminarios.Location = new System.Drawing.Point(32, 119);
            this.chbSeminarios.Name = "chbSeminarios";
            this.chbSeminarios.Size = new System.Drawing.Size(77, 17);
            this.chbSeminarios.TabIndex = 4;
            this.chbSeminarios.Text = "Seminarios";
            this.chbSeminarios.UseVisualStyleBackColor = true;
            // 
            // btnFiltros
            // 
            this.btnFiltros.Location = new System.Drawing.Point(12, 200);
            this.btnFiltros.Name = "btnFiltros";
            this.btnFiltros.Size = new System.Drawing.Size(75, 23);
            this.btnFiltros.TabIndex = 5;
            this.btnFiltros.Text = "Filtros";
            this.btnFiltros.UseVisualStyleBackColor = true;
            this.btnFiltros.Click += new System.EventHandler(this.btnFiltros_Click);
            // 
            // btnInscribirte
            // 
            this.btnInscribirte.Location = new System.Drawing.Point(294, 396);
            this.btnInscribirte.Name = "btnInscribirte";
            this.btnInscribirte.Size = new System.Drawing.Size(202, 32);
            this.btnInscribirte.TabIndex = 6;
            this.btnInscribirte.Text = "Inscribirte";
            this.btnInscribirte.UseVisualStyleBackColor = true;
            this.btnInscribirte.Click += new System.EventHandler(this.btnInscribirte_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 262);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "ID del Evento";
            // 
            // tbIdEvento
            // 
            this.tbIdEvento.Location = new System.Drawing.Point(12, 278);
            this.tbIdEvento.Name = "tbIdEvento";
            this.tbIdEvento.Size = new System.Drawing.Size(165, 20);
            this.tbIdEvento.TabIndex = 8;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(12, 304);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(165, 34);
            this.btnBuscar.TabIndex = 9;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(12, 415);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormIncripcionEvento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.tbIdEvento);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnInscribirte);
            this.Controls.Add(this.btnFiltros);
            this.Controls.Add(this.chbSeminarios);
            this.Controls.Add(this.chbConferencias);
            this.Controls.Add(this.chbCharla);
            this.Controls.Add(this.Filtros);
            this.Controls.Add(this.dgEventos);
            this.Name = "FormIncripcionEvento";
            this.Text = "FormIncripcionEvento";
            ((System.ComponentModel.ISupportInitialize)(this.dgEventos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgEventos;
        private System.Windows.Forms.Label Filtros;
        private System.Windows.Forms.CheckBox chbCharla;
        private System.Windows.Forms.CheckBox chbConferencias;
        private System.Windows.Forms.CheckBox chbSeminarios;
        private System.Windows.Forms.Button btnFiltros;
        private System.Windows.Forms.Button btnInscribirte;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbIdEvento;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnSalir;
    }
}