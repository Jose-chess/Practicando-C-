using System;
using System.Windows.Forms;
using System.Drawing;

namespace Practicando_BD_con_una_calculadora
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
            btnProcesar = new Button();
            btnReiniciar = new Button();
            labelNumero1 = new Label();
            labelNumero2 = new Label();
            radioSuma = new RadioButton();
            radioResta = new RadioButton();
            radioMultiplicacion = new RadioButton();
            checkSuma = new CheckBox();
            checkResta = new CheckBox();
            checkMultiplicacion = new CheckBox();
            checkDivision = new CheckBox();
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            radioDivision = new RadioButton();
            labelSuma = new Label();
            labelResta = new Label();
            labelMultiplicacion = new Label();
            labelDivision = new Label();
            labelRadioSuma = new Label();
            labelRadioResta = new Label();
            labelRadioMultiplicacion = new Label();
            labelRadioDivision = new Label();
            btnHistorial = new Button();
            DataGridViewHistorial = new DataGridView();
            SuspendLayout();
            // 
            // btnProcesar
            // 
            btnProcesar.Location = new Point(214, 329);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(94, 29);
            btnProcesar.TabIndex = 0;
            btnProcesar.Text = "Procesar";
            btnProcesar.UseVisualStyleBackColor = true;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(335, 329);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(94, 29);
            btnReiniciar.TabIndex = 1;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // labelNumero1
            // 
            labelNumero1.AutoSize = true;
            labelNumero1.Location = new Point(236, 67);
            labelNumero1.Name = "labelNumero1";
            labelNumero1.Size = new Size(176, 20);
            labelNumero1.TabIndex = 2;
            labelNumero1.Text = "Ingrese el primer número";
            // 
            // labelNumero2
            // 
            labelNumero2.AutoSize = true;
            labelNumero2.Location = new Point(223, 109);
            labelNumero2.Name = "labelNumero2";
            labelNumero2.Size = new Size(189, 20);
            labelNumero2.TabIndex = 3;
            labelNumero2.Text = "Ingrese el segundo número";
            // 
            // radioSuma
            // 
            radioSuma.AutoSize = true;
            radioSuma.Location = new Point(456, 169);
            radioSuma.Name = "radioSuma";
            radioSuma.Size = new Size(67, 24);
            radioSuma.TabIndex = 4;
            radioSuma.TabStop = true;
            radioSuma.Text = "Suma";
            radioSuma.UseVisualStyleBackColor = true;
            // 
            // radioResta
            // 
            radioResta.AutoSize = true;
            radioResta.Location = new Point(456, 199);
            radioResta.Name = "radioResta";
            radioResta.Size = new Size(66, 24);
            radioResta.TabIndex = 5;
            radioResta.TabStop = true;
            radioResta.Text = "Resta";
            radioResta.UseVisualStyleBackColor = true;
            // 
            // radioMultiplicacion
            // 
            radioMultiplicacion.AutoSize = true;
            radioMultiplicacion.Location = new Point(456, 229);
            radioMultiplicacion.Name = "radioMultiplicacion";
            radioMultiplicacion.Size = new Size(124, 24);
            radioMultiplicacion.TabIndex = 6;
            radioMultiplicacion.TabStop = true;
            radioMultiplicacion.Text = "Multiplicación";
            radioMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // checkSuma
            // 
            checkSuma.AutoSize = true;
            checkSuma.Location = new Point(214, 170);
            checkSuma.Name = "checkSuma";
            checkSuma.Size = new Size(68, 24);
            checkSuma.TabIndex = 8;
            checkSuma.Text = "Suma";
            checkSuma.UseVisualStyleBackColor = true;
            // 
            // checkResta
            // 
            checkResta.AutoSize = true;
            checkResta.Location = new Point(214, 200);
            checkResta.Name = "checkResta";
            checkResta.Size = new Size(67, 24);
            checkResta.TabIndex = 9;
            checkResta.Text = "Resta";
            checkResta.UseVisualStyleBackColor = true;
            // 
            // checkMultiplicacion
            // 
            checkMultiplicacion.AutoSize = true;
            checkMultiplicacion.Location = new Point(214, 230);
            checkMultiplicacion.Name = "checkMultiplicacion";
            checkMultiplicacion.Size = new Size(125, 24);
            checkMultiplicacion.TabIndex = 10;
            checkMultiplicacion.Text = "Multiplicación";
            checkMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // checkDivision
            // 
            checkDivision.AutoSize = true;
            checkDivision.Location = new Point(214, 260);
            checkDivision.Name = "checkDivision";
            checkDivision.Size = new Size(84, 24);
            checkDivision.TabIndex = 11;
            checkDivision.Text = "División";
            checkDivision.UseVisualStyleBackColor = true;
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(418, 64);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(125, 27);
            txtNumero1.TabIndex = 12;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(418, 102);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(125, 27);
            txtNumero2.TabIndex = 13;
            // 
            // radioDivision
            // 
            radioDivision.AutoSize = true;
            radioDivision.Location = new Point(456, 260);
            radioDivision.Name = "radioDivision";
            radioDivision.Size = new Size(83, 24);
            radioDivision.TabIndex = 14;
            radioDivision.TabStop = true;
            radioDivision.Text = "División";
            radioDivision.UseVisualStyleBackColor = true;
            // 
            // labelSuma
            // 
            labelSuma.AutoSize = true;
            labelSuma.Location = new Point(301, 171);
            labelSuma.Name = "labelSuma";
            labelSuma.Size = new Size(0, 20);
            labelSuma.TabIndex = 15;
            // 
            // labelResta
            // 
            labelResta.AutoSize = true;
            labelResta.Location = new Point(301, 199);
            labelResta.Name = "labelResta";
            labelResta.Size = new Size(0, 20);
            labelResta.TabIndex = 16;
            // 
            // labelMultiplicacion
            // 
            labelMultiplicacion.AutoSize = true;
            labelMultiplicacion.Location = new Point(345, 231);
            labelMultiplicacion.Name = "labelMultiplicacion";
            labelMultiplicacion.Size = new Size(0, 20);
            labelMultiplicacion.TabIndex = 17;
            // 
            // labelDivision
            // 
            labelDivision.AutoSize = true;
            labelDivision.Location = new Point(301, 262);
            labelDivision.Name = "labelDivision";
            labelDivision.Size = new Size(0, 20);
            labelDivision.TabIndex = 18;
            // 
            // labelRadioSuma
            // 
            labelRadioSuma.AutoSize = true;
            labelRadioSuma.Location = new Point(529, 171);
            labelRadioSuma.Name = "labelRadioSuma";
            labelRadioSuma.Size = new Size(0, 20);
            labelRadioSuma.TabIndex = 19;
            // 
            // labelRadioResta
            // 
            labelRadioResta.AutoSize = true;
            labelRadioResta.Location = new Point(528, 201);
            labelRadioResta.Name = "labelRadioResta";
            labelRadioResta.Size = new Size(0, 20);
            labelRadioResta.TabIndex = 20;
            // 
            // labelRadioMultiplicacion
            // 
            labelRadioMultiplicacion.AutoSize = true;
            labelRadioMultiplicacion.Location = new Point(586, 233);
            labelRadioMultiplicacion.Name = "labelRadioMultiplicacion";
            labelRadioMultiplicacion.Size = new Size(0, 20);
            labelRadioMultiplicacion.TabIndex = 21;
            // 
            // labelRadioDivision
            // 
            labelRadioDivision.AutoSize = true;
            labelRadioDivision.Location = new Point(545, 264);
            labelRadioDivision.Name = "labelRadioDivision";
            labelRadioDivision.Size = new Size(0, 20);
            labelRadioDivision.TabIndex = 22;
            // 
            // btnHistorial
            // 
            btnHistorial.Location = new Point(456, 329);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(94, 29);
            btnHistorial.TabIndex = 23;
            btnHistorial.Text = "Historial";
            btnHistorial.UseVisualStyleBackColor = true;
            // 
            // DataGridViewHistorial
            // 
            DataGridViewHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridViewHistorial.Location = new Point(12, 64);
            DataGridViewHistorial.Name = "DataGridViewHistorial";
            DataGridViewHistorial.Size = new Size(180, 200);
            DataGridViewHistorial.TabIndex = 24;
            DataGridViewHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DataGridViewHistorial);
            Controls.Add(btnHistorial);
            Controls.Add(labelRadioDivision);
            Controls.Add(labelRadioMultiplicacion);
            Controls.Add(labelRadioResta);
            Controls.Add(labelRadioSuma);
            Controls.Add(labelDivision);
            Controls.Add(labelMultiplicacion);
            Controls.Add(labelResta);
            Controls.Add(labelSuma);
            Controls.Add(radioDivision);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            Controls.Add(checkDivision);
            Controls.Add(checkMultiplicacion);
            Controls.Add(checkResta);
            Controls.Add(checkSuma);
            Controls.Add(radioMultiplicacion);
            Controls.Add(radioResta);
            Controls.Add(radioSuma);
            Controls.Add(labelNumero2);
            Controls.Add(labelNumero1);
            Controls.Add(btnReiniciar);
            Controls.Add(btnProcesar);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProcesar;
        private Button btnReiniciar;
        private Label labelNumero1;
        private Label labelNumero2;
        private RadioButton radioSuma;
        private RadioButton radioResta;
        private RadioButton radioMultiplicacion;
        private CheckBox checkSuma;
        private CheckBox checkResta;
        private CheckBox checkMultiplicacion;
        private CheckBox checkDivision;
        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private RadioButton radioDivision;
        private Label labelSuma;
        private Label labelResta;
        private Label labelMultiplicacion;
        private Label labelDivision;
        private Label labelRadioSuma;
        private Label labelRadioResta;
        private Label labelRadioMultiplicacion;
        private Label labelRadioDivision;
        private Button btnHistorial;
        private DataGridView DataGridViewHistorial;
    }
}
