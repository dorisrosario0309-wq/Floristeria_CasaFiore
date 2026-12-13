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
            label2 = new Label();
            pnlKpiStockBajo = new Panel();
            label3 = new Label();
            pnlKpiValor = new Panel();
            label4 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            panel3 = new Panel();
            btnAgregar = new Button();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            txtStock = new Label();
            txtPrecio = new Label();
            txtNombre = new Label();
            txtCodigo = new Label();
            label5 = new Label();
            label6 = new Label();
            dgvProductos = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            lblTotalProductos = new Label();
            label7 = new Label();
            lblValorTotalInventario = new Label();
            label8 = new Label();
            label9 = new Label();
            listBox1 = new ListBox();
            pnlSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlKpiTotal.SuspendLayout();
            pnlKpiStockBajo.SuspendLayout();
            pnlKpiValor.SuspendLayout();
            panel2.SuspendLayout();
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
            pnlKpiTotal.Controls.Add(label2);
            pnlKpiTotal.Location = new Point(240, 13);
            pnlKpiTotal.Name = "pnlKpiTotal";
            pnlKpiTotal.Size = new Size(193, 25);
            pnlKpiTotal.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(30, 28, 26);
            label2.Location = new Point(3, 1);
            label2.Name = "label2";
            label2.Size = new Size(125, 20);
            label2.TabIndex = 0;
            label2.Text = "Total Arreglos: 0";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiStockBajo
            // 
            pnlKpiStockBajo.BackColor = Color.FromArgb(244, 217, 216);
            pnlKpiStockBajo.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiStockBajo.Controls.Add(label3);
            pnlKpiStockBajo.Location = new Point(439, 13);
            pnlKpiStockBajo.Name = "pnlKpiStockBajo";
            pnlKpiStockBajo.Size = new Size(193, 25);
            pnlKpiStockBajo.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(30, 28, 26);
            label3.Location = new Point(3, 1);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 1;
            label3.Text = "Stock Crítico: 0";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiValor
            // 
            pnlKpiValor.BackColor = Color.FromArgb(244, 217, 216);
            pnlKpiValor.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiValor.Controls.Add(label4);
            pnlKpiValor.Location = new Point(638, 13);
            pnlKpiValor.Name = "pnlKpiValor";
            pnlKpiValor.Size = new Size(193, 25);
            pnlKpiValor.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(30, 28, 26);
            label4.Location = new Point(3, 1);
            label4.Name = "label4";
            label4.Size = new Size(159, 20);
            label4.TabIndex = 2;
            label4.Text = "Valor Catálogo: $0.00";
            label4.TextAlign = ContentAlignment.MiddleLeft;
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
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnEliminar);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(btnAgregar);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(txtStock);
            panel2.Controls.Add(txtPrecio);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtCodigo);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(235, 95);
            panel2.Name = "panel2";
            panel2.Size = new Size(296, 433);
            panel2.TabIndex = 6;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(245, 237, 224);
            btnLimpiar.FlatStyle = FlatStyle.Popup;
            btnLimpiar.Location = new Point(14, 313);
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
            btnEliminar.Location = new Point(14, 280);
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
            btnBuscar.Location = new Point(14, 247);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(253, 27);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar por código";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(180, 130, 45);
            panel3.Location = new Point(14, 226);
            panel3.Name = "panel3";
            panel3.Size = new Size(260, 1);
            panel3.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(150, 30, 40);
            btnAgregar.FlatStyle = FlatStyle.Popup;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(14, 181);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(258, 31);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar al Catálogo";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(92, 141);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Cantidad...";
            textBox4.Size = new Size(179, 27);
            textBox4.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(92, 107);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "$0.00";
            textBox3.Size = new Size(179, 27);
            textBox3.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(92, 73);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Ramo...";
            textBox2.Size = new Size(179, 27);
            textBox2.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(92, 39);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "0000...";
            textBox1.Size = new Size(179, 27);
            textBox1.TabIndex = 5;
            // 
            // txtStock
            // 
            txtStock.AutoSize = true;
            txtStock.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStock.Location = new Point(14, 142);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(45, 16);
            txtStock.TabIndex = 4;
            txtStock.Text = "Stock:";
            // 
            // txtPrecio
            // 
            txtPrecio.AutoSize = true;
            txtPrecio.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(14, 112);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(51, 16);
            txtPrecio.TabIndex = 3;
            txtPrecio.Text = "Precio:";
            // 
            // txtNombre
            // 
            txtNombre.AutoSize = true;
            txtNombre.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(14, 81);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(62, 16);
            txtNombre.TabIndex = 2;
            txtNombre.Text = "Nombre:";
            // 
            // txtCodigo
            // 
            txtCodigo.AutoSize = true;
            txtCodigo.Font = new Font("Georgia", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigo.Location = new Point(14, 50);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(54, 16);
            txtCodigo.TabIndex = 1;
            txtCodigo.Text = "Código:";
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
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colPrecio, colStock });
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.GridColor = Color.FromArgb(230, 222, 212);
            dgvProductos.Location = new Point(556, 122);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowHeadersWidth = 51;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 28, 26);
            dgvProductos.RowsDefaultCellStyle = dataGridViewCellStyle3;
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
            // lblTotalProductos
            // 
            lblTotalProductos.AutoSize = true;
            lblTotalProductos.Location = new Point(555, 409);
            lblTotalProductos.Name = "lblTotalProductos";
            lblTotalProductos.Size = new Size(136, 20);
            lblTotalProductos.TabIndex = 9;
            lblTotalProductos.Text = "Total de Productos:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(697, 409);
            label7.Name = "label7";
            label7.Size = new Size(18, 20);
            label7.TabIndex = 10;
            label7.Text = "0";
            // 
            // lblValorTotalInventario
            // 
            lblValorTotalInventario.AutoSize = true;
            lblValorTotalInventario.Location = new Point(556, 446);
            lblValorTotalInventario.Name = "lblValorTotalInventario";
            lblValorTotalInventario.Size = new Size(178, 20);
            lblValorTotalInventario.TabIndex = 11;
            lblValorTotalInventario.Text = "Valor Total del Inventario:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(563, 469);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 12;
            label8.Text = "$0.00";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(782, 379);
            label9.Name = "label9";
            label9.Size = new Size(167, 20);
            label9.TabIndex = 13;
            label9.Text = "Arreglos con Stock Bajo";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(784, 420);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(275, 104);
            listBox1.TabIndex = 14;
            // 
            // FrmCatalogoDoris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 237, 224);
            ClientSize = new Size(1080, 562);
            Controls.Add(listBox1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lblValorTotalInventario);
            Controls.Add(label7);
            Controls.Add(lblTotalProductos);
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
            Load += FrmCatalogoDoris_Load;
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
        private Label label2;
        private Label label3;
        private Label label4;
        private Panel panel1;
        private Panel panel2;
        private Label label5;
        private Label txtCodigo;
        private Label txtStock;
        private Label txtPrecio;
        private Label txtNombre;
        private TextBox textBox1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Button btnAgregar;
        private Panel panel3;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Label label6;
        private DataGridView dgvProductos;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colStock;
        private Label lblTotalProductos;
        private Label label7;
        private Label lblValorTotalInventario;
        private Label label8;
        private Label label9;
        private ListBox listBox1;
    }
}