using System.Security.Cryptography;
using System.Text;

namespace SCSS_MERCADO.Modelos
{
    public class Usuario
    {
        public int          Id           { get; set; }
        public string       NomeCompleto { get; set; } = string.Empty;
        public string       Username     { get; set; } = string.Empty;
        public string       SenhaHash    { get; set; } = string.Empty;
        public string       Salt         { get; set; } = string.Empty;
        public NivelUsuario Nivel        { get; set; } = NivelUsuario.Operador;
        public bool         Ativo        { get; set; } = true;
        public DateTime     DataCriacao  { get; set; } = DateTime.Now;
        public DateTime?    UltimoLogin  { get; set; }

        public string NivelDescricao
        {
            get
            {
                if (Nivel == NivelUsuario.Administrador) return "Administrador";
                if (Nivel == NivelUsuario.Gestor)        return "Gestor";
                return "Operador";
            }
        }

        public bool PodeGerirUtilizadores   => Nivel == NivelUsuario.Administrador;
        public bool PodeVerRelatorios        => Nivel != NivelUsuario.Operador;
        public bool PodeEditarCadastros      => Nivel != NivelUsuario.Operador;

        public void DefinirSenha(string senhaPlana)
        {
            Salt      = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            SenhaHash = GerarHash(senhaPlana, Salt);
        }

        public bool VerificarSenha(string senhaPlana)
        {
            return GerarHash(senhaPlana, Salt) == SenhaHash;
        }

        private static string GerarHash(string senha, string salt)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha + salt));
            return Convert.ToHexString(bytes).ToLower();
        }

        public override string ToString()
        {
            return NomeCompleto + " [" + NivelDescricao + "]";
        }
    }
}
