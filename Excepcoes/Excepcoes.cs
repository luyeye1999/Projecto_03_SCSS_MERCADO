namespace SCSS_MERCADO.Excepcoes
{
    public class ProdutoNaoEncontradoException : Exception
    {
        public ProdutoNaoEncontradoException(int id)
            : base("Produto com ID " + id + " nao encontrado.")
        {
        }
    }
    public class StockInsuficienteException : Exception
    {
        public StockInsuficienteException(string produto, int disponivel, int pedido)
            : base("Stock insuficiente para '" + produto + "'. Disponivel: " + disponivel + ", Pedido: " + pedido + ".")
        {
        }
    }
    public class QuantidadeInvalidaException : Exception
    {
        public QuantidadeInvalidaException(int qtd)
            : base("Quantidade invalida: " + qtd + ". Deve ser maior que zero.")
        {
        }
    }
    public class UtilizadorNaoAutorizadoException : Exception
    {
        public UtilizadorNaoAutorizadoException(string accao)
            : base("Nao tem permissao para: " + accao + ".")
        {
        }
    }
}
