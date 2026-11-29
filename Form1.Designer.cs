namespace SerlevService
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlCliente, pnlEquipo, pnlFalla, pnlGestion;
        private System.Windows.Forms.Label lblTituloCliente, lblTituloEquipo, lblTituloFalla, lblTituloGestion;
        private System.Windows.Forms.TextBox txtNombre, txtTelefono, txtMarca, txtModelo, txtFalla;
        private System.Windows.Forms.TextBox txtPresupuesto, txtFechaEntrega;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnGuardar, btnImprimir, btnHistorial;
        private System.Windows.Forms.Label lblNombre, lblTelefono, lblMarca, lblModelo, lblFalla;
        private System.Windows.Forms.Label lblPresupuesto, lblEstado, lblFechaEntrega;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlCliente = new System.Windows.Forms.Panel();
            this.pnlEquipo = new System.Windows.Forms.Panel();
            this.pnlFalla = new System.Windows.Forms.Panel();
            this.pnlGestion = new System.Windows.Forms.Panel();
            this.lblTituloCliente = new System.Windows.Forms.Label();
            this.lblTituloEquipo = new System.Windows.Forms.Label();
            this.lblTituloFalla = new System.Windows.Forms.Label();
            this.lblTituloGestion = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtFalla = new System.Windows.Forms.TextBox();
            this.txtPresupuesto = new System.Windows.Forms.TextBox();
            this.txtFechaEntrega = new System.Windows.Forms.TextBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblFalla = new System.Windows.Forms.Label();
            this.lblPresupuesto = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblFechaEntrega = new System.Windows.Forms.Label();

            // --- VENTANA ---
            this.Text = "SERLEV COMPUTERS - Gestión de Servicio Técnico";
            this.Size = new System.Drawing.Size(950, 850);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // --- LOGO ---
            this.pictureBoxLogo.Location = new System.Drawing.Point(30, 20);
            this.pictureBoxLogo.Size = new System.Drawing.Size(280, 110);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.Image = System.Drawing.Image.FromStream(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("SerlevService.Resources.SERLEV.png"));
            this.Controls.Add(this.pictureBoxLogo);

            // --- TÍTULO ---
            this.lblTitulo.Text = "ORDEN DE SERVICIO";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTitulo.Location = new System.Drawing.Point(480, 50);
            this.lblTitulo.AutoSize = true;
            this.Controls.Add(this.lblTitulo);

            // --- PANEL CLIENTE ---
            this.pnlCliente.BackColor = System.Drawing.Color.White;
            this.pnlCliente.Location = new System.Drawing.Point(30, 150);
            this.pnlCliente.Size = new System.Drawing.Size(870, 120);
            this.lblTituloCliente.Text = "INFORMACIÓN DEL CLIENTE";
            this.lblTituloCliente.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloCliente.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloCliente.Location = new System.Drawing.Point(15, 10);
            this.lblTituloCliente.AutoSize = true;
            this.pnlCliente.Controls.Add(this.lblTituloCliente);
            this.lblNombre.Text = "Nombre y Apellido:"; this.lblNombre.Location = new System.Drawing.Point(15, 50); this.lblNombre.AutoSize = true;
            this.txtNombre.Location = new System.Drawing.Point(150, 47); this.txtNombre.Size = new System.Drawing.Size(250, 25); this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTelefono.Text = "Teléfono:"; this.lblTelefono.Location = new System.Drawing.Point(450, 50); this.lblTelefono.AutoSize = true;
            this.txtTelefono.Location = new System.Drawing.Point(550, 47); this.txtTelefono.Size = new System.Drawing.Size(200, 25); this.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCliente.Controls.Add(this.lblNombre); this.pnlCliente.Controls.Add(this.txtNombre);
            this.pnlCliente.Controls.Add(this.lblTelefono); this.pnlCliente.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.pnlCliente);

            // --- PANEL EQUIPO ---
            this.pnlEquipo.BackColor = System.Drawing.Color.White;
            this.pnlEquipo.Location = new System.Drawing.Point(30, 290);
            this.pnlEquipo.Size = new System.Drawing.Size(870, 120);
            this.lblTituloEquipo.Text = "INFORMACIÓN DEL EQUIPO";
            this.lblTituloEquipo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloEquipo.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloEquipo.Location = new System.Drawing.Point(15, 10);
            this.lblTituloEquipo.AutoSize = true;
            this.pnlEquipo.Controls.Add(this.lblTituloEquipo);
            this.lblMarca.Text = "Marca:"; this.lblMarca.Location = new System.Drawing.Point(15, 50); this.lblMarca.AutoSize = true;
            this.txtMarca.Location = new System.Drawing.Point(150, 47); this.txtMarca.Size = new System.Drawing.Size(250, 25); this.txtMarca.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModelo.Text = "Modelo:"; this.lblModelo.Location = new System.Drawing.Point(450, 50); this.lblModelo.AutoSize = true;
            this.txtModelo.Location = new System.Drawing.Point(550, 47); this.txtModelo.Size = new System.Drawing.Size(200, 25); this.txtModelo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEquipo.Controls.Add(this.lblMarca); this.pnlEquipo.Controls.Add(this.txtMarca);
            this.pnlEquipo.Controls.Add(this.lblModelo); this.pnlEquipo.Controls.Add(this.txtModelo);
            this.Controls.Add(this.pnlEquipo);

            // --- PANEL FALLA ---
            this.pnlFalla.BackColor = System.Drawing.Color.White;
            this.pnlFalla.Location = new System.Drawing.Point(30, 430);
            this.pnlFalla.Size = new System.Drawing.Size(870, 120);
            this.lblTituloFalla.Text = "DETALLE DE LA FALLA";
            this.lblTituloFalla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloFalla.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloFalla.Location = new System.Drawing.Point(15, 10);
            this.lblTituloFalla.AutoSize = true;
            this.pnlFalla.Controls.Add(this.lblTituloFalla);
            this.lblFalla.Text = "Descripción:"; this.lblFalla.Location = new System.Drawing.Point(15, 50); this.lblFalla.AutoSize = true;
            this.txtFalla.Location = new System.Drawing.Point(150, 47); this.txtFalla.Size = new System.Drawing.Size(700, 25); this.txtFalla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFalla.Controls.Add(this.lblFalla); this.pnlFalla.Controls.Add(this.txtFalla);
            this.Controls.Add(this.pnlFalla);

            // --- PANEL GESTIÓN ---
            this.pnlGestion.BackColor = System.Drawing.Color.White;
            this.pnlGestion.Location = new System.Drawing.Point(30, 570);
            this.pnlGestion.Size = new System.Drawing.Size(870, 120);
            this.lblTituloGestion.Text = "GESTIÓN DE REPARACIÓN";
            this.lblTituloGestion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloGestion.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloGestion.Location = new System.Drawing.Point(15, 10);
            this.lblTituloGestion.AutoSize = true;
            this.pnlGestion.Controls.Add(this.lblTituloGestion);
            this.lblPresupuesto.Text = "Presupuesto ($):"; this.lblPresupuesto.Location = new System.Drawing.Point(15, 50); this.lblPresupuesto.AutoSize = true;
            this.txtPresupuesto.Location = new System.Drawing.Point(150, 47); this.txtPresupuesto.Size = new System.Drawing.Size(150, 25); this.txtPresupuesto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEstado.Text = "Estado:"; this.lblEstado.Location = new System.Drawing.Point(330, 50); this.lblEstado.AutoSize = true;
            this.cmbEstado.Location = new System.Drawing.Point(400, 47); this.cmbEstado.Size = new System.Drawing.Size(180, 25); this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Items.AddRange(new object[] { "Pendiente", "En Revisión", "Reparado", "Entregado", "Sin Reparación" }); this.cmbEstado.SelectedIndex = 0;
            this.lblFechaEntrega.Text = "Fecha Entrega:"; this.lblFechaEntrega.Location = new System.Drawing.Point(600, 50); this.lblFechaEntrega.AutoSize = true;
            this.txtFechaEntrega.Location = new System.Drawing.Point(700, 47); this.txtFechaEntrega.Size = new System.Drawing.Size(150, 25); this.txtFechaEntrega.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGestion.Controls.Add(this.lblPresupuesto); this.pnlGestion.Controls.Add(this.txtPresupuesto);
            this.pnlGestion.Controls.Add(this.lblEstado); this.pnlGestion.Controls.Add(this.cmbEstado);
            this.pnlGestion.Controls.Add(this.lblFechaEntrega); this.pnlGestion.Controls.Add(this.txtFechaEntrega);
            this.Controls.Add(this.pnlGestion);

            // --- BOTONES ---
            this.btnGuardar.Text = "GUARDAR ORDEN";
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(550, 720);
            this.btnGuardar.Size = new System.Drawing.Size(170, 45);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.Controls.Add(this.btnGuardar);

            this.btnImprimir.Text = "IMPRIMIR ORDEN";
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.Location = new System.Drawing.Point(730, 720);
            this.btnImprimir.Size = new System.Drawing.Size(170, 45);
            this.btnImprimir.BackColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            this.Controls.Add(this.btnImprimir);

            this.btnHistorial.Text = "VER HISTORIAL";
            this.btnHistorial.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHistorial.Location = new System.Drawing.Point(370, 720);
            this.btnHistorial.Size = new System.Drawing.Size(170, 45);
            this.btnHistorial.BackColor = System.Drawing.Color.DarkOrange;
            this.btnHistorial.ForeColor = System.Drawing.Color.White;
            this.btnHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorial.FlatAppearance.BorderSize = 0;
            this.btnHistorial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);
            this.Controls.Add(this.btnHistorial);
        }
    }
}