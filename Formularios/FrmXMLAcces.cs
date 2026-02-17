using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Calculadora.Formularios
{
    public partial class FrmXMLAcces : Form
    {

        public FrmXMLAcces()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            XElement xml = new XElement("root");

            

            for (int i =0; i<dgvPersonas.Rows.Count; i++)
            {
                xml.Add(
                    new XElement("Persona"),
                    new XAttribute("ID", dgvPersonas.Rows[i].Cells[0].Value),
                    new XElement("Personas", dgvPersonas.Rows[i].Cells[1].Value),
                    new XElement("Telefono", dgvPersonas.Rows[i].Cells[2].Value));

            }
            try
            {
                xml.Save("Archivo.xml");
                MessageBox.Show("Guardado ", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
