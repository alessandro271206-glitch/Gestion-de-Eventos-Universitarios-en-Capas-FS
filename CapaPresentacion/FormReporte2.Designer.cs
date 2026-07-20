namespace CapaPresentacion
{
    partial class FormReporte2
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
            this.label2 = new System.Windows.Forms.Label();
            this.cbSedeReporte2 = new System.Windows.Forms.ComboBox();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.ctrGrafico2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(575, 431);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Sede:";
            // 
            // cbSedeReporte2
            // 
            this.cbSedeReporte2.FormattingEnabled = true;
            this.cbSedeReporte2.Location = new System.Drawing.Point(53, 12);
            this.cbSedeReporte2.Name = "cbSedeReporte2";
            this.cbSedeReporte2.Size = new System.Drawing.Size(121, 21);
            this.cbSedeReporte2.TabIndex = 4;
            // 
            // btnGraficar
            // 
            this.btnGraficar.Location = new System.Drawing.Point(99, 50);
            this.btnGraficar.Name = "btnGraficar";
            this.btnGraficar.Size = new System.Drawing.Size(75, 23);
            this.btnGraficar.TabIndex = 5;
            this.btnGraficar.Text = "Graficar";
            this.btnGraficar.UseVisualStyleBackColor = true;
            this.btnGraficar.Click += new System.EventHandler(this.btnGraficar_Click);
            // 
            // ctrGrafico2
            // 
            chartArea2.Name = "ChartArea1";
            this.ctrGrafico2.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ctrGrafico2.Legends.Add(legend2);
            this.ctrGrafico2.Location = new System.Drawing.Point(219, 12);
            this.ctrGrafico2.Name = "ctrGrafico2";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.ctrGrafico2.Series.Add(series2);
            this.ctrGrafico2.Size = new System.Drawing.Size(431, 413);
            this.ctrGrafico2.TabIndex = 6;
            this.ctrGrafico2.Text = "chart1";
            // 
            // FormReporte2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 466);
            this.Controls.Add(this.ctrGrafico2);
            this.Controls.Add(this.btnGraficar);
            this.Controls.Add(this.cbSedeReporte2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSalir);
            this.Name = "FormReporte2";
            this.Text = "FormReporte2";
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbSedeReporte2;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctrGrafico2;
    }
}