using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppExemplo3.Formularios; 

namespace AppExemplo3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btExemploGrid_Click(object sender, EventArgs e)
        {
            FormExemploGrid form = new FormExemploGrid();   
            form.ShowDialog();
        }

        private void btAtividade1_Click(object sender, EventArgs e)
        {
            FormCadastrarVeiculos form = new FormCadastrarVeiculos();
            form.ShowDialog();
        }

        private void btAtividade2_Click(object sender, EventArgs e)
        {
            FormRegistroNotas form = new FormRegistroNotas();   
            form.ShowDialog();
        }
    }
}
