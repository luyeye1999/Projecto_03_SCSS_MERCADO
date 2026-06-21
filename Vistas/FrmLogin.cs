using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmLogin : Form
    {
        private readonly GestorInventario _gestor;
        private int _tentativas = 0;

        public FrmLogin(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MostrarErro("Preencha o campo utilizador.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MostrarErro("Preencha o campo senha.");
                txtSenha.Focus();
                return;
            }

            try
            {
                var u = _gestor.Autenticar(txtUsername.Text.Trim(), txtSenha.Text);

                if (u == null)
                {
                    _tentativas++;
                    MostrarErro("Usuário ou senha invalidas. Tentativa " + _tentativas + "/3.");
                    txtSenha.Clear();
                    txtSenha.Focus();

                    if (_tentativas >= 3)
                    {
                        MessageBox.Show(
                            "Numero maximo de tentativas atingido.\nAplicacao encerrada.",
                            "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                    return;
                }

                SessaoActual.Utilizador = u;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de ligacao:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Application.Exit();
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnEntrar_Click(sender, e);
            }
        }

        private void lblMostrarSenha_Click(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !txtSenha.UseSystemPasswordChar;
            lblMostrarSenha.Text = txtSenha.UseSystemPasswordChar ? "👁" : "🙈";
        }

        private void MostrarErro(string mensagem)
        {
            lblErro.Text    = mensagem;
            lblErro.Visible = true;
        }
    }
}
