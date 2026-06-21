using System.Globalization;

namespace SCSS_MERCADO.Utilitarios
{
    public static class Validador
    {
        public static bool TextoValido(string? texto)
        {
            return !string.IsNullOrWhiteSpace(texto);
        }

        public static bool QuantidadeValida(int qtd)
        {
            return qtd > 0;
        }

        public static bool ParseDecimal(string texto, out decimal valor)
        {
            string normalizado = (texto ?? "").Replace(',', '.');
            return decimal.TryParse(normalizado, NumberStyles.Any,
                CultureInfo.InvariantCulture, out valor) && valor >= 0;
        }

        public static bool EmailValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            return email.Contains('@') && email.Contains('.');
        }
    }
}
