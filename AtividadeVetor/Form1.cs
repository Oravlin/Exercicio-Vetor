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
    public partial class FrnMenu : Form
    {
        public FrnMenu()
        {
            InitializeComponent();
        }

        private void tsmiSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void exercício1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            frmExercicio1 frmExercicio1 = new frmExercicio1();
            frmExercicio1.Show();
        }

        private void tsmiExercicio2_Click(object sender, EventArgs e)
        {
            Hide();
            frmExercicio2 ex2 = new frmExercicio2();
            ex2.Show();
        }

        private void tsmiExercicio3_Click(object sender, EventArgs e)
        {
            Hide();
            frmExercicio3 ex3 = new frmExercicio3();
            ex3.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tsmiExercicio3_Click_1(object sender, EventArgs e)
        {
            Hide();
            frmExercicio3 ex3 = new frmExercicio3();
            ex3.Show();
        }
    }
}
