namespace Control_De_Inventario
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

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
            components = new System.ComponentModel.Container();
            lblCod = new Label();
            lblProd = new Label();
            lblCosto = new Label();
            lblExis = new Label();
            lblMin = new Label();
            lblMov = new Label();
            txtCodigo = new TextBox();
            txtProducto = new TextBox();
            txtCosto = new TextBox();
            txtExistencia = new TextBox();
            txtMinimo = new TextBox();
            txtMovimiento = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            lblResultado = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();

            lblCod.AutoSize = true;
            lblCod.Location = new Point(20, 24);
            lblCod.Name = "lblCod";
            lblCod.Size = new Size(46, 15);
            lblCod.TabIndex = 0;
            lblCod.Text = "Código:";

            lblProd.AutoSize = true;
            lblProd.Location = new Point(260, 24);
            lblProd.Name = "lblProd";
            lblProd.Size = new Size(54, 15);
            lblProd.TabIndex = 1;
            lblProd.Text = "Producto:";

            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(20, 56);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(38, 15);
            lblCosto.TabIndex = 2;
            lblCosto.Text = "Costo:";

            lblExis.AutoSize = true;
            lblExis.Location = new Point(260, 56);
            lblExis.Name = "lblExis";
            lblExis.Size = new Size(57, 15);
            lblExis.TabIndex = 3;
            lblExis.Text = "Existencia:";

            lblMin.AutoSize = true;
            lblMin.Location = new Point(415, 56);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(45, 15);
            lblMin.TabIndex = 4;
            lblMin.Text = "Mínimo:";

            lblMov.AutoSize = true;
            lblMov.Location = new Point(20, 92);
            lblMov.Name = "lblMov";
            lblMov.Size = new Size(69, 15);
            lblMov.TabIndex = 5;
            lblMov.Text = "Movimiento:";

            txtCodigo.Location = new Point(85, 20);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(140, 23);
            txtCodigo.TabIndex = 6;

            txtProducto.Location = new Point(330, 20);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(210, 23);
            txtProducto.TabIndex = 7;

            txtCosto.Location = new Point(85, 52);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(140, 23);
            txtCosto.TabIndex = 8;

            txtExistencia.Location = new Point(335, 52);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(65, 23);
            txtExistencia.TabIndex = 9;

            txtMinimo.Location = new Point(475, 52);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(65, 23);
            txtMinimo.TabIndex = 10;

            txtMovimiento.Location = new Point(105, 88);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(120, 23);
            txtMovimiento.TabIndex = 11;

            rbtEntrada.AutoSize = true;
            rbtEntrada.Checked = true;
            rbtEntrada.Location = new Point(250, 88);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(65, 19);
            rbtEntrada.TabIndex = 12;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;

            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(340, 88);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(56, 19);
            rbtSalida.TabIndex = 13;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;

            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(20, 130);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 14;

            btnRegistrar.Location = new Point(20, 175);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 32);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;

            btnAplicar.Location = new Point(145, 175);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(115, 32);
            btnAplicar.TabIndex = 16;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;

            btnNuevo.Location = new Point(270, 175);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(130, 32);
            btnNuevo.TabIndex = 17;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.UseVisualStyleBackColor = true;

            btnSalir.Location = new Point(410, 175);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(115, 32);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;

            errorProvider1.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 260);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblResultado);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(txtMovimiento);
            Controls.Add(txtMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(txtCosto);
            Controls.Add(txtProducto);
            Controls.Add(txtCodigo);
            Controls.Add(lblMov);
            Controls.Add(lblMin);
            Controls.Add(lblExis);
            Controls.Add(lblCosto);
            Controls.Add(lblProd);
            Controls.Add(lblCod);
            Name = "Form1";
            Text = "Almacén La Económica - Inventario (frmInventario)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblCod = null!;
        private Label lblProd = null!;
        private Label lblCosto = null!;
        private Label lblExis = null!;
        private Label lblMin = null!;
        private Label lblMov = null!;
        private TextBox txtCodigo = null!;
        private TextBox txtProducto = null!;
        private TextBox txtCosto = null!;
        private TextBox txtExistencia = null!;
        private TextBox txtMinimo = null!;
        private TextBox txtMovimiento = null!;
        private RadioButton rbtEntrada = null!;
        private RadioButton rbtSalida = null!;
        private Label lblResultado = null!;
        private Button btnRegistrar = null!;
        private Button btnAplicar = null!;
        private Button btnNuevo = null!;
        private Button btnSalir = null!;
        private ErrorProvider errorProvider1 = null!;
    }
}