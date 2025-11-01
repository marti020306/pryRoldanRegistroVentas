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

        struct RegistroVentas
        {
            public string Fecha;
            public string Producto;
            public string Cantidad;
            public string Precio;

        }

        private RegistroVentas[] vectorVentas = new RegistroVentas[100];
        private int indice = 0;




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
            else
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

                vectorVentas[indice] = new RegistroVentas
                {
                    Fecha = vFecha.ToShortDateString(),
                    Producto = vProducto,
                    Cantidad = vCantidad.ToString(),
                    Precio = vPrecio.ToString()
                };
                indice++;
            }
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
