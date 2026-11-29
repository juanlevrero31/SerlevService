using System;
using System.Data;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SerlevService
{
    public partial class FormHistorial : Form
    {
        private DataGridView dgvOrdenes;
        private TextBox txtBuscar;

        public FormHistorial()
        {
            this.Text = "Historial de Órdenes - SERLEV";
            this.Size = new System.Drawing.Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);

            // --- BUSCADOR ---
            Label lblBuscar = new Label();
            lblBuscar.Text = "Buscar Cliente:";
            lblBuscar.Location = new System.Drawing.Point(20, 20);
            lblBuscar.AutoSize = true;
            this.Controls.Add(lblBuscar);

            txtBuscar = new TextBox();
            txtBuscar.Location = new System.Drawing.Point(20, 40);
            txtBuscar.Size = new System.Drawing.Size(250, 25);
            txtBuscar.TextChanged += (s, e) => CargarDatos(txtBuscar.Text);
            this.Controls.Add(txtBuscar);

            // --- BOTONES ---
            Button btnActualizar = new Button();
            btnActualizar.Text = "ACTUALIZAR";
            btnActualizar.Location = new System.Drawing.Point(290, 38);
            btnActualizar.Size = new System.Drawing.Size(120, 30);
            btnActualizar.BackColor = System.Drawing.Color.FromArgb(30, 60, 120);
            btnActualizar.ForeColor = System.Drawing.Color.White;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Click += (s, e) => CargarDatos(txtBuscar.Text);
            this.Controls.Add(btnActualizar);

            Button btnExportar = new Button();
            btnExportar.Text = "EXPORTAR EXCEL";
            btnExportar.Location = new System.Drawing.Point(420, 38);
            btnExportar.Size = new System.Drawing.Size(140, 30);
            btnExportar.BackColor = System.Drawing.Color.SeaGreen;
            btnExportar.ForeColor = System.Drawing.Color.White;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Click += (s, e) => ExportarCSV();
            this.Controls.Add(btnExportar);

            Button btnEliminar = new Button();
            btnEliminar.Text = "ELIMINAR ORDEN";
            btnEliminar.Location = new System.Drawing.Point(570, 38);
            btnEliminar.Size = new System.Drawing.Size(140, 30);
            btnEliminar.BackColor = System.Drawing.Color.Crimson;
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Click += (s, e) => EliminarOrden();
            this.Controls.Add(btnEliminar);

            Button btnCambiarEstado = new Button();
            btnCambiarEstado.Text = "CAMBIAR ESTADO";
            btnCambiarEstado.Location = new System.Drawing.Point(720, 38);
            btnCambiarEstado.Size = new System.Drawing.Size(140, 30);
            btnCambiarEstado.BackColor = System.Drawing.Color.SteelBlue;
            btnCambiarEstado.ForeColor = System.Drawing.Color.White;
            btnCambiarEstado.FlatStyle = FlatStyle.Flat;
            btnCambiarEstado.Click += (s, e) => CambiarEstado();
            this.Controls.Add(btnCambiarEstado);

            // --- TABLA ---
            dgvOrdenes = new DataGridView();
            dgvOrdenes.Location = new System.Drawing.Point(20, 80);
            dgvOrdenes.Size = new System.Drawing.Size(1000, 500);
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.BackgroundColor = System.Drawing.Color.White;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(dgvOrdenes);

            CargarDatos();
        }

        private void CargarDatos(string filtro = "")
        {
            try
            {
                string rutaDb = Path.Combine(Application.StartupPath, "serlev_db.db");
                using (var connection = new SqliteConnection($"Data Source={rutaDb}"))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    
                    if (string.IsNullOrWhiteSpace(filtro))
                    {
                        command.CommandText = "SELECT * FROM Ordenes ORDER BY ID DESC";
                    }
                    else
                    {
                        command.CommandText = "SELECT * FROM Ordenes WHERE Nombre LIKE $filtro OR Telefono LIKE $filtro ORDER BY ID DESC";
                        command.Parameters.AddWithValue("$filtro", "%" + filtro + "%");
                    }
                    
                    using (var reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvOrdenes.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarOrden()
        {
            if (dgvOrdenes.CurrentRow == null) { MessageBox.Show("Seleccioná una fila de la tabla."); return; }
            
            var id = dgvOrdenes.CurrentRow.Cells["ID"].Value.ToString();
            if (MessageBox.Show("¿Seguro que querés eliminar la orden ID " + id + "?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string rutaDb = Path.Combine(Application.StartupPath, "serlev_db.db");
                using (var conn = new SqliteConnection($"Data Source={rutaDb}"))
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = "DELETE FROM Ordenes WHERE ID = $id";
                    cmd.Parameters.AddWithValue("$id", id);
                    cmd.ExecuteNonQuery();
                }
                CargarDatos(txtBuscar.Text);
            }
        }

        private void CambiarEstado()
        {
            if (dgvOrdenes.CurrentRow == null) { MessageBox.Show("Seleccioná una fila de la tabla."); return; }
            var id = dgvOrdenes.CurrentRow.Cells["ID"].Value.ToString();
            
            Form prompt = new Form() { Width = 300, Height = 150, Text = "Cambiar Estado", StartPosition = FormStartPosition.CenterParent };
            TextBox textBox = new TextBox() { Left = 20, Top = 20, Width = 250, Text = dgvOrdenes.CurrentRow.Cells["Estado"].Value.ToString() };
            Button confirmation = new Button() { Text = "Aceptar", Left = 100, Top = 60, Width = 100, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textBox); prompt.Controls.Add(confirmation);
            
            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string rutaDb = Path.Combine(Application.StartupPath, "serlev_db.db");
                using (var conn = new SqliteConnection($"Data Source={rutaDb}"))
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = "UPDATE Ordenes SET Estado = $estado WHERE ID = $id";
                    cmd.Parameters.AddWithValue("$estado", textBox.Text);
                    cmd.Parameters.AddWithValue("$id", id);
                    cmd.ExecuteNonQuery();
                }
                CargarDatos(txtBuscar.Text);
            }
        }

        private void ExportarCSV()
        {
            if (dgvOrdenes.DataSource == null) return;
            
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo CSV|*.csv";
            sfd.FileName = "Ordenes_SERLEV_" + DateTime.Now.ToString("dd-MM-yyyy") + ".csv";
            
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dt = (DataTable)dgvOrdenes.DataSource;
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            sw.Write(dt.Columns[i]);
                            if (i < dt.Columns.Count - 1) sw.Write(";");
                        }
                        sw.WriteLine();

                        foreach (DataRow row in dt.Rows)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                sw.Write(row[i].ToString());
                                if (i < dt.Columns.Count - 1) sw.Write(";");
                            }
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show("¡Exportado con éxito!\nSe abrirá en Excel automáticamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error al exportar: " + ex.Message); }
            }
        }
    }
}