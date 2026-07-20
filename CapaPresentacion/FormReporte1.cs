using CapaDatos;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CapaPresentacion
{
    public partial class FormReporte1 : Form
    {
        private NSede nSede = new NSede();
        private NCarrera nCarrera = new NCarrera();
        private NCategoria nCategoria = new NCategoria();
        private NAsistencia nAsistencia = new NAsistencia();

        public FormReporte1()
        {
            InitializeComponent();
            EstiloWeb.AplicarReporte(this, "Afinidad Académica por Categoría",
                label2, cbSedeReporte1, btnFiltrar, ctrGrafico1, btnSalir);
            MostrarComboboxSede(nSede.ListarTodo());
        }

        private void MostrarComboboxSede(List<Sede> lista)
        {
            cbSedeReporte1.DataSource = null;
            cbSedeReporte1.Items.Clear();

            if (lista != null && lista.Count > 0)
            {
                cbSedeReporte1.DataSource = lista;
                cbSedeReporte1.ValueMember = "sedeID";
                cbSedeReporte1.DisplayMember = "nombreSede";
                cbSedeReporte1.SelectedIndex = 0;
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (cbSedeReporte1.Text == "")
            {
                MessageBox.Show("Seleccione una Sede.");
                return;
            }

            int idSede = 0;

            if (cbSedeReporte1.SelectedItem is Sede)
            {
                Sede sedeElegida = (Sede)cbSedeReporte1.SelectedItem;
                idSede = sedeElegida.sedeID;
            }
            else
            {
                MessageBox.Show("Error de enlace de datos con la BD.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string semestre = "2026-1";
            CargarReporteAfinidad(idSede, semestre);
        }

        private void CargarReporteAfinidad(int idSede, string semestre)
        {
            List<Carrera> carreras = nCarrera.ListarTodo();
            List<Categoria> categorias = nCategoria.ListarTodo();
            List<Asistencia> asistencias = nAsistencia.ListarPorFiltros(idSede, semestre);

            ctrGrafico1.Series.Clear();
            ctrGrafico1.Titles.Clear();
            ctrGrafico1.Titles.Add("Afinidad Académica por Categoría");

            foreach (var categoria in categorias)
            {
                Series serie = new Series(categoria.nombreCategoria);
                serie.ChartType = SeriesChartType.StackedColumn100;
                serie.IsValueShownAsLabel = true;
                serie.LabelFormat = "#.##'%'";
                ctrGrafico1.Series.Add(serie);
            }

            foreach (var carrera in carreras)
            {
                foreach (var categoria in categorias)
                {
                    int contadorAsistencias = 0;

                    foreach (var asis in asistencias)
                    {
                        if (asis.Inscripcion != null && asis.Inscripcion.Usuario != null &&
                            asis.Inscripcion.InstanciaEvento != null && asis.Inscripcion.InstanciaEvento.Evento != null)
                        {
                            if (asis.Inscripcion.Usuario.carreraID == carrera.carreraID &&
                                asis.Inscripcion.InstanciaEvento.Evento.categoriaID == categoria.categoriaID)
                            {
                                contadorAsistencias++;
                            }
                        }
                    }

                    int indicePunto = ctrGrafico1.Series[categoria.nombreCategoria].Points.AddXY(carrera.nombreCarrera, contadorAsistencias);

                    ctrGrafico1.Series[categoria.nombreCategoria].Points[indicePunto].IsValueShownAsLabel = (contadorAsistencias > 0);
                }
            }

            ctrGrafico1.ChartAreas[0].AxisX.Interval = 1;
            ctrGrafico1.ChartAreas[0].AxisX.Title = "Carreras";
            ctrGrafico1.ChartAreas[0].AxisY.Title = "Porcentaje de Asistencia";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}