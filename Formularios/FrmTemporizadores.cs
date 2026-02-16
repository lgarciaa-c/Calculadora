using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Media;
using CSCore.SoundOut;


namespace Calculadora.Formularios
{
    public partial class FrmTemporizadores : Form
    {
        string alarma1 = "";
        public FrmTemporizadores()
        {
            InitializeComponent();
        }

        private void trmHora_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
            if (lblHora.Text == alarma1)
            {
                SoundPlayer player = new SoundPlayer(@"C:\Users\nicol\OneDrive\Documentos\Si\4to Semestre\TopicosProgramacion\Calculadora\Sonidos\Fuerza Regida - Ch y la Pizza.wav");
                player.Play();

            }
        }

        private void alarmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alarma1 = Interaction.InputBox("Ingrese la hora para la alarma ", "Sistema", "00:00:00 x.x");
        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }
    }
}
