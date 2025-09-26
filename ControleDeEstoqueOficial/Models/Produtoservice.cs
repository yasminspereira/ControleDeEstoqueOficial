using ControleEstoque.Data;
using Npgsql;

namespace ControleDeEstoqueOficial.Models
{
    public class ProdutoService
    {
        public List<Produto> ListarProdutos()
        {
            var lista = new List<Produto>();

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT * FROM produto ORDER BY id_produto", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Produto
                        {
                            IdProduto = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Preco = reader.GetDecimal(2),
                            Quantidade = reader.GetInt32(3)
                        });
                    }
                }
            }
            return lista;
        }

        public void CadastrarProduto(Produto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nome)) throw new Exception("Nome não pode estar vazio");
            if (p.Preco <= 0) throw new Exception("Preço deve ser maior que zero");
            if (p.Quantidade < 0) throw new Exception("Quantidade não pode ser negativa");

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO produto (nome, preco, quantidade) VALUES (@nome, @preco, @quantidade)", conn))
                {
                    cmd.Parameters.AddWithValue("nome", p.Nome);
                    cmd.Parameters.AddWithValue("preco", p.Preco);
                    cmd.Parameters.AddWithValue("quantidade", p.Quantidade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AtualizarQuantidade(int id, int novaQtd)
        {
            if (novaQtd < 0) throw new Exception("Estoque não pode ser negativo");

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE produto SET quantidade = @qtd WHERE id_produto = @id", conn))
                {
                    cmd.Parameters.AddWithValue("qtd", novaQtd);
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}