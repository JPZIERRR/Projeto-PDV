namespace TrabalhoFinal
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            AtualizarGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
            AtualizarGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            new Form4().ShowDialog();
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = Banco.Produtos;
            
        }

    }
}
