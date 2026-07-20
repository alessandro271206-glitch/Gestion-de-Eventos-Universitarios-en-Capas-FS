using CapaDatos;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CapaPresentacion
{
    public partial class FormReporte3 : Form
    {
        private NSede nSede = new NSede();
        private NInscripcion nInscripcion = new NInscripcion();
        private NAsistencia nAsistencia = new NAsistencia();

        public FormReporte3()
        {
            InitializeComponent();
            EstiloWeb.AplicarReporte(this, "Tasa de Deserción por Día y Bloque Horario",
                label2, cbSedeReporte3, btnGraficar, ctrGrafico3, btnSalir);
            MostrarComboboxSede(nSede.ListarTodo());
        }

        private void MostrarComboboxSede(List<Sede> lista)
        {
            cbSedeReporte3.DataSource = null;
            cbSedeReporte3.Items.Clear();

            if (lista != null && lista.Count > 0)
            {
                cbSedeReporte3.DataSource = lista;
                cbSedeReporte3.ValueMember = "sedeID";
                cbSedeReporte3.DisplayMember = "nombreSede";
                cbSedeReporte3.SelectedIndex = 0;
            }
        }
        private void btnGraficar_Click_1(object sender, EventArgs e)
        {
            if (cbSedeReporte3.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una Sede.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSede = 0;
            if (cbSedeReporte3.SelectedItem is Sede)
            {
                Sede sedeElegida = (Sede)cbSedeReporte3.SelectedItem;
                idSede = sedeElegida.sedeID;
            }
            else
            {
                MessageBox.Show("Error de enlace de datos con la BD.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string semestre = "2026-1";
            CargarReporteDesercion(idSede, semestre);
        }
        private void CargarReporteDesercion(int idSede, string semestre)
        {
            List<Inscripcion> inscripciones = nInscripcion.ListarPorFiltros(idSede, semestre);
            List<Asistencia> asistencias = nAsistencia.ListarPorFiltros(idSede, semestre);

            ctrGrafico3.Series.Clear();
            ctrGrafico3.Titles.Clear();
            ctrGrafico3.Titles.Add("Tasa de Deserción por Día y Bloque Horario");

            DayOfWeek[] diasSemana = {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
            };

            string[] nombresDias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

            var bloquesHorarios = new[] {
                new { Nombre = "Turno Mañana (08:00 - 12:59)", HoraInicio = 8, HoraFin = 12 },
                new { Nombre = "Turno Tarde (13:00 - 17:59)", HoraInicio = 13, HoraFin = 17 },
                new { Nombre = "Turno Noche (18:00 - 22:00)", HoraInicio = 18, HoraFin = 22 }
            };

            foreach (var bloque in bloquesHorarios)
            {
                Series linea = new Series(bloque.Nombre);
                linea.ChartType = SeriesChartType.Line;
                linea.BorderWidth = 3;
                linea.MarkerStyle = MarkerStyle.Circle;
                linea.MarkerSize = 8;
                linea.LabelFormat = "0'%'";

                for (int i = 0; i < diasSemana.Length; i++)
                {
                    DayOfWeek diaActual = diasSemana[i];

                    int totalInscritos = inscripciones.Count(ins =>
                        ins.InstanciaEvento.fechaHoraInicio.DayOfWeek == diaActual &&
                        ins.InstanciaEvento.fechaHoraInicio.Hour >= bloque.HoraInicio &&
                        ins.InstanciaEvento.fechaHoraInicio.Hour <= bloque.HoraFin
                    );

                    int totalAsistidos = asistencias.Count(asis =>
                        asis.Inscripcion.InstanciaEvento.fechaHoraInicio.DayOfWeek == diaActual &&
                        asis.Inscripcion.InstanciaEvento.fechaHoraInicio.Hour >= bloque.HoraInicio &&
                        asis.Inscripcion.InstanciaEvento.fechaHoraInicio.Hour <= bloque.HoraFin
                    );

                    int noAsistieron = totalInscritos - totalAsistidos;
                    double tasaDesercion = totalInscritos > 0
                        ? ((double)noAsistieron / totalInscritos) * 100
                        : 0;

                    int indicePunto = linea.Points.AddXY(nombresDias[i], tasaDesercion);
                    linea.Points[indicePunto].IsValueShownAsLabel = (tasaDesercion > 0);
                }

                ctrGrafico3.Series.Add(linea);
            }

            ctrGrafico3.ChartAreas[0].AxisX.Interval = 1;
            ctrGrafico3.ChartAreas[0].AxisX.Title = "Días de la Semana";
            ctrGrafico3.ChartAreas[0].AxisY.Title = "Porcentaje de Inasistencia (%)";
            ctrGrafico3.ChartAreas[0].AxisY.Maximum = 100;
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
