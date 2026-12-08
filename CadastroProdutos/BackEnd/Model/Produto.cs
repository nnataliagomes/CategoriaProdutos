using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;
using CadastroDeProdutos.Backend;
using CadastroProdutos.BackEnd.Model;

namespace CadastroDeProdutos.Backend.Model
{
    public class Produto
    {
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

        public decimal Preco { get; set; }

        public int Quantidade { get; set; }

        public bool Ativo { get; set; }

        // Estratégia 1: URL externa
        public string ImagemUrl { get; set; }

        // Estratégia 2: Imagem armazenada no MySQL
        public byte[] ImagemBlob { get; set; }

        // Estratégia 3: URL do servidor
        public string ImagemServidor { get; set; }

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


                // está recebendo o tipo que trabalhamos no mysql, o add é diferente do addvalue, já que esse pega o objeto
                comando.Parameters.Add("@imagemBlob", MySqlDbType.LongBlob).Value =
                    (object)produto.ImagemBlob ?? DBNull.Value;

                comando.Parameters.AddWithValue(
                    "@imagemServidor",
                    (object)produto.ImagemServidor ?? DBNull.Value
                );

                return Banco.ExecutarComandoRetornandoId(comando);
            }
        }


    }
}
