using MySqlConnector;
using SCSS_MERCADO.Interfaces;
using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Repositorios
{
    public class FornecedorRepositorio : IRepositorio<Fornecedor>
    {
        public int Inserir(Fornecedor fornecedor)
        {
            fornecedor.Validar();

            string sql = "INSERT INTO Fornecedor (nome, nif, telefone, email, endereco, ativo) " +
                         "VALUES (@nome, @nif, @telefone, @email, @endereco, @ativo); " +
                         "SELECT LAST_INSERT_ID();";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nome",      fornecedor.Nome);
                    cmd.Parameters.AddWithValue("@nif",       fornecedor.Nif);
                    cmd.Parameters.AddWithValue("@telefone",  fornecedor.Telefone);
                    cmd.Parameters.AddWithValue("@email",     fornecedor.Email);
                    cmd.Parameters.AddWithValue("@endereco",  fornecedor.Endereco);
                    cmd.Parameters.AddWithValue("@ativo",     fornecedor.Ativo);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Actualizar(Fornecedor fornecedor)
        {
            fornecedor.Validar();

            string sql = "UPDATE Fornecedor SET nome=@nome, nif=@nif, telefone=@telefone, " +
                         "email=@email, endereco=@endereco, ativo=@ativo WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id",       fornecedor.Id);
                    cmd.Parameters.AddWithValue("@nome",     fornecedor.Nome);
                    cmd.Parameters.AddWithValue("@nif",      fornecedor.Nif);
                    cmd.Parameters.AddWithValue("@telefone", fornecedor.Telefone);
                    cmd.Parameters.AddWithValue("@email",    fornecedor.Email);
                    cmd.Parameters.AddWithValue("@endereco", fornecedor.Endereco);
                    cmd.Parameters.AddWithValue("@ativo",    fornecedor.Ativo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "UPDATE Fornecedor SET ativo=0 WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Fornecedor? ObterPorId(int id)
        {
            string sql = "SELECT id, nome, nif, telefone, email, endereco, ativo " +
                         "FROM Fornecedor WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read()) return Mapear(r);
                        return null;
                    }
                }
            }
        }

        public List<Fornecedor> ObterTodos()
        {
            string sql = "SELECT id, nome, nif, telefone, email, endereco, ativo " +
                         "FROM Fornecedor WHERE ativo=1 ORDER BY nome";

            List<Fornecedor> lista = new List<Fornecedor>();

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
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

        private static Fornecedor Mapear(MySqlDataReader r)
        {
            Fornecedor f = new Fornecedor();
            f.Id       = r.GetInt32("id");
            f.Nome     = r.GetString("nome");
            f.Nif      = r.IsDBNull(r.GetOrdinal("nif"))      ? "" : r.GetString("nif");
            f.Telefone = r.IsDBNull(r.GetOrdinal("telefone")) ? "" : r.GetString("telefone");
            f.Email    = r.IsDBNull(r.GetOrdinal("email"))    ? "" : r.GetString("email");
            f.Endereco = r.IsDBNull(r.GetOrdinal("endereco")) ? "" : r.GetString("endereco");
            f.Ativo    = r.GetBoolean("ativo");
            return f;
        }
    }
}
