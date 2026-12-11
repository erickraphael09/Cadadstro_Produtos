using cadastro_produtos.Backend;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace CadastroDeProdutos.Backend.Model
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        /// <summary>
        /// Consulta as categorias cadastradas e retorna uma lista de objetos Categoria.
        /// </summary>
        public static List<Categoria> ListarCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            string sql = "SELECT id, nome FROM categoria ORDER BY nome;";

            using (MySqlCommand comando = new MySqlCommand(sql))
            {
                using (MySqlDataReader reader = Banco.ExecutarConsulta(comando))
                {
                    while (reader.Read())
                    {
                        Categoria categoria = new Categoria();

                        categoria.Id = reader.GetInt32("id");
                        categoria.Nome = reader.GetString("nome");

                        categorias.Add(categoria);
                    }
                }
            }

            return categorias;
        }


    }
}
