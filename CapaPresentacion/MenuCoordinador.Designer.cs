namespace CapaPresentacion
{
    partial class MenuCoordinador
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
            this.btnSectorAmbiente = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSectorUsuario = new System.Windows.Forms.Button();
            this.btnSectorEvento = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSectorAmbiente
            // 
            this.btnSectorAmbiente.Location = new System.Drawing.Point(538, 197);
            this.btnSectorAmbiente.Name = "btnSectorAmbiente";
            this.btnSectorAmbiente.Size = new System.Drawing.Size(185, 41);
            this.btnSectorAmbiente.TabIndex = 12;
            this.btnSectorAmbiente.Text = "Sector Ambiente";
            this.btnSectorAmbiente.UseVisualStyleBackColor = true;
            this.btnSectorAmbiente.Click += new System.EventHandler(this.btnSectorAmbiente_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(15, 406);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(95, 25);
            this.btnSalir.TabIndex = 11;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(275, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "MENU COORDINADOR";
            // 
            // btnSectorUsuario
            // 
            this.btnSectorUsuario.Location = new System.Drawing.Point(279, 197);
            this.btnSectorUsuario.Name = "btnSectorUsuario";
            this.btnSectorUsuario.Size = new System.Drawing.Size(185, 41);
            this.btnSectorUsuario.TabIndex = 9;
            this.btnSectorUsuario.Text = "Sector Usuario";
            this.btnSectorUsuario.UseVisualStyleBackColor = true;
            this.btnSectorUsuario.Click += new System.EventHandler(this.btnSectorUsuario_Click);
            // 
            // btnSectorEvento
            // 
            this.btnSectorEvento.Location = new System.Drawing.Point(39, 197);
            this.btnSectorEvento.Name = "btnSectorEvento";
            this.btnSectorEvento.Size = new System.Drawing.Size(176, 41);
            this.btnSectorEvento.TabIndex = 8;
            this.btnSectorEvento.Text = "Sector Evento";
            this.btnSectorEvento.UseVisualStyleBackColor = true;
            this.btnSectorEvento.Click += new System.EventHandler(this.btnSectorEvento_Click);
            // 
            // MenuCoordinador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSectorAmbiente);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSectorUsuario);
            this.Controls.Add(this.btnSectorEvento);
            this.Name = "MenuCoordinador";
            this.Text = "MenuCoordinador";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSectorAmbiente;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSectorUsuario;
        private System.Windows.Forms.Button btnSectorEvento;
    }
}