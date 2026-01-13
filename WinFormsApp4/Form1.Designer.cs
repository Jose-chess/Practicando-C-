namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtResultado = new Button();
            btnBorrar = new Button();
            btnSalir = new Button();
            txtNumero2 = new TextBox();
            txtNumero1 = new TextBox();
            label_Numero1 = new Label();
            label_Numero2 = new Label();
            label_Suma = new Label();
            label_Resta = new Label();
            label_Multiplicacion = new Label();
            labelDivision = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            SuspendLayout();
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(163, 317);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(94, 29);
            txtResultado.TabIndex = 0;
            txtResultado.Text = "Resultado";
            txtResultado.UseVisualStyleBackColor = true;
            txtResultado.Click += button1_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(319, 317);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(94, 29);
            btnBorrar.TabIndex = 1;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(483, 317);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(468, 142);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(125, 27);
            txtNumero2.TabIndex = 3;
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(150, 142);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(125, 27);
            txtNumero1.TabIndex = 4;
            txtNumero1.TextChanged += textBox2_TextChanged;
            // 
            // label_Numero1
            // 
            label_Numero1.AutoSize = true;
            label_Numero1.Location = new Point(121, 119);
            label_Numero1.Name = "label_Numero1";
            label_Numero1.Size = new Size(176, 20);
            label_Numero1.TabIndex = 5;
            label_Numero1.Text = "Ingrese el primer numero";
            label_Numero1.Click += label1_Click;
            // 
            // label_Numero2
            // 
            label_Numero2.AutoSize = true;
            label_Numero2.Location = new Point(430, 119);
            label_Numero2.Name = "label_Numero2";
            label_Numero2.Size = new Size(189, 20);
            label_Numero2.TabIndex = 6;
            label_Numero2.Text = "Ingrese el segundo numero";
            // 
            // label_Suma
            // 
            label_Suma.AutoSize = true;
            label_Suma.Location = new Point(88, 207);
            label_Suma.Name = "label_Suma";
            label_Suma.Size = new Size(46, 20);
            label_Suma.TabIndex = 7;
            label_Suma.Text = "Suma";
            // 
            // label_Resta
            // 
            label_Resta.AutoSize = true;
            label_Resta.Location = new Point(247, 207);
            label_Resta.Name = "label_Resta";
            label_Resta.Size = new Size(45, 20);
            label_Resta.TabIndex = 8;
            label_Resta.Text = "Resta";
            // 
            // label_Multiplicacion
            // 
            label_Multiplicacion.AutoSize = true;
            label_Multiplicacion.Location = new Point(371, 207);
            label_Multiplicacion.Name = "label_Multiplicacion";
            label_Multiplicacion.Size = new Size(107, 20);
            label_Multiplicacion.TabIndex = 9;
            label_Multiplicacion.Text = "Multiplicación ";
            // 
            // labelDivision
            // 
            labelDivision.AutoSize = true;
            labelDivision.Location = new Point(596, 207);
            labelDivision.Name = "labelDivision";
            labelDivision.Size = new Size(62, 20);
            labelDivision.TabIndex = 10;
            labelDivision.Text = "Division";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(51, 230);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 11;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(216, 230);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 12;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(371, 230);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 13;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(562, 230);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(labelDivision);
            Controls.Add(label_Multiplicacion);
            Controls.Add(label_Resta);
            Controls.Add(label_Suma);
            Controls.Add(label_Numero2);
            Controls.Add(label_Numero1);
            Controls.Add(txtNumero1);
            Controls.Add(txtNumero2);
            Controls.Add(btnSalir);
            Controls.Add(btnBorrar);
            Controls.Add(txtResultado);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button txtResultado;
        private Button btnBorrar;
        private Button btnSalir;
        private TextBox txtNumero2;
        private TextBox txtNumero1;
        private Label label_Numero1;
        private Label label_Numero2;
        private Label label_Suma;
        private Label label_Resta;
        private Label label_Multiplicacion;
        private Label labelDivision;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
    }
}
