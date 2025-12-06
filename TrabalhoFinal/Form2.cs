using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace TrabalhoFinal
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (inpNome.Text != null && inpVlr.Text != null && inpQtd.Text != null)
            {
                Produto p = new Produto()
                {
                    Id = Banco.Produtos.Count + 1,
                    Nome = inpNome.Text,
                    Preco = double.Parse(inpVlr.Text),
                    Quantidade = int.Parse(inpQtd.Text)
                };

                Banco.Produtos.Add(p);
                MessageBox.Show("Produto Adicionado!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Preencha todos os campos corretamente!");
            }
                
        }
    }
}
