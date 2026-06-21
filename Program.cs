using SCSS_MERCADO.Repositorios;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Vistas;
namespace SCSS_MERCADO
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!ConexaoBD.TestarLigacao())
            {
                DialogResult r = MessageBox.Show(
                    "Nao foi possivel ligar ao MySQL.\n\n" +
                    "Verifique:\n" +
                    "  - XAMPP MySQL esta activo\n" +
                    "  - BD 'supermercadobd' existe\n" +
                    "  - Credenciais em ConexaoBD.cs\n\n" +
                    "Deseja continuar mesmo assim?",
                    "Erro de Ligacao",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (r == DialogResult.No) return;
            }

            GestorInventario gestor = new GestorInventario();

            try
            {
                if (!gestor.ExisteQualquerUtilizador())
                {
                    FrmCadastrarUtilizador frm = new FrmCadastrarUtilizador(gestor);
                    if (frm.ShowDialog() != DialogResult.OK) return;
                }
            }
            catch
            {
                MessageBox.Show("Erro ao inicial o utilizador");
                return;
            }
            FrmLogin frmLogin = new FrmLogin(gestor);
            if (frmLogin.ShowDialog() != DialogResult.OK) return;
            Application.Run(new FrmPrincipal(gestor));
        }
    }
}