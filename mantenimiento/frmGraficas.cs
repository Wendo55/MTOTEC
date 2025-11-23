using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Drawing.Imaging; 

namespace mantenimiento
{
    public partial class frmGraficas : Form
    {
        private DataGridView dgvOrigen;

        public frmGraficas(DataGridView dgv)
        {
            InitializeComponent();
            dgvOrigen = dgv;

            LlenarFiltros();
            ConfigurarGrafico();
            AsignarEventos();
            CargarGrafica();
            ActualizarEstadisticas();
        }

        public frmGraficas()
        {
            InitializeComponent();

            LlenarFiltros();
            ConfigurarGrafico();
            AsignarEventos();
            CargarDatosPrueba();
            ActualizarEstadisticas();
        }

        private void ConfigurarGrafico()
        {
            chartMantenimientos.Series["Mantenimientos"].ChartType = SeriesChartType.Pie;
            chartMantenimientos.Series["Mantenimientos"].IsValueShownAsLabel = true;
            chartMantenimientos.Series["Mantenimientos"]["PieLabelStyle"] = "Outside";
            chartMantenimientos.Series["Mantenimientos"]["PieLineColor"] = "Black";
            chartMantenimientos.Series["Mantenimientos"].Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            chartMantenimientos.Series["Mantenimientos"].Points.Clear();

            chartMantenimientos.Legends[0].Font = new Font("Segoe UI", 10F);
            chartMantenimientos.Legends[0].BackColor = Color.Transparent;
        }

       
        private void LlenarFiltros()
        {
            cmbAño.Items.Clear();
            cmbAño.Items.Add("Todos");

            if (dgvOrigen != null)
            {
                foreach (DataGridViewRow row in dgvOrigen.Rows)
                {
                    if (row.Cells["FechaRealizacion"] != null &&
                        row.Cells["FechaRealizacion"].Value != null)
                    {
                        DateTime fecha;

                        if (DateTime.TryParse(row.Cells["FechaRealizacion"].Value.ToString(), out fecha))
                        {
                            if (!cmbAño.Items.Contains(fecha.Year.ToString()))
                                cmbAño.Items.Add(fecha.Year.ToString());
                        }
                    }
                }
            }

            cmbAño.SelectedIndex = 0;

            cmbMes.Items.Clear();
            cmbMes.Items.Add("Todos");
            cmbMes.Items.Add("Enero");
            cmbMes.Items.Add("Febrero");
            cmbMes.Items.Add("Marzo");
            cmbMes.Items.Add("Abril");
            cmbMes.Items.Add("Mayo");
            cmbMes.Items.Add("Junio");
            cmbMes.Items.Add("Julio");
            cmbMes.Items.Add("Agosto");
            cmbMes.Items.Add("Septiembre");
            cmbMes.Items.Add("Octubre");
            cmbMes.Items.Add("Noviembre");
            cmbMes.Items.Add("Diciembre");
            cmbMes.SelectedIndex = 0;
        }

   
        private void AsignarEventos()
        {
            btnActualizar.Click += BtnActualizar_Click;
            btnCerrar.Click += BtnCerrar_Click;

            btnGenerarPDF.Click += btnGenerarPDF_Click;
            btnExcel.Click += btnExcel_Click;

            cmbAño.SelectedIndexChanged += (s, e) => CargarGrafica();
            cmbMes.SelectedIndexChanged += (s, e) => CargarGrafica();
        }

        //TECNM I21050589
        private void CargarDatosPrueba()
        {
            Random rand = new Random();
            int pendientes = rand.Next(5, 15);
            int completados = rand.Next(10, 25);

            chartMantenimientos.Series["Mantenimientos"].Points.Clear();

            var ptPendiente = chartMantenimientos.Series["Mantenimientos"].Points.AddXY("⏳ Pendiente", pendientes);
            chartMantenimientos.Series["Mantenimientos"].Points[ptPendiente].Color = Color.FromArgb(243, 156, 18);
            chartMantenimientos.Series["Mantenimientos"].Points[ptPendiente].LabelForeColor = Color.FromArgb(52, 73, 94);

            var ptFinalizado = chartMantenimientos.Series["Mantenimientos"].Points.AddXY("✓ Completado", completados);
            chartMantenimientos.Series["Mantenimientos"].Points[ptFinalizado].Color = Color.FromArgb(46, 204, 113);
            chartMantenimientos.Series["Mantenimientos"].Points[ptFinalizado].LabelForeColor = Color.FromArgb(52, 73, 94);

            lblNumTotal.Text = (pendientes + completados).ToString();
            lblNumPendientes.Text = pendientes.ToString();
            lblNumFinalizados.Text = completados.ToString();
        }

 
        private void CargarGrafica()
        {
            if (dgvOrigen == null || dgvOrigen.Rows.Count == 0)
            {
                CargarDatosPrueba();
                return;
            }

            chartMantenimientos.Series["Mantenimientos"].Points.Clear();

            int pendientes = 0;
            int completados = 0;

            // Usamos ObtenerFilasFiltradas para aplicar el filtro
            List<DataGridViewRow> filasFiltradas = ObtenerFilasFiltradas();

            foreach (DataGridViewRow row in filasFiltradas)
            {
                string estado = row.Cells["Estado"].Value.ToString().ToUpper();

                switch (estado)
                {
                    case "PENDIENTE":
                        pendientes++;
                        break;
                    case "COMPLETADO":
                        completados++;
                        break;
                }
            }

            // CA096
            if (pendientes == 0 && completados == 0)
            {
                ActualizarEstadisticas(0, 0);
                return;
            }

            if (pendientes > 0)
            {
                var ptPendiente = chartMantenimientos.Series["Mantenimientos"].Points.AddXY("⏳ Pendiente", pendientes);
                chartMantenimientos.Series["Mantenimientos"].Points[ptPendiente].Color = Color.FromArgb(243, 156, 18);
            }

            if (completados > 0)
            {
                var ptFinalizado = chartMantenimientos.Series["Mantenimientos"].Points.AddXY("✓ Completado", completados);
                chartMantenimientos.Series["Mantenimientos"].Points[ptFinalizado].Color = Color.FromArgb(46, 204, 113);
            }

            ActualizarEstadisticas();
        }

            //ODIO ESTO FAK
        private List<DataGridViewRow> ObtenerFilasFiltradas()
        {
            List<DataGridViewRow> filasFiltradas = new List<DataGridViewRow>();

            if (dgvOrigen == null || dgvOrigen.Rows.Count == 0)
                return filasFiltradas;

            foreach (DataGridViewRow row in dgvOrigen.Rows)
            {
                if (row.Cells["Estado"] == null || row.Cells["Estado"].Value == null)
                    continue;

                DateTime fecha;
                if (row.Cells["FechaRealizacion"] != null && row.Cells["FechaRealizacion"].Value != null)
                {
                    if (!DateTime.TryParse(row.Cells["FechaRealizacion"].Value.ToString(), out fecha))
                        continue;
                }
                else
                    continue;

                if (cmbAño.SelectedIndex > 0)
                {
                    if (int.TryParse(cmbAño.SelectedItem.ToString(), out int anoSeleccionado))
                    {
                        if (fecha.Year != anoSeleccionado)
                            continue;
                    }
                }

                if (cmbMes.SelectedIndex > 0)
                {
                    int mesSeleccionado = cmbMes.SelectedIndex;

                    if (fecha.Month != mesSeleccionado)
                        continue;
                }

                // Si la fila pasa todos los filtros, la añadimos
                filasFiltradas.Add(row);
            }

            return filasFiltradas;
        }

    
        private void ActualizarEstadisticas(int pendientes, int completados)
        {
            int total = pendientes + completados;

            AnimarNumero(lblNumTotal, int.Parse(lblNumTotal.Text), total);
            AnimarNumero(lblNumPendientes, int.Parse(lblNumPendientes.Text), pendientes);
            AnimarNumero(lblNumFinalizados, int.Parse(lblNumFinalizados.Text), completados);
        }

    
        private void ActualizarEstadisticas()
        {
            int total = 0;
            int pendientes = 0;
            int completados = 0;

            foreach (var point in chartMantenimientos.Series["Mantenimientos"].Points)
            {
                int valor = (int)point.YValues[0];
                total += valor;

                if (point.AxisLabel.Contains("Pendiente"))
                    pendientes = valor;
                else if (point.AxisLabel.Contains("Completado"))
                    completados = valor;
            }

            AnimarNumero(lblNumTotal, int.Parse(lblNumTotal.Text), total);
            AnimarNumero(lblNumPendientes, int.Parse(lblNumPendientes.Text), pendientes);
            AnimarNumero(lblNumFinalizados, int.Parse(lblNumFinalizados.Text), completados);
        }

     
        private async void AnimarNumero(Label label, int inicio, int fin)
        {
            if (inicio == fin) return;

            int pasos = 20;
            double incremento = (double)(fin - inicio) / pasos;
            double valorActual = inicio;

            for (int i = 0; i < pasos; i++)
            {
                valorActual += incremento;
                label.Text = ((int)Math.Round(valorActual)).ToString();
                await System.Threading.Tasks.Task.Delay(20);
            }

            label.Text = fin.ToString();
        }

       
        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            btnActualizar.Enabled = false;
            btnActualizar.Text = "⏳ Actualizando...";

            CargarGrafica();

            System.Threading.Tasks.Task.Delay(500).ContinueWith(t =>
            {
                if (!this.IsDisposed)
                {
                    this.Invoke(new Action(() =>
                    {
                        btnActualizar.Text = "🔄 Actualizar";
                        btnActualizar.Enabled = true;

                        MessageBox.Show("✓ Gráfica actualizada correctamente",
                            "Actualización",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }));
                }
            });
        }

   
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Está seguro de que desea cerrar la ventana de gráficas?",
                "Confirmar cierre",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                this.Close();
        }

      
        public void CambiarTipoGrafico(SeriesChartType tipo)
        {
            chartMantenimientos.Series["Mantenimientos"].ChartType = tipo;

            switch (tipo)
            {
                case SeriesChartType.Pie:
                    chartMantenimientos.Series["Mantenimientos"].IsValueShownAsLabel = true;
                    chartMantenimientos.Series["Mantenimientos"]["PieLabelStyle"] = "Outside";
                    chartMantenimientos.Series["Mantenimientos"]["PieLineColor"] = "Black";
                    break;

                case SeriesChartType.Bar:
                case SeriesChartType.Column:
                    chartMantenimientos.Series["Mantenimientos"].IsValueShownAsLabel = true;
                    chartMantenimientos.ChartAreas[0].AxisX.Interval = 1;
                    chartMantenimientos.Series["Mantenimientos"]["PieLabelStyle"] = "";
                    break;

                case SeriesChartType.Doughnut:
                    chartMantenimientos.Series["Mantenimientos"].IsValueShownAsLabel = true;
                    chartMantenimientos.Series["Mantenimientos"]["DoughnutLabelStyle"] = "Outside";
                    chartMantenimientos.Series["Mantenimientos"]["PieLineColor"] = "Black";
                    break;
            }

            CargarGrafica();
        }

  
        public void ActualizarDesdeOrigen(DataGridView dgv)
        {
            dgvOrigen = dgv;
            CargarGrafica();
        }

      
        private void btnExcel_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> filas = ObtenerFilasFiltradas();

            if (filas.Count == 0)
            {
                MessageBox.Show("No hay datos filtrados para exportar a Excel.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = $"Mantenimientos_Exportacion_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = sfd.FileName;
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                   
                    string headers = string.Join(",", dgvOrigen.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText));
                    sb.AppendLine(headers);

                    foreach (DataGridViewRow row in filas)
                    {
                        
                        string[] values = row.Cells.Cast<DataGridViewCell>()
                                                   .Select(c => c.Value != null ? $"\"{c.Value.ToString().Replace("\"", "\"\"")}\"" : "")
                                                   .ToArray();
                        sb.AppendLine(string.Join(",", values));
                    }

                    File.WriteAllText(filePath, sb.ToString(), System.Text.Encoding.UTF8);

                    MessageBox.Show($"Exportación a Excel (CSV) exitosa en:\n{filePath}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al exportar a Excel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    
        private void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg";

            string filtroAno = cmbAño.SelectedIndex > 0 ? cmbAño.SelectedItem.ToString() : "TodoAno";
            string filtroMes = cmbMes.SelectedIndex > 0 ? cmbMes.SelectedItem.ToString() : "TodoMes";

            sfd.FileName = $"Grafico_Mantenimientos_{filtroAno}_{filtroMes}_{DateTime.Now:yyyyMMdd}.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ImageFormat imageFormat;

                    if (sfd.FilterIndex == 1) 
                    {
                        imageFormat = ImageFormat.Png;
                    }
                    else 
                    {
                        imageFormat = ImageFormat.Jpeg;
                    }

                   
                    using (Bitmap chartImage = new Bitmap(chartMantenimientos.Width, chartMantenimientos.Height))
                    {
                        chartMantenimientos.DrawToBitmap(chartImage, new Rectangle(0, 0, chartMantenimientos.Width, chartMantenimientos.Height));

                        chartImage.Save(sfd.FileName, imageFormat);
                    }

                    MessageBox.Show($"Gráfico exportado como imagen a:\n{sfd.FileName}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al exportar el gráfico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}