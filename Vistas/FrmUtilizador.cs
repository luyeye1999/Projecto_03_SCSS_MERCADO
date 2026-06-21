using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmUtilizador : Form
    {
        private readonly GestorInventario _gestor;
        private readonly Usuario?         _utilizador;
        private readonly bool             _modoEdicao;

        public FrmUtilizador(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor     = gestor;
            _modoEdicao = false;
            Text        = "Novo Utilizador";

            // No modo novo, mostrar campos de senha e ocultar checkbox
            pnlSenha.Visible       = true;
            chkAlterarSenha.Visible = false;
        }

        public FrmUtilizador(GestorInventario gestor, Usuario utilizador)
        {
            InitializeComponent();
            _gestor      = gestor;
            _utilizador  = utilizador;
            _modoEdicao  = true;
            Text         = "Editar Utilizador - " + utilizador.Username;

            // No modo edicao, ocultar senha por defeito
            pnlSenha.Visible        = false;
            chkAlterarSenha.Visible = true;
            chkAlterarSenha.Checked = false;

            // Preencher campos
            txtNomeCompleto.Text     = utilizador.NomeCompleto;
            txtUsername.Text         = utilizador.Username;
            cmbNivel.SelectedIndex   = (int)utilizador.Nivel - 1;
            chkAtivo.Checked         = utilizador.Ativo;
        }

        private void chkAlterarSenha_CheckedChanged(object sender, EventArgs e)
        {
            pnlSenha.Visible = chkAlterarSenha.Checked;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeCompleto.Text))
            {
                MessageBox.Show("O nome completo e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCompleto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("O username e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (txtUsername.Text.Contains(' '))
            {
                MessageBox.Show("O username nao pode conter espacos.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            bool precisaSenha = !_modoEdicao || chkAlterarSenha.Checked;

            if (precisaSenha)
            {
                if (string.IsNullOrWhiteSpace(txtSenha.Text))
                {
                    MessageBox.Show("A senha e obrigatoria.", "Validacao",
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

                if (txtSenha.Text != txtConfirmarSenha.Text)
                {
                    MessageBox.Show("As senhas nao coincidem.", "Validacao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarSenha.Focus();
                    return;
                }
            }

            try
            {
                NivelUsuario nivel = (NivelUsuario)(cmbNivel.SelectedIndex + 1);

                if (!_modoEdicao)
                {
                    Usuario novo = new Usuario();
                    novo.NomeCompleto = txtNomeCompleto.Text.Trim();
                    novo.Username     = txtUsername.Text.Trim().ToLower();
                    novo.Nivel        = nivel;
                    novo.Ativo        = true;
                    novo.DataCriacao  = DateTime.Now;
                    novo.DefinirSenha(txtSenha.Text);

                    _gestor.CriarUtilizador(novo);
                }
                else
                {
                    Usuario editado = new Usuario();
                    editado.Id           = _utilizador!.Id;
                    editado.NomeCompleto = txtNomeCompleto.Text.Trim();
                    editado.Username     = txtUsername.Text.Trim().ToLower();
                    editado.Nivel        = nivel;
                    editado.Ativo        = chkAtivo.Checked;
                    editado.SenhaHash    = _utilizador.SenhaHash;
                    editado.Salt         = _utilizador.Salt;
                    editado.DataCriacao  = _utilizador.DataCriacao;

                    _gestor.ActualizarUtilizador(editado);

                    if (chkAlterarSenha.Checked)
                    {
                        _gestor.AlterarSenha(_utilizador.Id, txtSenha.Text);
                    }
                }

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
