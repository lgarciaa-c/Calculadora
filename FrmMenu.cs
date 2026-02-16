using Calculadora.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void calculadoraSimpleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 CalculadoraSimple = new Form1();
            CalculadoraSimple.Show();
        }

        private void burbujaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBurbuja burbuja = new FrmBurbuja();
            burbuja.Show();
        }

        private void registroDePersonasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void registrToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.Form2 registro = new Formularios.Form2();
            registro.Show();
        }

        private void relojToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTemporizadores Reloj = new FrmTemporizadores();
            Reloj.Show();
        }

        private void editorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEditor editor = new FrmEditor();
            editor.Show();
        }

        private void contadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmContador contador = new FrmContador();
            contador.Show();
        }

        private void xMLDirectorioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmXMLAcces xml = new FrmXMLAcces();
            xml.Show();
        }
    }
}
