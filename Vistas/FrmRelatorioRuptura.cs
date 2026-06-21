using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmRelatorioRuptura : Form
    {
        private readonly GestorInventario _gestor;

        public FrmRelatorioRuptura(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }

        private void FrmRelatorioRuptura_Load(object sender, EventArgs e)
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
                List<Produto> lista = _gestor.ObterProdutosEmRuptura();
                dgvRuptura.Rows.Clear();

                int totalRupturas = 0;
                int totalMinimos  = 0;

                foreach (Produto prod in lista)
                {
                    string estado = prod.QuantidadeActual == 0 ? "RUPTURA" : "MINIMO";

                    int idx = dgvRuptura.Rows.Add(
                        prod.Id,
                        prod.CodigoBarras,
                        prod.Nome,
                        prod.NomeCategoria,
                        prod.QuantidadeActual,
                        prod.StockMinimo,
                        Formatador.Moeda(prod.PrecoVenda),
                        estado);

                    dgvRuptura.Rows[idx].Tag = prod;

                    if (prod.QuantidadeActual == 0)
                    {
                        dgvRuptura.Rows[idx].DefaultCellStyle.BackColor = Constantes.CorRuptura;
                        totalRupturas++;
                    }
                    else
                    {
                        dgvRuptura.Rows[idx].DefaultCellStyle.BackColor = Constantes.CorAlerta;
                        totalMinimos++;
                    }
                }

                lblInfo.Text = "Em alerta: " + lista.Count +
                               "   |   Rupturas: " + totalRupturas +
                               "   |   Minimo: " + totalMinimos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
