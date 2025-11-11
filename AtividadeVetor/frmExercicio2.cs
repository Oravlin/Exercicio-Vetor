using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadeVetor
{
    public partial class frmExercicio2 : Form
    {
        public frmExercicio2()
        {
            InitializeComponent();
        }

        double[] A = new double[10];
        double[] B = new double[10];
        int i = 0;


        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtEntrada.Text != "" && Convert.ToDouble(txtEntrada.Text) > 0){
                if (i <= 9)
                {
                    A[i] = Convert.ToDouble(txtEntrada.Text);
                    B[i] = 0 - A[i];
                    MessageBox.Show($"Você deve inserir mais {9 - i} números");
                    txtEntrada.Clear();
                    txtEntrada.Focus();
                    i++;
                }
                if (i == 10)
                {
                    txtSaidaA.Text = string.Join(", ", A);
                    txtSaidaB.Text = string.Join(", ", B);
                }

            }
            else
            {
                MessageBox.Show("Por favor, digite um número positivo");
                txtEntrada.Focus();
            }
        }

        private void lblEntrada_Click(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Hide();
            FrnMenu menu = new FrnMenu();
            menu.Show();
        }
    }
}
