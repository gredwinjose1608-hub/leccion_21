using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace InventarioTienda
{
    public partial class Form1 : Form
    {
        // LISTA DE PRODUCTOS
        private BindingList<Producto> lista =
            new BindingList<Producto>();

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
        }

        // EVENTO LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvProductos.AutoGenerateColumns = true;
            dgvProductos.DataSource = lista;

            dgvProductos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProductos.AllowUserToAddRows = false;

            FormatoPrecio();
        }

        // FORMATO DE PRECIO
        private void FormatoPrecio()
        {
            if (dgvProductos.Columns["Precio"] != null)
            {
                dgvProductos.Columns["Precio"].DefaultCellStyle.Format =
                    "\"RD$ \"#,##0.00";
            }
        }

        // AGREGAR PRODUCTO
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int cantidad;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser un número.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("La cantidad debe ser un número entero.");
                return;
            }

            if (txtCodigo.Text == "" || txtNombre.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            Producto p = new Producto();

            p.Codigo = txtCodigo.Text;
            p.Nombre = txtNombre.Text;
            p.Precio = precio;
            p.Cantidad = cantidad;

            lista.Add(p);

            LimpiarCampos();
        }

        // SELECCIONAR PRODUCTO
        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            Producto p = (Producto)dgvProductos.CurrentRow.DataBoundItem;

            if (p == null) return;

            txtCodigo.Text = p.Codigo;
            txtNombre.Text = p.Nombre;
            txtPrecio.Text = p.Precio.ToString();
            txtCantidad.Text = p.Cantidad.ToString();
        }

        // EDITAR PRODUCTO
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            decimal precio;
            int cantidad;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser un número.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("La cantidad debe ser un número entero.");
                return;
            }

            Producto p = (Producto)dgvProductos.CurrentRow.DataBoundItem;

            p.Codigo = txtCodigo.Text;
            p.Nombre = txtNombre.Text;
            p.Precio = precio;
            p.Cantidad = cantidad;

            dgvProductos.Refresh();

            MessageBox.Show("Producto actualizado.");
        }

        // ELIMINAR PRODUCTO
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            Producto p = (Producto)dgvProductos.CurrentRow.DataBoundItem;

            DialogResult r = MessageBox.Show(
                "¿Desea eliminar el producto " + p.Nombre + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                lista.Remove(p);
                LimpiarCampos();
            }
        }

        // BUSCAR PRODUCTO
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();

            var filtrados = lista
                .Where(x => x.Nombre.ToLower().Contains(texto))
                .ToList();

            dgvProductos.DataSource =
                new BindingList<Producto>(filtrados);

            FormatoPrecio();
        }

        // VER TODOS LOS PRODUCTOS
        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            dgvProductos.DataSource = lista;
            FormatoPrecio();
        }

        // PRODUCTOS CON MENOS DE 10 UNIDADES
        private void btnBajoStock_Click(object sender, EventArgs e)
        {
            var filtrados = lista
                .Where(x => x.Cantidad < 10)
                .OrderBy(x => x.Cantidad)
                .ToList();

            dgvProductos.DataSource =
                new BindingList<Producto>(filtrados);

            FormatoPrecio();
        }

        // LIMPIAR CAMPOS
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }

        // GUARDAR LISTA COMO CSV
        private void GuardarCsv(string ruta)
        {
            using (StreamWriter sw = new StreamWriter(ruta))
            {
                sw.WriteLine("Codigo;Nombre;Precio;Cantidad");

                foreach (Producto p in lista)
                {
                    sw.WriteLine(p.Codigo + ";" + p.Nombre
                        + ";" + p.Precio + ";" + p.Cantidad);
                }
            }
        }

        // BOTON GUARDAR CSV
        private void btnGuardarCsv_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();

            dlg.Filter = "Archivos CSV (*.csv)|*.csv";
            dlg.FileName = "inventario.csv";

            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                GuardarCsv(dlg.FileName);

                MessageBox.Show("Archivo guardado.");
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message);
            }
        }

        // CARGAR LISTA DESDE CSV
        private void CargarCsv(string ruta)
        {
            lista.Clear();

            string[] lineas = File.ReadAllLines(ruta);

            for (int i = 1; i < lineas.Length; i++)
            {
                string[] p = lineas[i].Split(';');

                Producto producto = new Producto();

                producto.Codigo = p[0];
                producto.Nombre = p[1];
                producto.Precio = decimal.Parse(p[2]);
                producto.Cantidad = int.Parse(p[3]);

                lista.Add(producto);
            }

            dgvProductos.DataSource = lista;
            FormatoPrecio();
        }

        // BOTON ABRIR CSV
        private void btnAbrirCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            dlg.Filter = "Archivos CSV (*.csv)|*.csv";

            if (dlg.ShowDialog() != DialogResult.OK) return;

            if (!File.Exists(dlg.FileName))
            {
                MessageBox.Show("El archivo ya no existe.");
                return;
            }

            try
            {
                CargarCsv(dlg.FileName);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error al leer: " + ex.Message);
            }
        }

        // BOTON GUARDAR JSON
        private void btnGuardarJson_Click(object sender, EventArgs e)
        {
            string ruta = Path.Combine(
                Application.StartupPath, "inventario.json");

            List<Producto> datos = lista.ToList();

            string json = JsonSerializer.Serialize(datos);

            try
            {
                File.WriteAllText(ruta, json);

                MessageBox.Show("Archivo JSON guardado.");
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // BOTON ABRIR JSON
        private void btnAbrirJson_Click(object sender, EventArgs e)
        {
            string ruta = Path.Combine(
                Application.StartupPath, "inventario.json");

            if (!File.Exists(ruta))
            {
                MessageBox.Show("El archivo JSON no existe.");
                return;
            }

            try
            {
                string texto = File.ReadAllText(ruta);

                List<Producto> leidos =
                    JsonSerializer.Deserialize<List<Producto>>(texto)
                    ?? new List<Producto>();

                lista = new BindingList<Producto>(leidos);

                dgvProductos.DataSource = lista;

                FormatoPrecio();

                MessageBox.Show("Registros leídos: " + lista.Count);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error al leer: " + ex.Message);
            }
            catch (JsonException ex)
            {
                MessageBox.Show("El archivo JSON tiene un formato incorrecto: "
                    + ex.Message);
            }
        }
    }
}