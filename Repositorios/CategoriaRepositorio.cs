using MySqlConnector;
using SCSS_MERCADO.Interfaces;
using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Repositorios
{
    public class CategoriaRepositorio : IRepositorio<Categoria>
    {
        public int Inserir(Categoria categoria)
        {
            categoria.Validar();

            string sql = "INSERT INTO Categoria (nome, descricao, ativo) " +
                         "VALUES (@nome, @descricao, @ativo); " +
                         "SELECT LAST_INSERT_ID();";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nome",      categoria.Nome);
                    cmd.Parameters.AddWithValue("@descricao", categoria.Descricao);
                    cmd.Parameters.AddWithValue("@ativo",     categoria.Ativo);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Actualizar(Categoria categoria)
        {
            categoria.Validar();

            string sql = "UPDATE Categoria SET nome=@nome, descricao=@descricao, ativo=@ativo " +
                         "WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id",        categoria.Id);
                    cmd.Parameters.AddWithValue("@nome",      categoria.Nome);
                    cmd.Parameters.AddWithValue("@descricao", categoria.Descricao);
                    cmd.Parameters.AddWithValue("@ativo",     categoria.Ativo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "UPDATE Categoria SET ativo=0 WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Categoria? ObterPorId(int id)
        {
            string sql = "SELECT id, nome, descricao, ativo FROM Categoria WHERE id=@id";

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

        public List<Categoria> ObterTodos()
        {
            string sql = "SELECT id, nome, descricao, ativo FROM Categoria " +
                         "WHERE ativo=1 ORDER BY nome";

            List<Categoria> lista = new List<Categoria>();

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

        private static Categoria Mapear(MySqlDataReader r)
        {
            Categoria c = new Categoria();
            c.Id        = r.GetInt32("id");
            c.Nome      = r.GetString("nome");
            c.Descricao = r.IsDBNull(r.GetOrdinal("descricao")) ? "" : r.GetString("descricao");
            c.Ativo     = r.GetBoolean("ativo");
            return c;
        }
    }
}
