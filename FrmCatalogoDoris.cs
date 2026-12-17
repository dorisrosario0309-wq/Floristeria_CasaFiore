using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CasaFiore
{
    public partial class FrmCatalogoDoris : Form
    {
        public FrmCatalogoDoris()
        {
            InitializeComponent();
            colImagen.DefaultCellStyle.NullValue = null;
            dgvProductos.AllowUserToAddRows = false;

            // Conectar eventos de botones y vista previa del enlace
            btnAgregar.Click += BtnAgregar_Click;
            btnBuscar.Click += BtnBuscar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            txtRutaImagen.TextChanged += (s, e) => CargarVistaPrevia(txtRutaImagen.Text.Trim().Trim('"'));

            ActualizarVista();
        }

        private void TxtRutaImagen_Leave(object? sender, EventArgs e)
        {
            CargarVistaPrevia(txtRutaImagen.Text.Trim());
        }

        private void CargarVistaPrevia(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
            {
                picPreview.Image = null;
                return;
            }

            if (ruta.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                picPreview.LoadAsync(ruta);
            }
            else if (File.Exists(ruta))
            {
                picPreview.Image = Image.FromFile(ruta);
            }
            else
            {
                picPreview.Image = null;
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !double.TryParse(txtPrecio.Text, out double precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Completa todos los campos con datos válidos.", "CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var nuevo = new ArregloFloral(
                    txtCodigo.Text.Trim(),
                    txtNombre.Text.Trim(),
                    precio,
                    stock,
                    txtRutaImagen.Text.Trim().Trim('"')
                );

                CatalogoFloral.Instancia.Agregar(nuevo);
                ActualizarVista();
                LimpiarCampos();

                MessageBox.Show("Arreglo agregado al catálogo.", "CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación - CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            var encontrado = CatalogoFloral.Instancia.BuscarPorCodigo(txtCodigo.Text);
            if (encontrado == null)
            {
                MessageBox.Show("No se encontró un arreglo con ese código.", "CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblNombre.Text = encontrado.Nombre;
            txtPrecio.Text = encontrado.Precio.ToString("0.00");
            txtStock.Text = encontrado.Stock.ToString();
            txtRutaImagen.Text = encontrado.RutaImagen;
            CargarVistaPrevia(encontrado.RutaImagen);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (CatalogoFloral.Instancia.EliminarPorCodigo(txtCodigo.Text))
            {
                ActualizarVista();
                LimpiarCampos();
                MessageBox.Show("Arreglo eliminado del catálogo.", "CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontró ese código para eliminar.", "CasaFiore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtRutaImagen.Clear();
            picPreview.Image = null;
            txtCodigo.Focus();
        }

        private void ActualizarVista()
        {
            var catalogo = CatalogoFloral.Instancia;

            dgvProductos.Rows.Clear();
            foreach (var a in catalogo.ObtenerTodos())
            {
                Image? imagenFila = null;
                if (!string.IsNullOrWhiteSpace(a.RutaImagen) && File.Exists(a.RutaImagen))
                {
                    imagenFila = Image.FromFile(a.RutaImagen);
                }

                dgvProductos.Rows.Add(a.Codigo, a.Nombre, $"${a.Precio:N2}", a.Stock, imagenFila);
            }

            var stockBajo = catalogo.ObtenerStockBajo();
            lblTotalArreglos.Text = $"Total Arreglos: {catalogo.TotalArreglos}";
            lblStockCritico.Text = $"Stock Crítico: {stockBajo.Count}";
            lblValorCatalogo.Text = $"Valor Catálogo: ${catalogo.CalcularValorTotalCatalogo():N2}";

            lstStockBajo.Items.Clear();
            foreach (var a in stockBajo)
            {
                lstStockBajo.Items.Add(a.ToString());
            }

        }

        private void btnNavClientes_Click(object sender, EventArgs e)
        {
            new CatalogoclienteDoris().Show();
        }
    }
}
