namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                int a = 0, b = 0, resultado = 0;

                a = Convert.ToInt32(VariableA.Text);
                b = int.Parse(VariableB.Text);

                if (rbdSuma.Checked)
                    resultado= a+b;
                if(rbdResta.Checked)
                    resultado= a-b;
                if(rbdMultiplicacion.Checked)
                    resultado= a*b;
                if(rbdDivision.Checked) 
                    resultado= a/b; 

                MessageBox.Show("El resultado de la suma es:" + resultado.ToString(), "sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
               // Reset();

            }
            catch (Exception)
            {
                MessageBox.Show("error en la conversion de datos", "sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        public void Reset()
        {
            VariableA.Text = "";
            VariableB.Clear();
            VariableA.Focus();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
