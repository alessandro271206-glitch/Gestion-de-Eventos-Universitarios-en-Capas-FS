namespace CapaPresentacion
{
    partial class FormAmbiente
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
            this.btnModificarAmbiente = new System.Windows.Forms.Button();
            this.tbCapacidadMaxima = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRegistrarAmbiente = new System.Windows.Forms.Button();
            this.cbSede = new System.Windows.Forms.ComboBox();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgAmbiente = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgAmbiente)).BeginInit();
            this.SuspendLayout();
            // 
            // btnModificarAmbiente
            // 
            this.btnModificarAmbiente.Location = new System.Drawing.Point(121, 180);
            this.btnModificarAmbiente.Name = "btnModificarAmbiente";
            this.btnModificarAmbiente.Size = new System.Drawing.Size(102, 23);
            this.btnModificarAmbiente.TabIndex = 67;
            this.btnModificarAmbiente.Text = "Modificar ";
            this.btnModificarAmbiente.UseVisualStyleBackColor = true;
            this.btnModificarAmbiente.Click += new System.EventHandler(this.btnModificarAmbiente_Click);
            // 
            // tbCapacidadMaxima
            // 
            this.tbCapacidadMaxima.Location = new System.Drawing.Point(121, 108);
            this.tbCapacidadMaxima.Name = "tbCapacidadMaxima";
            this.tbCapacidadMaxima.Size = new System.Drawing.Size(151, 20);
            this.tbCapacidadMaxima.TabIndex = 66;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 13);
            this.label4.TabIndex = 63;
            this.label4.Text = "Capacidad Maxima:";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(11, 417);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(122, 23);
            this.btnSalir.TabIndex = 62;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(229, 180);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(128, 23);
            this.btnEliminar.TabIndex = 61;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRegistrarAmbiente
            // 
            this.btnRegistrarAmbiente.Location = new System.Drawing.Point(15, 180);
            this.btnRegistrarAmbiente.Name = "btnRegistrarAmbiente";
            this.btnRegistrarAmbiente.Size = new System.Drawing.Size(93, 23);
            this.btnRegistrarAmbiente.TabIndex = 60;
            this.btnRegistrarAmbiente.Text = "Registrar";
            this.btnRegistrarAmbiente.UseVisualStyleBackColor = true;
            this.btnRegistrarAmbiente.Click += new System.EventHandler(this.btnRegistrarAmbiente_Click);
            // 
            // cbSede
            // 
            this.cbSede.FormattingEnabled = true;
            this.cbSede.Location = new System.Drawing.Point(121, 75);
            this.cbSede.Name = "cbSede";
            this.cbSede.Size = new System.Drawing.Size(121, 21);
            this.cbSede.TabIndex = 59;
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(121, 43);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(151, 20);
            this.tbNombre.TabIndex = 58;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 13);
            this.label3.TabIndex = 56;
            this.label3.Text = "Nombre del Abiente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 55;
            this.label2.Text = "Sede:";
            // 
            // dgAmbiente
            // 
            this.dgAmbiente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAmbiente.Location = new System.Drawing.Point(372, 14);
            this.dgAmbiente.Name = "dgAmbiente";
            this.dgAmbiente.Size = new System.Drawing.Size(421, 393);
            this.dgAmbiente.TabIndex = 53;
            // 
            // FormAmbiente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnModificarAmbiente);
            this.Controls.Add(this.tbCapacidadMaxima);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnRegistrarAmbiente);
            this.Controls.Add(this.cbSede);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgAmbiente);
            this.Name = "FormAmbiente";
            this.Text = "FormAmbiente";
            ((System.ComponentModel.ISupportInitialize)(this.dgAmbiente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnModificarAmbiente;
        private System.Windows.Forms.TextBox tbCapacidadMaxima;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegistrarAmbiente;
        private System.Windows.Forms.ComboBox cbSede;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgAmbiente;
    }
}