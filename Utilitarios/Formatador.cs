namespace SCSS_MERCADO.Utilitarios
{
    public static class Formatador
    {
        public static string Moeda(decimal valor)
        {
            return valor.ToString("N2") + " Kz";
        }

        public static string Data(DateTime d)
        {
            return d.ToString("dd/MM/yyyy");
        }

        public static string DataHora(DateTime d)
        {
            return d.ToString("dd/MM/yyyy HH:mm");
        }

        public static string Percentagem(decimal valor)
        {
            return valor.ToString("N1") + "%";
        }
    }
}
