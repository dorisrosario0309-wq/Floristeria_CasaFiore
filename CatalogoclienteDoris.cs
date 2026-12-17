using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; // <-- Agregado para File.Exists
using System.Linq; // Necesario para .Sum(...)
using System.Text;
using System.Windows.Forms;

namespace CasaFiore
{
    public partial class CatalogoclienteDoris : Form
    {
        private List<ArregloFloral> carritoActual = new List<ArregloFloral>();

        public CatalogoclienteDoris()
        {
            InitializeComponent();

            // Carga el catálogo al abrir la ventana y lo actualiza si vuelves desde el administrador
            this.Activated += (s, e) => CargarCatalogoCliente(CatalogoFloral.Instancia.ObtenerTodos());
            CargarCatalogoCliente(CatalogoFloral.Instancia.ObtenerTodos());
        }

        private void CargarCatalogoCliente(IEnumerable<ArregloFloral> lista)
        {
            flpCatalogo.Controls.Clear();
            foreach (var item in lista)
            {
                Image? foto = null;
                if (!string.IsNullOrWhiteSpace(item.RutaImagen) && File.Exists(item.RutaImagen))
                {
                    foto = Image.FromFile(item.RutaImagen);
                }

                flpCatalogo.Controls.Add(CrearTarjetaArreglo(item, foto));
            }
        }

        private Panel CrearTarjetaArreglo(ArregloFloral arreglo, Image? fotoArreglo)
        {
            Panel card = new Panel
            {
                Size = new Size(198, 265),
                BackColor = Color.FromArgb(252, 249, 244),
                Margin = new Padding(0, 0, 14, 16)
            };

            PictureBox pic = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(178, 130),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 237, 224),
                Image = fotoArreglo
            };

            Label lblNombre = new Label
            {
                Location = new Point(10, 146),
                Size = new Size(178, 22),
                Font = new Font("Georgia", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 28, 26),
                Text = arreglo.Nombre
            };

            Label lblPrecio = new Label
            {
                Location = new Point(10, 170),
                Size = new Size(178, 18),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 55, 50),
                Text = $"${arreglo.Precio:N2}"
            };

            Label lblStock = new Label
            {
                Location = new Point(10, 190),
                Size = new Size(178, 16),
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(120, 112, 104),
                Text = $"Disponibles: {arreglo.Stock}"
            };

            Button btnAnadir = new Button
            {
                Location = new Point(10, 218),
                Size = new Size(110, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(138, 34, 48), // Burdeos CasaFiore
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                Text = "Añadir al Carrito",
                Cursor = Cursors.Hand
            };
            btnAnadir.FlatAppearance.BorderSize = 0;
            btnAnadir.Click += (s, e) => AgregarAlCarrito(arreglo);

            Button btnDetalles = new Button
            {
                Location = new Point(126, 218),
                Size = new Size(62, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 237, 224),
                ForeColor = Color.FromArgb(60, 55, 50),
                Font = new Font("Segoe UI", 8.2f, FontStyle.Regular),
                Text = "Detalles",
                Cursor = Cursors.Hand
            };
            btnDetalles.FlatAppearance.BorderColor = Color.FromArgb(215, 205, 192);
            btnDetalles.FlatAppearance.BorderSize = 1;
            btnDetalles.Click += (s, e) => MostrarDetallesArreglo(arreglo);

            card.Controls.AddRange(new Control[] { pic, lblNombre, lblPrecio, lblStock, btnAnadir, btnDetalles });
            return card;
        }

        private void AgregarAlCarrito(ArregloFloral arreglo)
        {
            if (arreglo.Stock <= 0)
            {
                MessageBox.Show("Este arreglo está agotado temporalmente.", "CasaFiore", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            carritoActual.Add(arreglo);
            double total = carritoActual.Sum(a => a.Precio);
            btnContadorMostrando.Text = $"Carrito: {carritoActual.Count} artículos";
            btnTotal.Text = $"Total: ${total:N2}";
        }

        private void MostrarDetallesArreglo(ArregloFloral arreglo)
        {
            MessageBox.Show(
                $"{arreglo.Nombre}\nCódigo: {arreglo.Codigo}\nPrecio: ${arreglo.Precio:N2}\nDisponibles: {arreglo.Stock}",
                "Detalle del Arreglo - CasaFiore",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}