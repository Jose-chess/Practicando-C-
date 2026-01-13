using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventarioApp
{
    public partial class Venta : Form
    {
        string conexion = "Server=localhost;Database=InventarioDB;Integrated Security=true;";

        public Venta()
        {
            InitializeComponent();
        }

        private void CargarArticulos()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Articulos", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvArticulos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los artículos: " + ex.Message);
            }
        }

        private void Venta_Load(object sender, EventArgs e)
        {
            CargarArticulos();
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un artículo para vender.");
                return;
            }

            int idArticulo = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["ID"].Value);
            string nombre = dgvArticulos.CurrentRow.Cells["Nombre"].Value.ToString();
            int stock = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["Cantidad"].Value);
            decimal precio = Convert.ToDecimal(dgvArticulos.CurrentRow.Cells["Precio"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Cuántos '{nombre}' deseas vender? (Stock disponible: {stock})",
                "Vender Artículo", "1");

            if (!int.TryParse(input, out int cantidadVendida) || cantidadVendida <= 0)
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            if (cantidadVendida > stock)
            {
                MessageBox.Show("No hay suficiente stock.");
                return;
            }

            decimal total = cantidadVendida * precio;

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Insertar venta
                    SqlCommand VentaCmd = new SqlCommand(
                        "INSERT INTO Ventas (ArticuloID, Cantidad, Fecha, Total) VALUES (@ArticuloID, @Cantidad, @Fecha, @Total)",
                        con, transaction);
                    VentaCmd.Parameters.AddWithValue("@ArticuloID", idArticulo);
                    VentaCmd.Parameters.AddWithValue("@Cantidad", cantidadVendida);
                    VentaCmd.Parameters.AddWithValue("@Fecha", DateTime.Now);
                    VentaCmd.Parameters.AddWithValue("@Total", total);
                    VentaCmd.ExecuteNonQuery();

                    // Actualizar stock
                    SqlCommand StockCmd = new SqlCommand(
                        "UPDATE Articulos SET Cantidad = Cantidad - @Cantidad WHERE ID=@ID",
                        con, transaction);
                    StockCmd.Parameters.AddWithValue("@Cantidad", cantidadVendida);
                    StockCmd.Parameters.AddWithValue("@ID", idArticulo);
                    StockCmd.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show($"Venta realizada correctamente. Total: {total:C}");
                    CargarArticulos();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al procesar la venta: " + ex.Message);
                }
            }
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un artículo para actualizar.");
                return;
            }

            int id = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["ID"].Value);

            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    string query = "UPDATE Articulos SET Nombre=@Nombre, Cantidad=@Cantidad, Precio=@Precio WHERE ID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Artículo actualizado correctamente.");
                CargarArticulos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el artículo: " + ex.Message);
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un artículo para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["ID"].Value);

            DialogResult result = MessageBox.Show(
                "¿Seguro que deseas eliminar este artículo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo);
            if (result == DialogResult.No) return;

            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    string query = "DELETE FROM Articulos WHERE ID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Artículo eliminado correctamente.");
                CargarArticulos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el artículo: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
        }
    }
}
