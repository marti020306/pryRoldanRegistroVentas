namespace pryRoldanRegistroVentas
{
    partial class frmRegistroVentas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblFecha = new Label();
            lblProducto = new Label();
            lblCantidad = new Label();
            lblPrecio = new Label();
            dtpFecha = new DateTimePicker();
            cbxProducto = new ComboBox();
            nudCantidad = new NumericUpDown();
            mtxPrecioUnitario = new MaskedTextBox();
            cmdAceptar = new Button();
            cmdCancelar = new Button();
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(136, 28);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(286, 34);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registro De Ventas";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(39, 117);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(47, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(39, 187);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(69, 20);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(39, 270);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(69, 20);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(39, 358);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(107, 20);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio Unitario";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(172, 117);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(250, 27);
            dtpFecha.TabIndex = 5;
            // 
            // cbxProducto
            // 
            cbxProducto.FormattingEnabled = true;
            cbxProducto.Items.AddRange(new object[] { "CPU", "RAM", "GABINETE" });
            cbxProducto.Location = new Point(172, 187);
            cbxProducto.Name = "cbxProducto";
            cbxProducto.Size = new Size(250, 28);
            cbxProducto.TabIndex = 6;
            cbxProducto.SelectedIndexChanged += cbxProducto_SelectedIndexChanged;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(172, 268);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(250, 27);
            nudCantidad.TabIndex = 7;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // mtxPrecioUnitario
            // 
            mtxPrecioUnitario.Location = new Point(172, 351);
            mtxPrecioUnitario.Mask = "999999999";
            mtxPrecioUnitario.Name = "mtxPrecioUnitario";
            mtxPrecioUnitario.Size = new Size(250, 27);
            mtxPrecioUnitario.TabIndex = 8;
            mtxPrecioUnitario.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // cmdAceptar
            // 
            cmdAceptar.Location = new Point(465, 429);
            cmdAceptar.Name = "cmdAceptar";
            cmdAceptar.Size = new Size(94, 29);
            cmdAceptar.TabIndex = 9;
            cmdAceptar.Text = "Aceptar";
            cmdAceptar.UseVisualStyleBackColor = true;
            cmdAceptar.Click += cmdAceptar_Click;
            // 
            // cmdCancelar
            // 
            cmdCancelar.Location = new Point(328, 429);
            cmdCancelar.Name = "cmdCancelar";
            cmdCancelar.Size = new Size(94, 29);
            cmdCancelar.TabIndex = 10;
            cmdCancelar.Text = "Cancelar";
            cmdCancelar.UseVisualStyleBackColor = true;
            cmdCancelar.Click += cmdCancelar_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BorderStyle = BorderStyle.Fixed3D;
            lblResultado.Location = new Point(36, 483);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(2, 22);
            lblResultado.TabIndex = 11;
            // 
            // frmRegistroVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 544);
            Controls.Add(lblResultado);
            Controls.Add(cmdCancelar);
            Controls.Add(cmdAceptar);
            Controls.Add(mtxPrecioUnitario);
            Controls.Add(nudCantidad);
            Controls.Add(cbxProducto);
            Controls.Add(dtpFecha);
            Controls.Add(lblPrecio);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(lblFecha);
            Controls.Add(lblTitulo);
            Name = "frmRegistroVentas";
            Text = "Registro De Ventas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblFecha;
        private Label lblProducto;
        private Label lblCantidad;
        private Label lblPrecio;
        private DateTimePicker dtpFecha;
        private ComboBox cbxProducto;
        private NumericUpDown nudCantidad;
        private MaskedTextBox mtxPrecioUnitario;
        private Button cmdAceptar;
        private Button cmdCancelar;
        private Label lblResultado;
    }
}
