using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CapaPresentacion
{
    /// <summary>
    /// Utilidad centralizada para reestructurar y re-estilizar los Windows Forms
    /// existentes dándoles una apariencia tipo "portal web institucional"
    /// (login con tarjeta centrada, menús con sidebar de navegación y
    /// formularios internos dentro de tarjetas), usando únicamente controles
    /// y propiedades nativas de Windows Forms. No se toca la lógica de negocio:
    /// los botones y sus eventos Click se conservan tal cual estaban.
    /// </summary>
    public static class EstiloWeb
    {
        // Paleta general
        public static readonly Color Primario = ColorTranslator.FromHtml("#7B2FF0");
        public static readonly Color PrimarioOscuro = ColorTranslator.FromHtml("#5A1FB8");
        public static readonly Color Exito = ColorTranslator.FromHtml("#22A06B");
        public static readonly Color Peligro = ColorTranslator.FromHtml("#E23D6F");
        public static readonly Color Secundario = ColorTranslator.FromHtml("#4B5565");
        public static readonly Color FondoPagina = ColorTranslator.FromHtml("#EEF0F5");
        public static readonly Color FondoTarjeta = Color.White;
        public static readonly Color Texto = ColorTranslator.FromHtml("#1F2430");
        public static readonly Color TextoSuave = ColorTranslator.FromHtml("#8A93A6");
        public static readonly Color Borde = ColorTranslator.FromHtml("#DCE0E8");

        // Paleta "sidebar" (oscura, tipo aula virtual universitaria)
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#141A33");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#232B52");
        public static readonly Color SidebarTexto = ColorTranslator.FromHtml("#C7CEDD");

        // Paleta login
        private static readonly Color LoginArriba = ColorTranslator.FromHtml("#0B1330");
        private static readonly Color LoginAbajo = ColorTranslator.FromHtml("#1E2A55");

        // Degradado principal (cabeceras y botón de acción primario),
        // tomado del diseño de referencia "Mantenimiento de Usuarios".
        public static readonly Color GradienteInicio = ColorTranslator.FromHtml("#C43D8E");
        public static readonly Color GradienteFin = ColorTranslator.FromHtml("#7B2FF0");

        // Paleta de tabla estilo "web"
        public static readonly Color TablaCabecera = ColorTranslator.FromHtml("#15131C");
        public static readonly Color TablaFilaAlterna = ColorTranslator.FromHtml("#FAFAFC");
        public static readonly Color TablaSeleccion = ColorTranslator.FromHtml("#FBE3EF");

        public static readonly Color EtiquetaCampo = ColorTranslator.FromHtml("#7A8296");

        private static readonly Font FuenteBase = new Font("Segoe UI", 9F, FontStyle.Regular);
        private static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);

        // =====================================================================
        // 1) FORMULARIOS INTERNOS (CRUD): cabecera degradada + tarjeta de
        //    tabla (si el formulario tiene una grilla) + tarjeta de
        //    formulario con los campos organizados en una grilla de columnas
        //    y botones de acción con estilo "píldora", replicando el diseño
        //    de referencia (Mantenimiento de Usuarios).
        // =====================================================================
        public static void Aplicar(Form form, string titulo)
        {
            if (form == null) return;
            form.SuspendLayout();

            form.Text = titulo;
            form.Font = FuenteBase;
            form.BackColor = FondoPagina;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(760, 560);

            // 1) Se capturan y desprenden todos los controles originales.
            var originales = new List<Control>();
            foreach (Control c in form.Controls) originales.Add(c);
            foreach (Control c in originales) form.Controls.Remove(c);

            var grilla = originales.OfType<DataGridView>().FirstOrDefault();
            var botones = originales.OfType<Button>().ToList();
            var checks = originales.OfType<CheckBox>().ToList();
            var etiquetas = originales.OfType<Label>().ToList();
            var entradas = originales
                .Where(c => c is TextBox || c is ComboBox || c is DateTimePicker || c is NumericUpDown)
                .ToList();

            // 2) Se empareja cada campo de entrada con la etiqueta más cercana
            //    (misma fila o justo encima), igual que "CÓDIGO / NOMBRE / ..."
            //    en el diseño de referencia.
            var usadas = new HashSet<Label>();
            var pares = new List<Tuple<Label, Control>>();
            foreach (var entrada in entradas.OrderBy(c => c.Top).ThenBy(c => c.Left))
            {
                Label mejor = null;
                double mejorDistancia = double.MaxValue;
                foreach (var etiqueta in etiquetas)
                {
                    if (usadas.Contains(etiqueta)) continue;
                    double centroEtiqueta = etiqueta.Top + etiqueta.Height / 2.0;
                    double centroEntrada = entrada.Top + entrada.Height / 2.0;
                    bool mismaFila = Math.Abs(centroEtiqueta - centroEntrada) < 16 && etiqueta.Left <= entrada.Left + 12;
                    bool encima = etiqueta.Bottom <= entrada.Top + 10 && Math.Abs(etiqueta.Left - entrada.Left) < 80;
                    if (!mismaFila && !encima) continue;

                    double distancia = Math.Abs(etiqueta.Top - entrada.Top) + Math.Abs(etiqueta.Left - entrada.Left);
                    if (distancia < mejorDistancia) { mejorDistancia = distancia; mejor = etiqueta; }
                }
                if (mejor != null) usadas.Add(mejor);
                pares.Add(Tuple.Create(mejor, entrada));
            }
            var etiquetasSueltas = etiquetas.Where(e => !usadas.Contains(e))
                                             .OrderBy(e => e.Top).ThenBy(e => e.Left).ToList();
            pares = pares.OrderBy(p => p.Item2.Top).ThenBy(p => p.Item2.Left).ToList();

            // 3) Cabecera degradada (magenta -> violeta), igual al encabezado
            //    "Usuarios registrados" del diseño de referencia.
            var encabezado = new Panel { Name = "pnlEncabezadoWeb", Dock = DockStyle.Top, Height = 68 };
            encabezado.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new LinearGradientBrush(encabezado.ClientRectangle, GradienteInicio, GradienteFin, 0f))
                {
                    e.Graphics.FillRectangle(brush, encabezado.ClientRectangle);
                }
            };
            var lblTitulo = new Label
            {
                Text = titulo,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(28, 0, 0, 0)
            };
            encabezado.Controls.Add(lblTitulo);

            // 4) Zona de contenido, con scroll por si el formulario no entra
            //    completo en la pantalla.
            var contenido = new Panel
            {
                Name = "pnlContenidoWeb",
                Dock = DockStyle.Fill,
                BackColor = FondoPagina,
                AutoScroll = true
            };

            const int anchoDisponible = 1000;
            const int margenExterno = 24;
            int y = margenExterno;

            // 4.a) Tarjeta de tabla (si el formulario tiene una grilla de registros).
            if (grilla != null)
            {
                EstilizarGrilla(grilla);

                var tarjetaTabla = new Panel
                {
                    Name = "pnlTarjetaTablaWeb",
                    BackColor = FondoTarjeta,
                    Location = new Point(margenExterno, y),
                    Size = new Size(anchoDisponible, 250),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                AplicarBordeRedondeado(tarjetaTabla, 14);

                var lblTablaTitulo = new Label
                {
                    Text = titulo + " registrados",
                    Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
                    ForeColor = Texto,
                    AutoSize = false,
                    Location = new Point(20, 16),
                    Size = new Size(tarjetaTabla.Width - 40, 24),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };

                grilla.Parent?.Controls.Remove(grilla);
                grilla.Location = new Point(20, 48);
                grilla.Size = new Size(tarjetaTabla.Width - 40, tarjetaTabla.Height - 68);
                grilla.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

                tarjetaTabla.Controls.Add(lblTablaTitulo);
                tarjetaTabla.Controls.Add(grilla);
                contenido.Controls.Add(tarjetaTabla);

                y += tarjetaTabla.Height + 20;
            }

            // 4.b) Tarjeta de formulario: campos en grilla + filtros/checks + botones.
            var tarjetaForm = new Panel
            {
                Name = "pnlTarjetaFormWeb",
                BackColor = FondoTarjeta,
                Location = new Point(margenExterno, y),
                Size = new Size(anchoDisponible, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AplicarBordeRedondeado(tarjetaForm, 14);

            const int margenInterno = 24;
            int anchoInterno = anchoDisponible - margenInterno * 2;
            int columnas = pares.Count == 0 ? 1 : (pares.Count <= 2 ? pares.Count : 3);
            const int espacioColumnas = 20;
            int anchoColumna = columnas > 0
                ? (anchoInterno - espacioColumnas * (columnas - 1)) / columnas
                : anchoInterno;

            int cy = 24;
            int col = 0;
            int filaAltoMax = 0;

            foreach (var par in pares)
            {
                var etiquetaOriginal = par.Item1;
                var campo = par.Item2;
                int x = margenInterno + col * (anchoColumna + espacioColumnas);

                Label lblCampo = etiquetaOriginal ?? new Label();
                if (etiquetaOriginal != null) etiquetaOriginal.Parent?.Controls.Remove(etiquetaOriginal);

                string textoEtiqueta = (lblCampo.Text ?? "campo").Trim();
                if (textoEtiqueta.EndsWith(":")) textoEtiqueta = textoEtiqueta.Substring(0, textoEtiqueta.Length - 1);
                lblCampo.Text = textoEtiqueta.ToUpperInvariant();
                lblCampo.AutoSize = false;
                lblCampo.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                lblCampo.ForeColor = EtiquetaCampo;
                lblCampo.TextAlign = ContentAlignment.BottomLeft;
                lblCampo.Location = new Point(x, cy);
                lblCampo.Size = new Size(anchoColumna, 16);
                lblCampo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                tarjetaForm.Controls.Add(lblCampo);

                campo.Parent?.Controls.Remove(campo);
                EstilizarEntrada(campo);
                campo.Location = new Point(x, cy + 20);
                campo.Width = anchoColumna;
                campo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                tarjetaForm.Controls.Add(campo);
                campo.BringToFront();

                int altoFila = 20 + Math.Max(campo.Height, 28) + 18;
                filaAltoMax = Math.Max(filaAltoMax, altoFila);

                col++;
                if (col >= columnas)
                {
                    col = 0;
                    cy += filaAltoMax;
                    filaAltoMax = 0;
                }
            }
            if (col != 0) cy += filaAltoMax;

            // Etiquetas sueltas (p. ej. "Filtros:") como subtítulos de sección.
            foreach (var etiquetaSuelta in etiquetasSueltas)
            {
                etiquetaSuelta.Parent?.Controls.Remove(etiquetaSuelta);
                etiquetaSuelta.AutoSize = false;
                etiquetaSuelta.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                etiquetaSuelta.ForeColor = Texto;
                etiquetaSuelta.TextAlign = ContentAlignment.MiddleLeft;
                etiquetaSuelta.Location = new Point(margenInterno, cy);
                etiquetaSuelta.Size = new Size(anchoInterno, 22);
                etiquetaSuelta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                tarjetaForm.Controls.Add(etiquetaSuelta);
                cy += 30;
            }

            // Checkboxes (filtros), en fila.
            if (checks.Count > 0)
            {
                int cx = margenInterno;
                foreach (var check in checks)
                {
                    check.Parent?.Controls.Remove(check);
                    check.AutoSize = true;
                    check.FlatStyle = FlatStyle.Flat;
                    check.ForeColor = Texto;
                    check.Font = FuenteBase;
                    check.Cursor = Cursors.Hand;
                    check.Location = new Point(cx, cy);
                    tarjetaForm.Controls.Add(check);
                    cx += check.PreferredSize.Width + 32;
                }
                cy += 34;
            }

            // Línea separadora antes de los botones.
            var separador = new Panel
            {
                BackColor = Borde,
                Location = new Point(margenInterno, cy),
                Size = new Size(anchoInterno, 1),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            tarjetaForm.Controls.Add(separador);
            cy += 20;

            // 5) Botones de acción: "Salir" se separa al final, alineado a la
            //    izquierda pero con menor énfasis (como un enlace secundario).
            var botonSalir = botones.FirstOrDefault(b => (b.Text ?? "").ToLowerInvariant().Contains("salir"));
            var botonesAccion = botones.Where(b => b != botonSalir).ToList();

            int bx = margenInterno;
            foreach (var boton in botonesAccion)
            {
                boton.Parent?.Controls.Remove(boton);
                switch (ClasificarBoton(boton.Text))
                {
                    case EstiloBoton.Primario:
                        EstilizarBotonPrimario(boton);
                        break;
                    case EstiloBoton.Peligro:
                        EstilizarBotonContorno(boton, Peligro);
                        break;
                    default:
                        EstilizarBotonContorno(boton, Secundario);
                        break;
                }
                boton.Location = new Point(bx, cy);
                tarjetaForm.Controls.Add(boton);
                bx += boton.Width + 12;
            }

            if (botonSalir != null)
            {
                botonSalir.Parent?.Controls.Remove(botonSalir);
                EstilizarBotonTexto(botonSalir);
                botonSalir.Location = new Point(bx + 12, cy);
                tarjetaForm.Controls.Add(botonSalir);
                bx += botonSalir.Width + 12;
            }

            cy += 40 + 24;
            tarjetaForm.Size = new Size(anchoDisponible, Math.Max(cy, 80));
            contenido.Controls.Add(tarjetaForm);

            form.Controls.Add(contenido);
            form.Controls.Add(encabezado);

            int anchoForm = anchoDisponible + margenExterno * 2 + 40;
            int altoContenido = y + tarjetaForm.Height + margenExterno;
            int altoForm = Math.Min(920, encabezado.Height + altoContenido + 16);
            form.ClientSize = new Size(anchoForm, altoForm);

            form.ResumeLayout(true);
        }

        // =====================================================================
        // 4) REPORTES: misma cabecera degradada + tarjetas blancas que el
        //    resto del sistema, con una tarjeta de filtro (combo + botón) y
        //    una tarjeta para el gráfico. Las series del gráfico usan la
        //    misma paleta morada/magenta en vez de los colores por defecto.
        // =====================================================================
        public static void AplicarReporte(Form form, string titulo, Label lblFiltro, ComboBox cbFiltro,
            Button botonAccion, Chart grafico, Button botonSalir)
        {
            if (form == null) return;
            form.SuspendLayout();

            form.Text = titulo;
            form.Font = FuenteBase;
            form.BackColor = FondoPagina;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(780, 620);

            var originales = new List<Control>();
            foreach (Control c in form.Controls) originales.Add(c);
            foreach (Control c in originales) form.Controls.Remove(c);

            var encabezado = new Panel { Name = "pnlEncabezadoWeb", Dock = DockStyle.Top, Height = 68 };
            encabezado.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new LinearGradientBrush(encabezado.ClientRectangle, GradienteInicio, GradienteFin, 0f))
                {
                    e.Graphics.FillRectangle(brush, encabezado.ClientRectangle);
                }
            };
            var lblTituloHeader = new Label
            {
                Text = titulo,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(28, 0, 0, 0)
            };
            encabezado.Controls.Add(lblTituloHeader);

            var contenido = new Panel
            {
                Name = "pnlContenidoWeb",
                Dock = DockStyle.Fill,
                BackColor = FondoPagina,
                AutoScroll = true
            };

            const int anchoDisponible = 1000;
            const int margenExterno = 24;
            int y = margenExterno;

            // Tarjeta de filtro (Sede + botón Graficar/Filtrar).
            var tarjetaFiltro = new Panel
            {
                Name = "pnlTarjetaFiltroWeb",
                BackColor = FondoTarjeta,
                Location = new Point(margenExterno, y),
                Size = new Size(anchoDisponible, 92)
            };
            AplicarBordeRedondeado(tarjetaFiltro, 14);

            lblFiltro.Parent?.Controls.Remove(lblFiltro);
            string textoFiltro = (lblFiltro.Text ?? "campo").Trim().TrimEnd(':');
            lblFiltro.Text = textoFiltro.ToUpperInvariant();
            lblFiltro.AutoSize = false;
            lblFiltro.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFiltro.ForeColor = EtiquetaCampo;
            lblFiltro.TextAlign = ContentAlignment.BottomLeft;
            lblFiltro.Location = new Point(24, 14);
            lblFiltro.Size = new Size(220, 16);

            cbFiltro.Parent?.Controls.Remove(cbFiltro);
            EstilizarEntrada(cbFiltro);
            cbFiltro.Location = new Point(24, 34);
            cbFiltro.Width = 260;

            botonAccion.Parent?.Controls.Remove(botonAccion);
            EstilizarBotonPrimario(botonAccion);
            botonAccion.Location = new Point(24 + 260 + 16, 32);

            tarjetaFiltro.Controls.Add(lblFiltro);
            tarjetaFiltro.Controls.Add(cbFiltro);
            tarjetaFiltro.Controls.Add(botonAccion);
            contenido.Controls.Add(tarjetaFiltro);
            y += tarjetaFiltro.Height + 20;

            // Tarjeta del gráfico.
            grafico.Parent?.Controls.Remove(grafico);
            EstilizarGrafico(grafico);

            var tarjetaGrafico = new Panel
            {
                Name = "pnlTarjetaGraficoWeb",
                BackColor = FondoTarjeta,
                Location = new Point(margenExterno, y),
                Size = new Size(anchoDisponible, 420)
            };
            AplicarBordeRedondeado(tarjetaGrafico, 14);

            grafico.Location = new Point(20, 20);
            grafico.Size = new Size(tarjetaGrafico.Width - 40, tarjetaGrafico.Height - 40);
            tarjetaGrafico.Controls.Add(grafico);
            contenido.Controls.Add(tarjetaGrafico);
            y += tarjetaGrafico.Height + margenExterno;

            if (botonSalir != null)
            {
                botonSalir.Parent?.Controls.Remove(botonSalir);
                EstilizarBotonTexto(botonSalir);
                botonSalir.Location = new Point(margenExterno, y);
                contenido.Controls.Add(botonSalir);
                y += botonSalir.Height + margenExterno;
            }

            form.Controls.Add(contenido);
            form.Controls.Add(encabezado);

            int anchoForm = anchoDisponible + margenExterno * 2 + 40;
            int altoForm = Math.Min(920, encabezado.Height + y + 16);
            form.ClientSize = new Size(anchoForm, altoForm);

            form.ResumeLayout(true);
        }

        // Paleta morada/magenta para las series de los gráficos de reportes,
        // en vez de la paleta de colores por defecto de los Chart de WinForms.
        private static readonly Color[] PaletaSeriesReportes = new[]
        {
            ColorTranslator.FromHtml("#7B2FF0"),
            ColorTranslator.FromHtml("#C43D8E"),
            ColorTranslator.FromHtml("#5A1FB8"),
            ColorTranslator.FromHtml("#A85FE0"),
            ColorTranslator.FromHtml("#E38AC4"),
            ColorTranslator.FromHtml("#4B2AA0"),
        };

        private static void EstilizarGrafico(Chart grafico)
        {
            grafico.BackColor = FondoTarjeta;
            grafico.Palette = ChartColorPalette.None;
            grafico.PaletteCustomColors = PaletaSeriesReportes;

            foreach (ChartArea area in grafico.ChartAreas)
            {
                area.BackColor = FondoTarjeta;
                area.AxisX.LineColor = Borde;
                area.AxisY.LineColor = Borde;
                area.AxisX.MajorGrid.LineColor = Borde;
                area.AxisY.MajorGrid.LineColor = Borde;
                area.AxisX.LabelStyle.ForeColor = Texto;
                area.AxisY.LabelStyle.ForeColor = Texto;
                area.AxisX.TitleForeColor = TextoSuave;
                area.AxisY.TitleForeColor = TextoSuave;
            }
            foreach (Legend legend in grafico.Legends)
            {
                legend.BackColor = Color.Transparent;
                legend.Font = FuenteBase;
                legend.ForeColor = Texto;
            }
            grafico.Titles.Clear();
        }

        //    igual al patrón típico de portales universitarios.
        // =====================================================================
        public static void AplicarLogin(Form form, string tituloApp, string subtitulo,
            Label lblTitulo, Label lblUsuario, TextBox txtUsuario,
            Label lblPassword, TextBox txtPassword, Button btnIngresar)
        {
            if (form == null) return;
            form.SuspendLayout();

            form.Text = tituloApp;
            form.Font = FuenteBase;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ClientSize = new Size(900, 560);
            form.BackColor = LoginArriba;
            form.Paint += (s, e) =>
            {
                using (var brush = new LinearGradientBrush(form.ClientRectangle, LoginArriba, LoginAbajo, 90f))
                {
                    e.Graphics.FillRectangle(brush, form.ClientRectangle);
                }
            };

            const int anchoTarjeta = 400;

            var sombra = new Panel { Name = "pnlSombraLogin", BackColor = ColorTranslator.FromHtml("#08102A"), Size = new Size(anchoTarjeta, 1) };
            var tarjeta = new Panel { Name = "pnlTarjetaLogin", BackColor = Color.White, Size = new Size(anchoTarjeta, 1) };
            AplicarBordeRedondeado(tarjeta, 18);
            AplicarBordeRedondeado(sombra, 18);

            var logo = new Label
            {
                Text = tituloApp.Length > 0 ? tituloApp.Substring(0, 1).ToUpper() : "U",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Primario,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(64, 64),
                Location = new Point((anchoTarjeta - 64) / 2, 32)
            };
            AplicarBordeRedondeado(logo, 32);

            lblTitulo.Parent?.Controls.Remove(lblTitulo);
            lblTitulo.AutoSize = false;
            lblTitulo.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Texto;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Size = new Size(anchoTarjeta - 48, 26);
            lblTitulo.Location = new Point(24, 112);

            var lblSub = new Label
            {
                Text = subtitulo,
                Font = FuenteBase,
                ForeColor = TextoSuave,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(anchoTarjeta - 48, 20),
                Location = new Point(24, 140)
            };

            int y = 190;
            void ColocarCampo(Label lbl, TextBox txt)
            {
                lbl.Parent?.Controls.Remove(lbl);
                lbl.AutoSize = false;
                lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                lbl.ForeColor = TextoSuave;
                lbl.Size = new Size(anchoTarjeta - 64, 16);
                lbl.Location = new Point(32, y);
                y += 20;

                txt.Parent?.Controls.Remove(txt);
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = ColorTranslator.FromHtml("#F5F6FA");
                txt.ForeColor = Texto;
                txt.Font = new Font("Segoe UI", 10F);
                txt.Size = new Size(anchoTarjeta - 64, 26);
                txt.Location = new Point(32, y);
                y += 44;

                tarjeta.Controls.Add(lbl);
                tarjeta.Controls.Add(txt);
            }

            tarjeta.Controls.Add(logo);
            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblSub);
            ColocarCampo(lblUsuario, txtUsuario);
            txtPassword.UseSystemPasswordChar = true;
            ColocarCampo(lblPassword, txtPassword);

            btnIngresar.Parent?.Controls.Remove(btnIngresar);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.BackColor = Primario;
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.Size = new Size(anchoTarjeta - 64, 40);
            btnIngresar.Location = new Point(32, y + 8);
            AplicarBordeRedondeado(btnIngresar, 8);
            tarjeta.Controls.Add(btnIngresar);

            int altoTarjeta = y + 8 + btnIngresar.Height + 32;
            tarjeta.Size = new Size(anchoTarjeta, altoTarjeta);
            sombra.Size = new Size(anchoTarjeta, altoTarjeta);

            form.Controls.Add(sombra);
            form.Controls.Add(tarjeta);
            tarjeta.BringToFront();

            void Centrar()
            {
                tarjeta.Left = (form.ClientSize.Width - tarjeta.Width) / 2;
                tarjeta.Top = (form.ClientSize.Height - tarjeta.Height) / 2;
                sombra.Left = tarjeta.Left + 6;
                sombra.Top = tarjeta.Top + 6;
                form.Invalidate();
            }
            Centrar();
            form.Resize += (s, e) => Centrar();

            form.ResumeLayout(true);
        }

        // =====================================================================
        // 3) MENÚ PRINCIPAL: sidebar oscuro de navegación (con los botones
        //    ya existentes reubicados) + encabezado + panel de bienvenida.
        // =====================================================================
        public static void AplicarMenuPrincipal(Form form, string nombreSeccion, string bienvenida,
            Label lblEncabezadoOriginal, Button[] botonesNav, Button botonSalir = null)
        {
            if (form == null) return;
            form.SuspendLayout();

            form.Text = nombreSeccion;
            form.Font = FuenteBase;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = FondoPagina;
            form.ClientSize = new Size(960, 560);

            if (lblEncabezadoOriginal != null)
            {
                lblEncabezadoOriginal.Parent?.Controls.Remove(lblEncabezadoOriginal);
                lblEncabezadoOriginal.Visible = false;
            }

            var sidebar = new Panel { Name = "pnlSidebarWeb", Dock = DockStyle.Left, Width = 230, BackColor = Sidebar };

            var logo = new Label
            {
                Text = nombreSeccion.Length > 0 ? nombreSeccion.Substring(0, 1).ToUpper() : "U",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Primario,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(44, 44),
                Location = new Point(20, 24)
            };
            AplicarBordeRedondeado(logo, 22);

            var lblNombreSeccion = new Label
            {
                Text = nombreSeccion,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(160, 44),
                Location = new Point(76, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(lblNombreSeccion);

            int y = 96;
            foreach (var boton in botonesNav)
            {
                boton.Parent?.Controls.Remove(boton);
                EstilizarBotonNav(boton, boton == botonesNav[0]);
                boton.Size = new Size(sidebar.Width - 32, 44);
                boton.Location = new Point(16, y);
                sidebar.Controls.Add(boton);
                y += 52;
            }

            if (botonSalir != null)
            {
                botonSalir.Parent?.Controls.Remove(botonSalir);
                botonSalir.FlatStyle = FlatStyle.Flat;
                botonSalir.FlatAppearance.BorderSize = 0;
                botonSalir.BackColor = Sidebar;
                botonSalir.ForeColor = Peligro;
                botonSalir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                botonSalir.TextAlign = ContentAlignment.MiddleLeft;
                botonSalir.Padding = new Padding(16, 0, 0, 0);
                botonSalir.Cursor = Cursors.Hand;
                botonSalir.Size = new Size(sidebar.Width, 48);
                botonSalir.Dock = DockStyle.Bottom;
                sidebar.Controls.Add(botonSalir);
            }

            var encabezado = new Panel { Name = "pnlEncabezadoWeb", Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
            var lblTituloHeader = new Label
            {
                Text = nombreSeccion,
                ForeColor = Texto,
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0)
            };
            var lineaHeader = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Borde };
            encabezado.Controls.Add(lblTituloHeader);
            encabezado.Controls.Add(lineaHeader);

            var contenido = new Panel { Name = "pnlContenidoWeb", Dock = DockStyle.Fill, BackColor = FondoPagina };
            var tarjetaBienvenida = new Panel
            {
                Size = new Size(520, 160),
                BackColor = Color.White
            };
            AplicarBordeRedondeado(tarjetaBienvenida, 14);
            var lblBienvenidaTitulo = new Label
            {
                Text = bienvenida,
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                ForeColor = PrimarioOscuro,
                AutoSize = false,
                Size = new Size(tarjetaBienvenida.Width - 48, 30),
                Location = new Point(24, 28)
            };
            var lblBienvenidaSub = new Label
            {
                Text = "Usa las opciones del menú lateral para continuar.",
                Font = FuenteBase,
                ForeColor = TextoSuave,
                AutoSize = false,
                Size = new Size(tarjetaBienvenida.Width - 48, 40),
                Location = new Point(24, 66)
            };
            tarjetaBienvenida.Controls.Add(lblBienvenidaTitulo);
            tarjetaBienvenida.Controls.Add(lblBienvenidaSub);
            contenido.Controls.Add(tarjetaBienvenida);

            void CentrarBienvenida()
            {
                tarjetaBienvenida.Left = (contenido.Width - tarjetaBienvenida.Width) / 2;
                tarjetaBienvenida.Top = (contenido.Height - tarjetaBienvenida.Height) / 2;
            }
            contenido.Resize += (s, e) => CentrarBienvenida();

            form.Controls.Add(contenido);
            form.Controls.Add(encabezado);
            form.Controls.Add(sidebar);

            CentrarBienvenida();
            form.ResumeLayout(true);
        }

        // =====================================================================
        // Botones de los formularios CRUD: clasificación + estilos
        // =====================================================================
        private enum EstiloBoton { Primario, Peligro, Secundario }

        private static EstiloBoton ClasificarBoton(string textoBoton)
        {
            string t = (textoBoton ?? string.Empty).ToLowerInvariant();
            if (Contiene(t, "eliminar", "cancelar", "borrar", "canselar"))
                return EstiloBoton.Peligro;
            if (Contiene(t, "registrar", "guardar", "aceptar", "confirmar", "inscrib", "enviar", "ingresar", "iniciar"))
                return EstiloBoton.Primario;
            return EstiloBoton.Secundario;
        }

        /// <summary>Botón "píldora" con relleno degradado (acción principal: Guardar/Registrar/Inscribirte...).</summary>
        private static void EstilizarBotonPrimario(Button boton)
        {
            string texto = boton.Text;
            PrepararBotonBase(boton);
            boton.ForeColor = Color.Transparent;

            boton.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, boton.Width - 1, boton.Height - 1);
                using (var ruta = CrearRutaRedondeada(rect, 8))
                using (var brush = new LinearGradientBrush(rect, GradienteInicio, GradienteFin, 0f))
                {
                    e.Graphics.FillPath(brush, ruta);
                }
                TextRenderer.DrawText(e.Graphics, texto, boton.Font, rect, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        /// <summary>Botón "píldora" con contorno de color y fondo blanco (Nuevo/Modificar/Eliminar/Buscar...).</summary>
        private static void EstilizarBotonContorno(Button boton, Color color)
        {
            string texto = boton.Text;
            PrepararBotonBase(boton);
            boton.ForeColor = Color.Transparent;

            Color fondoActual = FondoTarjeta;
            boton.MouseEnter += (s, e) => { fondoActual = ControlPaint.Light(color, 0.92f); boton.Invalidate(); };
            boton.MouseLeave += (s, e) => { fondoActual = FondoTarjeta; boton.Invalidate(); };

            boton.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, boton.Width - 1, boton.Height - 1);
                using (var ruta = CrearRutaRedondeada(rect, 8))
                using (var relleno = new SolidBrush(fondoActual))
                using (var pluma = new Pen(color, 1.4f))
                {
                    e.Graphics.FillPath(relleno, ruta);
                    e.Graphics.DrawPath(pluma, ruta);
                }
                TextRenderer.DrawText(e.Graphics, texto, boton.Font, rect, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        /// <summary>Botón tipo enlace, sin contorno (Salir).</summary>
        private static void EstilizarBotonTexto(Button boton)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = FondoTarjeta;
            boton.ForeColor = TextoSuave;
            boton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            boton.Height = 38;
            boton.Width = Math.Max(boton.Width, TextRenderer.MeasureText(boton.Text, boton.Font).Width + 24);
            boton.FlatAppearance.MouseOverBackColor = FondoTarjeta;
            boton.MouseEnter += (s, e) => boton.ForeColor = Peligro;
            boton.MouseLeave += (s, e) => boton.ForeColor = TextoSuave;
        }

        private static void PrepararBotonBase(Button boton)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            boton.Height = 38;
            int anchoTexto = TextRenderer.MeasureText(boton.Text, boton.Font).Width;
            boton.Width = Math.Max(boton.Width, anchoTexto + 56);
            AplicarBordeRedondeado(boton, 8);
        }

        private static void EstilizarBotonNav(Button boton, bool activo)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = activo ? SidebarHover : Sidebar;
            boton.ForeColor = activo ? Color.White : SidebarTexto;
            boton.Font = new Font("Segoe UI", 9.5F, activo ? FontStyle.Bold : FontStyle.Regular);
            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.Padding = new Padding(16, 0, 0, 0);
            boton.Cursor = Cursors.Hand;
            boton.FlatAppearance.MouseOverBackColor = SidebarHover;

            boton.MouseEnter += (s, e) => boton.BackColor = SidebarHover;
            boton.MouseLeave += (s, e) => boton.BackColor = activo ? SidebarHover : Sidebar;

            AplicarBordeRedondeado(boton, 6);
        }

        // =====================================================================
        // Campos de entrada (TextBox / ComboBox / DateTimePicker / NumericUpDown)
        // =====================================================================
        private static void EstilizarEntrada(Control campo)
        {
            switch (campo)
            {
                case TextBox texto:
                    texto.BorderStyle = BorderStyle.FixedSingle;
                    texto.BackColor = Color.White;
                    texto.ForeColor = Texto;
                    texto.Font = FuenteBase;
                    texto.Height = 28;
                    break;
                case ComboBox combo:
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = Color.White;
                    combo.ForeColor = Texto;
                    combo.Font = FuenteBase;
                    break;
                case DateTimePicker fecha:
                    fecha.Font = FuenteBase;
                    fecha.CalendarForeColor = Texto;
                    fecha.CalendarMonthBackground = Color.White;
                    break;
                case NumericUpDown numero:
                    numero.Font = FuenteBase;
                    numero.BorderStyle = BorderStyle.FixedSingle;
                    break;
            }
        }

        private static void EstilizarGrilla(DataGridView grilla)
        {
            grilla.BorderStyle = BorderStyle.None;
            grilla.BackgroundColor = FondoTarjeta;
            grilla.GridColor = Borde;
            grilla.RowHeadersVisible = false;
            grilla.EnableHeadersVisualStyles = false;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.MultiSelect = false;
            grilla.Font = FuenteBase;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToResizeRows = false;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grilla.ColumnHeadersDefaultCellStyle.BackColor = TablaCabecera;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = TablaCabecera;
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            grilla.ColumnHeadersHeight = 38;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grilla.DefaultCellStyle.BackColor = Color.White;
            grilla.DefaultCellStyle.ForeColor = Texto;
            grilla.DefaultCellStyle.SelectionBackColor = TablaSeleccion;
            grilla.DefaultCellStyle.SelectionForeColor = Texto;
            grilla.DefaultCellStyle.Padding = new Padding(8, 4, 4, 4);

            grilla.AlternatingRowsDefaultCellStyle.BackColor = TablaFilaAlterna;
            grilla.AlternatingRowsDefaultCellStyle.SelectionBackColor = TablaSeleccion;
            grilla.AlternatingRowsDefaultCellStyle.SelectionForeColor = Texto;
            grilla.RowTemplate.Height = 32;
        }

        private static bool Contiene(string texto, params string[] palabras)
        {
            foreach (var palabra in palabras)
            {
                if (texto.Contains(palabra)) return true;
            }
            return false;
        }

        // =====================================================================
        // Bordes redondeados (Region + GraphicsPath, técnica nativa de WinForms)
        // =====================================================================
        private static GraphicsPath CrearRutaRedondeada(Rectangle rect, int radio)
        {
            var path = new GraphicsPath();
            int d = Math.Min(radio * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Aplica un borde redondeado estilo web a un control usando
        /// Region + GraphicsPath (técnica nativa de WinForms).
        /// </summary>
        private static void AplicarBordeRedondeado(Control control, int radio)
        {
            void Redondear()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                var rect = new Rectangle(0, 0, control.Width, control.Height);
                using (var path = CrearRutaRedondeada(rect, radio))
                {
                    control.Region = new Region(path);
                }
            }

            Redondear();
            control.SizeChanged += (s, e) => Redondear();
        }
    }
}
