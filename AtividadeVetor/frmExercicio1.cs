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
    public partial class frmExercicio1 : Form
    {
        public frmExercicio1()
        {
            InitializeComponent();
        }
        double[] A = new double[15];
        double[] B = new double[15];
        int i = 0;
        private void btnCalcular_Click(object sender, EventArgs e)
        {
             
           
            if (i <= 14)
            {
                if (txtElemento.Text != "")
                {
                    if (i < 14)
                    {
                        A[i] = Convert.ToDouble(txtElemento.Text);
                        B[i] = Math.Pow(A[i], 2);
                        i++;
                    
                        MessageBox.Show($"Você deve inserir mais {14 - i} números");
                        txtElemento.Clear();
                        txtElemento.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, insira um número.");
                }
            }
            else
            {
                txtSaidaA.Text = string.Join(", ", A);
                txtSaidaB.Text = string.Join (", ", B);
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
