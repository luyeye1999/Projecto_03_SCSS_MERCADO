namespace SCSS_MERCADO.Modelos
{
    public class Fornecedor
    {
        public int    Id       { get; set; }
        public string Nome     { get; set; } = string.Empty;
        public string Nif      { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email    { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public bool   Ativo    { get; set; } = true;

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                throw new Exception("Nome do fornecedor e obrigatorio.");
            }

            if (!string.IsNullOrWhiteSpace(Email) && !Email.Contains('@'))
            {
                throw new Exception("Email invalido.");
            }
        }

        public override string ToString()
        {
            return Nome;
        }
    }
}
