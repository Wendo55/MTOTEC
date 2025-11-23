using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Linq;

namespace mantenimiento
{
    public partial class frmDashboard : Form
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Mantenimiento;Trusted_Connection=True;";

        public frmDashboard()
        {
            InitializeComponent();

            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnGenerarPDF.Click += btnGenerarPDF_Click;
            btnFiltrar.Click += btnFiltrar_Click;
            btnLimpiarFiltro.Click += btnLimpiarFiltro_Click;

            CrearBaseDatosYTabla();
            ConfigurarFiltros();
            CargarDatos();
            ActualizarEstadisticas();
        }

        private void ConfigurarFiltros()
        {
            cmbMes.Items.Clear();
            cmbMes.Items.Add("Todos los meses");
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

            cmbAño.Items.Clear();
            cmbAño.Items.Add("Todos los años");
            int añoActual = DateTime.Now.Year;
            for (int i = añoActual; i >= añoActual - 5; i--)
            {
                cmbAño.Items.Add(i.ToString());
            }
            cmbAño.SelectedIndex = 0;
        }

        private void CrearBaseDatosYTabla()
        {
            try
            {
                string masterConnection = @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;";
                using (SqlConnection conn = new SqlConnection(masterConnection))
                {
                    conn.Open();
                    string checkDb = "SELECT database_id FROM sys.databases WHERE Name = 'Mantenimiento'";
                    SqlCommand cmdCheck = new SqlCommand(checkDb, conn);
                    object result = cmdCheck.ExecuteScalar();
                    if (result == null)
                    {
                        string createDb = "CREATE DATABASE Mantenimiento";
                        SqlCommand cmdCreate = new SqlCommand(createDb, conn);
                        cmdCreate.ExecuteNonQuery();
                        MessageBox.Show("Base de datos 'Mantenimiento' creada exitosamente ", "Éxito");
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string checkTable = "SELECT COUNT(*) FROM sys.tables WHERE name = 'Mantenimientos'";
                    SqlCommand cmdCheckTable = new SqlCommand(checkTable, conn);
                    int tableExists = Convert.ToInt32(cmdCheckTable.ExecuteScalar());

                    if (tableExists > 0)
                    {
                        string checkColumn = @"SELECT COUNT(*) FROM sys.columns 
                                               WHERE object_id = OBJECT_ID('Mantenimientos') 
                                               AND name = 'Estado'";
                        SqlCommand cmdCheckColumn = new SqlCommand(checkColumn, conn);
                        int hasNewStructure = Convert.ToInt32(cmdCheckColumn.ExecuteScalar());

                        if (hasNewStructure == 0)
                        {
                            var result = MessageBox.Show(
                                "La tabla tiene una estructura antigua.\n\n" +
                                "¿Deseas actualizar la estructura?\n\n" +
                                "ADVERTENCIA: Esto eliminará todos los datos existentes ",
                                "Actualizar Estructura",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (result == DialogResult.Yes)
                            {
                                // Eliminar tabla antigua
                                SqlCommand cmdDrop = new SqlCommand("DROP TABLE Mantenimientos", conn);
                                cmdDrop.ExecuteNonQuery();

                                // Crear tabla nueva
                                CrearTablaNueva(conn);
                                MessageBox.Show("Tabla actualizada exitosamente ", "Éxito");
                            }
                        }
                    }
                    else
                    {
                        CrearTablaNueva(conn);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear BD o tabla: {ex.Message}");
            }
        }

        private void CrearTablaNueva(SqlConnection conn)
        {
            string createTable = @"
                CREATE TABLE Mantenimientos (
                    ID INT PRIMARY KEY IDENTITY(1,1),
                    Descripcion NVARCHAR(500),
                    NombreUsuario NVARCHAR(100),
                    Ubicacion NVARCHAR(200),
                    FechaRealizacion DATETIME,
                    FechaProximo DATETIME,
                    NumeroSerie NVARCHAR(100),
                    Estado NVARCHAR(50) NOT NULL DEFAULT 'Pendiente'
                )";
            SqlCommand cmd = new SqlCommand(createTable, conn);
            cmd.ExecuteNonQuery();

            try
            {
                SqlCommand cmdPath = new SqlCommand("SELECT physical_name FROM sys.master_files WHERE database_id = DB_ID('Mantenimiento')", conn);
                SqlDataReader reader = cmdPath.ExecuteReader();
                string ubicacion = "";
                while (reader.Read())
                {
                    ubicacion += reader[0].ToString() + "\n";
                }
                reader.Close();

                MessageBox.Show($"✅ Tabla creada exitosamente \n\n" +
                                $"📂 Ubicación de la base de datos:\n{ubicacion}\n\n" +
                                $"📌 Cadena de conexión:\n{connectionString}",
                                "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
        }


        private void CargarDatos(int? mes = null, int? año = null)
        {
            try
            {
                if (dgvMantenimientos.Columns.Count == 0)
                {
                    dgvMantenimientos.Columns.Add("ID", "ID");
                    dgvMantenimientos.Columns.Add("Descripcion", "Descripción");
                    dgvMantenimientos.Columns.Add("NombreUsuario", "Nombre Usuario");
                    dgvMantenimientos.Columns.Add("Ubicacion", "Ubicación");
                    dgvMantenimientos.Columns.Add("FechaRealizacion", "Fecha Realización");
                    dgvMantenimientos.Columns.Add("FechaProximo", "Próximo Mantenimiento");
                    dgvMantenimientos.Columns.Add("NumeroSerie", "Número de Serie");
                    dgvMantenimientos.Columns.Add("Estado", "Estado");

                    dgvMantenimientos.Columns["ID"].Visible = false;
                }

                dgvMantenimientos.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Mantenimientos WHERE 1=1";

                    if (mes.HasValue)
                    {
                        query += " AND MONTH(FechaRealizacion) = @mes";
                    }
                    if (año.HasValue)
                    {
                        query += " AND YEAR(FechaRealizacion) = @año";
                    }

                    query += " ORDER BY ID DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (mes.HasValue)
                        cmd.Parameters.AddWithValue("@mes", mes.Value);
                    if (año.HasValue)
                        cmd.Parameters.AddWithValue("@año", año.Value);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvMantenimientos.Rows.Add(
                            reader["ID"],
                            reader["Descripcion"]?.ToString() ?? "",
                            reader["NombreUsuario"]?.ToString() ?? "",
                            reader["Ubicacion"]?.ToString() ?? "",
                            reader["FechaRealizacion"] != DBNull.Value ?
                                Convert.ToDateTime(reader["FechaRealizacion"]).ToString("dd/MM/yyyy") : "",
                            reader["FechaProximo"] != DBNull.Value ?
                                Convert.ToDateTime(reader["FechaProximo"]).ToString("dd/MM/yyyy") : "",
                            reader["NumeroSerie"]?.ToString() ?? "",
                            reader["Estado"]?.ToString() ?? ""
                        );
                    }
                }

                ActualizarEstadisticas(mes, año);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void ActualizarEstadisticas(int? mes = null, int? año = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string filtroMesAño = "";
                    if (mes.HasValue)
                        filtroMesAño += " AND MONTH(FechaRealizacion) = @mes";
                    if (año.HasValue)
                        filtroMesAño += " AND YEAR(FechaRealizacion) = @año";

                    string queryTotal = "SELECT COUNT(*) FROM Mantenimientos WHERE 1=1" + filtroMesAño;
                    SqlCommand cmdTotal = new SqlCommand(queryTotal, conn);
                    if (mes.HasValue)
                        cmdTotal.Parameters.AddWithValue("@mes", mes.Value);
                    if (año.HasValue)
                        cmdTotal.Parameters.AddWithValue("@año", año.Value);
                    int total = Convert.ToInt32(cmdTotal.ExecuteScalar());

                    string queryPendientes = "SELECT COUNT(*) FROM Mantenimientos WHERE UPPER(Estado) = 'PENDIENTE'" + filtroMesAño;
                    SqlCommand cmdPendientes = new SqlCommand(queryPendientes, conn);
                    if (mes.HasValue)
                        cmdPendientes.Parameters.AddWithValue("@mes", mes.Value);
                    if (año.HasValue)
                        cmdPendientes.Parameters.AddWithValue("@año", año.Value);
                    int pendientes = Convert.ToInt32(cmdPendientes.ExecuteScalar());

                    string queryCompletados = "SELECT COUNT(*) FROM Mantenimientos WHERE UPPER(Estado) = 'COMPLETADO'" + filtroMesAño;
                    SqlCommand cmdCompletados = new SqlCommand(queryCompletados, conn);
                    if (mes.HasValue)
                        cmdCompletados.Parameters.AddWithValue("@mes", mes.Value);
                    if (año.HasValue)
                        cmdCompletados.Parameters.AddWithValue("@año", año.Value);
                    int completados = Convert.ToInt32(cmdCompletados.ExecuteScalar());

                    lblNumTotal.Text = total.ToString();
                    lblNumPendientes.Text = pendientes.ToString();
                    lblNumCompletados.Text = completados.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estadísticas: {ex.Message}");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            int? mes = null;
            int? año = null;

            if (cmbMes.SelectedIndex > 0)
            {
                mes = cmbMes.SelectedIndex; 
            }

            if (cmbAño.SelectedIndex > 0)
            {
                if (int.TryParse(cmbAño.SelectedItem.ToString(), out int añoSeleccionado))
                {
                    año = añoSeleccionado;
                }
            }

            CargarDatos(mes, año);
            MessageBox.Show("Filtros aplicados ", "Información");
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            cmbMes.SelectedIndex = 0;
            cmbAño.SelectedIndex = 0;
            CargarDatos();
            MessageBox.Show("Filtros limpiados ", "Información");
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                frmNuevoEditar frm = new frmNuevoEditar();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"INSERT INTO Mantenimientos 
                                             (Descripcion, NombreUsuario, Ubicacion, FechaRealizacion, FechaProximo, NumeroSerie, Estado)
                                             VALUES (@desc, @usuario, @ubicacion, @fReal, @fProx, @serie, @estado)";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@desc", frm.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@usuario", frm.NombreUsuario ?? "");
                        cmd.Parameters.AddWithValue("@ubicacion", frm.Ubicacion ?? "");
                        cmd.Parameters.AddWithValue("@fReal", frm.FechaRealizacion == DateTime.MinValue ? (object)DBNull.Value : frm.FechaRealizacion);
                        cmd.Parameters.AddWithValue("@fProx", frm.FechaProximo == DateTime.MinValue ? (object)DBNull.Value : frm.FechaProximo);
                        cmd.Parameters.AddWithValue("@serie", frm.NumeroSerie ?? "");
                        cmd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(frm.EstadoSeleccionado) ? "Pendiente" : frm.EstadoSeleccionado);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        MessageBox.Show($"✅ Mantenimiento agregado exitosamente 😺\n\n" +
                                        $"Filas insertadas: {filasAfectadas}\n" +
                                        $"Usuario: {frm.NombreUsuario}\n" +
                                        $"Número de Serie: {frm.NumeroSerie}",
                                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al agregar mantenimiento:\n\n{ex.Message}\n\nStackTrace:\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMantenimientos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un mantenimiento ");
                return;
            }

            try
            {
                int idRegistro = Convert.ToInt32(dgvMantenimientos.CurrentRow.Cells["ID"].Value);

                string estadoActual = dgvMantenimientos.CurrentRow.Cells["Estado"].Value?.ToString() ?? "Pendiente";

                DateTime fechaRealizacion = DateTime.MinValue;
                if (dgvMantenimientos.CurrentRow.Cells["FechaRealizacion"].Value != null &&
                    DateTime.TryParse(dgvMantenimientos.CurrentRow.Cells["FechaRealizacion"].Value.ToString(), out DateTime fr))
                {
                    fechaRealizacion = fr;
                }

                DateTime fechaProximo = DateTime.MinValue;
                if (dgvMantenimientos.CurrentRow.Cells["FechaProximo"].Value != null &&
                    DateTime.TryParse(dgvMantenimientos.CurrentRow.Cells["FechaProximo"].Value.ToString(), out DateTime fp))
                {
                    fechaProximo = fp;
                }

                frmNuevoEditar frm = new frmNuevoEditar(
                    dgvMantenimientos.CurrentRow.Cells["Descripcion"].Value?.ToString() ?? "",
                    dgvMantenimientos.CurrentRow.Cells["NombreUsuario"].Value?.ToString() ?? "",
                    dgvMantenimientos.CurrentRow.Cells["Ubicacion"].Value?.ToString() ?? "",
                    fechaRealizacion,
                    fechaProximo,
                    dgvMantenimientos.CurrentRow.Cells["NumeroSerie"].Value?.ToString() ?? "",
                    estadoActual
                );

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"UPDATE Mantenimientos SET 
                                             Descripcion=@desc, NombreUsuario=@usuario, Ubicacion=@ubicacion,
                                             FechaRealizacion=@fReal, FechaProximo=@fProx, NumeroSerie=@serie,
                                             Estado=@estado 
                                             WHERE ID=@idRegistro";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@desc", frm.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@usuario", frm.NombreUsuario ?? "");
                        cmd.Parameters.AddWithValue("@ubicacion", frm.Ubicacion ?? "");
                        cmd.Parameters.AddWithValue("@fReal", frm.FechaRealizacion == DateTime.MinValue ? (object)DBNull.Value : frm.FechaRealizacion);
                        cmd.Parameters.AddWithValue("@fProx", frm.FechaProximo == DateTime.MinValue ? (object)DBNull.Value : frm.FechaProximo);
                        cmd.Parameters.AddWithValue("@serie", frm.NumeroSerie ?? "");
                        cmd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(frm.EstadoSeleccionado) ? "Pendiente" : frm.EstadoSeleccionado);
                        cmd.Parameters.AddWithValue("@idRegistro", idRegistro);
                        cmd.ExecuteNonQuery();
                    }

                    CargarDatos();
                    MessageBox.Show("Mantenimiento actualizado ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMantenimientos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un mantenimiento ");
                return;
            }

            try
            {
                int idRegistro = Convert.ToInt32(dgvMantenimientos.CurrentRow.Cells["ID"].Value);

                if (MessageBox.Show("¿Eliminar este registro? ", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Mantenimientos WHERE ID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", idRegistro);
                        cmd.ExecuteNonQuery();
                    }

                    CargarDatos();
                    MessageBox.Show("Eliminado ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Mantenimientos";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show($"Datos actualizados \n\nTotal de registros en BD: {total}", "Actualizar");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al contar registros: {ex.Message}\n\nVerifica que la estructura de la tabla esté actualizada.", "Error");
            }
        }


        private void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            if (dgvMantenimientos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un mantenimiento para generar el PDF ", "Información");
                return;
            }

            try
            {
                string numeroSerie = dgvMantenimientos.CurrentRow.Cells["NumeroSerie"].Value?.ToString() ?? "";
                string nombreUsuario = dgvMantenimientos.CurrentRow.Cells["NombreUsuario"].Value?.ToString() ?? "";
                string ubicacion = dgvMantenimientos.CurrentRow.Cells["Ubicacion"].Value?.ToString() ?? "";
                string descripcion = dgvMantenimientos.CurrentRow.Cells["Descripcion"].Value?.ToString() ?? "";
                string fechaRealizacion = dgvMantenimientos.CurrentRow.Cells["FechaRealizacion"].Value?.ToString() ?? "";
                string fechaProximo = dgvMantenimientos.CurrentRow.Cells["FechaProximo"].Value?.ToString() ?? "";
                string estado = dgvMantenimientos.CurrentRow.Cells["Estado"].Value?.ToString() ?? "";

                OpenFileDialog openDialog = new OpenFileDialog();
                openDialog.Filter = "Archivos PDF|*.pdf";
                openDialog.Title = "Selecciona tu plantilla PDF (FO-7.1.3-02 A)";

                if (openDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string plantillaPDF = openDialog.FileName;

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivos PDF|*.pdf";
                saveDialog.Title = "Guardar PDF de Mantenimiento";
                saveDialog.FileName = $"Mantenimiento_{numeroSerie}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string pdfDestino = saveDialog.FileName;

                GenerarPDFConDatos(plantillaPDF, pdfDestino, numeroSerie, nombreUsuario, ubicacion,
                                     descripcion, fechaRealizacion, fechaProximo, estado);

                MessageBox.Show($"PDF generado exitosamente \n\nUbicación: {pdfDestino}", "Éxito",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("¿Deseas abrir el PDF?", "Abrir PDF",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(pdfDestino);
                    }
                    catch {  }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar PDF: {ex.Message}", "Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarPDFConDatos(string plantillaPDF, string pdfDestino, string numeroSerie,
                                         string nombreUsuario, string ubicacion, string descripcion,
                                         string fechaRealizacion, string fechaProximo, string estado)
        {
            PdfReader reader = null;
            PdfStamper stamper = null;

            try
            {
                reader = new PdfReader(plantillaPDF);
                stamper = new PdfStamper(reader, new FileStream(pdfDestino, FileMode.Create));

                AcroFields fields = stamper.AcroFields;

                if (fields.Fields.Count > 0)
                {
                    RellenarCamposFormulario(fields, numeroSerie, nombreUsuario, ubicacion,
                                             descripcion, fechaRealizacion, fechaProximo, estado);
                    stamper.FormFlattening = true;
                }
                else
                {
                    EscribirSobrePDF(stamper, reader, numeroSerie, nombreUsuario, ubicacion,
                                     descripcion, fechaRealizacion, fechaProximo, estado);
                }

                stamper.Close();
                reader.Close();
            }
            catch (Exception ex)
            {
                if (stamper != null) stamper.Close();
                if (reader != null) reader.Close();
                throw new Exception($"Error al procesar PDF: {ex.Message}");
            }
        }

        private void RellenarCamposFormulario(AcroFields fields, string numeroSerie, string nombreUsuario,
                                              string ubicacion, string descripcion,
                                              string fechaRealizacion, string fechaProximo, string estado)
        {
            TrySetField(fields, "Fecha", DateTime.Now.ToString("dd/MM/yyyy"));
            TrySetField(fields, "fecha", DateTime.Now.ToString("dd/MM/yyyy"));
            TrySetField(fields, "Identificacion", numeroSerie);
            TrySetField(fields, "Identificación", numeroSerie);
            TrySetField(fields, "NumeroSerie", numeroSerie);
            TrySetField(fields, "NombreUsuario", nombreUsuario);
            TrySetField(fields, "Usuario", nombreUsuario);
            TrySetField(fields, "Ubicacion", ubicacion);
            TrySetField(fields, "Descripcion", descripcion);
            TrySetField(fields, "FechaRealizacion", fechaRealizacion);
            TrySetField(fields, "FechaProximo", fechaProximo);
            TrySetField(fields, "Estado", estado);

            TrySetField(fields, "Identificacio", numeroSerie);
            TrySetField(fields, "nombre_usuario", nombreUsuario);
            TrySetField(fields, "ubicacion_equipo", ubicacion);
            TrySetField(fields, "desc_trabajo", descripcion);
            TrySetField(fields, "fecha_realizacion", fechaRealizacion);
            TrySetField(fields, "proximo_mtto", fechaProximo);
        }

        private void EscribirSobrePDF(PdfStamper stamper, PdfReader reader, string numeroSerie,
                                     string nombreUsuario, string ubicacion, string descripcion,
                                     string fechaRealizacion, string fechaProximo, string estado)
        {
            iTextSharp.text.pdf.PdfContentByte cb = stamper.GetOverContent(1); 
            BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            cb.SetColorFill(iTextSharp.text.BaseColor.BLACK);
            cb.SetFontAndSize(bf, 10);

            cb.BeginText();
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"N° Serie: {numeroSerie}", 100, 750, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Usuario: {nombreUsuario}", 100, 730, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Ubicación: {ubicacion}", 100, 710, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Descripción: {descripcion}", 100, 690, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Fecha: {fechaRealizacion}", 400, 750, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Próximo: {fechaProximo}", 400, 730, 0);
            cb.ShowTextAligned(iTextSharp.text.Element.ALIGN_LEFT, $"Estado: {estado}", 400, 710, 0);
            cb.EndText();
        }

        private void TrySetField(AcroFields fields, string fieldName, string value)
        {
            if (fields.GetField(fieldName) != null)
            {
                fields.SetField(fieldName, value);
            }
        }

        private void btnVerGraficas_Click_1(object sender, EventArgs e)
        {
            frmGraficas graficas = new frmGraficas(dgvMantenimientos);
            graficas.Show();
        }

        private void btnHistorial_Click_1(object sender, EventArgs e)
        {
            frmHistorial historial = new frmHistorial(dgvMantenimientos);
            historial.Show();
        }
    }
}