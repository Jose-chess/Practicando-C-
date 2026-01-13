namespace WinFormsApp3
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
            btn_Salir = new Button();
            lbl_letrero1 = new Label();
            label1 = new Label();
            text_numero1 = new TextBox();
            text_numero2 = new TextBox();
            textBox1 = new TextBox();
            lbl_Resultado = new Label();
            btn_procesar = new Button();
            SuspendLayout();
            // 
            // btn_Salir
            // 
            btn_Salir.Location = new Point(438, 345);
            btn_Salir.Name = "btn_Salir";
            btn_Salir.Size = new Size(94, 29);
            btn_Salir.TabIndex = 3;
            btn_Salir.Text = "Salir";
            btn_Salir.UseVisualStyleBackColor = true;
            btn_Salir.Click += btn_Salir_Click;
            // 
            // lbl_letrero1
            // 
            lbl_letrero1.AutoSize = true;
            lbl_letrero1.Location = new Point(45, 101);
            lbl_letrero1.Name = "lbl_letrero1";
            lbl_letrero1.Size = new Size(150, 20);
            lbl_letrero1.TabIndex = 1;
            lbl_letrero1.Text = "Dijite Primer Número";
            lbl_letrero1.Click += lbl_letrero1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 149);
            label1.Name = "label1";
            label1.Size = new Size(166, 20);
            label1.TabIndex = 2;
            label1.Text = "Dijite Segundo Número";
            label1.Click += label1_Click;
            // 
            // text_numero1
            // 
            text_numero1.Location = new Point(228, 101);
            text_numero1.Name = "text_numero1";
            text_numero1.Size = new Size(125, 27);
            text_numero1.TabIndex = 0;
            text_numero1.TextChanged += textBox1_TextChanged;
            // 
            // text_numero2
            // 
            text_numero2.Location = new Point(228, 142);
            text_numero2.Name = "text_numero2";
            text_numero2.Size = new Size(125, 27);
            text_numero2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(228, 195);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 2;
            // 
            // lbl_Resultado
            // 
            lbl_Resultado.AutoSize = true;
            lbl_Resultado.Location = new Point(92, 197);
            lbl_Resultado.Name = "lbl_Resultado";
            lbl_Resultado.Size = new Size(75, 20);
            lbl_Resultado.TabIndex = 4;
            lbl_Resultado.Text = "Resultado";
            // 
            // btn_procesar
            // 
            btn_procesar.Location = new Point(329, 345);
            btn_procesar.Name = "btn_procesar";
            btn_procesar.Size = new Size(94, 29);
            btn_procesar.TabIndex = 5;
            btn_procesar.Text = "Procesar";
            btn_procesar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_procesar);
            Controls.Add(lbl_Resultado);
            Controls.Add(textBox1);
            Controls.Add(text_numero2);
            Controls.Add(text_numero1);
            Controls.Add(label1);
            Controls.Add(lbl_letrero1);
            Controls.Add(btn_Salir);
            Name = "Form1";
            Text = "Mi primer formulario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Salir;
        private Label lbl_letrero1;
        private Label label1;
        private TextBox text_numero1;
        private TextBox text_numero2;
        private TextBox textBox1;
        private Label lbl_Resultado;
        private Button btn_procesar;
    }
}
