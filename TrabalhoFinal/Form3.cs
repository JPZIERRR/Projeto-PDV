using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrabalhoFinal
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(inpId.Text);
            var produto = Banco.Produtos.FirstOrDefault(p => p.Id == id);
            
            if (produto != null) {
                Banco.Produtos.Remove(produto);
                MessageBox.Show("Produto deletado!");
                this.Close();
            }

            else
            {
                MessageBox.Show("Produto inexistente! ID não encontrado!");
            }
        }
    }
}
