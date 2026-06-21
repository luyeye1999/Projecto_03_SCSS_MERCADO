using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmCadastrarUtilizador : Form
    {
        private readonly GestorInventario _gestor;

        public FrmCadastrarUtilizador(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Nome completo e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (txtUsername.Text.Contains(' '))
            {
                MessageBox.Show("Username nao pode ter espacos.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Senha e obrigatoria.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Focus();
                return;
            }

            if (txtSenha.Text.Length < 6)
            {
                MessageBox.Show("A senha deve ter no minimo 6 caracteres.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Focus();
                return;
            }

            if (txtSenha.Text != txtConfirmar.Text)
            {
                MessageBox.Show("As senhas nao coincidem.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmar.Focus();
                return;
            }

            try
            {
                Usuario u = new Usuario();
                u.NomeCompleto = txtNome.Text.Trim();
                u.Username     = txtUsername.Text.Trim().ToLower();
                u.Nivel        = NivelUsuario.Administrador;
                u.Ativo        = true;
                u.DataCriacao  = DateTime.Now;
                u.DefinirSenha(txtSenha.Text);

                _gestor.CriarUtilizador(u);

                MessageBox.Show(
                    "Administrador criado com sucesso!\nPode agora fazer login.",
                    "Configuracao Inicial",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
