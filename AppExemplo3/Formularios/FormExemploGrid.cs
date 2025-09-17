using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppExemplo3.Formularios
{
    public partial class FormExemploGrid : Form
    {
        public FormExemploGrid()
        {
            InitializeComponent();
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            tabel_dgv.Rows.Add(txtDescricao.Text, Convert.ToDouble(txtValorUnit.Text), Convert.ToDouble(txtQuant.Text),Convert.ToDouble(txtTotal.Text));
            txtDescricao.Clear();
            txtValorUnit.Clear();
            txtQuant.Clear();
            txtTotal.Clear();
            txtDescricao.Select();
        }

        private void btDeletar_Click(object sender, EventArgs e)
        {
            int linha = tabel_dgv.CurrentRow.Index;
            int qtlinha = tabel_dgv.RowCount;
            if(qtlinha > 1)
            {
                DialogResult resp = MessageBox.Show("deseja mesmo deletar?", "ads", MessageBoxButtons.YesNo);

                if(resp == DialogResult.Yes)
                {
                    tabel_dgv.Rows.RemoveAt(linha);
                }
            }

        }
    }
}
