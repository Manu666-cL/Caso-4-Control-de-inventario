using System;
using System.Globalization;
using System.Windows.Forms;

namespace Control_De_Inventario
{
    public partial class Form1 : Form
    {
        private bool productoRegistrado = false;
        private string codigoProd = "";
        private string nombreProd = "";
        private decimal costoProd = 0m;
        private int existenciaProd = 0;
        private int minimoProd = 0;

        public Form1()
        {
            InitializeComponent();
            ConectarEventos();
        }

        private void ConectarEventos()
        {
            btnRegistrar.Click -= btnRegistrar_Click;
            btnRegistrar.Click += btnRegistrar_Click;

            btnAplicar.Click -= btnAplicar_Click;
            btnAplicar.Click += btnAplicar_Click;

            btnNuevo.Click -= btnNuevo_Click;
            btnNuevo.Click += btnNuevo_Click;

            btnSalir.Click -= btnSalir_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void ActualizarResumen()
        {
            decimal valorInventario = existenciaProd * costoProd;
            lblResultado.Text = $"Existencia actual: {existenciaProd} | Valor del inventario: RD${valorInventario:N2}";
        }

        private bool ValidarRegistro()
        {
            errorProvider1.Clear();
            bool valido = true;

            string cod = txtCodigo.Text.Trim();
            if (cod.Length != 3 || !int.TryParse(cod, out _))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, "Ingrese el nombre del producto.");
                valido = false;
            }

            if (!decimal.TryParse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal costo) || costo <= 0m)
            {
                errorProvider1.SetError(txtCosto, "Ingrese un costo decimal mayor que 0.");
                valido = false;
            }

            if (!int.TryParse(txtExistencia.Text.Trim(), out int existencia) || existencia < 0)
            {
                errorProvider1.SetError(txtExistencia, "Ingrese un entero desde 0 en adelante.");
                valido = false;
            }

            if (!int.TryParse(txtMinimo.Text.Trim(), out int minimo) || minimo <= 0)
            {
                errorProvider1.SetError(txtMinimo, "Ingrese un entero mayor que 0.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            codigoProd = cod;
            nombreProd = txtProducto.Text.Trim();
            costoProd = costo;
            existenciaProd = existencia;
            minimoProd = minimo;
            return true;
        }

        private void SetCamposProductoHabilitados(bool habilitado)
        {
            txtCodigo.Enabled = habilitado;
            txtProducto.Enabled = habilitado;
            txtCosto.Enabled = habilitado;
            txtExistencia.Enabled = habilitado;
            txtMinimo.Enabled = habilitado;
            btnRegistrar.Enabled = habilitado;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarRegistro()) return;

            productoRegistrado = true;
            SetCamposProductoHabilitados(false);
            ActualizarResumen();

            MessageBox.Show("Producto registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existenciaProd <= minimoProd)
            {
                MessageBox.Show("La existencia es menor o igual al mínimo. Debe reponer el producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAplicar_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!productoRegistrado)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar movimientos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool esSalida = rbtSalida.Checked;
            if (!int.TryParse(txtMovimiento.Text.Trim(), out int mov) || mov <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (esSalida && mov > existenciaProd)
            {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia actual.");
                MessageBox.Show("La salida supera la existencia disponible.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (esSalida)
            {
                DialogResult res = MessageBox.Show("¿Confirma aplicar esta salida?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res != DialogResult.Yes) return;

                existenciaProd -= mov;
            }
            else
            {
                existenciaProd += mov;
            }

            txtExistencia.Text = existenciaProd.ToString();
            ActualizarResumen();
            MessageBox.Show("Movimiento aplicado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existenciaProd <= minimoProd)
            {
                MessageBox.Show("Producto por reponer: la existencia es menor o igual al mínimo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            productoRegistrado = false;
            codigoProd = "";
            nombreProd = "";
            costoProd = 0m;
            existenciaProd = 0;
            minimoProd = 0;

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            lblResultado.Text = "";
            rbtEntrada.Checked = true;

            SetCamposProductoHabilitados(true);
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}