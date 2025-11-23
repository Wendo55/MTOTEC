using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace mantenimiento
{
    partial class frmGraficas
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMantenimientos;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Panel cardPendientes;
        private System.Windows.Forms.Panel cardFinalizados;
        private System.Windows.Forms.Label lblTotalMantenimientos;
        private System.Windows.Forms.Label lblPendientes;
        private System.Windows.Forms.Label lblFinalizados;
        private System.Windows.Forms.Label lblNumTotal;
        private System.Windows.Forms.Label lblNumPendientes;
        private System.Windows.Forms.Label lblNumFinalizados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.filtro = new System.Windows.Forms.Panel();
            this.lblFiltros = new System.Windows.Forms.Label();
            this.lblMes = new System.Windows.Forms.Label();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.lblAño = new System.Windows.Forms.Label();
            this.cmbAño = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnLimpiarFiltro = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalMantenimientos = new System.Windows.Forms.Label();
            this.lblNumTotal = new System.Windows.Forms.Label();
            this.cardPendientes = new System.Windows.Forms.Panel();
            this.lblPendientes = new System.Windows.Forms.Label();
            this.lblNumPendientes = new System.Windows.Forms.Label();
            this.cardFinalizados = new System.Windows.Forms.Panel();
            this.lblFinalizados = new System.Windows.Forms.Label();
            this.lblNumFinalizados = new System.Windows.Forms.Label();
            this.panelChart = new System.Windows.Forms.Panel();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnGenerarPDF = new System.Windows.Forms.Button();
            this.chartMantenimientos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.filtro.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.cardPendientes.SuspendLayout();
            this.cardFinalizados.SuspendLayout();
            this.panelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMantenimientos)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.filtro);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Controls.Add(this.lblSubtitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1156, 100);
            this.panelHeader.TabIndex = 4;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelHeader_Paint);
            // 
            // filtro
            // 
            this.filtro.BackColor = System.Drawing.Color.White;
            this.filtro.Controls.Add(this.lblFiltros);
            this.filtro.Controls.Add(this.lblMes);
            this.filtro.Controls.Add(this.cmbMes);
            this.filtro.Controls.Add(this.lblAño);
            this.filtro.Controls.Add(this.cmbAño);
            this.filtro.Controls.Add(this.lblEstado);
            this.filtro.Controls.Add(this.cmbEstado);
            this.filtro.Controls.Add(this.btnFiltrar);
            this.filtro.Controls.Add(this.btnLimpiarFiltro);
            this.filtro.Location = new System.Drawing.Point(596, 12);
            this.filtro.Name = "filtro";
            this.filtro.Size = new System.Drawing.Size(530, 67);
            this.filtro.TabIndex = 8;
            // 
            // lblFiltros
            // 
            this.lblFiltros.AutoSize = true;
            this.lblFiltros.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiltros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblFiltros.Location = new System.Drawing.Point(3, 3);
            this.lblFiltros.Name = "lblFiltros";
            this.lblFiltros.Size = new System.Drawing.Size(93, 20);
            this.lblFiltros.TabIndex = 0;
            this.lblFiltros.Text = "🔍 FILTROS";
            // 
            // lblMes
            // 
            this.lblMes.AutoSize = true;
            this.lblMes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblMes.Location = new System.Drawing.Point(4, 23);
            this.lblMes.Name = "lblMes";
            this.lblMes.Size = new System.Drawing.Size(32, 15);
            this.lblMes.TabIndex = 1;
            this.lblMes.Text = "Mes:";
            // 
            // cmbMes
            // 
            this.cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMes.FormattingEnabled = true;
            this.cmbMes.Location = new System.Drawing.Point(7, 41);
            this.cmbMes.Name = "cmbMes";
            this.cmbMes.Size = new System.Drawing.Size(130, 23);
            this.cmbMes.TabIndex = 2;
            // 
            // lblAño
            // 
            this.lblAño.AutoSize = true;
            this.lblAño.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAño.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblAño.Location = new System.Drawing.Point(152, 23);
            this.lblAño.Name = "lblAño";
            this.lblAño.Size = new System.Drawing.Size(32, 15);
            this.lblAño.TabIndex = 3;
            this.lblAño.Text = "Año:";
            // 
            // cmbAño
            // 
            this.cmbAño.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAño.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAño.FormattingEnabled = true;
            this.cmbAño.Location = new System.Drawing.Point(155, 41);
            this.cmbAño.Name = "cmbAño";
            this.cmbAño.Size = new System.Drawing.Size(100, 23);
            this.cmbAño.TabIndex = 4;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblEstado.Location = new System.Drawing.Point(262, 23);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(45, 15);
            this.lblEstado.TabIndex = 5;
            this.lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(261, 40);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(120, 23);
            this.cmbEstado.TabIndex = 6;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnFiltrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrar.FlatAppearance.BorderSize = 0;
            this.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(395, 40);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(120, 24);
            this.btnFiltrar.TabIndex = 7;
            this.btnFiltrar.Text = "🔎 Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiarFiltro
            // 
            this.btnLimpiarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnLimpiarFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltro.FlatAppearance.BorderSize = 0;
            this.btnLimpiarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltro.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarFiltro.ForeColor = System.Drawing.Color.White;
            this.btnLimpiarFiltro.Location = new System.Drawing.Point(395, 8);
            this.btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            this.btnLimpiarFiltro.Size = new System.Drawing.Size(120, 26);
            this.btnLimpiarFiltro.TabIndex = 8;
            this.btnLimpiarFiltro.Text = "✖ Limpiar";
            this.btnLimpiarFiltro.UseVisualStyleBackColor = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(477, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📊 Resumen de Mantenimientos";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(35, 60);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(336, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Visualiza estadísticas y tendencias de mantenimientos";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelEstadisticas.BackColor = System.Drawing.Color.Transparent;
            this.panelEstadisticas.Controls.Add(this.cardTotal);
            this.panelEstadisticas.Controls.Add(this.cardPendientes);
            this.panelEstadisticas.Controls.Add(this.cardFinalizados);
            this.panelEstadisticas.Location = new System.Drawing.Point(30, 120);
            this.panelEstadisticas.Name = "panelEstadisticas";
            this.panelEstadisticas.Size = new System.Drawing.Size(1096, 100);
            this.panelEstadisticas.TabIndex = 3;
            // 
            // cardTotal
            // 
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.Controls.Add(this.lblTotalMantenimientos);
            this.cardTotal.Controls.Add(this.lblNumTotal);
            this.cardTotal.Location = new System.Drawing.Point(0, 0);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(330, 90);
            this.cardTotal.TabIndex = 0;
            this.cardTotal.Paint += new System.Windows.Forms.PaintEventHandler(this.CardTotal_Paint);
            // 
            // lblTotalMantenimientos
            // 
            this.lblTotalMantenimientos.AutoSize = true;
            this.lblTotalMantenimientos.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalMantenimientos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalMantenimientos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblTotalMantenimientos.Location = new System.Drawing.Point(20, 20);
            this.lblTotalMantenimientos.Name = "lblTotalMantenimientos";
            this.lblTotalMantenimientos.Size = new System.Drawing.Size(189, 20);
            this.lblTotalMantenimientos.TabIndex = 0;
            this.lblTotalMantenimientos.Text = "📋 Total Mantenimientos";
            // 
            // lblNumTotal
            // 
            this.lblNumTotal.AutoSize = true;
            this.lblNumTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblNumTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblNumTotal.Location = new System.Drawing.Point(20, 40);
            this.lblNumTotal.Name = "lblNumTotal";
            this.lblNumTotal.Size = new System.Drawing.Size(38, 45);
            this.lblNumTotal.TabIndex = 1;
            this.lblNumTotal.Text = "0";
            // 
            // cardPendientes
            // 
            this.cardPendientes.BackColor = System.Drawing.Color.White;
            this.cardPendientes.Controls.Add(this.lblPendientes);
            this.cardPendientes.Controls.Add(this.lblNumPendientes);
            this.cardPendientes.Location = new System.Drawing.Point(350, 0);
            this.cardPendientes.Name = "cardPendientes";
            this.cardPendientes.Size = new System.Drawing.Size(330, 90);
            this.cardPendientes.TabIndex = 1;
            this.cardPendientes.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPendientes_Paint);
            // 
            // lblPendientes
            // 
            this.lblPendientes.AutoSize = true;
            this.lblPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblPendientes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.lblPendientes.Location = new System.Drawing.Point(20, 20);
            this.lblPendientes.Name = "lblPendientes";
            this.lblPendientes.Size = new System.Drawing.Size(112, 20);
            this.lblPendientes.TabIndex = 0;
            this.lblPendientes.Text = "⏳ Pendientes";
            // 
            // lblNumPendientes
            // 
            this.lblNumPendientes.AutoSize = true;
            this.lblNumPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblNumPendientes.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblNumPendientes.Location = new System.Drawing.Point(20, 40);
            this.lblNumPendientes.Name = "lblNumPendientes";
            this.lblNumPendientes.Size = new System.Drawing.Size(38, 45);
            this.lblNumPendientes.TabIndex = 1;
            this.lblNumPendientes.Text = "0";
            // 
            // cardFinalizados
            // 
            this.cardFinalizados.BackColor = System.Drawing.Color.White;
            this.cardFinalizados.Controls.Add(this.lblFinalizados);
            this.cardFinalizados.Controls.Add(this.lblNumFinalizados);
            this.cardFinalizados.Location = new System.Drawing.Point(700, 0);
            this.cardFinalizados.Name = "cardFinalizados";
            this.cardFinalizados.Size = new System.Drawing.Size(330, 90);
            this.cardFinalizados.TabIndex = 2;
            this.cardFinalizados.Paint += new System.Windows.Forms.PaintEventHandler(this.CardFinalizados_Paint);
            // 
            // lblFinalizados
            // 
            this.lblFinalizados.AutoSize = true;
            this.lblFinalizados.BackColor = System.Drawing.Color.Transparent;
            this.lblFinalizados.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFinalizados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblFinalizados.Location = new System.Drawing.Point(20, 20);
            this.lblFinalizados.Name = "lblFinalizados";
            this.lblFinalizados.Size = new System.Drawing.Size(102, 20);
            this.lblFinalizados.TabIndex = 0;
            this.lblFinalizados.Text = "✓ Finalizados";
            // 
            // lblNumFinalizados
            // 
            this.lblNumFinalizados.AutoSize = true;
            this.lblNumFinalizados.BackColor = System.Drawing.Color.Transparent;
            this.lblNumFinalizados.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumFinalizados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblNumFinalizados.Location = new System.Drawing.Point(20, 40);
            this.lblNumFinalizados.Name = "lblNumFinalizados";
            this.lblNumFinalizados.Size = new System.Drawing.Size(38, 45);
            this.lblNumFinalizados.TabIndex = 1;
            this.lblNumFinalizados.Text = "0";
            // 
            // panelChart
            // 
            this.panelChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelChart.BackColor = System.Drawing.Color.White;
            this.panelChart.Controls.Add(this.btnExcel);
            this.panelChart.Controls.Add(this.btnGenerarPDF);
            this.panelChart.Controls.Add(this.chartMantenimientos);
            this.panelChart.Location = new System.Drawing.Point(30, 240);
            this.panelChart.Name = "panelChart";
            this.panelChart.Size = new System.Drawing.Size(1096, 380);
            this.panelChart.TabIndex = 2;
            this.panelChart.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelChart_Paint);
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = System.Drawing.Color.Green;
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(9, 180);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(130, 40);
            this.btnExcel.TabIndex = 10;
            this.btnExcel.Text = "📄 Generar Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnGenerarPDF
            // 
            this.btnGenerarPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnGenerarPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerarPDF.FlatAppearance.BorderSize = 0;
            this.btnGenerarPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarPDF.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerarPDF.ForeColor = System.Drawing.Color.White;
            this.btnGenerarPDF.Location = new System.Drawing.Point(9, 117);
            this.btnGenerarPDF.Name = "btnGenerarPDF";
            this.btnGenerarPDF.Size = new System.Drawing.Size(130, 40);
            this.btnGenerarPDF.TabIndex = 9;
            this.btnGenerarPDF.Text = "📄 Generar PDF";
            this.btnGenerarPDF.UseVisualStyleBackColor = false;
            this.btnGenerarPDF.Click += new System.EventHandler(this.btnGenerarPDF_Click);
            // 
            // chartMantenimientos
            // 
            this.chartMantenimientos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartMantenimientos.BorderlineColor = System.Drawing.Color.Transparent;
            chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea2.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            chartArea2.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(240)))));
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            chartArea2.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea2.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            chartArea2.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(240)))));
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            chartArea2.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.BackColor = System.Drawing.Color.White;
            chartArea2.BorderColor = System.Drawing.Color.Transparent;
            chartArea2.Name = "ChartArea1";
            this.chartMantenimientos.ChartAreas.Add(chartArea2);
            legend2.Alignment = System.Drawing.StringAlignment.Center;
            legend2.BackColor = System.Drawing.Color.Transparent;
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend2.Font = new System.Drawing.Font("Segoe UI", 9F);
            legend2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            this.chartMantenimientos.Legends.Add(legend2);
            this.chartMantenimientos.Location = new System.Drawing.Point(153, 20);
            this.chartMantenimientos.Name = "chartMantenimientos";
            this.chartMantenimientos.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            this.chartMantenimientos.PaletteCustomColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))))};
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            series2.Legend = "Legend1";
            series2.Name = "Mantenimientos";
            this.chartMantenimientos.Series.Add(series2);
            this.chartMantenimientos.Size = new System.Drawing.Size(877, 340);
            this.chartMantenimientos.TabIndex = 0;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(30, 640);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(130, 40);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "🔄 Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.MouseEnter += new System.EventHandler(this.Btn_MouseEnter);
            this.btnActualizar.MouseLeave += new System.EventHandler(this.Btn_MouseLeave);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(996, 640);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(130, 40);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "✕ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.MouseEnter += new System.EventHandler(this.Btn_MouseEnter);
            this.btnCerrar.MouseLeave += new System.EventHandler(this.Btn_MouseLeave);
            // 
            // frmGraficas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1156, 700);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.panelChart);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "frmGraficas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gráficas - Mantenimiento";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.filtro.ResumeLayout(false);
            this.filtro.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();
            this.cardPendientes.ResumeLayout(false);
            this.cardPendientes.PerformLayout();
            this.cardFinalizados.ResumeLayout(false);
            this.cardFinalizados.PerformLayout();
            this.panelChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartMantenimientos)).EndInit();
            this.ResumeLayout(false);

        }

        // Eventos Paint para cada tarjeta
        private void CardTotal_Paint(object sender, PaintEventArgs e)
        {
            PanelCard_Paint(sender, e, Color.FromArgb(52, 152, 219));
        }

        private void CardPendientes_Paint(object sender, PaintEventArgs e)
        {
            PanelCard_Paint(sender, e, Color.FromArgb(243, 156, 18));
        }

        private void CardFinalizados_Paint(object sender, PaintEventArgs e)
        {
            PanelCard_Paint(sender, e, Color.FromArgb(46, 204, 113));
        }

        // Evento para el degradado del header
        private void PanelHeader_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.FromArgb(142, 68, 173),
                Color.FromArgb(204, 149, 222),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }
        }

        // Evento para el panel del gráfico
        private void PanelChart_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = GetRoundedRectangle(panel.ClientRectangle, 10))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (Pen pen = new Pen(Color.FromArgb(220, 230, 240), 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        // Evento para las tarjetas de estadísticas con borde de color
        private void PanelCard_Paint(object sender, PaintEventArgs e, Color borderColor)
        {
            Panel panel = sender as Panel;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = GetRoundedRectangle(panel.ClientRectangle, 8))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (Pen pen = new Pen(borderColor, 3))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }

            // Barra de color en la parte superior
            using (GraphicsPath barPath = new GraphicsPath())
            {
                barPath.AddArc(0, 0, 16, 16, 180, 90);
                barPath.AddArc(panel.Width - 16, 0, 16, 16, 270, 90);
                barPath.AddLine(panel.Width, 5, 0, 5);
                barPath.CloseFigure();

                using (SolidBrush brush = new SolidBrush(borderColor))
                {
                    e.Graphics.FillPath(brush, barPath);
                }
            }
        }

        // Método auxiliar para crear rectángulos redondeados
        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }

        // Efectos hover para los botones
        private void Btn_MouseEnter(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                Color originalColor = btn.BackColor;
                btn.BackColor = ControlPaint.Light(originalColor, 0.2f);
            }
        }

        private void Btn_MouseLeave(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                if (btn == btnActualizar)
                    btn.BackColor = Color.FromArgb(52, 152, 219);
                else if (btn == btnCerrar)
                    btn.BackColor = Color.FromArgb(231, 76, 60);
            }
        }

        private Panel filtro;
        private Label lblFiltros;
        private Label lblMes;
        private ComboBox cmbMes;
        private Label lblAño;
        private ComboBox cmbAño;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button btnFiltrar;
        private Button btnLimpiarFiltro;
        private Button btnGenerarPDF;
        private Button btnExcel;
    }
}