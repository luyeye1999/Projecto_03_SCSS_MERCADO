namespace SCSS_MERCADO.Modelos
{
    public class Categoria
    {
        public int    Id        { get; set; }
        public string Nome      { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public bool   Ativo     { get; set; } = true;

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                throw new Exception("Nome da categoria e obrigatorio.");
            }
        }
        public override string ToString()
        {
            return Nome;
        }
    }
}
