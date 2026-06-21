using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmListaCategorias : Form
    {
        private readonly GestorInventario _gestor;
        private List<Categoria> _lista;

        public FrmListaCategorias(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
            _lista  = new List<Categoria>();
        }

        private void FrmListaCategorias_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            FrmCategoria frm = new FrmCategoria(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarCategorias();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Categoria? c = ObterSeleccionada();
            if (c == null) return;

            FrmCategoria frm = new FrmCategoria(_gestor, c);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarCategorias();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Categoria? cate = ObterSeleccionada();
            if (cate == null) return;

            DialogResult r = MessageBox.Show(
                "Deseja eliminar a categoria '" + cate.Nome + "'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                _gestor.EliminarCategoria(cate.Id);
                CarregarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCategorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }

        private void CarregarCategorias()
        {
            try
            {
                _lista = _gestor.ListarCategorias();
                dgvCategorias.Rows.Clear();

                foreach (Categoria cat in _lista)
                {
                    int idx = dgvCategorias.Rows.Add(cat.Id, cat.Nome, cat.Descricao, cat.Ativo ? "Sim" : "Nao");
                    dgvCategorias.Rows[idx].Tag = cat;
                }

                lblInfo.Text = "Total: " + _lista.Count + " categoria(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Categoria? ObterSeleccionada()
        {
            if (dgvCategorias.CurrentRow == null || dgvCategorias.CurrentRow.Tag == null)
            {
                MessageBox.Show("Seleccione uma categoria na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvCategorias.CurrentRow.Tag as Categoria;
        }
    }
}
