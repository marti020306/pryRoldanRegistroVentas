namespace pryRoldanRegistroVentas
{
    public partial class frmRegistroVentas : Form
    {
        public frmRegistroVentas()
        {
            InitializeComponent();
        }
        // Declarar variables
        DateTime vFecha = DateTime.Now;
        string vProducto = "";
        int vCantidad = 0;
        int vPrecio = 0;
       
       
        
       
   
        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cbxProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxProducto.SelectedIndex == -1)
            {
                nudCantidad.Enabled = false;

            }

            else
            {
                nudCantidad.Enabled = true;
            }
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad.Value == 0)
            {
                mtxPrecioUnitario.Enabled = false;
            }
            else
            {
                mtxPrecioUnitario.Enabled = true;
            }
        }

        private void cmdCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cancelar la venta?", "Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Limpiar los controles
                cbxProducto.SelectedIndex = -1;
                nudCantidad.Value = 0;
                mtxPrecioUnitario.Clear();
                mtxPrecioUnitario.Enabled = false;
                nudCantidad.Enabled = false;
                dtpFecha.Value = DateTime.Now;
                cbxProducto.Focus();
            }
        }

        private void cmdAceptar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cbxProducto.Text;
            vCantidad = Convert.ToInt32(nudCantidad.Value);
            vPrecio = Convert.ToInt32(mtxPrecioUnitario.Text);

            //Mostrar Resultados

            lblResultado.Text +=
                 vFecha + " " + vProducto
                 + " " + "Cantidad: " + vCantidad + " " + "$" + vPrecio + "\n";
            LimpiarResultados();
        }

        private void LimpiarResultados()
        {
            cbxProducto.SelectedIndex = -1;
            nudCantidad.Value = 0;
            mtxPrecioUnitario.Clear();
            mtxPrecioUnitario.Enabled = false;
            nudCantidad.Enabled = false;
            dtpFecha.Value = DateTime.Now;
            cbxProducto.Focus();
        }
    }
}
