namespace Calculadora.Formularios
{
    partial class FrmContador
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCuenta = new Label();
            btnInicio = new Button();
            btnDetener = new Button();
            tbVelocidad = new TrackBar();
            tmrContador = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)tbVelocidad).BeginInit();
            SuspendLayout();
            // 
            // lblCuenta
            // 
            lblCuenta.AutoSize = true;
            lblCuenta.Font = new Font("Segoe UI", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCuenta.Location = new Point(315, 22);
            lblCuenta.Name = "lblCuenta";
            lblCuenta.Size = new Size(109, 128);
            lblCuenta.TabIndex = 0;
            lblCuenta.Text = "0";
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(196, 279);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(118, 42);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Iniciar";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(400, 279);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(105, 42);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // tbVelocidad
            // 
            tbVelocidad.Enabled = false;
            tbVelocidad.Location = new Point(211, 190);
            tbVelocidad.Maximum = 5;
            tbVelocidad.Minimum = 1;
            tbVelocidad.Name = "tbVelocidad";
            tbVelocidad.Size = new Size(342, 45);
            tbVelocidad.TabIndex = 3;
            tbVelocidad.Value = 1;
            tbVelocidad.Scroll += tbVelocidad_Scroll;
            // 
            // tmrContador
            // 
            tmrContador.Interval = 1;
            tmrContador.Tick += tmrContador_Tick;
            // 
            // FrmContador
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tbVelocidad);
            Controls.Add(btnDetener);
            Controls.Add(btnInicio);
            Controls.Add(lblCuenta);
            Name = "FrmContador";
            Text = "FrmContador";
            ((System.ComponentModel.ISupportInitialize)tbVelocidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCuenta;
        private Button btnInicio;
        private Button btnDetener;
        private TrackBar tbVelocidad;
        private System.Windows.Forms.Timer tmrContador;
    }
}