using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmListaFornecedores : Form
    {
        private readonly GestorInventario _gestor;
        private List<Fornecedor> _lista;

        public FrmListaFornecedores(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
            _lista  = new List<Fornecedor>();
        }

        private void FrmListaFornecedores_Load(object sender, EventArgs e)
        {
            CarregarFornecedores();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            FrmFornecedor frm = new FrmFornecedor(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarFornecedores();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Fornecedor? forne = ObterSeleccionado();
            if (forne == null) return;

            FrmFornecedor frm = new FrmFornecedor(_gestor, forne);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarFornecedores();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Fornecedor? fornec = ObterSeleccionado();
            if (fornec == null) return;

            DialogResult r = MessageBox.Show(
                "Deseja eliminar o fornecedor '" + fornec.Nome + "'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                _gestor.EliminarFornecedor(fornec.Id);
                CarregarFornecedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFornecedores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }

        private void CarregarFornecedores()
        {
            try
            {
                _lista = _gestor.ListarFornecedores();
                dgvFornecedores.Rows.Clear();

                foreach (Fornecedor forn in _lista)
                {
                    int idx = dgvFornecedores.Rows.Add(
                        forn.Id, forn.Nome, forn.Nif, forn.Telefone, forn.Email, forn.Endereco, forn.Ativo ? "Sim" : "Nao");
                    dgvFornecedores.Rows[idx].Tag = forn;
                }

                lblInfo.Text = "Total: " + _lista.Count + " fornecedor(es)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Fornecedor? ObterSeleccionado()
        {
            if (dgvFornecedores.CurrentRow == null || dgvFornecedores.CurrentRow.Tag == null)
            {
                MessageBox.Show("Seleccione um fornecedor na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvFornecedores.CurrentRow.Tag as Fornecedor;
        }
    }
}
