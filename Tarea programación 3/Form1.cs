using System.Runtime.CompilerServices;

namespace Tarea_programación_3
{
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent(); //Inicializa los controles del formulario 

            this.Shown += Form1_Shown; //cuando el formulario se muestre por primera vez, se llama el form1_shown

            txtNumero1.KeyDown += txtNumero1_KeyDown; //detecta cuando se preciona la tecla en txtNumero1

            btnProcesar.Click += btnProcesar_Click; //detecta cuando se preciona el boton procesar

            btnReiniciar.Click += btnReiniciar_Click; //detecta cuando se preciona el botoón reiniciar
        }

        //evento que ocurre cuando el formulario se muestra 
        private void Form1_Shown(object sender, EventArgs e)
        {
            //ejecuta la accion después de que la interfaz este lista
            this.BeginInvoke((Action)(() =>
            {
                txtNumero1.Focus(); //pone el cursor en la caja de texto txtNumero1
                txtNumero1.SelectAll(); //selecciona todo el texto de la caja
            }));
        }

        // evento que ocurre cuando se preciona la tecla txtNumero1
        private void txtNumero1_KeyDown(object sender, KeyEventArgs e)
        {
            // si se preciona la tecla de espacio
            if (e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true; //evita que se agrege espacion en la caja de texto
                txtNumero2.Focus(); // pone el cursor en la caja de texto txtNumero2
                txtNumero2.SelectAll(); //selecciona todo el texto de la caja
            }
        }



        // evento que ocurre cuando se preciona el boton procesar
        private void btnProcesar_Click(object sender, EventArgs e)
        {
            double num1, num2; // variables para almacenar los nímero ingresados

            // intenta convertir el texto de las cajas en números
            if (!double.TryParse(txtNumero1.Text, out num1) || !double.TryParse(txtNumero2.Text, out num2))
            {
                // si falla la conversóón, muestra un mensaje de error
                MessageBox.Show("Ingrese números válidos");
                txtNumero1.Focus(); // pone el cursor en la caja de texto txtNumero1
                txtNumero1.SelectAll(); //selecciona su contenido
                return;  // sale del método sin continuar
            }


            // limpia los resultados anteriores de las etiquetas
            labelSuma.Text = "";
            labelResta.Text = "";
            labelMultiplicacion.Text = "";
            labelDivision.Text = "";

            // si el checkbox de suma está seleccionado, se calcula la suma
            if (checkSuma.Checked)
                labelSuma.Text = (num1 + num2).ToString();
            // si el checkbox de resta está seleccionado, se calcula la resta
            if (checkResta.Checked)
                labelResta.Text = (num1 - num2).ToString();
            // si el checkbox de multiplicación está seleccionado, se calcula la multiplicación
            if (checkMultiplicacion.Checked)
                labelMultiplicacion.Text = (num1 * num2).ToString();
            // si el checkbox de división está seleccionado, se calcula la división
            if (checkDivision.Checked)

                if (num2 == 0)
                    // si el segundo número es cero, muestra un mensaje de error
                    labelDivision.Text = "Error";
                else
                    //si no es cero, realiza la división
                    labelDivision.Text = (num1 / num2).ToString();

            // limpia los resultados de las operaciones con radio buttons
            labelRadioSuma.Text = "";
            labelRadioResta.Text = "";
            labelRadioMultiplicacion.Text = "";
            labelRadioDivision.Text = "";

            // si es el radio button de suma que está seleccionado se calcula la suma
            if (radioSuma.Checked)
                labelRadioSuma.Text = (num1 + num2).ToString();
            // si es el radio button de resta que está seleccionado se calcula la resta
            if (radioResta.Checked)
                labelRadioResta.Text = (num1 - num2).ToString();
            // si es el radio button de multiplicación que está seleccionado se calcula la multiplicación
            if (radioMultiplicacion.Checked)
                labelRadioMultiplicacion.Text = (num1 * num2).ToString();
            // si es el radio de button de división que está seleccionado se calcula la división
            if (radioDivision.Checked)
                // si el segundo número es cero, muestra un mensaje de error
                if (num2 == 0)
                    labelRadioDivision.Text = "Error";
                // si no es cero se realiza la división
                else
                    labelRadioDivision.Text = (num1 / num2).ToString();
        }
        // evento que ocurre cuando se preciona el boton reiniciar
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            // limpia las cajas de texto
            txtNumero1.Text = "";
            txtNumero2.Text = "";

            //deselecciona todos los checkbox
            checkSuma.Checked = false;
            checkResta.Checked = false;
            checkMultiplicacion.Checked = false;
            checkDivision.Checked = false;

            // deselecciona todo los radiobutton
            radioSuma.Checked = false;
            radioResta.Checked = false;
            radioMultiplicacion.Checked = false;
            radioDivision.Checked = false;

            // limpia las etiquetas de los resultados
            labelSuma.Text = "";
            labelResta.Text = "";
            labelMultiplicacion.Text = "";
            labelDivision.Text = "";

            labelRadioSuma.Text = "";
            labelRadioResta.Text = "";
            labelRadioMultiplicacion.Text = "";
            labelRadioDivision.Text = "";

            // pone el cursor en la caja de texto txtNumero1
            txtNumero1.Focus();

        } 
    }
}