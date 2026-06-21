using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmProduto : Form
    {
        private readonly GestorInventario _gestor;
        private readonly Produto?         _produto;
        private readonly bool             _modoEdicao;

        public FrmProduto(GestorInventario gestor)
        {
            InitializeComponent();
            _gestor     = gestor;
            _modoEdicao = false;
            Text        = "Novo Produto";
        }

        public FrmProduto(GestorInventario gestor, Produto produto)
        {
            InitializeComponent();
            _gestor     = gestor;
            _produto    = produto;
            _modoEdicao = true;
            Text        = "Editar Produto - " + produto.Nome;
        }

        private void FrmEditarProduto_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
            if (_modoEdicao && _produto != null)
            {
                PreencherCampos(_produto);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                Produto p = ConstruirProduto();

                if (_modoEdicao)
                {
                    p.Id = _produto!.Id;
                    _gestor.ActualizarProduto(p);
                }
                else
                {
                    _gestor.CriarProduto(p);
                }

                MessageBox.Show("Produto guardado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void txtCusto_Leave(object sender, EventArgs e)
        {
            ActualizarMargem();
        }

        private void txtVenda_Leave(object sender, EventArgs e)
        {
            ActualizarMargem();
        }

        private void CarregarCategorias()
        {
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add(new ItemCategoria(0, "-- Seleccione uma categoria --"));

            List<Categoria> categorias = _gestor.ListarCategorias();
            foreach (Categoria c in categorias)
            {
                cmbCategoria.Items.Add(new ItemCategoria(c.Id, c.Nome));
            }

            cmbCategoria.SelectedIndex = 0;
        }

        private void PreencherCampos(Produto p)
        {
            txtCodigo.Text   = p.CodigoBarras;
            txtNome.Text     = p.Nome;
            txtCusto.Text    = p.PrecoCusto.ToString("N2");
            txtVenda.Text    = p.PrecoVenda.ToString("N2");
            txtStockMin.Text = p.StockMinimo.ToString();
            chkAtivo.Checked = p.Ativo;

            foreach (object item in cmbCategoria.Items)
            {
                if (item is ItemCategoria ic && ic.Id == p.CategoriaId)
                {
                    cmbCategoria.SelectedItem = ic;
                    break;
                }
            }

            ActualizarMargem();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome do produto e obrigatorio.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (cmbCategoria.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione uma categoria.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }

            if (!Validador.ParseDecimal(txtCusto.Text, out _))
            {
                MessageBox.Show("Preco de custo invalido. Use numeros com virgula. Ex: 1500,00", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCusto.Focus();
                return false;
            }

            if (!Validador.ParseDecimal(txtVenda.Text, out _))
            {
                MessageBox.Show("Preco de venda invalido. Use numeros com virgula. Ex: 2000,00", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVenda.Focus();
                return false;
            }

            if (!int.TryParse(txtStockMin.Text, out int min) || min < 0)
            {
                MessageBox.Show("Stock minimo invalido. Deve ser um numero inteiro maior ou igual a 0.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockMin.Focus();
                return false;
            }

            return true;
        }

        private Produto ConstruirProduto()
        {
            Validador.ParseDecimal(txtCusto.Text, out decimal custo);
            Validador.ParseDecimal(txtVenda.Text, out decimal venda);
            int.TryParse(txtStockMin.Text, out int minimo);
            ItemCategoria ic = (ItemCategoria)cmbCategoria.SelectedItem!;

            Produto p = new Produto();
            p.CodigoBarras = txtCodigo.Text.Trim();
            p.Nome         = txtNome.Text.Trim();
            p.CategoriaId  = ic.Id;
            p.PrecoCusto   = custo;
            p.PrecoVenda   = venda;
            p.StockMinimo  = minimo;
            p.Ativo        = chkAtivo.Checked;
            return p;
        }

        private void ActualizarMargem()
        {
            if (Validador.ParseDecimal(txtCusto.Text, out decimal custo) &&
                Validador.ParseDecimal(txtVenda.Text, out decimal venda))
            {
                decimal margem = venda - custo;
                decimal pct    = custo > 0 ? (margem / custo) * 100 : 0;

                lblMargem.Text      = "Margem: " + Formatador.Moeda(margem) + "  (" + Formatador.Percentagem(pct) + ")";
                lblMargem.ForeColor = margem >= 0 ? Color.DarkGreen : Color.DarkRed;
            }
        }

        private class ItemCategoria
        {
            public int    Id   { get; set; }
            public string Nome { get; set; }

            public ItemCategoria(int id, string nome)
            {
                Id   = id;
                Nome = nome;
            }

            public override string ToString()
            {
                return Nome;
            }
        }
    }
}
