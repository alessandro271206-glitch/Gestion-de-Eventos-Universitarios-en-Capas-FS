using CapaDatos;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CapaPresentacion
{
    public partial class FormReporte2 : Form
    {
        private NSede nSede = new NSede();
        private NIntanciaEvento nInstancia = new NIntanciaEvento();
        NCategoria nCategoria = new NCategoria();
        public FormReporte2()
        {
            InitializeComponent();
            EstiloWeb.AplicarReporte(this, "Aforo Máximo vs Inscripciones Reales por Categoría",
                label2, cbSedeReporte2, btnGraficar, ctrGrafico2, btnSalir);
            MostrarComboboxSede(nSede.ListarTodo());
        }

        private void MostrarComboboxSede(List<Sede> lista)
        {
            cbSedeReporte2.DataSource = null;
            cbSedeReporte2.Items.Clear();

            if (lista != null && lista.Count > 0)
            {
                cbSedeReporte2.DataSource = lista;
                cbSedeReporte2.ValueMember = "sedeID";
                cbSedeReporte2.DisplayMember = "nombreSede";
                cbSedeReporte2.SelectedIndex = 0;
            }
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            if (cbSedeReporte2.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una Sede.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSede = 0;
            if (cbSedeReporte2.SelectedItem is Sede)
            {
                Sede sedeElegida = (Sede)cbSedeReporte2.SelectedItem;
                idSede = sedeElegida.sedeID;
            }
            else
            {
                MessageBox.Show("Error de enlace de datos con la BD.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string semestre = "2026-1";
            GenerarGraficoBarrasDobles(idSede, semestre);
        }

        private void GenerarGraficoBarrasDobles(int idSede, string semestre)
        {
            List<Categoria> categorias = nCategoria.ListarTodo();
            List<InstanciaEvento> instancias = nInstancia.ListarParaReporte2(idSede, semestre);

            ctrGrafico2.Series.Clear();
            ctrGrafico2.Titles.Clear();
            ctrGrafico2.Titles.Add("Aforo Máximo vs Inscripciones Reales por Categoría");

            Series serieAforo = new Series("Aforo Ofrecido");
            serieAforo.ChartType = SeriesChartType.Column; 
            serieAforo.IsValueShownAsLabel = true;

            Series serieInscripciones = new Series("Inscripciones Reales");
            serieInscripciones.ChartType = SeriesChartType.Column;
            serieInscripciones.IsValueShownAsLabel = true;

            foreach (var categoria in categorias)
            {
                var instanciasDeCategoria = instancias.Where(i => i.Evento.categoriaID == categoria.categoriaID).ToList();
                int sumaAforo = instanciasDeCategoria.Sum(i => i.cuposTotal);
                int sumaInscripciones = instanciasDeCategoria.SelectMany(i => i.Inscripcion).Count();
                serieAforo.Points.AddXY(categoria.nombreCategoria, sumaAforo);
                serieInscripciones.Points.AddXY(categoria.nombreCategoria, sumaInscripciones);
            }

            ctrGrafico2.Series.Add(serieAforo);
            ctrGrafico2.Series.Add(serieInscripciones);
            ctrGrafico2.ChartAreas[0].AxisX.Interval = 1;
            ctrGrafico2.ChartAreas[0].AxisX.Title = "Categorías de Eventos";
            ctrGrafico2.ChartAreas[0].AxisY.Title = "Cantidad de Personas";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
