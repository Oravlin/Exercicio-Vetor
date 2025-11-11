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
    public partial class frmExercicio3 : Form
    {
        public frmExercicio3()
        {
            InitializeComponent();
        }
        int i = 0;
        double[] A = new double[30];
        double[] B = new double[30];

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtEntrada.Text != "")
            {
                if (i <= 29)
                {
                    A[i] = Convert.ToDouble(txtEntrada.Text);
                    B[i] = Math.Pow(A[i], 3);
                    MessageBox.Show($"Você deve inserir mais {29 - i} números");
                    txtEntrada.Clear();
                    txtEntrada.Focus();
                    i++;
                }
                if (i == 30)
                {
                    txtSaidaA.Text = string.Join(", ", A);
                    txtSaidaB.Text = string.Join(", ", B);
                }
            }
            else
            {
                MessageBox.Show("Por favor, insira um número");
            }
        }

        private void frmExercicio3_Load(object sender, EventArgs e)
        {

        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Boolean achou = false;
            if (txtPesquisa.Text != "")
            {
                for (int p = 0; p <= 29; p++)
                {
                    if (B[p] == Convert.ToDouble(txtPesquisa.Text))
                    {
                        MessageBox.Show($"Esse número existe e está na posição {p + 1}");
                        achou = true;
                        break;
                    }

                }
                if (achou == false)
                {
                    MessageBox.Show("Este número não existe no vetor B");
                }
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Hide();
            FrnMenu menu = new FrnMenu();
            menu.Show();
        }
    }
}
