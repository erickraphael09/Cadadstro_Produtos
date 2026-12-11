using CadastroDeProdutos.Backend.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cadastro_produtos
{
    public partial class FrmListarProdutos : Form
    {
        public FrmListarProdutos()
        {
            InitializeComponent();
        }

        private void FrmListarProdutos_Load(object sender, EventArgs e, string v)
        {
            List<Produto> produtos = Produto.ListarProdutos();

            MessageBox.Show("Nenhum produto encontrado"),
                "Informação",
                MessageBoxButtons.OK,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information;
            );
            return;

            //Preencher o DataGridView com as informações do banco de dados
            dgvListarProdutos.DataSource = produtos;

            // Alterar nome das colunas
            if (dgvListarProdutos.Columns.Contains("Id") &&
                dgvListarProdutos.Columns.Contains("Nome") &&
                dgvListarProdutos.Columns.Contains("NomeCategoria") &&
                dgvListarProdutos.Columns.Contains("Preco") &&''
                dgvListarProdutos.Columns.Contains("Quantidade") &&
                dgvListarProdutos.Columns.Contains("Ativo"))
            {
                dgvListarProdutos.Columns["Id"].HeaderText = "Código";
                dgvListarProdutos.Columns["Nome"].HeaderText = "Nome do Produto";
                dgvListarProdutos.Columns["NomeCategoria"].HeaderText = "Categoria";
                dgvListarProdutos.Columns["Preco"].HeaderText = "Preço";
                dgvListarProdutos.Columns["Quantidade"].HeaderText = "Estoque";
                dgvListarProdutos.Columns["Ativo"].HeaderText = "Disponivel";


                // Ocultar informações
                dgvListarProdutos.Columns["ImagemURL"].Visible = false;
                dgvListarProdutos.Columns["ImagemBlob"].Visible = false;
                dgvListarProdutos.Columns["ImagemServidor"].Visible = false;
                dgvListarProdutos.Columns["IdCategoria"].Visible = false;

                // Definir a ordem das colunas
                dgvListarProdutos.Columns["Id"].DisplayIndex = 1;

                // Ajustar largura das colunas
                dgvListarProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvListarProdutos.Columns["Id"].Width = 50;
                dgvListarProdutos.Columns["Nome"].Width = 200;

                dgvListarProdutos.Columns["Preco"].Width = 150;
                dgvListarProdutos.Columns["Ativo"].Width = 100;
                dgvListarProdutos.Columns["Quantidade"].Width = 100;
                dgvListarProdutos.Columns["NomeCategoria"].Width = 150;





        private void FrmListarProdutos_Load(object sender, EventArgs e)
        {

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}






