namespace CapaPresentacion
{
    partial class FormReporte3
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
            this.ctrGrafico3 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.cbSedeReporte3 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico3)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(577, 445);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // ctrGrafico3
            // 
            chartArea2.Name = "ChartArea1";
            this.ctrGrafico3.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ctrGrafico3.Legends.Add(legend2);
            this.ctrGrafico3.Location = new System.Drawing.Point(221, 12);
            this.ctrGrafico3.Name = "ctrGrafico3";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.ctrGrafico3.Series.Add(series2);
            this.ctrGrafico3.Size = new System.Drawing.Size(431, 413);
            this.ctrGrafico3.TabIndex = 10;
            this.ctrGrafico3.Text = "chart1";
            // 
            // btnGraficar
            // 
            this.btnGraficar.Location = new System.Drawing.Point(101, 50);
            this.btnGraficar.Name = "btnGraficar";
            this.btnGraficar.Size = new System.Drawing.Size(75, 23);
            this.btnGraficar.TabIndex = 9;
            this.btnGraficar.Text = "Graficar";
            this.btnGraficar.UseVisualStyleBackColor = true;
            this.btnGraficar.Click += new System.EventHandler(this.btnGraficar_Click_1);
            // 
            // cbSedeReporte3
            // 
            this.cbSedeReporte3.FormattingEnabled = true;
            this.cbSedeReporte3.Location = new System.Drawing.Point(55, 12);
            this.cbSedeReporte3.Name = "cbSedeReporte3";
            this.cbSedeReporte3.Size = new System.Drawing.Size(121, 21);
            this.cbSedeReporte3.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Sede:";
            // 
            // FormReporte3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(665, 480);
            this.Controls.Add(this.ctrGrafico3);
            this.Controls.Add(this.btnGraficar);
            this.Controls.Add(this.cbSedeReporte3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSalir);
            this.Name = "FormReporte3";
            this.Text = "FormReporte3";
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctrGrafico3;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.ComboBox cbSedeReporte3;
        private System.Windows.Forms.Label label2;
    }
}