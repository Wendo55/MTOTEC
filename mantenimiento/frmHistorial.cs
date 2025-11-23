using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace mantenimiento
{
    public partial class frmHistorial : Form
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Mantenimiento;Trusted_Connection=True;";
        private DataGridView dgvMantenimientosOriginal;

        public frmHistorial(DataGridView dgvMantenimientos)
        {
            InitializeComponent();

            // Guardar referencia al DataGridView original
            dgvMantenimientosOriginal = dgvMantenimientos;

            // Inicializar controles
            InicializarComboEstado();
            ConfigurarDataGridView();

            // Cargar todos los datos inicialmente
            CargarHistorial();
        }

        private void InicializarComboEstado()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En proceso");
            cmbEstado.Items.Add("Completado");
            cmbEstado.SelectedIndex = 0;
        }

        private void ConfigurarDataGridView()
        {
            // Limpiar columnas existentes
            dgvHistorial.Columns.Clear();

            // Agregar columnas
            dgvHistorial.Columns.Add("ID", "ID");
            dgvHistorial.Columns.Add("NumeroSerie", "Número de Serie");
            dgvHistorial.Columns.Add("Descripcion", "Descripción");
            dgvHistorial.Columns.Add("NombreUsuario", "Usuario");
            dgvHistorial.Columns.Add("Ubicacion", "Ubicación");
            dgvHistorial.Columns.Add("FechaRealizacion", "Fecha Realización");
            dgvHistorial.Columns.Add("FechaProximo", "Próximo Mantenimiento");
            dgvHistorial.Columns.Add("Estado", "Estado");

            // Ocultar columna ID
            dgvHistorial.Columns["ID"].Visible = false;

            // Configurar anchos de columnas
            dgvHistorial.Columns["NumeroSerie"].Width = 120;
            dgvHistorial.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvHistorial.Columns["NombreUsuario"].Width = 150;
            dgvHistorial.Columns["Ubicacion"].Width = 150;
            dgvHistorial.Columns["FechaRealizacion"].Width = 120;
            dgvHistorial.Columns["FechaProximo"].Width = 150;
            dgvHistorial.Columns["Estado"].Width = 100;
        }

        private void CargarHistorial(DateTime? fechaDesde = null, DateTime? fechaHasta = null, string estadoFiltro = "Todos")
        {
            try
            {
                dgvHistorial.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Construir consulta con filtros
                    string query = "SELECT * FROM Mantenimientos WHERE 1=1";

                    if (fechaDesde.HasValue)
                    {
                        query += " AND FechaRealizacion >= @fechaDesde";
                    }

                    if (fechaHasta.HasValue)
                    {
                        query += " AND FechaRealizacion <= @fechaHasta";
                    }

                    if (estadoFiltro != "Todos")
                    {
                        query += " AND UPPER(Estado) = @estado";
                    }

                    query += " ORDER BY FechaRealizacion DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (fechaDesde.HasValue)
                        cmd.Parameters.AddWithValue("@fechaDesde", fechaDesde.Value.Date);

                    if (fechaHasta.HasValue)
                        cmd.Parameters.AddWithValue("@fechaHasta", fechaHasta.Value.Date.AddDays(1).AddSeconds(-1));

                    if (estadoFiltro != "Todos")
                        cmd.Parameters.AddWithValue("@estado", estadoFiltro.ToUpper());

                    SqlDataReader reader = cmd.ExecuteReader();

                    int totalRegistros = 0;

                    while (reader.Read())
                    {
                        dgvHistorial.Rows.Add(
                            reader["ID"],
                            reader["NumeroSerie"]?.ToString() ?? "",
                            reader["Descripcion"]?.ToString() ?? "",
                            reader["NombreUsuario"]?.ToString() ?? "",
                            reader["Ubicacion"]?.ToString() ?? "",
                            reader["FechaRealizacion"] != DBNull.Value ?
                                Convert.ToDateTime(reader["FechaRealizacion"]).ToString("dd/MM/yyyy") : "",
                            reader["FechaProximo"] != DBNull.Value ?
                                Convert.ToDateTime(reader["FechaProximo"]).ToString("dd/MM/yyyy") : "",
                            reader["Estado"]?.ToString() ?? ""
                        );
                        totalRegistros++;
                    }

                    reader.Close();

                    // Actualizar título con cantidad de registros
                    lblSubtitulo.Text = $"Total de registros encontrados: {totalRegistros}";

                    // Aplicar formato de colores a las celdas según el estado
                    AplicarFormatoEstado();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al cargar historial:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFormatoEstado()
        {
            foreach (DataGridViewRow row in dgvHistorial.Rows)
            {
                if (row.Cells["Estado"].Value != null)
                {
                    string estado = row.Cells["Estado"].Value.ToString().ToUpper();

                    switch (estado)
                    {
                        case "PENDIENTE":
                            row.Cells["Estado"].Style.BackColor = Color.FromArgb(255, 235, 205);
                            row.Cells["Estado"].Style.ForeColor = Color.FromArgb(204, 102, 0);
                            break;
                        case "EN PROCESO":
                            row.Cells["Estado"].Style.BackColor = Color.FromArgb(173, 216, 230);
                            row.Cells["Estado"].Style.ForeColor = Color.FromArgb(0, 102, 204);
                            break;
                        case "COMPLETADO":
                            row.Cells["Estado"].Style.BackColor = Color.FromArgb(144, 238, 144);
                            row.Cells["Estado"].Style.ForeColor = Color.FromArgb(0, 100, 0);
                            break;
                    }

                    // Centrar el texto del estado
                    row.Cells["Estado"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fechaDesde = dtpDesde.Checked ? (DateTime?)dtpDesde.Value.Date : null;
                DateTime? fechaHasta = dtpHasta.Checked ? (DateTime?)dtpHasta.Value.Date : null;
                string estadoFiltro = cmbEstado.SelectedItem?.ToString() ?? "Todos";

                // Validar que la fecha desde sea menor o igual a la fecha hasta
                if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde > fechaHasta)
                {
                    MessageBox.Show("⚠️ La fecha 'Desde' no puede ser mayor a la fecha 'Hasta'",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CargarHistorial(fechaDesde, fechaHasta, estadoFiltro);

                MessageBox.Show("✅ Filtros aplicados correctamente",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al aplicar filtros:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvHistorial.Rows.Count == 0)
            {
                MessageBox.Show("⚠️ No hay registros para exportar",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Preguntar formato de exportación
            DialogResult resultado = MessageBox.Show(
                "¿Deseas exportar a PDF?\n\n" +
                "Sí = PDF con formato profesional\n" +
                "No = CSV para Excel",
                "Formato de Exportación",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Cancel)
                return;

            if (resultado == DialogResult.Yes)
            {
                ExportarAPDF();
            }
            else
            {
                ExportarACSV();
            }
        }

        private void ExportarAPDF()
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivos PDF|*.pdf";
                saveDialog.Title = "Guardar Historial en PDF";
                saveDialog.FileName = $"Historial_Mantenimientos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                // Crear documento PDF
                Document doc = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveDialog.FileName, FileMode.Create));

                doc.Open();

                // Título
                iTextSharp.text.Font tituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                Paragraph titulo = new Paragraph("HISTORIAL DE MANTENIMIENTOS", tituloFont);
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 10f;
                doc.Add(titulo);

                // Fecha de generación
                iTextSharp.text.Font fechaFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                Paragraph fecha = new Paragraph($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", fechaFont);
                fecha.Alignment = Element.ALIGN_CENTER;
                fecha.SpacingAfter = 20f;
                doc.Add(fecha);

                // Crear tabla
                PdfPTable tabla = new PdfPTable(7);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 12f, 20f, 15f, 15f, 12f, 12f, 10f });

                // Encabezados
                iTextSharp.text.Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9, BaseColor.WHITE);
                string[] headers = { "N° Serie", "Descripción", "Usuario", "Ubicación", "Fecha Real.", "Próximo Mtto", "Estado" };

                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, headerFont));
                    cell.BackgroundColor = new BaseColor(52, 73, 94);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5;
                    tabla.AddCell(cell);
                }

                // Datos
                iTextSharp.text.Font dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 8);

                foreach (DataGridViewRow row in dgvHistorial.Rows)
                {
                    if (row.IsNewRow) continue;

                    tabla.AddCell(new Phrase(row.Cells["NumeroSerie"].Value?.ToString() ?? "", dataFont));
                    tabla.AddCell(new Phrase(row.Cells["Descripcion"].Value?.ToString() ?? "", dataFont));
                    tabla.AddCell(new Phrase(row.Cells["NombreUsuario"].Value?.ToString() ?? "", dataFont));
                    tabla.AddCell(new Phrase(row.Cells["Ubicacion"].Value?.ToString() ?? "", dataFont));
                    tabla.AddCell(new Phrase(row.Cells["FechaRealizacion"].Value?.ToString() ?? "", dataFont));
                    tabla.AddCell(new Phrase(row.Cells["FechaProximo"].Value?.ToString() ?? "", dataFont));

                    // Celda de estado con color
                    string estado = row.Cells["Estado"].Value?.ToString() ?? "";
                    PdfPCell celdaEstado = new PdfPCell(new Phrase(estado, dataFont));
                    celdaEstado.HorizontalAlignment = Element.ALIGN_CENTER;

                    switch (estado.ToUpper())
                    {
                        case "PENDIENTE":
                            celdaEstado.BackgroundColor = new BaseColor(255, 235, 205);
                            break;
                        case "EN PROCESO":
                            celdaEstado.BackgroundColor = new BaseColor(173, 216, 230);
                            break;
                        case "COMPLETADO":
                            celdaEstado.BackgroundColor = new BaseColor(144, 238, 144);
                            break;
                    }

                    tabla.AddCell(celdaEstado);
                }

                doc.Add(tabla);

                // Pie de página
                Paragraph pie = new Paragraph($"\nTotal de registros: {dgvHistorial.Rows.Count}", fechaFont);
                pie.Alignment = Element.ALIGN_RIGHT;
                pie.SpacingBefore = 10f;
                doc.Add(pie);

                doc.Close();
                writer.Close();

                MessageBox.Show($"✅ PDF exportado exitosamente\n\n📂 Ubicación:\n{saveDialog.FileName}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("¿Deseas abrir el PDF?", "Abrir PDF",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(saveDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al exportar a PDF:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarACSV()
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivos CSV|*.csv";
                saveDialog.Title = "Guardar Historial en CSV";
                saveDialog.FileName = $"Historial_Mantenimientos_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                using (StreamWriter sw = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                {
                    // Escribir encabezados
                    sw.WriteLine("N° Serie,Descripción,Usuario,Ubicación,Fecha Realización,Próximo Mantenimiento,Estado");

                    // Escribir datos
                    foreach (DataGridViewRow row in dgvHistorial.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string linea = string.Format("{0},{1},{2},{3},{4},{5},{6}",
                            EscaparCSV(row.Cells["NumeroSerie"].Value?.ToString()),
                            EscaparCSV(row.Cells["Descripcion"].Value?.ToString()),
                            EscaparCSV(row.Cells["NombreUsuario"].Value?.ToString()),
                            EscaparCSV(row.Cells["Ubicacion"].Value?.ToString()),
                            EscaparCSV(row.Cells["FechaRealizacion"].Value?.ToString()),
                            EscaparCSV(row.Cells["FechaProximo"].Value?.ToString()),
                            EscaparCSV(row.Cells["Estado"].Value?.ToString())
                        );

                        sw.WriteLine(linea);
                    }
                }

                MessageBox.Show($"✅ CSV exportado exitosamente\n\n📂 Ubicación:\n{saveDialog.FileName}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("¿Deseas abrir la carpeta?", "Abrir Carpeta",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start("explorer.exe", "/select," + saveDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al exportar a CSV:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string EscaparCSV(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return "";

            // Si contiene coma, comillas o salto de línea, encerrar entre comillas
            if (valor.Contains(",") || valor.Contains("\"") || valor.Contains("\n"))
            {
                // Duplicar las comillas internas
                valor = valor.Replace("\"", "\"\"");
                return $"\"{valor}\"";
            }

            return valor;
        }
    }
}