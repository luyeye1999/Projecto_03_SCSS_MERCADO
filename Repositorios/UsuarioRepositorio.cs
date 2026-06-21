using MySqlConnector;
using SCSS_MERCADO.Interfaces;
using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Repositorios
{
    public class UsuarioRepositorio : IRepositorio<Usuario>
    {
        public int Inserir(Usuario usuario)
        {
            string sql =
                "INSERT INTO Usuario (nomeCompleto, username, senhaHash, salt, nivel, ativo, dataCriacao) " +
                "VALUES (@nc, @un, @sh, @s, @nv, @a, @dc); " +
                "SELECT LAST_INSERT_ID();";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nc", usuario.NomeCompleto);
                    cmd.Parameters.AddWithValue("@un", usuario.Username);
                    cmd.Parameters.AddWithValue("@sh", usuario.SenhaHash);
                    cmd.Parameters.AddWithValue("@s",  usuario.Salt);
                    cmd.Parameters.AddWithValue("@nv", (int)usuario.Nivel);
                    cmd.Parameters.AddWithValue("@a",  usuario.Ativo);
                    cmd.Parameters.AddWithValue("@dc", usuario.DataCriacao);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Actualizar(Usuario usuario)
        {
            string sql =
                "UPDATE Usuario SET nomeCompleto=@nc, username=@un, nivel=@nv, ativo=@a " +
                "WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", usuario.Id);
                    cmd.Parameters.AddWithValue("@nc", usuario.NomeCompleto);
                    cmd.Parameters.AddWithValue("@un", usuario.Username);
                    cmd.Parameters.AddWithValue("@nv", (int)usuario.Nivel);
                    cmd.Parameters.AddWithValue("@a",  usuario.Ativo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ActualizarSenha(int id, string novaSenha)
        {
            Usuario tmp = new Usuario();
            tmp.DefinirSenha(novaSenha);

            string sql = "UPDATE Usuario SET senhaHash=@sh, salt=@s WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@sh", tmp.SenhaHash);
                    cmd.Parameters.AddWithValue("@s",  tmp.Salt);
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "UPDATE Usuario SET ativo=0 WHERE id=@id";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Usuario? ObterPorId(int id)
        {
            string sql = SqlBase() + " WHERE u.id=@id";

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

        public List<Usuario> ObterTodos()
        {
            string sql = SqlBase() + " ORDER BY u.nomeCompleto";

            List<Usuario> lista = new List<Usuario>();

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

        public Usuario? Autenticar(string username, string senhaPlana)
        {
            string sql = SqlBase() + " WHERE LOWER(u.username)=LOWER(@un) AND u.ativo=1";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@un", username.Trim().ToLower());
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        Usuario u = Mapear(r);
                        r.Close();

                        if (!u.VerificarSenha(senhaPlana)) return null;

                        using (MySqlCommand upd = new MySqlCommand(
                            "UPDATE Usuario SET ultimoLogin=NOW() WHERE id=@id", con))
                        {
                            upd.Parameters.AddWithValue("@id", u.Id);
                            upd.ExecuteNonQuery();
                        }

                        u.UltimoLogin = DateTime.Now;
                        return u;
                    }
                }
            }
        }

        public bool UsernameExiste(string username, int? excluirId = null)
        {
            string sql = excluirId.HasValue
                ? "SELECT COUNT(*) FROM Usuario WHERE LOWER(username)=LOWER(@un) AND id<>@eid"
                : "SELECT COUNT(*) FROM Usuario WHERE LOWER(username)=LOWER(@un)";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@un", username.Trim().ToLower());
                    if (excluirId.HasValue)
                        cmd.Parameters.AddWithValue("@eid", excluirId.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool ExisteQualquerUtilizador()
        {
            string sql = "SELECT COUNT(*) FROM Usuario";

            using (MySqlConnection con = ConexaoBD.ObterLigacao())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private static string SqlBase()
        {
            return "SELECT u.id, u.nomeCompleto, u.username, u.senhaHash, u.salt, " +
                   "u.nivel, u.ativo, u.dataCriacao, u.ultimoLogin FROM Usuario u";
        }

        private static Usuario Mapear(MySqlDataReader r)
        {
            Usuario u = new Usuario();
            u.Id           = r.GetInt32("id");
            u.NomeCompleto = r.GetString("nomeCompleto");
            u.Username     = r.GetString("username");
            u.SenhaHash    = r.GetString("senhaHash");
            u.Salt         = r.GetString("salt");
            u.Nivel        = (NivelUsuario)r.GetInt32("nivel");
            u.Ativo        = r.GetBoolean("ativo");
            u.DataCriacao  = r.GetDateTime("dataCriacao");
            u.UltimoLogin  = r.IsDBNull(r.GetOrdinal("ultimoLogin"))
                             ? null : r.GetDateTime("ultimoLogin");
            return u;
        }
    }
}
