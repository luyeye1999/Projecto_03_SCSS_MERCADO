using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmHistoricoMovimentacoes : Form
    {
        private readonly GestorInventario _gestor;

        public FrmHistoricoMovimentacoes(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }
        private void FrmHistoricoMovimentacoes_Load(object sender, EventArgs e)
        {
            dtpInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFim.Value    = DateTime.Today;
            CarregarMovimentacoes();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarMovimentacoes();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            dtpInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFim.Value    = DateTime.Today;
            CarregarMovimentacoes();
        }

        private void CarregarMovimentacoes()
        {
            try
            {
                List<Movimentacao> lista = _gestor.MovimentacoesPorPeriodo(dtpInicio.Value, dtpFim.Value);
                dgvMovimentacoes.Rows.Clear();

                decimal totalEntradas = 0;
                decimal totalSaidas   = 0;

                foreach (Movimentacao mov in lista)
                {
                    bool eEntrada = mov.TipoMovimentacao == TipoMovimentacao.Entrada;

                    int idx = dgvMovimentacoes.Rows.Add(
                        mov.Id,
                        Formatador.DataHora(mov.DataMovimentacao),
                        mov.TipoDescricao,
                        mov.NomeProduto,
                        mov.Quantidade,
                        Formatador.Moeda(mov.PrecoUnitario),
                        Formatador.Moeda(mov.ValorTotal),
                        mov.NomeFornecedor,
                        mov.NumeroFactura,
                        mov.Observacoes);

                    dgvMovimentacoes.Rows[idx].Tag = mov;

                    if (eEntrada)
                    {
                        dgvMovimentacoes.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        totalEntradas += mov.ValorTotal;
                    }
                    else
                    {
                        dgvMovimentacoes.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                        totalSaidas += mov.ValorTotal;
                    }
                }

                lblInfo.Text = "Movimentos: " + lista.Count +
                               "   |   Entradas: " + Formatador.Moeda(totalEntradas) +
                               "   |   Saidas: " + Formatador.Moeda(totalSaidas);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
