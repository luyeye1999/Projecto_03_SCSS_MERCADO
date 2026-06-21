using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmGerirUtilizadores : Form
    {
        private readonly GestorInventario _gestor;
        private List<Usuario> _lista;

        public FrmGerirUtilizadores(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
            _lista  = new List<Usuario>();
        }

        private void FrmGerirUtilizadores_Load(object sender, EventArgs e)
        {
            CarregarUtilizadores();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            FrmUtilizador frm = new FrmUtilizador(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarUtilizadores();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Usuario? u = ObterSeleccionado();
            if (u == null) return;

            FrmUtilizador frm = new FrmUtilizador(_gestor, u);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarUtilizadores();
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            Usuario? u = ObterSeleccionado();
            if (u == null) return;

            if (u.Id == SessaoActual.Utilizador?.Id)
            {
                MessageBox.Show("Nao pode desactivar a sua propria conta.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show(
                "Desactivar o utilizador '" + u.NomeCompleto + "'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                _gestor.EliminarUtilizador(u.Id);
                CarregarUtilizadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUtilizadores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }

        private void CarregarUtilizadores()
        {
            try
            {
                _lista = _gestor.ListarUtilizadores();
                dgvUtilizadores.Rows.Clear();

                foreach (Usuario u in _lista)
                {
                    string ultimoLogin = u.UltimoLogin.HasValue
                        ? u.UltimoLogin.Value.ToString("dd/MM/yyyy HH:mm")
                        : "—";

                    int idx = dgvUtilizadores.Rows.Add(
                        u.Id,
                        u.NomeCompleto,
                        u.Username,
                        u.NivelDescricao,
                        u.Ativo ? "Activo" : "Inactivo",
                        u.DataCriacao.ToString("dd/MM/yyyy"),
                        ultimoLogin);

                    dgvUtilizadores.Rows[idx].Tag = u;

                    if (!u.Ativo)
                    {
                        dgvUtilizadores.Rows[idx].DefaultCellStyle.ForeColor = Color.Gray;
                    }

                    if (u.Id == SessaoActual.Utilizador?.Id)
                    {
                        dgvUtilizadores.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
                    }
                }

                lblInfo.Text = "Total: " + _lista.Count + " utilizador(es)   |   Sessao: " +
                               SessaoActual.Utilizador?.Username;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Usuario? ObterSeleccionado()
        {
            if (dgvUtilizadores.CurrentRow == null || dgvUtilizadores.CurrentRow.Tag == null)
            {
                MessageBox.Show("Seleccione um utilizador na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvUtilizadores.CurrentRow.Tag as Usuario;
        }
    }
}
