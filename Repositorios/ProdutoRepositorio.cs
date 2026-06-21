using MySqlConnector;
using SCSS_MERCADO.Excepcoes;
using SCSS_MERCADO.Interfaces;
using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Repositorios
{
    public class ProdutoRepositorio : IRepositorio<Produto>
    {
        public int Inserir(Produto produto)
        {
            produto.Validar();

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                MySqlTransaction tr = con.BeginTransaction();
                try
                {
                    string sqlProd =
                        "INSERT INTO Produto (codigoBarras, nome, categoriaId, precoCusto, precoVenda, stockMinimo, ativo) " +
                        "VALUES (@cb, @nome, @catId, @custo, @venda, @min, @ativo); " +
                        "SELECT LAST_INSERT_ID();";

                    int novoId;
                    using (MySqlCommand cmd = new MySqlCommand(sqlProd, con, tr))
                    {
                        cmd.Parameters.AddWithValue("@cb",    produto.CodigoBarras);
                        cmd.Parameters.AddWithValue("@nome",  produto.Nome);
                        cmd.Parameters.AddWithValue("@catId", produto.CategoriaId);
                        cmd.Parameters.AddWithValue("@custo", produto.PrecoCusto);
                        cmd.Parameters.AddWithValue("@venda", produto.PrecoVenda);
                        cmd.Parameters.AddWithValue("@min",   produto.StockMinimo);
                        cmd.Parameters.AddWithValue("@ativo", produto.Ativo);
                        novoId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string sqlStock =
                        "INSERT IGNORE INTO Stock (produtoId, quantidadeActual) VALUES (@pid, 0)";

                    using (MySqlCommand cs = new MySqlCommand(sqlStock, con, tr))
                    {
                        cs.Parameters.AddWithValue("@pid", novoId);
                        cs.ExecuteNonQuery();
                    }

                    tr.Commit();
                    return novoId;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public bool Actualizar(Produto produto)
        {
            produto.Validar();

            string sql =
                "UPDATE Produto SET codigoBarras=@cb, nome=@nome, categoriaId=@catId, " +
                "precoCusto=@custo, precoVenda=@venda, stockMinimo=@min, ativo=@ativo " +
                "WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id",    produto.Id);
                    cmd.Parameters.AddWithValue("@cb",    produto.CodigoBarras);
                    cmd.Parameters.AddWithValue("@nome",  produto.Nome);
                    cmd.Parameters.AddWithValue("@catId", produto.CategoriaId);
                    cmd.Parameters.AddWithValue("@custo", produto.PrecoCusto);
                    cmd.Parameters.AddWithValue("@venda", produto.PrecoVenda);
                    cmd.Parameters.AddWithValue("@min",   produto.StockMinimo);
                    cmd.Parameters.AddWithValue("@ativo", produto.Ativo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "UPDATE Produto SET ativo=0 WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Produto? ObterPorId(int id)
        {
            List<Produto> lista = Consultar(SqlBase() + " WHERE p.id=@id",
                cmd => cmd.Parameters.AddWithValue("@id", id));

            if (lista.Count > 0) return lista[0];
            return null;
        }

        public Produto ObterOuLancar(int id)
        {
            Produto? p = ObterPorId(id);
            if (p == null) throw new ProdutoNaoEncontradoException(id);
            return p;
        }

        public List<Produto> ObterTodos()
        {
            return Consultar(SqlBase() + " WHERE p.ativo=1 ORDER BY p.nome", null);
        }

        public List<Produto> Pesquisar(string texto)
        {
            return Consultar(
                SqlBase() + " WHERE p.ativo=1 AND (p.nome LIKE @t OR p.codigoBarras LIKE @t) ORDER BY p.nome",
                cmd => cmd.Parameters.AddWithValue("@t", "%" + texto + "%"));
        }

        public List<Produto> ObterEmAlerta()
        {
            return Consultar(
                SqlBase() + " WHERE p.ativo=1 AND s.quantidadeActual <= p.stockMinimo ORDER BY s.quantidadeActual",
                null);
        }

        private static string SqlBase()
        {
            return "SELECT p.id, p.codigoBarras, p.nome, p.categoriaId, " +
                   "c.nome AS nomeCategoria, p.precoCusto, p.precoVenda, " +
                   "p.stockMinimo, p.ativo, " +
                   "s.id AS sId, s.quantidadeActual, s.dataUltimaActualizacao " +
                   "FROM Produto p " +
                   "LEFT JOIN Categoria c ON p.categoriaId = c.id " +
                   "LEFT JOIN Stock s ON s.produtoId = p.id";
        }

        private static List<Produto> Consultar(string sql, Action<MySqlCommand>? parametros)
        {
            List<Produto> lista = new List<Produto>();

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    if (parametros != null) parametros(cmd);

                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            lista.Add(Mapear(r));
                        }
                    }
                }
            }

            return lista;
        }

        private static Produto Mapear(MySqlDataReader r)
        {
            Produto p = new Produto();
            p.Id            = r.GetInt32("id");
            p.CodigoBarras  = r.IsDBNull(r.GetOrdinal("codigoBarras"))  ? "" : r.GetString("codigoBarras");
            p.Nome          = r.GetString("nome");
            p.CategoriaId   = r.GetInt32("categoriaId");
            p.NomeCategoria = r.IsDBNull(r.GetOrdinal("nomeCategoria")) ? "" : r.GetString("nomeCategoria");
            p.PrecoCusto    = r.GetDecimal("precoCusto");
            p.PrecoVenda    = r.GetDecimal("precoVenda");
            p.StockMinimo   = r.GetInt32("stockMinimo");
            p.Ativo         = r.GetBoolean("ativo");

            if (!r.IsDBNull(r.GetOrdinal("sId")))
            {
                Stock s = new Stock();
                s.Id                    = r.GetInt32("sId");
                s.ProdutoId             = p.Id;
                s.QuantidadeActual      = r.GetInt32("quantidadeActual");
                s.DataUltimaActualizacao = r.IsDBNull(r.GetOrdinal("dataUltimaActualizacao"))
                                          ? DateTime.Now
                                          : r.GetDateTime("dataUltimaActualizacao");
                p.Stock = s;
            }

            return p;
        }
    }
}
