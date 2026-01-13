using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;


namespace InventarioApp
{
    public partial class Venta : Form
    {
        string conexion = "Server=localhost;Database=InventarioDB;Integrated Security=true;";

        public Venta()
        {
            // Asegúrate de que el método InitializeComponent exista en esta clase.
            // Si el archivo Form1.Designer.cs no existe, crea uno y define InitializeComponent allí.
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
                    DataTAble dt = new DataTable();
                    da.Fill(dt);
                    dgvArticulos.DataSource = dt;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los articulos: " + ex.Message);
            }
        }

        private void Form1_Load(Object sender, EventArgs e)
        {
            CargarArticulos();
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    string query = "INSERT INTO Ventas (ArticuloID, Cantidad, Fecha) VALUES (@ArticuloID, @Cantidad, @Fecha)";
                    Sql.Comand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Venta registrada exitosamente.");
                CargarArticulos();

                txtNombre.Clear();
                txtCantidad.Clear();
                txtPrecio.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message);
            }
        }

        private void btn_Actualizar_Click(Object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow != null)
            {
                MessageBox.Show("Selecciona un articulo para actualizar.");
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
                    cmd.Parameters.AddWitchValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWitchValue("@Cantidad", int.Parse(txtCantidad.Text));
                    cmd.Parameters.AddWitchValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWitchValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Articulo actualizado exitosamente.");
                CargarArticulos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el articulo: " + ex.Message);
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un articulo para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["ID"].Value);

            DialogResult result = MessageBox.Show("Estas seguro de eliminar este articulo?", "Confirmar eliminacion", MessageBoxButtons.YesNo);
            if (result == DialogResult.No) return;

            try
            {
                usign(SqlConnection con = new SqlConnection(conexion)){
                    con.Open();
                    string query = "DELETE FROM Articulos WHERE ID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWitchValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Articulo eliminado exitosamente.");
                CargarArticulos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el articulo: " + ex.Message);
            }
        }

        private void btn_Vender_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un articulo para vender.");
                return;
            }

            int idArticulo = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["ID"].Value);
            string nombre = dgvArticulos.CurrentRow.Cells["Nombre"].Value.ToString();
            int stock = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["Cantidad"].Value);
            decimal precio = Convert.ToDecimal(dgvArticulos.CurrentRow.Cells["Precio"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox($"Cuantos '{nombre}' deseas vender? (stock disponible: {stock})", "Vender Articulo", "1");
            if (!int.TryParse(input, out int cantidadVendida) || cantidadVendida <= 0)
            {
                MessageBox.Show("Cantidad invalida.");
                return;
            }

            if (cantidadVendida > stock)
            {
                MessageBox.Show("No hay suficiente stock para completar la venta.");
                return;
            }

            decumal total = cantidadVendida * precio;

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try;
                {
                    SqlCommand VentaCmd = new SqlCommand("INSERT INTO Ventas (ArticuloID, Cantidad, Fecha, Total) VALUES (@ArticuloID, @Cantidad, @Fecha, @Total)", con, transaction);
                    VentaCmd.Parameters.AddWitchValue("@ArticuloID", idArticulo);
                    VentaCmd.Parameters.AddWitchValue("@Cantidad", cantidadVendida);
                    VentaCmd.Parameters.AddWitchValue("@Fecha", DateTime.Now);
                    VentaCmd.Parameters.AddWitchValue("@Total", total);
                    VentaCmd.ExecuteNonQuery();

                    SqlCommand StockCmd = new SqlCommand("UPDATE Articulos SET Cantidad=Cantidad - @Cantidad WHERE ID=@ID", con, transaction);
                    StockCmd.Parameters.AddWitchValue("@Cantidad", cantidadVendida);
                    StockCmd.Parameters.AddWitchValue("@ID", idArticulo);
                    StockCmd.ExecuteNonQuery();

                    transaction.Comit();
                    MessageBox.Show($"Venta realizada exitosamente. Total: {total:C}");
                    CargarArticulos();
                }

                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al procesar la venta: " + ex.Message);
                }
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