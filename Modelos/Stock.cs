namespace SCSS_MERCADO.Modelos
{
    public class Stock
    {
        public int      Id                     { get; set; }
        public int      ProdutoId              { get; set; }
        public int      QuantidadeActual       { get; set; }
        public DateTime DataUltimaActualizacao { get; set; } = DateTime.Now;
    }
}
