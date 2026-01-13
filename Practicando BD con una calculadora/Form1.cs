using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Practicando_BD_con_una_calculadora
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=DESKTOP-Jose\SQLEXPRESS;Initial Catalog=CalculadoraDB;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();

            this.Shown += Form1_Shown;

            txtNumero1.KeyDown += txtNumero1_KeyDown;

            btnProcesar.Click += btnProcesar_Click;
            btnReiniciar.Click += btnReiniciar_Click;
            btnHistorial.Click += btnHistorial_Click;
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            txtNumero1.Focus();
            txtNumero1.SelectAll();
        }

        private void txtNumero1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                txtNumero2.Focus();
                txtNumero2.SelectAll();
            }
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtNumero1.Text, out double num1) ||
                !double.TryParse(txtNumero2.Text, out double num2))
            {
                MessageBox.Show("Ingrese números válidos");
                txtNumero1.Focus();
                txtNumero1.SelectAll();
                return;
            }

            LimpiarEtiquetas();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Checkbox
                    if (checkSuma.Checked) ProcesarOperacion(conn, num1, num2, "Suma", num1 + num2, labelSuma);
                    if (checkResta.Checked) ProcesarOperacion(conn, num1, num2, "Resta", num1 - num2, labelResta);
                    if (checkMultiplicacion.Checked) ProcesarOperacion(conn, num1, num2, "Multiplicacion", num1 * num2, labelMultiplicacion);
                    if (checkDivision.Checked) ProcesarOperacion(conn, num1, num2, "Division", num2 == 0 ? double.NaN : num1 / num2, labelDivision);

                    // Radio buttons
                    if (radioSuma.Checked) ProcesarOperacion(conn, num1, num2, "Suma", num1 + num2, labelRadioSuma);
                    if (radioResta.Checked) ProcesarOperacion(conn, num1, num2, "Resta", num1 - num2, labelRadioResta);
                    if (radioMultiplicacion.Checked) ProcesarOperacion(conn, num1, num2, "Multiplicacion", num1 * num2, labelRadioMultiplicacion);
                    if (radioDivision.Checked) ProcesarOperacion(conn, num1, num2, "Division", num2 == 0 ? double.NaN : num1 / num2, labelRadioDivision);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ProcesarOperacion(SqlConnection conn, double n1, double n2, string operacion, double resultado, Label lbl)
        {
            if (double.IsNaN(resultado))
            {
                lbl.Text = "Error: No se puede dividir entre cero";
                return;
            }

            lbl.Text = resultado.ToString();

            string sql = "INSERT INTO Operaciones (Numero1, Numero2, Operacion, Resultado, Fecha) " +
                         "VALUES (@num1, @num2, @operacion, @resultado, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@num1", n1);
                cmd.Parameters.AddWithValue("@num2", n2);
                cmd.Parameters.AddWithValue("@operacion", operacion);
                cmd.Parameters.AddWithValue("@resultado", resultado);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            txtNumero1.Clear();
            txtNumero2.Clear();

            checkSuma.Checked = false;
            checkResta.Checked = false;
            checkMultiplicacion.Checked = false;
            checkDivision.Checked = false;

            radioSuma.Checked = false;
            radioResta.Checked = false;
            radioMultiplicacion.Checked = false;
            radioDivision.Checked = false;

            LimpiarEtiquetas();

            txtNumero1.Focus();
        }

        private void LimpiarEtiquetas()
        {
            labelSuma.Text = "";
            labelResta.Text = "";
            labelMultiplicacion.Text = "";
            labelDivision.Text = "";

            labelRadioSuma.Text = "";
            labelRadioResta.Text = "";
            labelRadioMultiplicacion.Text = "";
            labelRadioDivision.Text = "";
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM Operaciones ORDER BY Fecha DESC", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        DataGridViewHistorial.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial: " + ex.Message);
            }
        }
    }
}
