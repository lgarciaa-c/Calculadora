using Calculadora.Claw;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class FrmBurbuja : Form
    {
        public FrmBurbuja()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            Ordenamientos ordenamiento = new Ordenamientos();
            int [] ordenado =  new int [dgvDesordenado.RowCount-1];
            for (int i = 0; i < dgvDesordenado.RowCount; i++)

            {
                ordenado[i] = Convert.ToInt32(dgvDesordenado.Rows[i].Cells[0].Value);
            }
            ordenado = ordenamiento.Burbuja(ordenado);

            //Define el tamaño de las filas del DataGridView de acuerdo al tamaño del arreglo 
            dgvOrdenado.DataSource = ordenado;

            //Llena el DataGridView con los valores del ordenado
            for (int i = 0; i < ordenado.Length; i++)
            {
                dgvOrdenado.Rows[i].Cells[0].Value = ordenado[i];
            }
        }
    }
}
