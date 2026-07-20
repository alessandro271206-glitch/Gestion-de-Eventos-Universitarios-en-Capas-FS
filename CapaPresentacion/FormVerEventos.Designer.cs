namespace CapaPresentacion
{
    partial class FormVerEventos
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
            this.dgMisInscripciones = new System.Windows.Forms.DataGridView();
            this.btnCanselarAsistencia = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnConfirmarAsistencia = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgMisInscripciones)).BeginInit();
            this.SuspendLayout();
            // 
            // dgMisInscripciones
            // 
            this.dgMisInscripciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMisInscripciones.Location = new System.Drawing.Point(68, 28);
            this.dgMisInscripciones.Name = "dgMisInscripciones";
            this.dgMisInscripciones.Size = new System.Drawing.Size(646, 301);
            this.dgMisInscripciones.TabIndex = 0;
            // 
            // btnCanselarAsistencia
            // 
            this.btnCanselarAsistencia.Location = new System.Drawing.Point(418, 346);
            this.btnCanselarAsistencia.Name = "btnCanselarAsistencia";
            this.btnCanselarAsistencia.Size = new System.Drawing.Size(218, 40);
            this.btnCanselarAsistencia.TabIndex = 1;
            this.btnCanselarAsistencia.Text = "Canselar Asistencia";
            this.btnCanselarAsistencia.UseVisualStyleBackColor = true;
            this.btnCanselarAsistencia.Click += new System.EventHandler(this.btnCanselarAsistencia_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(22, 415);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnConfirmarAsistencia
            // 
            this.btnConfirmarAsistencia.Location = new System.Drawing.Point(127, 346);
            this.btnConfirmarAsistencia.Name = "btnConfirmarAsistencia";
            this.btnConfirmarAsistencia.Size = new System.Drawing.Size(218, 40);
            this.btnConfirmarAsistencia.TabIndex = 3;
            this.btnConfirmarAsistencia.Text = "Confirmar Asistencia";
            this.btnConfirmarAsistencia.UseVisualStyleBackColor = true;
            this.btnConfirmarAsistencia.Click += new System.EventHandler(this.btnConfirmarAsistencia_Click);
            // 
            // FormVerEventos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnConfirmarAsistencia);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnCanselarAsistencia);
            this.Controls.Add(this.dgMisInscripciones);
            this.Name = "FormVerEventos";
            this.Text = "FormVerEventos";
            ((System.ComponentModel.ISupportInitialize)(this.dgMisInscripciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgMisInscripciones;
        private System.Windows.Forms.Button btnCanselarAsistencia;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnConfirmarAsistencia;
    }
}