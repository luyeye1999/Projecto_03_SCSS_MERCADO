using SCSS_MERCADO.Interfaces;

namespace SCSS_MERCADO.Modelos
{
    public class Produto : IAlertavel
    {
        public int     Id            { get; set; }
        public string  CodigoBarras  { get; set; } = string.Empty;
        public string  Nome          { get; set; } = string.Empty;
        public int     CategoriaId   { get; set; }
        public string  NomeCategoria { get; set; } = string.Empty;
        public decimal PrecoCusto    { get; set; }
        public decimal PrecoVenda    { get; set; }
        public int     StockMinimo   { get; set; } = 5;
        public bool    Ativo         { get; set; } = true;
        public Stock   Stock         { get; set; } = new Stock();

        public int     QuantidadeActual  => Stock.QuantidadeActual;
        public decimal MargemLucro       => PrecoVenda - PrecoCusto;
        public decimal ValorStockCusto   => PrecoCusto * Stock.QuantidadeActual;
        public decimal ValorStockVenda   => PrecoVenda * Stock.QuantidadeActual;

        public bool VerificarAlerta()
        {
            return Stock.QuantidadeActual <= StockMinimo;
        }

        public string ObterMensagemAlerta()
        {
            if (Stock.QuantidadeActual == 0)
            {
                return "[RUPTURA] " + Nome + ": stock esgotado!";
            }
            return "[MINIMO] " + Nome + ": " + Stock.QuantidadeActual + " un. (min: " + StockMinimo + ")";
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                throw new Exception("Nome do produto e obrigatorio.");
            }

            if (CategoriaId <= 0)
            {
                throw new Exception("Seleccione uma categoria.");
            }

            if (PrecoCusto < 0 || PrecoVenda < 0)
            {
                throw new Exception("Precos nao podem ser negativos.");
            }
        }

        public override string ToString()
        {
            return "[" + CodigoBarras + "] " + Nome + " | Stock: " + Stock.QuantidadeActual;
        }
    }
}
