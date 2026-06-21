using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmFornecedor : Form
    {
        private readonly GestorInventario _gestor;
        private readonly Fornecedor?      _fornecedor;
        private readonly bool             _modoEdicao;

        public FrmFornecedor(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor     = gestor;
            _modoEdicao = false;
            Text        = "Novo Fornecedor";
        }

        public FrmFornecedor(GestorInventario gestor, Fornecedor fornecedor)
        {
            InitializeComponent();
            _gestor     = gestor;
            _fornecedor = fornecedor;
            _modoEdicao = true;
            Text        = "Editar Fornecedor - " + fornecedor.Nome;

            txtNome.Text     = fornecedor.Nome;
            txtNif.Text      = fornecedor.Nif;
            txtTelefone.Text = fornecedor.Telefone;
            txtEmail.Text    = fornecedor.Email;
            txtEndereco.Text = fornecedor.Endereco;
            chkAtivo.Checked = fornecedor.Ativo;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome do fornecedor e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Validador.EmailValido(txtEmail.Text))
            {
                MessageBox.Show("O email informado e invalido.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                Fornecedor f = new Fornecedor();
                f.Nome     = txtNome.Text.Trim();
                f.Nif      = txtNif.Text.Trim();
                f.Telefone = txtTelefone.Text.Trim();
                f.Email    = txtEmail.Text.Trim();
                f.Endereco = txtEndereco.Text.Trim();
                f.Ativo    = chkAtivo.Checked;

                if (_modoEdicao)
                {
                    f.Id = _fornecedor!.Id;
                    _gestor.ActualizarFornecedor(f);
                }
                else
                {
                    _gestor.CriarFornecedor(f);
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
