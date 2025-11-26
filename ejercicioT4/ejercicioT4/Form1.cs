using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicioT4
{
    public partial class Form1 : Form
    { // --------- ARREGLO DE PRODUCTOS ---------
        private Producto[] productos = new Producto[100];
        private int n = 0;

        // --------- CONTROLES (creados por código) ---------
        private Label lblCodigo, lblNombre, lblCantidad, lblPrecio, lblBuscar;
        private TextBox txtCodigo, txtNombre, txtCantidad, txtPrecio, txtBuscar;
        private DataGridView dgvProductos;
        private Button btnInsertar, btnModificar, btnEliminar, btnBuscar, btnOrdenar, btnMostrar;

        public Form1()
        {
            InitializeComponent();
            CrearControles();   // aquí creamos TODO el formulario por código
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
        //   1. CREAR CONTROLES 
        private void CrearControles()
        {
            this.Text = "Gestión de productos";

            int leftLabel = 20;
            int leftText = 120;
            int top = 20;
            int sep = 30;

            // Labels + TextBox
            lblCodigo = new Label { Text = "Código", Location = new Point(leftLabel, top), AutoSize = true };
            txtCodigo = new TextBox { Name = "txtCodigo", Location = new Point(leftText, top), Width = 150 };

            top += sep;
            lblNombre = new Label { Text = "Nombre", Location = new Point(leftLabel, top), AutoSize = true };
            txtNombre = new TextBox { Name = "txtNombre", Location = new Point(leftText, top), Width = 250 };

            top += sep;
            lblCantidad = new Label { Text = "Cantidad", Location = new Point(leftLabel, top), AutoSize = true };
            txtCantidad = new TextBox { Name = "txtCantidad", Location = new Point(leftText, top), Width = 100 };

            top += sep;
            lblPrecio = new Label { Text = "Precio", Location = new Point(leftLabel, top), AutoSize = true };
            txtPrecio = new TextBox { Name = "txtPrecio", Location = new Point(leftText, top), Width = 100 };

            top += sep;
            lblBuscar = new Label { Text = "Buscar", Location = new Point(leftLabel, top), AutoSize = true };
            txtBuscar = new TextBox { Name = "txtBuscar", Location = new Point(leftText, top), Width = 250 };

            // Botones
            int topButtons = 20;
            int leftButtons = 420;
            int sepButtons = 90;

            btnInsertar = new Button { Text = "Insertar", Location = new Point(leftButtons, topButtons), Width = 80 };
            btnModificar = new Button { Text = "Modificar", Location = new Point(leftButtons + sepButtons, topButtons), Width = 80 };
            btnEliminar = new Button { Text = "Eliminar", Location = new Point(leftButtons + 2 * sepButtons, topButtons), Width = 80 };

            int topButtons2 = topButtons + 40;
            btnBuscar = new Button { Text = "Buscar", Location = new Point(leftButtons, topButtons2), Width = 80 };
            btnOrdenar = new Button { Text = "Ordenar", Location = new Point(leftButtons + sepButtons, topButtons2), Width = 80 };
            btnMostrar = new Button { Text = "Mostrar todo", Location = new Point(leftButtons + 2 * sepButtons, topButtons2), Width = 100 };

            // DataGridView
            dgvProductos = new DataGridView
            {
                Name = "dgvProductos",
                Location = new Point(120, top + 40),
                Width = 760,
                Height = 260,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgvProductos.Columns.Add("Codigo", "Código");
            dgvProductos.Columns.Add("Nombre", "Nombre");
            dgvProductos.Columns.Add("Cantidad", "Cantidad");
            dgvProductos.Columns.Add("Precio", "Precio");
            dgvProductos.Columns.Add("Total", "Total");

            // Agregar controles al formulario
            this.Controls.Add(lblCodigo);
            this.Controls.Add(txtCodigo);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(txtCantidad);
            this.Controls.Add(lblPrecio);
            this.Controls.Add(txtPrecio);
            this.Controls.Add(lblBuscar);
            this.Controls.Add(txtBuscar);

            this.Controls.Add(btnInsertar);
            this.Controls.Add(btnModificar);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(btnBuscar);
            this.Controls.Add(btnOrdenar);
            this.Controls.Add(btnMostrar);

            this.Controls.Add(dgvProductos);

            // Enlazar eventos
            btnInsertar.Click += btnInsertar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnOrdenar.Click += btnOrdenar_Click;
            btnMostrar.Click += btnMostrar_Click;
            dgvProductos.CellClick += dgvProductos_CellClick;
        }
        //   2. FUNCIONES AUXILIARES
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            txtCodigo.Focus();
        }

        private void MostrarProductos()
        {
            dgvProductos.Rows.Clear();
            for (int i = 0; i < n; i++)
            {
                if (productos[i] != null)
                {
                    dgvProductos.Rows.Add(
                        productos[i].Codigo,
                        productos[i].Nombre,
                        productos[i].Cantidad,
                        productos[i].Precio,
                        productos[i].Total
                    );
                }
            }
        }

        private int BuscarIndicePorCodigo(string codigo)
        {
            for (int i = 0; i < n; i++)
            {
                if (productos[i] != null && productos[i].Codigo == codigo)
                {
                    return i;
                }
            }
            return -1;
        }

        private bool ValidarEntrada(out string msg)
        {
            msg = "";

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                msg = "Ingrese el código.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                msg = "Ingrese el nombre.";
                return false;
            }
            if (!int.TryParse(txtCantidad.Text, out int cant) || cant < 0)
            {
                msg = "Cantidad inválida.";
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
            {
                msg = "Precio inválido.";
                return false;
            }

            return true;
        }
        //   3. EVENTOS DE BOTONES
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntrada(out string msg))
            {
                MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (n >= productos.Length)
            {
                MessageBox.Show("Arreglo lleno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string codigo = txtCodigo.Text.Trim();
            if (BuscarIndicePorCodigo(codigo) != -1)
            {
                MessageBox.Show("Ya existe un producto con ese código.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Producto p = new Producto
            {
                Codigo = codigo,
                Nombre = txtNombre.Text.Trim(),
                Cantidad = int.Parse(txtCantidad.Text),
                Precio = decimal.Parse(txtPrecio.Text)
            };
            p.CalcularTotal();

            productos[n] = p;
            n++;

            MostrarProductos();
            LimpiarCampos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntrada(out string msg))
            {
                MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string codigo = txtCodigo.Text.Trim();
            int idx = BuscarIndicePorCodigo(codigo);

            if (idx == -1)
            {
                MessageBox.Show("No se encontró un producto con ese código.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            productos[idx].Nombre = txtNombre.Text.Trim();
            productos[idx].Cantidad = int.Parse(txtCantidad.Text);
            productos[idx].Precio = decimal.Parse(txtPrecio.Text);
            productos[idx].CalcularTotal();

            MostrarProductos();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int fila = dgvProductos.SelectedRows[0].Index;

            if (fila < 0 || fila >= n)
                return;

            for (int i = fila; i < n - 1; i++)
            {
                productos[i] = productos[i + 1];
            }

            productos[n - 1] = null;
            n--;

            MostrarProductos();
            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(termino))
            {
                MostrarProductos();
                return;
            }

            dgvProductos.Rows.Clear();

            for (int i = 0; i < n; i++)
            {
                var p = productos[i];
                if (p != null &&
                    (p.Codigo.ToLower().Contains(termino) ||
                     p.Nombre.ToLower().Contains(termino)))
                {
                    dgvProductos.Rows.Add(p.Codigo, p.Nombre, p.Cantidad, p.Precio, p.Total);
                }
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            // burbuja por nombre
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (string.Compare(productos[j].Nombre, productos[j + 1].Nombre, true) > 0)
                    {
                        Producto aux = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = aux;
                    }
                }
            }

            MostrarProductos();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarProductos();
        }
        //   4. EVENTO DEL DATAGRIDVIEW
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProductos.Rows.Count)
                return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
            if (fila.Cells[0].Value == null) return;

            txtCodigo.Text = fila.Cells[0].Value.ToString();
            txtNombre.Text = fila.Cells[1].Value.ToString();
            txtCantidad.Text = fila.Cells[2].Value.ToString();
            txtPrecio.Text = fila.Cells[3].Value.ToString();
        }
    }


    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }

        public void CalcularTotal()
        {
            Total = Cantidad * Precio;
        }
    }
}