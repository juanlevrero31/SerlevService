using System;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SerlevService
{
    public partial class Form1 : Form
    {
        private PrintDocument printDoc = new PrintDocument();
        private string textoAImprimir = "";

        public Form1()
        {
            InitializeComponent();
            printDoc.PrintPage += new PrintPageEventHandler(printDoc_PrintPage);

            // Cargamos el ícono desde los recursos incrustados
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.IO.Stream iconStream = assembly.GetManifestResourceStream("SerlevService.Resources.SERLEV.ico");
            if (iconStream != null)
            {
                this.Icon = new System.Drawing.Icon(iconStream);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtFalla.Text))
            {
                MessageBox.Show("Por favor, complete al menos el Nombre y la Falla reportada.", "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection("Data Source=serlev_db.db"))
                {
                    connection.Open();
                    
                    // Crear la tabla si no existe
                    var createTableCmd = connection.CreateCommand();
                    createTableCmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Ordenes (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            Fecha TEXT,
                            Nombre TEXT,
                            Telefono TEXT,
                            Marca TEXT,
                            Modelo TEXT,
                            Falla TEXT,
                            Presupuesto TEXT,
                            Estado TEXT,
                            FechaEntrega TEXT
                        );";
                    createTableCmd.ExecuteNonQuery();

                    // Insertar los datos
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO Ordenes (Fecha, Nombre, Telefono, Marca, Modelo, Falla, Presupuesto, Estado, FechaEntrega) 
                        VALUES ($fecha, $nombre, $telefono, $marca, $modelo, $falla, $presupuesto, $estado, $fechaEntrega)";
                    
                    command.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    command.Parameters.AddWithValue("$nombre", txtNombre.Text);
                    command.Parameters.AddWithValue("$telefono", txtTelefono.Text);
                    command.Parameters.AddWithValue("$marca", txtMarca.Text);
                    command.Parameters.AddWithValue("$modelo", txtModelo.Text);
                    command.Parameters.AddWithValue("$falla", txtFalla.Text);
                    command.Parameters.AddWithValue("$presupuesto", txtPresupuesto.Text);
                    command.Parameters.AddWithValue("$estado", cmbEstado.Text);
                    command.Parameters.AddWithValue("$fechaEntrega", txtFechaEntrega.Text);
                    
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("¡Orden guardada con éxito en la base de datos!", "SERLEV COMPUTERS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtNombre.Clear(); txtTelefono.Clear(); txtMarca.Clear(); txtModelo.Clear(); txtFalla.Clear();
                txtPresupuesto.Clear(); txtFechaEntrega.Clear(); cmbEstado.SelectedIndex = 0;
                txtNombre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar al menos el nombre del cliente para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDoc;
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            
            // Fuentes
            Font fontTitulo = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fontSubtitulo = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontNormal = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fontCondiciones = new Font("Segoe UI", 7, FontStyle.Regular); // Fuente más chica para las condiciones
            Font fontPie = new Font("Segoe UI", 8, FontStyle.Italic);
            Brush brush = Brushes.Black;

            float y = 20;

            // 1. Logo
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.IO.Stream stream = assembly.GetManifestResourceStream("SerlevService.Resources.SERLEV.png");
            if (stream != null)
            {
                Image logo = Image.FromStream(stream);
                g.DrawImage(logo, 50, y, 150, 60);
                y += 70;
            }

            // 2. Encabezado
            g.DrawString("SERLEV COMPUTERS", fontTitulo, brush, 50, y); y += 30;
            g.DrawString("Servicio Técnico Especializado", fontSubtitulo, brush, 50, y); y += 20;
            g.DrawString("Tel: 15-61471250 | serlevcomputers@yahoo.com.ar", fontNormal, brush, 50, y); y += 30;

            g.DrawLine(Pens.Black, 50, y, 700, y); y += 15;

            // 3. Datos
            g.DrawString($"FECHA: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", fontNormal, brush, 50, y); y += 30;
            
            g.DrawString("--- DATOS DEL CLIENTE ---", fontSubtitulo, brush, 50, y); y += 20;
            g.DrawString($"Nombre: {txtNombre.Text}", fontNormal, brush, 60, y); y += 20;
            g.DrawString($"Teléfono: {txtTelefono.Text}", fontNormal, brush, 60, y); y += 30;

            g.DrawString("--- DATOS DEL EQUIPO ---", fontSubtitulo, brush, 50, y); y += 20;
            g.DrawString($"Marca: {txtMarca.Text}", fontNormal, brush, 60, y); y += 20;
            g.DrawString($"Modelo: {txtModelo.Text}", fontNormal, brush, 60, y); y += 30;

            g.DrawString("--- FALLA REPORTADA ---", fontSubtitulo, brush, 50, y); y += 20;
            g.DrawString($"{txtFalla.Text}", fontNormal, brush, 60, y); y += 30;

            g.DrawString("--- GESTIÓN ---", fontSubtitulo, brush, 50, y); y += 20;
            g.DrawString($"Presupuesto: ${txtPresupuesto.Text}", fontNormal, brush, 60, y); y += 20;
            g.DrawString($"Estado: {cmbEstado.Text}", fontNormal, brush, 60, y); y += 20;
            g.DrawString($"Fecha de Entrega: {txtFechaEntrega.Text}", fontNormal, brush, 60, y); y += 30;

            g.DrawLine(Pens.Black, 50, y, 700, y); y += 15;

            // 4. CONDICIONES DEL SERVICIO
            g.DrawString("CONDICIONES DEL SERVICIO:", fontSubtitulo, brush, 50, y); y += 15;
            
            string condiciones = "El respaldo de datos (backup) es responsabilidad exclusiva del cliente; el taller no responde por pérdidas de información. " +
                                 "El diagnóstico tiene costo en caso de no aceptarse el presupuesto. " +
                                 "La garantía cubre únicamente los repuestos reemplazados y la mano de obra especificada, quedando anulada si se violan las fajas de seguridad o por mal uso. " +
                                 "Pasados los 30 días desde el aviso de finalización o presupuesto sin retirar el equipo, se aplicarán cargos por almacenamiento; transcurridos 90 días se considerará abandonado. " +
                                 "Indispensable presentar este comprobante para el retiro.";

            // Dibujamos el texto de las condiciones en un rectángulo para que se ajuste automáticamente
            RectangleF rectCondiciones = new RectangleF(50, y, 650, 100);
            g.DrawString(condiciones, fontCondiciones, brush, rectCondiciones);
            
            y += 100; // Bajamos el cursor para la firma

            // 5. Firma final
            g.DrawLine(Pens.Black, 50, y, 700, y); y += 20;
            g.DrawString("Firma del Cliente: ___________________________", fontNormal, brush, 50, y); y += 40;
            g.DrawString("¡Gracias por confiar en SERLEV COMPUTERS!", fontPie, brush, 50, y);
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            FormHistorial historial = new FormHistorial();
            historial.ShowDialog();
        }
    }
}