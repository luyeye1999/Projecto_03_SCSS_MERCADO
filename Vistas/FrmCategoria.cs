using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmCategoria : Form
    {
        private readonly GestorInventario _gestor;
        private readonly Categoria? _categoria;
        private readonly bool _modoEdicao;

        public FrmCategoria(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
            _modoEdicao = false;
            Text = "Nova Categoria";
        }

        public FrmCategoria(GestorInventario gestor, Categoria categoria)
        {
            InitializeComponent();
            _gestor = gestor;
            _categoria = categoria;
            _modoEdicao = true;
            Text = "Editar Categoria - " + categoria.Nome;

            txtNome.Text = categoria.Nome;
            txtDescricao.Text = categoria.Descricao;
            chkAtivo.Checked = categoria.Ativo;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome da categoria e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            try
            {
                Categoria c = new Categoria();
                c.Nome = txtNome.Text.Trim();
                c.Descricao = txtDescricao.Text.Trim();
                c.Ativo = chkAtivo.Checked;

                if (_modoEdicao)
                {
                    c.Id = _categoria!.Id;
                    _gestor.ActualizarCategoria(c);
                }
                else
                {
                    _gestor.CriarCategoria(c);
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
