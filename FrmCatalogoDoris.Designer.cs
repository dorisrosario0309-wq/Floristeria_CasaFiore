namespace CasaFiore
{
    partial class FrmCatalogoDoris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            pnlSideBar = new Panel();
            btnNavConfiguracion = new Button();
            btnNavClientes = new Button();
            btnNavInventario = new Button();
            btnNavPedidos = new Button();
            btnNavCatalogo = new Button();
            btnNavColecciones = new Button();
            btnNavInicio = new Button();
            picLogo = new PictureBox();
            pnlKpiTotal = new Panel();
            lblTotalArreglos = new Label();
            pnlKpiStockBajo = new Panel();
            lblStockCritico = new Label();
            pnlKpiValor = new Panel();
            lblValorCatalogo = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            label2 = new Label();
            picPreview = new PictureBox();
            txtRutaImagen = new TextBox();
            lblImagenProducto = new Label();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            panel3 = new Panel();
            btnAgregar = new Button();
            txtStock = new TextBox();
            txtPrecio = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            lblStock = new Label();
            lblPrecio = new Label();
            lblNombre = new Label();
            lblCodigo = new Label();
            label5 = new Label();
            label6 = new Label();
            dgvProductos = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colImagen = new DataGridViewImageColumn();
            label9 = new Label();
            lstStockBajo = new ListBox();
            pnlSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlKpiTotal.SuspendLayout();
            pnlKpiStockBajo.SuspendLayout();
            pnlKpiValor.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(30, 28, 26);
            label1.Location = new Point(244, 54);
            label1.Name = "label1";
            label1.Size = new Size(350, 20);
            label1.TabIndex = 0;
            label1.Text = "CasaFiore - Gestión de Catálogo Floral";
            // 
            // pnlSideBar
            // 
            pnlSideBar.BackColor = Color.FromArgb(29, 31, 32);
            pnlSideBar.Controls.Add(btnNavConfiguracion);
            pnlSideBar.Controls.Add(btnNavClientes);
            pnlSideBar.Controls.Add(btnNavInventario);
            pnlSideBar.Controls.Add(btnNavPedidos);
            pnlSideBar.Controls.Add(btnNavCatalogo);
            pnlSideBar.Controls.Add(btnNavColecciones);
            pnlSideBar.Controls.Add(btnNavInicio);
            pnlSideBar.Controls.Add(picLogo);
            pnlSideBar.Dock = DockStyle.Left;
            pnlSideBar.Location = new Point(0, 0);
            pnlSideBar.Name = "pnlSideBar";
            pnlSideBar.Size = new Size(210, 562);
            pnlSideBar.TabIndex = 1;
            // 
            // btnNavConfiguracion
            // 
            btnNavConfiguracion.FlatAppearance.BorderSize = 0;
            btnNavConfiguracion.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavConfiguracion.FlatStyle = FlatStyle.Flat;
            btnNavConfiguracion.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavConfiguracion.Image = Properties.Resources.settings;
            btnNavConfiguracion.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavConfiguracion.Location = new Point(-1, 492);
            btnNavConfiguracion.Name = "btnNavConfiguracion";
            btnNavConfiguracion.Padding = new Padding(35, 0, 0, 0);
            btnNavConfiguracion.Size = new Size(210, 32);
            btnNavConfiguracion.TabIndex = 7;
            btnNavConfiguracion.Text = "   Configuración";
            btnNavConfiguracion.TextAlign = ContentAlignment.MiddleLeft;
            btnNavConfiguracion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavConfiguracion.UseVisualStyleBackColor = true;
            // 
            // btnNavClientes
            // 
            btnNavClientes.FlatAppearance.BorderSize = 0;
            btnNavClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavClientes.FlatStyle = FlatStyle.Flat;
            btnNavClientes.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavClientes.Image = Properties.Resources.group;
            btnNavClientes.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavClientes.Location = new Point(-1, 300);
            btnNavClientes.Name = "btnNavClientes";
            btnNavClientes.Padding = new Padding(35, 0, 0, 0);
            btnNavClientes.Size = new Size(210, 32);
            btnNavClientes.TabIndex = 6;
            btnNavClientes.Text = "   Clientes";
            btnNavClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnNavClientes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavClientes.UseVisualStyleBackColor = true;
            btnNavClientes.Click += btnNavClientes_Click;
            // 
            // btnNavInventario
            // 
            btnNavInventario.FlatAppearance.BorderSize = 0;
            btnNavInventario.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavInventario.FlatStyle = FlatStyle.Flat;
            btnNavInventario.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavInventario.Image = Properties.Resources.box;
            btnNavInventario.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavInventario.Location = new Point(-1, 269);
            btnNavInventario.Name = "btnNavInventario";
            btnNavInventario.Padding = new Padding(35, 0, 0, 0);
            btnNavInventario.Size = new Size(210, 32);
            btnNavInventario.TabIndex = 5;
            btnNavInventario.Text = "   Inventario";
            btnNavInventario.TextAlign = ContentAlignment.MiddleLeft;
            btnNavInventario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavInventario.UseVisualStyleBackColor = true;
            // 
            // btnNavPedidos
            // 
            btnNavPedidos.FlatAppearance.BorderSize = 0;
            btnNavPedidos.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavPedidos.FlatStyle = FlatStyle.Flat;
            btnNavPedidos.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavPedidos.Image = Properties.Resources.online_shopping;
            btnNavPedidos.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavPedidos.Location = new Point(-1, 238);
            btnNavPedidos.Name = "btnNavPedidos";
            btnNavPedidos.Padding = new Padding(35, 0, 0, 0);
            btnNavPedidos.Size = new Size(210, 32);
            btnNavPedidos.TabIndex = 4;
            btnNavPedidos.Text = "   Pedidos";
            btnNavPedidos.TextAlign = ContentAlignment.MiddleLeft;
            btnNavPedidos.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavPedidos.UseVisualStyleBackColor = true;
            // 
            // btnNavCatalogo
            // 
            btnNavCatalogo.BackColor = Color.FromArgb(244, 217, 216);
            btnNavCatalogo.FlatAppearance.BorderSize = 0;
            btnNavCatalogo.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavCatalogo.FlatStyle = FlatStyle.Flat;
            btnNavCatalogo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavCatalogo.ForeColor = Color.FromArgb(180, 130, 45);
            btnNavCatalogo.Image = Properties.Resources.open_book;
            btnNavCatalogo.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavCatalogo.Location = new Point(-1, 208);
            btnNavCatalogo.Name = "btnNavCatalogo";
            btnNavCatalogo.Padding = new Padding(35, 0, 0, 0);
            btnNavCatalogo.Size = new Size(210, 32);
            btnNavCatalogo.TabIndex = 3;
            btnNavCatalogo.Text = "   Catálogo";
            btnNavCatalogo.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCatalogo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavCatalogo.UseVisualStyleBackColor = false;
            // 
            // btnNavColecciones
            // 
            btnNavColecciones.FlatAppearance.BorderSize = 0;
            btnNavColecciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavColecciones.FlatStyle = FlatStyle.Flat;
            btnNavColecciones.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavColecciones.Image = Properties.Resources.menu;
            btnNavColecciones.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavColecciones.Location = new Point(-1, 177);
            btnNavColecciones.Name = "btnNavColecciones";
            btnNavColecciones.Padding = new Padding(35, 0, 0, 0);
            btnNavColecciones.Size = new Size(210, 32);
            btnNavColecciones.TabIndex = 2;
            btnNavColecciones.Text = "       Colecciones";
            btnNavColecciones.TextAlign = ContentAlignment.MiddleLeft;
            btnNavColecciones.UseVisualStyleBackColor = true;
            // 
            // btnNavInicio
            // 
            btnNavInicio.FlatAppearance.BorderSize = 0;
            btnNavInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 45, 42);
            btnNavInicio.FlatStyle = FlatStyle.Flat;
            btnNavInicio.ForeColor = Color.FromArgb(220, 215, 208);
            btnNavInicio.Image = Properties.Resources.home__1_;
            btnNavInicio.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavInicio.Location = new Point(-1, 146);
            btnNavInicio.Name = "btnNavInicio";
            btnNavInicio.Padding = new Padding(35, 0, 0, 0);
            btnNavInicio.Size = new Size(210, 32);
            btnNavInicio.TabIndex = 1;
            btnNavInicio.Text = "   Inicio";
            btnNavInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnNavInicio.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavInicio.UseVisualStyleBackColor = true;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(29, 31, 32);
            picLogo.Image = Properties.Resources.logo;
            picLogo.Location = new Point(25, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(160, 95);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlKpiTotal
            // 
            pnlKpiTotal.BackColor = Color.FromArgb(244, 217, 216);
            pnlKpiTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiTotal.Controls.Add(lblTotalArreglos);
            pnlKpiTotal.Location = new Point(240, 13);
            pnlKpiTotal.Name = "pnlKpiTotal";
            pnlKpiTotal.Size = new Size(193, 25);
            pnlKpiTotal.TabIndex = 3;
            // 
            // lblTotalArreglos
            // 
            lblTotalArreglos.AutoSize = true;
            lblTotalArreglos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalArreglos.ForeColor = Color.FromArgb(30, 28, 26);
            lblTotalArreglos.Location = new Point(3, 1);
            lblTotalArreglos.Name = "lblTotalArreglos";
            lblTotalArreglos.Size = new Size(125, 20);
            lblTotalArreglos.TabIndex = 0;
            lblTotalArreglos.Text = "Total Arreglos: 0";
            lblTotalArreglos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiStockBajo
            // 
            pnlKpiStockBajo.BackColor = Color.FromArgb(244, 217, 216);
            pnlKpiStockBajo.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiStockBajo.Controls.Add(lblStockCritico);
            pnlKpiStockBajo.Location = new Point(439, 13);
            pnlKpiStockBajo.Name = "pnlKpiStockBajo";
            pnlKpiStockBajo.Size = new Size(193, 25);
            pnlKpiStockBajo.TabIndex = 4;
            // 
            // lblStockCritico
            // 
            lblStockCritico.AutoSize = true;
            lblStockCritico.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockCritico.ForeColor = Color.FromArgb(30, 28, 26);
            lblStockCritico.Location = new Point(3, 1);
            lblStockCritico.Name = "lblStockCritico";
            lblStockCritico.Size = new Size(113, 20);
            lblStockCritico.TabIndex = 1;
            lblStockCritico.Text = "Stock Crítico: 0";
            lblStockCritico.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiValor
            // 
            pnlKpiValor.BackColor = Color.FromArgb(244, 217, 216);
            pnlKpiValor.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiValor.Controls.Add(lblValorCatalogo);
            pnlKpiValor.Location = new Point(638, 13);
            pnlKpiValor.Name = "pnlKpiValor";
            pnlKpiValor.Size = new Size(193, 25);
            pnlKpiValor.TabIndex = 4;
            // 
            // lblValorCatalogo
            // 
            lblValorCatalogo.AutoSize = true;
            lblValorCatalogo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorCatalogo.ForeColor = Color.FromArgb(30, 28, 26);
            lblValorCatalogo.Location = new Point(3, 1);
            lblValorCatalogo.Name = "lblValorCatalogo";
            lblValorCatalogo.Size = new Size(159, 20);
            lblValorCatalogo.TabIndex = 2;
            lblValorCatalogo.Text = "Valor Catálogo: $0.00";
            lblValorCatalogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(220, 210, 198);
            panel1.Location = new Point(240, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(590, 1);
            panel1.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(244, 217, 216);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(picPreview);
            panel2.Controls.Add(txtRutaImagen);
            panel2.Controls.Add(lblImagenProducto);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnEliminar);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(btnAgregar);
            panel2.Controls.Add(txtStock);
            panel2.Controls.Add(txtPrecio);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtCodigo);
            panel2.Controls.Add(lblStock);
            panel2.Controls.Add(lblPrecio);
            panel2.Controls.Add(lblNombre);
            panel2.Controls.Add(lblCodigo);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(235, 95);
            panel2.Name = "panel2";
            panel2.Size = new Size(296, 449);
            panel2.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 226);
            label2.Name = "label2";
            label2.Size = new Size(43, 16);
            label2.TabIndex = 16;
            label2.Text = "Vista:";
            // 
            // picPreview
            // 
            picPreview.Location = new Point(88, 226);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(178, 35);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 15;
            picPreview.TabStop = false;
            // 
            // txtRutaImagen
            // 
            txtRutaImagen.Location = new Point(92, 178);
            txtRutaImagen.Name = "txtRutaImagen";
            txtRutaImagen.PlaceholderText = "https://...";
            txtRutaImagen.Size = new Size(179, 27);
            txtRutaImagen.TabIndex = 14;
            // 
            // lblImagenProducto
            // 
            lblImagenProducto.AutoSize = true;
            lblImagenProducto.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImagenProducto.Location = new Point(14, 182);
            lblImagenProducto.Name = "lblImagenProducto";
            lblImagenProducto.Size = new Size(58, 16);
            lblImagenProducto.TabIndex = 13;
            lblImagenProducto.Text = "Imagen:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(245, 237, 224);
            btnLimpiar.FlatStyle = FlatStyle.Popup;
            btnLimpiar.Location = new Point(14, 404);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(253, 27);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar campos";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(150, 30, 40);
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(14, 371);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(253, 27);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar por código";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(30, 28, 26);
            btnBuscar.FlatStyle = FlatStyle.Popup;
            btnBuscar.ForeColor = Color.FromArgb(235, 215, 175);
            btnBuscar.Location = new Point(14, 338);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(253, 27);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar por código";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(180, 130, 45);
            panel3.Location = new Point(14, 317);
            panel3.Name = "panel3";
            panel3.Size = new Size(260, 1);
            panel3.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(150, 30, 40);
            btnAgregar.FlatStyle = FlatStyle.Popup;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(14, 272);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(258, 31);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar al Catálogo";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(92, 141);
            txtStock.Name = "txtStock";
            txtStock.PlaceholderText = "Cantidad...";
            txtStock.Size = new Size(179, 27);
            txtStock.TabIndex = 8;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(92, 107);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.PlaceholderText = "$0.00";
            txtPrecio.Size = new Size(179, 27);
            txtPrecio.TabIndex = 7;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(92, 73);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ramo...";
            txtNombre.Size = new Size(179, 27);
            txtNombre.TabIndex = 6;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(92, 39);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PlaceholderText = "0000...";
            txtCodigo.Size = new Size(179, 27);
            txtCodigo.TabIndex = 5;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(14, 142);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(45, 16);
            lblStock.TabIndex = 4;
            lblStock.Text = "Stock:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(14, 112);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(51, 16);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "Precio:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(14, 81);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(62, 16);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCodigo.Location = new Point(14, 50);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(54, 16);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Código:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Image = Properties.Resources.sakura;
            label5.ImageAlign = ContentAlignment.MiddleLeft;
            label5.Location = new Point(14, 11);
            label5.Name = "label5";
            label5.Size = new Size(218, 16);
            label5.TabIndex = 0;
            label5.Text = "         Registro de Arreglo Floral";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(555, 95);
            label6.Name = "label6";
            label6.Size = new Size(311, 20);
            label6.TabIndex = 7;
            label6.Text = "Catálogo de Arreglos Florales (solo lectura)";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 241, 230);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 28, 26);
            dgvProductos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.FromArgb(250, 246, 240);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 28, 26);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(245, 237, 224);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colPrecio, colStock, colImagen });
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.GridColor = Color.FromArgb(230, 222, 212);
            dgvProductos.Location = new Point(556, 122);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(30, 28, 26);
            dgvProductos.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvProductos.Size = new Size(503, 248);
            dgvProductos.TabIndex = 8;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Código";
            colCodigo.MinimumWidth = 6;
            colCodigo.Name = "colCodigo";
            colCodigo.ReadOnly = true;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            // 
            // colPrecio
            // 
            colPrecio.HeaderText = "Precio";
            colPrecio.MinimumWidth = 6;
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            // 
            // colImagen
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.NullValue = "Null";
            colImagen.DefaultCellStyle = dataGridViewCellStyle3;
            colImagen.HeaderText = "Imagen";
            colImagen.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colImagen.MinimumWidth = 6;
            colImagen.Name = "colImagen";
            colImagen.ReadOnly = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(579, 385);
            label9.Name = "label9";
            label9.Size = new Size(167, 20);
            label9.TabIndex = 13;
            label9.Text = "Arreglos con Stock Bajo";
            // 
            // lstStockBajo
            // 
            lstStockBajo.FormattingEnabled = true;
            lstStockBajo.Location = new Point(575, 420);
            lstStockBajo.Name = "lstStockBajo";
            lstStockBajo.Size = new Size(484, 124);
            lstStockBajo.TabIndex = 14;
            // 
            // FrmCatalogoDoris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 237, 224);
            ClientSize = new Size(1080, 562);
            Controls.Add(lstStockBajo);
            Controls.Add(label9);
            Controls.Add(dgvProductos);
            Controls.Add(label6);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pnlKpiValor);
            Controls.Add(pnlKpiStockBajo);
            Controls.Add(pnlKpiTotal);
            Controls.Add(pnlSideBar);
            Controls.Add(label1);
            Name = "FrmCatalogoDoris";
            Text = "Catálogo para el Asesor de Inventario";
            pnlSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlKpiTotal.ResumeLayout(false);
            pnlKpiTotal.PerformLayout();
            pnlKpiStockBajo.ResumeLayout(false);
            pnlKpiStockBajo.PerformLayout();
            pnlKpiValor.ResumeLayout(false);
            pnlKpiValor.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel pnlSideBar;
        private PictureBox picLogo;
        private Button btnNavConfiguracion;
        private Button btnNavClientes;
        private Button btnNavInventario;
        private Button btnNavPedidos;
        private Button btnNavCatalogo;
        private Button btnNavColecciones;
        private Button btnNavInicio;
        private Panel pnlKpiTotal;
        private Panel pnlKpiStockBajo;
        private Panel pnlKpiValor;
        private Label lblTotalArreglos;
        private Label lblStockCritico;
        private Label lblValorCatalogo;
        private Panel panel1;
        private Panel panel2;
        private Label label5;
        private Label lblCodigo;
        private Label lblStock;
        private Label lblPrecio;
        private Label lblNombre;
        private TextBox txtCodigo;
        private TextBox txtStock;
        private TextBox txtPrecio;
        private TextBox txtNombre;
        private Button btnAgregar;
        private Panel panel3;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Label label6;
        private DataGridView dgvProductos;
        private Label label9;
        private ListBox lstStockBajo;
        private PictureBox picPreview;
        private TextBox txtRutaImagen;
        private Label lblImagenProducto;
        private Label label2;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewImageColumn colImagen;
    }
}