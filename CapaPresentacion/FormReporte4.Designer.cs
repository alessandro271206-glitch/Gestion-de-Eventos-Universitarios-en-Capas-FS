namespace CapaPresentacion
{
    partial class FormReporte4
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
            this.ctrGrafico4 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.cbSedeReporte4 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico4)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(580, 421);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // ctrGrafico4
            // 
            chartArea2.Name = "ChartArea1";
            this.ctrGrafico4.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ctrGrafico4.Legends.Add(legend2);
            this.ctrGrafico4.Location = new System.Drawing.Point(224, 2);
            this.ctrGrafico4.Name = "ctrGrafico4";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.ctrGrafico4.Series.Add(series2);
            this.ctrGrafico4.Size = new System.Drawing.Size(431, 413);
            this.ctrGrafico4.TabIndex = 14;
            this.ctrGrafico4.Text = "chart1";
            // 
            // btnGraficar
            // 
            this.btnGraficar.Location = new System.Drawing.Point(110, 54);
            this.btnGraficar.Name = "btnGraficar";
            this.btnGraficar.Size = new System.Drawing.Size(75, 23);
            this.btnGraficar.TabIndex = 13;
            this.btnGraficar.Text = "Graficar";
            this.btnGraficar.UseVisualStyleBackColor = true;
            this.btnGraficar.Click += new System.EventHandler(this.btnGraficar_Click_1);
            // 
            // cbSedeReporte4
            // 
            this.cbSedeReporte4.FormattingEnabled = true;
            this.cbSedeReporte4.Location = new System.Drawing.Point(64, 16);
            this.cbSedeReporte4.Name = "cbSedeReporte4";
            this.cbSedeReporte4.Size = new System.Drawing.Size(121, 21);
            this.cbSedeReporte4.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Sede:";
            // 
            // FormReporte4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(671, 453);
            this.Controls.Add(this.ctrGrafico4);
            this.Controls.Add(this.btnGraficar);
            this.Controls.Add(this.cbSedeReporte4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSalir);
            this.Name = "FormReporte4";
            this.Text = "FormReporte4";
            ((System.ComponentModel.ISupportInitialize)(this.ctrGrafico4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctrGrafico4;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.ComboBox cbSedeReporte4;
        private System.Windows.Forms.Label label2;
    }
}