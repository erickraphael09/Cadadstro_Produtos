using CadastroDeProdutos.Backend.Model;

namespace cadastro_produtos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            picImagemProduto.Click += btnSelecionarArquivo_Click;
        }

        private void picImagemProduto_Click(object sender, EventArgs e)
        {

        }

        private void btnSelecionarArquivo_Click(object? sender, EventArgs e)
        {
            // Configuração da caixa de dialogo (OpenFileDialog)
            FDialogImgProduto.InitialDirectory = "C:\\";
            FDialogImgProduto.Title = "Selecione a imagem";
            FDialogImgProduto.FileName = "";
            FDialogImgProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            FDialogImgProduto.ShowDialog();

            if (FDialogImgProduto.FileName != "")
            {
                // Obtem o caminho da imagem
                string caminhoArquivo = FDialogImgProduto.FileName;

                // Adiciona a imagem no PictureBox
                picImagemProduto.Image = System.Drawing.Image.FromFile(caminhoArquivo);


            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategoriaProduto.DataSource = Categoria.ListarCategorias();
            cmbCategoriaProduto.DisplayMember = "Nome";
            cmbCategoriaProduto.ValueMember = "Id";
            cmbCategoriaProduto.SelectedIndex = -1;
            rdAtivado.Checked = true;
        }

        private void cmbCategoriaProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCategoriaProduto.DisplayMember = "Nome";
        }

        private void gpbSituacao_Enter(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {

            string nomeProduto = txtNomeProduto.Text;
            int categoriaId = Convert.ToInt32(cmbCategoriaProduto.SelectedValue);
            decimal preco = Convert.ToInt32(txtQuantidade.Text);
            int quantidade = Convert.ToInt32(txtQuantidade.Text);

            // Recuperando o radioButton Selecionado metodo HARD:
            bool situacao = rdAtivado.Checked == true;

            // Recuperando bytes da imagem 
            byte[] imagemBlob = File.ReadAllBytes(FDialogImgProduto.FileName);

            // Recuperando URL da imagem
            string? strImagem = FDialogImgProduto.FileName;

            MessageBox.Show(strImagem);

            Produto novoProduto = new Produto(
                nomeProduto, categoriaId, preco, quantidade, situacao, imagemBlob, ""
            );

            if (Produto.CadastrarProduto(novoProduto) > 0)
            {
                MessageBox.Show("Produto cadastrado com sucesso!");
            }




        }

        private void listaDeProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListarProdutos frmListarProdutos = new FrmListarProdutos();

            frmListarProdutos.ShowDialog();
        }
    }
}
