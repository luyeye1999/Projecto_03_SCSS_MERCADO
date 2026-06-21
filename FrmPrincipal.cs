using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;
using SCSS_MERCADO.Vistas;

namespace SCSS_MERCADO
{
    public partial class FrmPrincipal : Form
    {
        private readonly GestorInventario _gestor;
        private System.Windows.Forms.Timer _timer;

        public FrmPrincipal(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor = gestor;
            _timer = new System.Windows.Forms.Timer();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            AplicarPermissoes();
            IniciarTimer();
            ActualizarBarra();
            AbrirListaProdutos();
        }

        // ── Menu Produtos ─────────────────────────────────────────────
        private void mnuListaProdutos_Click(object sender, EventArgs e)
        {
            AbrirListaProdutos();
        }

        private void mnuNovoProduto_Click(object sender, EventArgs e)
        {
            FrmProduto frm = new FrmProduto(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ActualizarBarra();
            }
        }

        private void mnuEntradaStock_Click(object sender, EventArgs e)
        {
            FrmMovimentacao frm = new FrmMovimentacao(_gestor, TipoMovimentacao.Entrada);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ActualizarBarra();
            }
        }

        private void mnuSaidaStock_Click(object sender, EventArgs e)
        {
            FrmMovimentacao frm = new FrmMovimentacao(_gestor, TipoMovimentacao.Saida);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ActualizarBarra();
            }
        }

        // ── Menu Cadastros ────────────────────────────────────────────
        private void mnuCategorias_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmListaCategorias");
        }

        private void mnuFornecedores_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmListaFornecedores");
        }

        // ── Menu Movimentacoes ────────────────────────────────────────
        private void mnuHistorico_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmHistoricoMovimentacoes");
        }

        // ── Menu Relatorios ───────────────────────────────────────────
        private void mnuRelatorioRuptura_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmRelatorioRuptura");
        }

        private void mnuValorInventario_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmValorInventario");
        }

        // ── Menu Utilizadores ─────────────────────────────────────────
        private void mnuUtilizadores_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmGerirUtilizadores");
        }

        // ── Menu Sistema ──────────────────────────────────────────────
        private void mnuSobre_Click(object sender, EventArgs e)
        {
            string mensagem =
                Constantes.NomeApp + " v" + Constantes.Versao + "\n" +
                "Utilizador: " + SessaoActual.Utilizador?.NomeCompleto + "\n" +
                "Nivel: " + SessaoActual.Utilizador?.NivelDescricao + "\n\n" +
                "Desenvolvidores" + Constantes.Autores;

            MessageBox.Show(mensagem, "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuSair_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "Deseja sair da aplicacao?",
                Constantes.NomeApp,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ── Auxiliares ────────────────────────────────────────────────
        private void AbrirListaProdutos()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is FrmListaProdutos)
                {
                    f.Activate();
                    return;
                }
            }

            FrmListaProdutos novo = new FrmListaProdutos(_gestor);
            novo.MdiParent = this;
            novo.Show();
        }

        private void AbrirFilho(string nome)
        {
            foreach (Form f in MdiChildren)
            {
                if (f.GetType().Name == nome)
                {
                    f.Activate();
                    return;
                }
            }
            Form? novo = null;

            if (nome == "FrmListaCategorias") novo = new FrmListaCategorias(_gestor);
            else if (nome == "FrmListaFornecedores") novo = new FrmListaFornecedores(_gestor);
            else if (nome == "FrmHistoricoMovimentacoes") novo = new FrmHistoricoMovimentacoes(_gestor);
            else if (nome == "FrmRelatorioRuptura") novo = new FrmRelatorioRuptura(_gestor);
            else if (nome == "FrmValorInventario") novo = new FrmValorInventario(_gestor);
            else if (nome == "FrmGerirUtilizadores") novo = new FrmGerirUtilizadores(_gestor);

            if (novo != null)
            {
                novo.MdiParent = this;
                novo.Show();
            }
        }

        private void AplicarPermissoes()
        {
            Usuario? u = SessaoActual.Utilizador;
            if (u == null) return;

            lblUtilizador.Text = "  Utilizador: " + u.NomeCompleto + "  [" + u.NivelDescricao + "]";
            mnuUtilizadores.Visible = u.PodeGerirUtilizadores;
            mnuCadastros.Visible = u.PodeEditarCadastros;
            mnuRelatorios.Visible = u.PodeVerRelatorios;
        }

        private void IniciarTimer()
        {
            _timer.Interval = 60000;
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            ActualizarBarra();
        }

        private void ActualizarBarra()
        {
            try
            {
                int n = _gestor.VerificarAlertasStock().Count;
                lblAlertas.Text = n > 0 ? "  " + n + " produto(s) em alerta" : "  Stock OK";
                lblAlertas.ForeColor = n > 0 ? Color.Firebrick : Color.LightGreen;
                lblHora.Text = "  " + DateTime.Now.ToString("dd/MM/yyyy  HH:mm") + "  ";
            }
            catch
            {

            }
        }
        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "Deseja sair da aplicacao?",
                Constantes.NomeApp,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void novoProdutoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProduto frm = new FrmProduto(_gestor);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ActualizarBarra();
            }
        }
        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmListaCategorias");
        }
        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmListaFornecedores");
        }

        private void todosProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirListaProdutos();
        }
        private void movimentaçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmHistoricoMovimentacoes");
        }

        private void produtosEmStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmRelatorioRuptura");
        }

        private void valorDoInventárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho("FrmValorInventario");
        }
    }
}
