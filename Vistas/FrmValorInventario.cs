using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmValorInventario : Form
    {
        private readonly GestorInventario _gestor;

        public FrmValorInventario(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }
        private void FrmValorInventario_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }
        private void CarregarDados()
        {
            try
            {
                List<Produto> lista = _gestor.ListarProdutos();
                dgvInventario.Rows.Clear();

                foreach (Produto p in lista)
                {
                    if (p.QuantidadeActual > 0)
                    {
                        int idx = dgvInventario.Rows.Add(
                            p.Nome,
                            p.NomeCategoria,
                            p.QuantidadeActual,
                            Formatador.Moeda(p.PrecoCusto),
                            Formatador.Moeda(p.ValorStockCusto),
                            Formatador.Moeda(p.PrecoVenda),
                            Formatador.Moeda(p.ValorStockVenda),
                            Formatador.Moeda(p.MargemLucro));

                        dgvInventario.Rows[idx].Tag = p;
                    }
                }
                decimal totalCusto = _gestor.CalcularValorTotalCusto();
                decimal totalVenda = _gestor.CalcularValorTotalVenda();
                decimal margem     = totalVenda - totalCusto;

                lblTotalCusto.Text      = "Total Custo: " + Formatador.Moeda(totalCusto);
                lblTotalVenda.Text      = "Total Venda: " + Formatador.Moeda(totalVenda);
                lblTotalMargem.Text     = "Margem Total: " + Formatador.Moeda(margem);
                lblTotalMargem.ForeColor = margem >= 0 ? Color.DarkGreen : Color.DarkRed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
