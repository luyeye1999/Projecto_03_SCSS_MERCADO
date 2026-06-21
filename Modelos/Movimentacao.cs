namespace SCSS_MERCADO.Modelos
{
    public class Movimentacao
    {
        public int              Id               { get; set; }
        public int              ProdutoId        { get; set; }
        public string           NomeProduto      { get; set; } = string.Empty;
        public int?             FornecedorId     { get; set; }
        public string           NomeFornecedor   { get; set; } = string.Empty;
        public TipoMovimentacao TipoMovimentacao { get; set; }
        public int              Quantidade       { get; set; }
        public decimal          PrecoUnitario    { get; set; }
        public string           NumeroFactura    { get; set; } = string.Empty;
        public string           Observacoes      { get; set; } = string.Empty;
        public DateTime         DataMovimentacao { get; set; } = DateTime.Now;

        public decimal ValorTotal    => PrecoUnitario * Quantidade;
        public string  TipoDescricao => TipoMovimentacao == TipoMovimentacao.Entrada ? "Entrada" : "Saida";
    }
}
