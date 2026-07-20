namespace CapaPresentacion
{
    partial class btnDarTuOpinion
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
            this.btnConfirmarAsistencia = new System.Windows.Forms.Button();
            this.btnMisInscripciones = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnInscripcion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnConfirmarAsistencia
            // 
            this.btnConfirmarAsistencia.Location = new System.Drawing.Point(525, 204);
            this.btnConfirmarAsistencia.Name = "btnConfirmarAsistencia";
            this.btnConfirmarAsistencia.Size = new System.Drawing.Size(176, 41);
            this.btnConfirmarAsistencia.TabIndex = 12;
            this.btnConfirmarAsistencia.Text = "Dar tu Opinion";
            this.btnConfirmarAsistencia.UseVisualStyleBackColor = true;
            this.btnConfirmarAsistencia.Click += new System.EventHandler(this.btnConfirmarAsistencia_Click);
            // 
            // btnMisInscripciones
            // 
            this.btnMisInscripciones.Location = new System.Drawing.Point(284, 204);
            this.btnMisInscripciones.Name = "btnMisInscripciones";
            this.btnMisInscripciones.Size = new System.Drawing.Size(176, 41);
            this.btnMisInscripciones.TabIndex = 11;
            this.btnMisInscripciones.Text = "Mis Inscripciones";
            this.btnMisInscripciones.UseVisualStyleBackColor = true;
            this.btnMisInscripciones.Click += new System.EventHandler(this.btnMisInscripciones_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(296, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "MENU ALUMNO";
            // 
            // btnInscripcion
            // 
            this.btnInscripcion.Location = new System.Drawing.Point(41, 204);
            this.btnInscripcion.Name = "btnInscripcion";
            this.btnInscripcion.Size = new System.Drawing.Size(176, 41);
            this.btnInscripcion.TabIndex = 9;
            this.btnInscripcion.Text = "Inscribete a un Evento";
            this.btnInscripcion.UseVisualStyleBackColor = true;
            this.btnInscripcion.Click += new System.EventHandler(this.btnInscripcion_Click);
            // 
            // btnDarTuOpinion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnConfirmarAsistencia);
            this.Controls.Add(this.btnMisInscripciones);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnInscripcion);
            this.Name = "btnDarTuOpinion";
            this.Text = "MenuAlumno";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConfirmarAsistencia;
        private System.Windows.Forms.Button btnMisInscripciones;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnInscripcion;
    }
}