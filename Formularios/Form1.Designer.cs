namespace Calculadora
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
            label1 = new Label();
            VariableA = new TextBox();
            label2 = new Label();
            VariableB = new TextBox();
            BtnCalcular = new Button();
            BtnReset = new Button();
            groupBox1 = new GroupBox();
            rbdSuma = new RadioButton();
            rbdResta = new RadioButton();
            rbdMultiplicacion = new RadioButton();
            rbdDivision = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 27);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Variable 1";
            label1.Click += label1_Click;
            // 
            // VariableA
            // 
            VariableA.ForeColor = SystemColors.ActiveCaption;
            VariableA.Location = new Point(49, 45);
            VariableA.Name = "VariableA";
            VariableA.Size = new Size(100, 23);
            VariableA.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 86);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 2;
            label2.Text = "Variable 2";
            // 
            // VariableB
            // 
            VariableB.Location = new Point(49, 121);
            VariableB.Name = "VariableB";
            VariableB.Size = new Size(100, 23);
            VariableB.TabIndex = 3;
            // 
            // BtnCalcular
            // 
            BtnCalcular.Location = new Point(452, 44);
            BtnCalcular.Name = "BtnCalcular";
            BtnCalcular.Size = new Size(92, 35);
            BtnCalcular.TabIndex = 4;
            BtnCalcular.Text = "Calcular";
            BtnCalcular.UseVisualStyleBackColor = true;
            BtnCalcular.Click += BtnCalcular_Click;
            // 
            // BtnReset
            // 
            BtnReset.Location = new Point(452, 90);
            BtnReset.Name = "BtnReset";
            BtnReset.Size = new Size(92, 31);
            BtnReset.TabIndex = 5;
            BtnReset.Text = "Reset\r\n";
            BtnReset.UseVisualStyleBackColor = true;
            BtnReset.Click += BtnReset_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbdDivision);
            groupBox1.Controls.Add(rbdMultiplicacion);
            groupBox1.Controls.Add(rbdResta);
            groupBox1.Controls.Add(rbdSuma);
            groupBox1.Location = new Point(257, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(131, 128);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Operaciones";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rbdSuma
            // 
            rbdSuma.AutoSize = true;
            rbdSuma.Location = new Point(16, 24);
            rbdSuma.Name = "rbdSuma";
            rbdSuma.Size = new Size(55, 19);
            rbdSuma.TabIndex = 0;
            rbdSuma.TabStop = true;
            rbdSuma.Text = "Suma";
            rbdSuma.UseVisualStyleBackColor = true;
            // 
            // rbdResta
            // 
            rbdResta.AutoSize = true;
            rbdResta.Location = new Point(16, 50);
            rbdResta.Name = "rbdResta";
            rbdResta.Size = new Size(53, 19);
            rbdResta.TabIndex = 1;
            rbdResta.TabStop = true;
            rbdResta.Text = "Resta";
            rbdResta.UseVisualStyleBackColor = true;
            // 
            // rbdMultiplicacion
            // 
            rbdMultiplicacion.AutoSize = true;
            rbdMultiplicacion.Location = new Point(16, 75);
            rbdMultiplicacion.Name = "rbdMultiplicacion";
            rbdMultiplicacion.Size = new Size(101, 19);
            rbdMultiplicacion.TabIndex = 2;
            rbdMultiplicacion.TabStop = true;
            rbdMultiplicacion.Text = "Multiplicacion";
            rbdMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // rbdDivision
            // 
            rbdDivision.AutoSize = true;
            rbdDivision.Location = new Point(16, 100);
            rbdDivision.Name = "rbdDivision";
            rbdDivision.Size = new Size(67, 19);
            rbdDivision.TabIndex = 3;
            rbdDivision.TabStop = true;
            rbdDivision.Text = "Division";
            rbdDivision.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(641, 306);
            Controls.Add(groupBox1);
            Controls.Add(BtnReset);
            Controls.Add(BtnCalcular);
            Controls.Add(VariableB);
            Controls.Add(label2);
            Controls.Add(VariableA);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox VariableA;
        private Label label2;
        private TextBox VariableB;
        private Button BtnCalcular;
        private Button BtnReset;
        private GroupBox groupBox1;
        private RadioButton rbdDivision;
        private RadioButton rbdMultiplicacion;
        private RadioButton rbdResta;
        private RadioButton rbdSuma;
    }
}
