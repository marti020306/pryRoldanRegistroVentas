namespace pryRoldanRegistroVentas
{
    public partial class frmRegistroVentas : Form
    {
        public frmRegistroVentas()
        {
            InitializeComponent();
        }

        struct RegistroVentas
        {
            public DateTime Fecha;
            public string Producto;
            public int Cantidad;
            public int Precio;
        }

        
        RegistroVentas[] vectorVentas = new RegistroVentas[10];

        
        int indice = 0;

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
                this.Close();
            }
        }

        private void cmdAceptar_Click(object sender, EventArgs e)
        {
            if (cbxProducto.SelectedIndex == -1 || nudCantidad.Value == 0 || mtxPrecioUnitario.Text == "")
            {
                MessageBox.Show("Faltan completar datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (indice >= 10)
            {
                MessageBox.Show("El vector de ventas está completo (10 registros).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

           
            vectorVentas[indice].Fecha = dtpFecha.Value;
            vectorVentas[indice].Producto = cbxProducto.Text;
            vectorVentas[indice].Cantidad = Convert.ToInt32(nudCantidad.Value);
            vectorVentas[indice].Precio = Convert.ToInt32(mtxPrecioUnitario.Text);

           
            lblResultado.Text +=
                vectorVentas[indice].Fecha.ToShortDateString() + " - " +
                vectorVentas[indice].Producto + " | " +
                "Cantidad: " + vectorVentas[indice].Cantidad + " | " +
                "Precio: $" + vectorVentas[indice].Precio + "\n";

           
            indice++;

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

