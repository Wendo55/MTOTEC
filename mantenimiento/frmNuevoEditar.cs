using System;
using System.Windows.Forms;
using System.Linq; // Necesario para usar LINQ si tienes listas/arrays de estados

namespace mantenimiento
{
    public partial class frmNuevoEditar : Form
    {
        // Propiedades Públicas para Transferir Datos
        public string Descripcion { get; private set; }
        public string NombreUsuario { get; private set; }
        public string Ubicacion { get; private set; }
        public DateTime FechaRealizacion { get; private set; }
        public DateTime FechaProximo { get; private set; }
        public string NumeroSerie { get; private set; }
        // <<< NUEVA PROPIEDAD PARA EL ESTADO
        public string EstadoSeleccionado { get; private set; }

        private readonly string[] estadosValidos = { "Pendiente", "En Proceso", "Completado", "Cancelado" };


        // >>> RECUERDA: Debes añadir el ComboBox (ej. cmbEstado) y la etiqueta
        // correspondientes en el diseñador (frmNuevoEditar.Designer.cs).


        // Constructor para NUEVO registro
        public frmNuevoEditar()
        {
            InitializeComponent();
            ConfigurarComboBoxEstado(null); // No hay estado inicial al crear

            // Configurar fechas por defecto
            dtpRealizacion.Value = DateTime.Now;
            dtpProximo.Value = DateTime.Now.AddMonths(3); // Próximo mantenimiento en 3 meses
        }

        // Constructor para EDITAR registro (ACTUALIZADO para recibir el estado)
        public frmNuevoEditar(string desc, string nombreUsuario, string ubicacion,
                              DateTime fReal, DateTime fProx, string numeroSerie,
                              string estadoActual) // <<< NUEVO PARÁMETRO
        {
            InitializeComponent();
            ConfigurarComboBoxEstado(estadoActual); // Establecer estado actual al editar

            txtDescripcion.Text = desc;
            txtNombreUsuario.Text = nombreUsuario;
            txtUbicacion.Text = ubicacion;
            dtpRealizacion.Value = fReal;
            dtpProximo.Value = fProx;
            txtNumeroSerie.Text = numeroSerie;
        }

        // Método de ayuda para configurar el ComboBox de Estado
        private void ConfigurarComboBoxEstado(string estadoActual)
        {
            // Aseguramos que el ComboBox tenga los valores
            // Debes cambiar cmbEstado por el nombre real de tu ComboBox
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(estadosValidos);

            if (!string.IsNullOrEmpty(estadoActual) && estadosValidos.Contains(estadoActual))
            {
                cmbEstado.SelectedItem = estadoActual;
            }
            else
            {
                // Si no hay estado actual o no es válido, por defecto es 'Pendiente'
                cmbEstado.SelectedItem = "Pendiente";
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios (se mantienen)
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtUbicacion.Text) ||
                string.IsNullOrWhiteSpace(txtNumeroSerie.Text))
            {
                MessageBox.Show("Los campos 'Nombre Usuario', 'Ubicación' y 'Número de Serie' son obligatorios 😺", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la fecha próxima sea después de la fecha de realización (se mantiene)
            if (dtpProximo.Value <= dtpRealizacion.Value)
            {
                MessageBox.Show("La fecha del próximo mantenimiento debe ser posterior a la fecha de realización 😺",
                                 "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpProximo.Focus();
                return;
            }

            // Validar que se haya seleccionado un estado
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un estado para el mantenimiento 😺", "Validación",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return;
            }


            // Asignar valores a las propiedades
            Descripcion = txtDescripcion.Text.Trim();
            NombreUsuario = txtNombreUsuario.Text.Trim();
            Ubicacion = txtUbicacion.Text.Trim();
            FechaRealizacion = dtpRealizacion.Value;
            FechaProximo = dtpProximo.Value;
            NumeroSerie = txtNumeroSerie.Text.Trim();
            // <<< ASIGNAR EL VALOR DEL ESTADO
            EstadoSeleccionado = cmbEstado.SelectedItem.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}