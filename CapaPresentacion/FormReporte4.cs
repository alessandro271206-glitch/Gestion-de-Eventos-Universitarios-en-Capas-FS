using CapaDatos;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CapaPresentacion
{
    public partial class FormReporte4 : Form
    {
        private NSede nSede = new NSede();
        private NEvaluacion nEvaluacion = new NEvaluacion();

        public FormReporte4()
        {
            InitializeComponent();
            EstiloWeb.AplicarReporte(this, "Promedio de Calificaciones por Categoría",
                label2, cbSedeReporte4, btnGraficar, ctrGrafico4, btnSalir);
            MostrarComboboxSede(nSede.ListarTodo());
        }
        private void btnGraficar_Click_1(object sender, EventArgs e)
        {
            if (cbSedeReporte4.SelectedIndex == -1) return;

            int idSede = ((Sede)cbSedeReporte4.SelectedItem).sedeID;
            string semestre = "2026-1";

            var datos = nEvaluacion.ListarPromediosPorCategoria(idSede, semestre);

            ctrGrafico4.Series.Clear();
            ctrGrafico4.Titles.Clear();
            ctrGrafico4.Titles.Add("Promedio de Calificaciones por Categoría");

            Series serie = new Series("Promedio")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (var item in datos)
            {
                var dic = (Dictionary<string, object>)item;
                serie.Points.AddXY((string)dic["Categoria"], Math.Round(Convert.ToDouble(dic["Promedio"]), 2));
            }

            ctrGrafico4.Series.Add(serie);
            ctrGrafico4.ChartAreas[0].AxisX.Title = "Categorías";
            ctrGrafico4.ChartAreas[0].AxisY.Title = "Promedio (1-5)";
            ctrGrafico4.ChartAreas[0].AxisY.Maximum = 5;
        }
        private void MostrarComboboxSede(List<Sede> lista)
        {
            cbSedeReporte4.DataSource = null;
            cbSedeReporte4.Items.Clear();

            if (lista != null && lista.Count > 0)
            {
                cbSedeReporte4.DataSource = lista;
                cbSedeReporte4.ValueMember = "sedeID";
                cbSedeReporte4.DisplayMember = "nombreSede";
                cbSedeReporte4.SelectedIndex = 0;
            }
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
