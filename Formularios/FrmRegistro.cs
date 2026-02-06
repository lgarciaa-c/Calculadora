using Calculadora.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculadora.Formularios
{
    public partial class Form2 : Form
    {
        List<Persona> persona = new List<Persona>();
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            persona.Add(new Persona() { Nombre = txtNombre.Text, Apellido = txtApellido.Text, Fecha = dtpFecha.Value });
            MessageBox.Show("Persona registrada con exito");
        }

        private void Registro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Registro.SelectedIndex == 1)
            {
                dgvPersonas.DataSource = null;
                dgvPersonas.DataSource = persona;
                verificarRegistro();
            }
        }
        private void verificarRegistro()
        {
            if (persona.Count > 0)

                btnEliminar.Enabled = true;
            else
            {
                btnEliminar.Enabled = false;
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            persona.RemoveAt(dgvPersonas.CurrentRow.Index);
            dgvPersonas.DataSource = null; //Limpiar el DataGridView
            dgvPersonas.DataSource = persona; //Volver a llenar eñ DataGridView 
            verificarRegistro(); // Verificar si habilito el boton
        }
    }
}
