using MySqlConnector;
using SCSS_MERCADO.Interfaces;
using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Repositorios
{
    public class MovimentacaoRepositorio : IRepositorio<Movimentacao>
    {
        public int Inserir(Movimentacao mov)
        {
            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                MySqlTransaction tr = con.BeginTransaction();
                try
                {
                    string sqlMov =
                        "INSERT INTO Movimentacao " +
                        "(produtoId, fornecedorId, tipoMovimentacao, quantidade, " +
                        " precoUnitario, numeroFactura, observacoes, dataMovimentacao) " +
                        "VALUES (@pid, @fid, @tipo, @qtd, @pu, @nf, @obs, @dt); " +
                        "SELECT LAST_INSERT_ID();";

                    int novoId;
                    using (MySqlCommand cmd = new MySqlCommand(sqlMov, con, tr))
                    {
                        cmd.Parameters.AddWithValue("@pid",  mov.ProdutoId);
                        cmd.Parameters.AddWithValue("@fid",  (object?)mov.FornecedorId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tipo", mov.TipoMovimentacao.ToString());
                        cmd.Parameters.AddWithValue("@qtd",  mov.Quantidade);
                        cmd.Parameters.AddWithValue("@pu",   mov.PrecoUnitario);
                        cmd.Parameters.AddWithValue("@nf",   mov.NumeroFactura);
                        cmd.Parameters.AddWithValue("@obs",  mov.Observacoes);
                        cmd.Parameters.AddWithValue("@dt",   mov.DataMovimentacao);
                        novoId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    int delta = mov.TipoMovimentacao == TipoMovimentacao.Entrada
                                ? mov.Quantidade : -mov.Quantidade;

                    string sqlStock =
                        "UPDATE Stock SET quantidadeActual = quantidadeActual + @delta, " +
                        "dataUltimaActualizacao = NOW() WHERE produtoId = @pid";

                    using (MySqlCommand cs = new MySqlCommand(sqlStock, con, tr))
                    {
                        cs.Parameters.AddWithValue("@delta", delta);
                        cs.Parameters.AddWithValue("@pid",   mov.ProdutoId);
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

        public bool Actualizar(Movimentacao entidade)
        {
            throw new NotSupportedException("Movimentacoes nao podem ser alteradas.");
        }

        public bool Eliminar(int id)
        {
            throw new NotSupportedException("Movimentacoes nao podem ser eliminadas.");
        }

        public Movimentacao? ObterPorId(int id)
        {
            List<Movimentacao> lista = Consultar(
                SqlBase() + " WHERE m.id=@id",
                cmd => cmd.Parameters.AddWithValue("@id", id));

            if (lista.Count > 0) return lista[0];
            return null;
        }

        public List<Movimentacao> ObterTodos()
        {
            return Consultar(SqlBase() + " ORDER BY m.dataMovimentacao DESC LIMIT 500", null);
        }

        public List<Movimentacao> PorPeriodo(DateTime inicio, DateTime fim)
        {
            return Consultar(
                SqlBase() + " WHERE m.dataMovimentacao BETWEEN @ini AND @fim ORDER BY m.dataMovimentacao DESC",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@ini", inicio);
                    cmd.Parameters.AddWithValue("@fim", fim.AddDays(1).AddSeconds(-1));
                });
        }

        public List<Movimentacao> PorProduto(int produtoId)
        {
            return Consultar(
                SqlBase() + " WHERE m.produtoId=@pid ORDER BY m.dataMovimentacao DESC",
                cmd => cmd.Parameters.AddWithValue("@pid", produtoId));
        }

        private static string SqlBase()
        {
            return "SELECT m.id, m.produtoId, p.nome AS nomeProduto, " +
                   "m.fornecedorId, f.nome AS nomeFornecedor, " +
                   "m.tipoMovimentacao, m.quantidade, m.precoUnitario, " +
                   "m.numeroFactura, m.observacoes, m.dataMovimentacao " +
                   "FROM Movimentacao m " +
                   "LEFT JOIN Produto p ON m.produtoId = p.id " +
                   "LEFT JOIN Fornecedor f ON m.fornecedorId = f.id";
        }

        private static List<Movimentacao> Consultar(string sql, Action<MySqlCommand>? parametros)
        {
            List<Movimentacao> lista = new List<Movimentacao>();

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

        private static Movimentacao Mapear(MySqlDataReader r)
        {
            TipoMovimentacao tipo = r.GetString("tipoMovimentacao") == "Entrada"
                                    ? TipoMovimentacao.Entrada
                                    : TipoMovimentacao.Saida;

            Movimentacao m = new Movimentacao();
            m.Id               = r.GetInt32("id");
            m.ProdutoId        = r.GetInt32("produtoId");
            m.NomeProduto      = r.IsDBNull(r.GetOrdinal("nomeProduto"))    ? "" : r.GetString("nomeProduto");
            m.FornecedorId     = r.IsDBNull(r.GetOrdinal("fornecedorId"))   ? null : r.GetInt32("fornecedorId");
            m.NomeFornecedor   = r.IsDBNull(r.GetOrdinal("nomeFornecedor")) ? "" : r.GetString("nomeFornecedor");
            m.TipoMovimentacao = tipo;
            m.Quantidade       = r.GetInt32("quantidade");
            m.PrecoUnitario    = r.IsDBNull(r.GetOrdinal("precoUnitario"))  ? 0 : r.GetDecimal("precoUnitario");
            m.NumeroFactura    = r.IsDBNull(r.GetOrdinal("numeroFactura"))  ? "" : r.GetString("numeroFactura");
            m.Observacoes      = r.IsDBNull(r.GetOrdinal("observacoes"))    ? "" : r.GetString("observacoes");
            m.DataMovimentacao = r.GetDateTime("dataMovimentacao");
            return m;
        }
    }
}
