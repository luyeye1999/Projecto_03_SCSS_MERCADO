using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmListaProdutos : Form
    {
        private readonly GestorInventario _gestor;
        private List<Produto> _listaProdutos;

        public FrmListaProdutos(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor       = gestor;
            _listaProdutos = new List<Produto>();
        }

        private void FrmListaProdutos_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            string texto = txtPesquisa.Text.Trim();
            if (texto.Length == 0)
            {
                CarregarProdutos();
            }
            else
            {
                _listaProdutos = _gestor.PesquisarProdutos(texto);
                PreencherGrelha();
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            FrmProduto frm = new FrmProduto(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Produto? p = ObterProdutoSelecionado();
            if (p == null) return;

            FrmProduto frm = new FrmProduto(_gestor, p);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Produto? prod = ObterProdutoSelecionado();
            if (prod == null) return;

            DialogResult r = MessageBox.Show(
                "Deseja eliminar o produto '" + prod.Nome + "'?",
                "Confirmar Eliminacao",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                _gestor.EliminarProduto(prod.Id);
                CarregarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEntrada_Click(object sender, EventArgs e)
        {
            Produto? produ = ObterProdutoSelecionado();
            int? idInicial = produ?.Id;

            FrmMovimentacao frm = new FrmMovimentacao(_gestor, TipoMovimentacao.Entrada, idInicial);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }

        private void btnSaida_Click(object sender, EventArgs e)
        {
            Produto? prt = ObterProdutoSelecionado();
            int? idInicial = prt?.Id;

            FrmMovimentacao frm = new FrmMovimentacao(_gestor, TipoMovimentacao.Saida, idInicial);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void dgvProdutos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }
        private void CarregarProdutos()
        {
            try
            {
                _listaProdutos = _gestor.ListarProdutos();
                PreencherGrelha();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PreencherGrelha()
        {
            dgvProdutos.Rows.Clear();

            foreach (Produto prod in _listaProdutos)
            {
                string estado = "OK";
                if (prod.QuantidadeActual == 0)     estado = "RUPTURA";
                else if (prod.VerificarAlerta())    estado = "MINIMO";

                int idx = dgvProdutos.Rows.Add(
                    prod.Id,
                    prod.CodigoBarras,
                    prod.Nome,
                    prod.NomeCategoria,
                    Formatador.Moeda(prod.PrecoCusto),
                    Formatador.Moeda(prod.PrecoVenda),
                    prod.QuantidadeActual,
                    prod.StockMinimo,
                    estado);

                DataGridViewRow row = dgvProdutos.Rows[idx];
                row.Tag = prod;

                if (prod.QuantidadeActual == 0)
                    row.DefaultCellStyle.BackColor = Constantes.CorRuptura;
                else if (prod.VerificarAlerta())
                    row.DefaultCellStyle.BackColor = Constantes.CorAlerta;
                else
                    row.DefaultCellStyle.BackColor = Constantes.CorNormal;
            }

            int totalAlertas = 0;
            foreach (Produto p in _listaProdutos)
            {
                if (p.VerificarAlerta()) totalAlertas++;
            }

            lblInfo.Text = "Total: " + _listaProdutos.Count + " produto(s)";
            if (totalAlertas > 0)
            {
                lblInfo.Text += "   |   " + totalAlertas + " em alerta";
                lblInfo.ForeColor = Color.DarkRed;
            }
            else
            {
                lblInfo.ForeColor = Color.DarkGreen;
            }
        }
        private Produto? ObterProdutoSelecionado()
        {
            if (dgvProdutos.CurrentRow == null || dgvProdutos.CurrentRow.Tag == null)
            {
                MessageBox.Show("Seleccione um produto na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvProdutos.CurrentRow.Tag as Produto;
        }
    }
}
