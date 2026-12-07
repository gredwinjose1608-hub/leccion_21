namespace InventarioTienda
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblCantidad;

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.TextBox txtBuscar;

        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnVerTodos;
        private System.Windows.Forms.Button btnBajoStock;

        private System.Windows.Forms.Button btnGuardarCsv;
        private System.Windows.Forms.Button btnAbrirCsv;
        private System.Windows.Forms.Button btnGuardarJson;
        private System.Windows.Forms.Button btnAbrirJson;

        private System.Windows.Forms.DataGridView dgvProductos;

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
            lblCodigo = new Label();
            lblNombre = new Label();
            lblPrecio = new Label();
            lblCantidad = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            txtCantidad = new TextBox();
            txtBuscar = new TextBox();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnVerTodos = new Button();
            btnBajoStock = new Button();
            btnGuardarCsv = new Button();
            btnAbrirCsv = new Button();
            btnGuardarJson = new Button();
            btnAbrirJson = new Button();
            dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(25, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(75, 25);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(225, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(425, 25);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(64, 25);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(625, 25);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(87, 25);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(25, 50);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(170, 31);
            txtCodigo.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(225, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(170, 31);
            txtNombre.TabIndex = 5;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(425, 50);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(170, 31);
            txtPrecio.TabIndex = 6;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(625, 50);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(170, 31);
            txtCantidad.TabIndex = 7;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(425, 110);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(170, 31);
            txtBuscar.TabIndex = 8;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(25, 105);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(110, 35);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(145, 105);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 35);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(265, 105);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 35);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(605, 105);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 35);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVerTodos
            // 
            btnVerTodos.Location = new Point(25, 155);
            btnVerTodos.Name = "btnVerTodos";
            btnVerTodos.Size = new Size(110, 35);
            btnVerTodos.TabIndex = 13;
            btnVerTodos.Text = "Ver todos";
            btnVerTodos.Click += btnVerTodos_Click;
            // 
            // btnBajoStock
            // 
            btnBajoStock.Location = new Point(145, 155);
            btnBajoStock.Name = "btnBajoStock";
            btnBajoStock.Size = new Size(110, 35);
            btnBajoStock.TabIndex = 14;
            btnBajoStock.Text = "Bajo stock";
            btnBajoStock.Click += btnBajoStock_Click;
            // 
            // btnGuardarCsv
            // 
            btnGuardarCsv.Location = new Point(25, 205);
            btnGuardarCsv.Name = "btnGuardarCsv";
            btnGuardarCsv.Size = new Size(140, 35);
            btnGuardarCsv.TabIndex = 15;
            btnGuardarCsv.Text = "Guardar CSV";
            btnGuardarCsv.Click += btnGuardarCsv_Click;
            // 
            // btnAbrirCsv
            // 
            btnAbrirCsv.Location = new Point(186, 205);
            btnAbrirCsv.Name = "btnAbrirCsv";
            btnAbrirCsv.Size = new Size(110, 35);
            btnAbrirCsv.TabIndex = 16;
            btnAbrirCsv.Text = "Abrir CSV";
            btnAbrirCsv.Click += btnAbrirCsv_Click;
            // 
            // btnGuardarJson
            // 
            btnGuardarJson.Location = new Point(313, 205);
            btnGuardarJson.Name = "btnGuardarJson";
            btnGuardarJson.Size = new Size(154, 35);
            btnGuardarJson.TabIndex = 17;
            btnGuardarJson.Text = "Guardar JSON";
            btnGuardarJson.Click += btnGuardarJson_Click;
            // 
            // btnAbrirJson
            // 
            btnAbrirJson.Location = new Point(485, 205);
            btnAbrirJson.Name = "btnAbrirJson";
            btnAbrirJson.Size = new Size(110, 35);
            btnAbrirJson.TabIndex = 18;
            btnAbrirJson.Text = "Abrir JSON";
            btnAbrirJson.Click += btnAbrirJson_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeight = 34;
            dgvProductos.Location = new Point(25, 260);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 62;
            dgvProductos.Size = new Size(770, 285);
            dgvProductos.TabIndex = 19;
            // 
            // Form1
            // 
            ClientSize = new Size(850, 570);
            Controls.Add(lblCodigo);
            Controls.Add(lblNombre);
            Controls.Add(lblPrecio);
            Controls.Add(lblCantidad);
            Controls.Add(txtCodigo);
            Controls.Add(txtNombre);
            Controls.Add(txtPrecio);
            Controls.Add(txtCantidad);
            Controls.Add(txtBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnVerTodos);
            Controls.Add(btnBajoStock);
            Controls.Add(btnGuardarCsv);
            Controls.Add(btnAbrirCsv);
            Controls.Add(btnGuardarJson);
            Controls.Add(btnAbrirJson);
            Controls.Add(dgvProductos);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventario de Tienda";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}