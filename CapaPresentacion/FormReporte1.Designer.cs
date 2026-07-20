namespace CapaPresentacion
{
    partial class FormReporte1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnSalir = new System.Windows.Forms.Button();
            this.ctrGrafico1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label2 = new System.Windows.Forms.Label();
            this.cbSedeReporte1 = new System.Windows.Forms.ComboBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(586, 460);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 0;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // ctrGrafico1
            // 
            chartArea2.Name = "ChartArea1";
            this.ctrGrafico1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ctrGrafico1.Legends.Add(legend2);
            this.ctrGrafico1.Location = new System.Drawing.Point(216, 4);
            this.ctrGrafico1.Name = "ctrGrafico1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.ctrGrafico1.Series.Add(series2);
            this.ctrGrafico1.Size = new System.Drawing.Size(445, 437);
            this.ctrGrafico1.TabIndex = 1;
            this.ctrGrafico1.Text = "Grafico 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Sede: ";
            // 
            // cbSedeReporte1
            // 
            this.cbSedeReporte1.FormattingEnabled = true;
            this.cbSedeReporte1.Location = new System.Drawing.Point(65, 10);
            this.cbSedeReporte1.Name = "cbSedeReporte1";
            this.cbSedeReporte1.Size = new System.Drawing.Size(121, 21);
            this.cbSedeReporte1.TabIndex = 5;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(111, 37);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrar.TabIndex = 6;
            this.btnFiltrar.Text = "Graficar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // FormReporte1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 495);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.cbSedeReporte1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ctrGrafico1);
            this.Controls.Add(this.btnSalir);
            this.Name = "FormReporte1";
            this.Text = "FormReporte1";
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctrGrafico1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbSedeReporte1;
        private System.Windows.Forms.Button btnFiltrar;
    }
}