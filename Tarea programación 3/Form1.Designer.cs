namespace Tarea_programación_3
{
    partial class Calculadora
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
            btnProcesar = new Button();
            checkSuma = new CheckBox();
            checkResta = new CheckBox();
            checkMultiplicacion = new CheckBox();
            checkDivision = new CheckBox();
            radioSuma = new RadioButton();
            radioResta = new RadioButton();
            radioMultiplicacion = new RadioButton();
            radioDivision = new RadioButton();
            labelNum1 = new Label();
            labelNum2 = new Label();
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            labelSuma = new Label();
            labelResta = new Label();
            labelMultiplicacion = new Label();
            labelDivision = new Label();
            labelRadioSuma = new Label();
            labelRadioResta = new Label();
            labelRadioMultiplicacion = new Label();
            labelRadioDivision = new Label();
            btnReiniciar = new Button();
            labelResultados = new Label();
            SuspendLayout();
            // 
            // btnProcesar
            // 
            btnProcesar.Location = new Point(207, 322);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(94, 29);
            btnProcesar.TabIndex = 0;
            btnProcesar.Text = "Procesar";
            btnProcesar.UseVisualStyleBackColor = true;
            btnProcesar.Click += btnProcesar_Click;
            // 
            // checkSuma
            // 
            checkSuma.AutoSize = true;
            checkSuma.Location = new Point(137, 153);
            checkSuma.Name = "checkSuma";
            checkSuma.Size = new Size(68, 24);
            checkSuma.TabIndex = 1;
            checkSuma.Text = "Suma";
            checkSuma.UseVisualStyleBackColor = true;
            // 
            // checkResta
            // 
            checkResta.AutoSize = true;
            checkResta.Location = new Point(137, 183);
            checkResta.Name = "checkResta";
            checkResta.Size = new Size(67, 24);
            checkResta.TabIndex = 2;
            checkResta.Text = "Resta";
            checkResta.UseVisualStyleBackColor = true;
            // 
            // checkMultiplicacion
            // 
            checkMultiplicacion.AutoSize = true;
            checkMultiplicacion.Location = new Point(137, 213);
            checkMultiplicacion.Name = "checkMultiplicacion";
            checkMultiplicacion.Size = new Size(125, 24);
            checkMultiplicacion.TabIndex = 3;
            checkMultiplicacion.Text = "Multiplicación";
            checkMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // checkDivision
            // 
            checkDivision.AutoSize = true;
            checkDivision.Location = new Point(137, 243);
            checkDivision.Name = "checkDivision";
            checkDivision.Size = new Size(84, 24);
            checkDivision.TabIndex = 4;
            checkDivision.Text = "División";
            checkDivision.UseVisualStyleBackColor = true;
            // 
            // radioSuma
            // 
            radioSuma.AutoSize = true;
            radioSuma.Location = new Point(333, 155);
            radioSuma.Name = "radioSuma";
            radioSuma.Size = new Size(67, 24);
            radioSuma.TabIndex = 5;
            radioSuma.TabStop = true;
            radioSuma.Text = "Suma";
            radioSuma.UseVisualStyleBackColor = true;
            // 
            // radioResta
            // 
            radioResta.AutoSize = true;
            radioResta.Location = new Point(333, 181);
            radioResta.Name = "radioResta";
            radioResta.Size = new Size(66, 24);
            radioResta.TabIndex = 6;
            radioResta.TabStop = true;
            radioResta.Text = "Resta";
            radioResta.UseVisualStyleBackColor = true;
            // 
            // radioMultiplicacion
            // 
            radioMultiplicacion.AutoSize = true;
            radioMultiplicacion.Location = new Point(333, 212);
            radioMultiplicacion.Name = "radioMultiplicacion";
            radioMultiplicacion.Size = new Size(124, 24);
            radioMultiplicacion.TabIndex = 7;
            radioMultiplicacion.TabStop = true;
            radioMultiplicacion.Text = "Multiplicación";
            radioMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // radioDivision
            // 
            radioDivision.AutoSize = true;
            radioDivision.Location = new Point(333, 241);
            radioDivision.Name = "radioDivision";
            radioDivision.Size = new Size(83, 24);
            radioDivision.TabIndex = 8;
            radioDivision.TabStop = true;
            radioDivision.Text = "División";
            radioDivision.UseVisualStyleBackColor = true;
            // 
            // labelNum1
            // 
            labelNum1.AutoSize = true;
            labelNum1.Location = new Point(125, 40);
            labelNum1.Name = "labelNum1";
            labelNum1.Size = new Size(185, 20);
            labelNum1.TabIndex = 9;
            labelNum1.Text = "Ingrese el primero número";
            // 
            // labelNum2
            // 
            labelNum2.AutoSize = true;
            labelNum2.Location = new Point(121, 77);
            labelNum2.Name = "labelNum2";
            labelNum2.Size = new Size(189, 20);
            labelNum2.TabIndex = 10;
            labelNum2.Text = "Ingrese el segundo número";
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(316, 33);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(125, 27);
            txtNumero1.TabIndex = 11;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(316, 74);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(125, 27);
            txtNumero2.TabIndex = 12;
            // 
            // labelSuma
            // 
            labelSuma.AutoSize = true;
            labelSuma.Location = new Point(277, 155);
            labelSuma.Name = "labelSuma";
            labelSuma.Size = new Size(0, 20);
            labelSuma.TabIndex = 13;
            // 
            // labelResta
            // 
            labelResta.AutoSize = true;
            labelResta.Location = new Point(277, 185);
            labelResta.Name = "labelResta";
            labelResta.Size = new Size(0, 20);
            labelResta.TabIndex = 14;
            // 
            // labelMultiplicacion
            // 
            labelMultiplicacion.AutoSize = true;
            labelMultiplicacion.Location = new Point(277, 217);
            labelMultiplicacion.Name = "labelMultiplicacion";
            labelMultiplicacion.Size = new Size(0, 20);
            labelMultiplicacion.TabIndex = 15;
            // 
            // labelDivision
            // 
            labelDivision.AutoSize = true;
            labelDivision.Location = new Point(277, 243);
            labelDivision.Name = "labelDivision";
            labelDivision.Size = new Size(0, 20);
            labelDivision.TabIndex = 16;
            // 
            // labelRadioSuma
            // 
            labelRadioSuma.AutoSize = true;
            labelRadioSuma.Location = new Point(455, 155);
            labelRadioSuma.Name = "labelRadioSuma";
            labelRadioSuma.Size = new Size(0, 20);
            labelRadioSuma.TabIndex = 17;
            // 
            // labelRadioResta
            // 
            labelRadioResta.AutoSize = true;
            labelRadioResta.Location = new Point(455, 187);
            labelRadioResta.Name = "labelRadioResta";
            labelRadioResta.Size = new Size(0, 20);
            labelRadioResta.TabIndex = 18;
            // 
            // labelRadioMultiplicacion
            // 
            labelRadioMultiplicacion.AutoSize = true;
            labelRadioMultiplicacion.Location = new Point(455, 217);
            labelRadioMultiplicacion.Name = "labelRadioMultiplicacion";
            labelRadioMultiplicacion.Size = new Size(0, 20);
            labelRadioMultiplicacion.TabIndex = 19;
            // 
            // labelRadioDivision
            // 
            labelRadioDivision.AutoSize = true;
            labelRadioDivision.Location = new Point(455, 247);
            labelRadioDivision.Name = "labelRadioDivision";
            labelRadioDivision.Size = new Size(0, 20);
            labelRadioDivision.TabIndex = 20;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(347, 322);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(94, 29);
            btnReiniciar.TabIndex = 21;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // labelResultados
            // 
            labelResultados.AutoSize = true;
            labelResultados.Location = new Point(229, 119);
            labelResultados.Name = "labelResultados";
            labelResultados.Size = new Size(81, 20);
            labelResultados.TabIndex = 22;
            labelResultados.Text = "Resultados";
            // 
            // Calculadora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 450);
            Controls.Add(labelResultados);
            Controls.Add(btnReiniciar);
            Controls.Add(labelRadioDivision);
            Controls.Add(labelRadioMultiplicacion);
            Controls.Add(labelRadioResta);
            Controls.Add(labelRadioSuma);
            Controls.Add(labelDivision);
            Controls.Add(labelMultiplicacion);
            Controls.Add(labelResta);
            Controls.Add(labelSuma);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            Controls.Add(labelNum2);
            Controls.Add(labelNum1);
            Controls.Add(radioDivision);
            Controls.Add(radioMultiplicacion);
            Controls.Add(radioResta);
            Controls.Add(radioSuma);
            Controls.Add(checkDivision);
            Controls.Add(checkMultiplicacion);
            Controls.Add(checkResta);
            Controls.Add(checkSuma);
            Controls.Add(btnProcesar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Calculadora";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProcesar;
        private CheckBox checkSuma;
        private CheckBox checkResta;
        private CheckBox checkMultiplicacion;
        private CheckBox checkDivision;
        private RadioButton radioSuma;
        private RadioButton radioResta;
        private RadioButton radioMultiplicacion;
        private RadioButton radioDivision;
        private Label labelNum1;
        private Label labelNum2;
        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private Label labelSuma;
        private Label labelResta;
        private Label labelMultiplicacion;
        private Label labelDivision;
        private Label labelRadioSuma;
        private Label labelRadioResta;
        private Label labelRadioMultiplicacion;
        private Label labelRadioDivision;
        private Button btnReiniciar;
        private Label labelResultados;
    }
}
