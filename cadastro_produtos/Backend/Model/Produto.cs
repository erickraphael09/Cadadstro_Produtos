using cadastro_produtos.Backend;
using CadastroDeProdutos.Backend;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace CadastroDeProdutos.Backend.Model
{
    public class Produto
    {
        public Produto(string nomeProduto, int categoriaId, decimal preco, int quantidade, bool situacao, byte[] imagemBlob, string v)
        {
            NomeProduto = nomeProduto;
            CategoriaId = categoriaId;
            Preco = preco;
            Quantidade = quantidade;
            Situacao = situacao;
            ImagemBlob = imagemBlob;
            V = v;
        }

        public Produto(string nome, int idCategoria, decimal preco, int quantidade, bool ativo, string imagemUrl, byte[] imagemBlob, string imagemServidor)
        {
            Nome = nome;
            IdCategoria = idCategoria;
            Preco = preco;
            Quantidade = quantidade;
            Ativo = ativo;
            ImagemUrl = imagemUrl;
            ImagemBlob = imagemBlob;
            ImagemServidor = imagemServidor;
        }

        public Produto(int id, string nome, int categoria, decimal preco, int quantidade, bool ativo, string imagemUrl, byte[] imagemBlob, string imagemServidor)
        {
            Id = id;
            Nome = nome;
            IdCategoria = categoria;
            Preco = preco;
            Quantidade = quantidade;
            Ativo = ativo;
            ImagemUrl = imagemUrl;
            ImagemBlob = imagemBlob;
            ImagemServidor = imagemServidor;
        }

        public int Id { get; set; }

        public string Nome { get; set; }

        public int IdCategoria { get; set; }

        public string nomeCategoria { get; private set; }

        public decimal Preco { get; set; }

        public int Quantidade { get; set; }

        public bool Ativo { get; set; }

        // Estratégia 1: URL externa
        public string ImagemUrl { get; set; }

        // Estratégia 2: Imagem armazenada no MySQL
        public byte[] ImagemBlob { get; set; }

        // Estratégia 3: URL do servidor
        public string ImagemServidor { get; set; }
        public string NomeProduto { get; }
        public int CategoriaId { get; }
        public bool Situacao { get; }
        public string V { get; }


        // Identifica a estratégia utilizada


        public static int CadastrarProduto(Produto produto)
        {
            string sql = @"
        INSERT INTO produto
        (
            nome,
            categoria,
            preco,
            quantidade,
            ativo,
            imagemUrl,
            imagemBlob,
            imagemServidor
        )
        VALUES
        (
            @nome,
            @categoria,
            @preco,
            @quantidade,
            @ativo,
            @imagemUrl,
            @imagemBlob,
            @imagemServidor
        );

        SELECT LAST_INSERT_ID();
    ";

            using (MySqlCommand comando = new MySqlCommand(sql))
            {
                comando.Parameters.AddWithValue("@nome", produto.Nome);
                comando.Parameters.AddWithValue("@categoria", produto.IdCategoria);
                comando.Parameters.AddWithValue("@preco", produto.Preco);
                comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                comando.Parameters.AddWithValue("@ativo", produto.Ativo);

                comando.Parameters.AddWithValue(
                    "@imagemUrl",
                    (object)produto.ImagemUrl ?? DBNull.Value
                );

                comando.Parameters.Add("@imagemBlob", MySqlDbType.LongBlob).Value =
                    (object)produto.ImagemBlob ?? DBNull.Value;

                comando.Parameters.AddWithValue(
                    "@imagemServidor",
                    (object)produto.ImagemServidor ?? DBNull.Value
                );

                return Banco.ExecutarComandoRetornandoId(comando);
            }
        }

        /// <summary>
        /// Lista os produtos cadastrados, incluindo o nome da categoria.
        /// Retorna uma lista de objetos Produto.
        /// </summary>
        /// <summary>
        /// Lista os produtos cadastrados, incluindo o nome da categoria.
        /// Retorna uma lista de objetos Produto.
        /// </summary>
        public static List<Produto> ListarProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            string sql = @"
        SELECT
            p.id,
            p.nome,
            p.categoria,
            c.nome as nomeCategoria,
            p.preco,
            p.quantidade,
            p.ativo,
            p.imagemUrl,
            p.imagemBlob,
            p.imagemServidor
        FROM produto p
        INNER JOIN categoria c ON p.categoria = c.id
        ORDER BY p.nome;
    ";

            using (MySqlCommand comando = new MySqlCommand(sql))
            {
                using (MySqlDataReader reader = Banco.ExecutarConsulta(comando))
                {
                    if (reader == null)
                    {
                        throw new Exception("Erro ao executar a consulta SQL. O leitor de dados retornou nulo.");
                    }

                    while (reader.Read())
                    {
                        Produto produto = new Produto(
                            reader.GetInt32("id"),
                            reader.GetString("nome"),
                            reader.GetInt32("categoria"),
                            reader.GetDecimal("preco"),
                            reader.GetInt32("quantidade"),
                            reader.GetBoolean("ativo"),

                            reader.IsDBNull(reader.GetOrdinal("imagemUrl"))
                                ? null
                                : reader.GetString("imagemUrl"),

                            reader.IsDBNull(reader.GetOrdinal("imagemBlob"))
                                ? null
                                : (byte[])reader["imagemBlob"],

                            reader.IsDBNull(reader.GetOrdinal("imagemServidor"))
                                ? null
                                : reader.GetString("imagemServidor")
                        );

                        produto.nomeCategoria = reader.GetString("nomeCategoria");

                        produtos.Add(produto);
                    }
                }
            }

            return produtos;
        }

    }

}
