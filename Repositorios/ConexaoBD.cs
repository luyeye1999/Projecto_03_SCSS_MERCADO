using MySqlConnector;

namespace SCSS_MERCADO.Repositorios
{
    public static class ConexaoBD
    {
        private static string _connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=supermercadobd;" +
            "User Id=root;" +
            "Password=;" +
            "CharSet=utf8mb4;";
        public static string ConnectionString
        {
            get { return _connectionString; }
            set { _connectionString = value; }
        }

        public static MySqlConnection ObterLigacao()
        {
            try
            {
                MySqlConnection conexao = new MySqlConnection(_connectionString);
                conexao.Open();
                return conexao;
            }
            catch (MySqlException ex)
            {
                throw new Exception(
                    "Erro ao ligar ao MySQL.\n" +
                    "Verifique se o XAMPP esta activo e a BD 'supermecadobd' existe.\n" +
                    "Detalhe: " + ex.Message, ex);
            }
        }

        public static bool TestarLigacao()
        {
            try
            {
                using (MySqlConnection c = ObterLigacao())
                {
                    return c.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
