using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrabalhoFinal
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            cmbProdutos.DataSource = null;
            cmbProdutos.DataSource = Banco.Produtos;
            cmbProdutos.DisplayMember = "Nome";
        }

        private void cmbProdutos_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbProdutos.SelectedItem == null) return;

            Produto p = (Produto)cmbProdutos.SelectedItem;
            inpNome.Text = p.Nome;
            inpVlr.Text = p.Preco.ToString();
            inpQtd.Text = p.Quantidade.ToString();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbProdutos.SelectedItem == null) return;

            Produto p = (Produto)cmbProdutos.SelectedItem;
            p.Nome = inpNome.Text;
            p.Preco = double.Parse(inpVlr.Text);
            p.Quantidade = int.Parse(inpQtd.Text);

            MessageBox.Show("Produto atualizado!");
            this.Close();
        }
    }
}
