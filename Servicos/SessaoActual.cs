using SCSS_MERCADO.Modelos;

namespace SCSS_MERCADO.Servicos
{
    public static class SessaoActual
    {
        public static Usuario? Utilizador { get; set; }
        public static bool Autenticado
        {
            get { return Utilizador != null && Utilizador.Ativo; }
        }
        public static void Terminar()
        {
            Utilizador = null;
        }
    }
}
