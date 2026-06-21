using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Servicos;
using SCSS_MERCADO.Utilitarios;

namespace SCSS_MERCADO.Vistas
{
    public partial class FrmMovimentacao : Form
    {
        private readonly GestorInventario _gestor;
        private readonly TipoMovimentacao _tipo;
        private readonly int?             _produtoIdInicial;

        public FrmMovimentacao(GestorInventario gestor, TipoMovimentacao tipo, int? produtoId = null)
        {
            InitializeComponent();
            _gestor          = gestor;
            _tipo            = tipo;
            _produtoIdInicial = produtoId;
        }

        private void FrmMovimentacao_Load(object sender, EventArgs e)
        {
            ConfigurarParaTipo();
            CarregarProdutos();
            if (_tipo == TipoMovimentacao.Entrada)
            {
                CarregarFornecedores();
            }
        }

        private void cmbProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedItem is ItemProduto ip && ip.Produto.Id > 0)
            {
                Produto p = ip.Produto;
                lblStockActual.Text = "Stock actual: " + p.QuantidadeActual + " un.   (Minimo: " + p.StockMinimo + ")";
                lblStockActual.ForeColor = p.VerificarAlerta() ? Color.DarkRed : Color.DarkGreen;

                if (_tipo == TipoMovimentacao.Entrada)
                    txtPreco.Text = p.PrecoCusto.ToString("N2");
                else
                    txtPreco.Text = p.PrecoVenda.ToString("N2");

                ActualizarTotal();
            }
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotal();
        }

        private void txtPreco_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotal();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione um produto.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Quantidade invalida. Deve ser um numero inteiro maior que zero.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantidade.Focus();
                return;
            }

            if (!Validador.ParseDecimal(txtPreco.Text, out decimal preco))
            {
                MessageBox.Show("Preco unitario invalido.", "Validacao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                return;
            }

            try
            {
                ItemProduto ip = (ItemProduto)cmbProduto.SelectedItem!;

                if (_tipo == TipoMovimentacao.Entrada)
                {
                    int? fornId = null;
                    if (cmbFornecedor.Visible && cmbFornecedor.SelectedItem is ItemFornecedor ifo && ifo.Id > 0)
                    {
                        fornId = ifo.Id;
                    }

                    _gestor.RegistarEntradaStock(ip.Produto.Id, qtd, fornId, preco,
                        txtFactura.Text.Trim(), txtObservacoes.Text.Trim());
                }
                else
                {
                    _gestor.RegistarSaidaStock(ip.Produto.Id, qtd, txtObservacoes.Text.Trim());
                }

                string tipoTexto = _tipo == TipoMovimentacao.Entrada ? "Entrada" : "Saida";
                MessageBox.Show(tipoTexto + " de " + qtd + " unidade(s) registada com sucesso!",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void ConfigurarParaTipo()
        {
            bool eEntrada = _tipo == TipoMovimentacao.Entrada;

            Text              = eEntrada ? "Entrada de Stock" : "Saida de Stock";
            lblTitulo.Text    = eEntrada ? "ENTRADA DE STOCK" : "SAIDA DE STOCK";
            lblTitulo.BackColor = eEntrada ? Color.FromArgb(23, 162, 184) : Color.FromArgb(220, 53, 69);

            lblFornecedor.Visible = eEntrada;
            cmbFornecedor.Visible = eEntrada;
            lblFactura.Visible    = eEntrada;
            txtFactura.Visible    = eEntrada;
        }

        private void CarregarProdutos()
        {
            cmbProduto.Items.Clear();
            cmbProduto.Items.Add(new ItemProduto(new Produto { Nome = "-- Seleccione um produto --" }));

            List<Produto> produtos = _gestor.ListarProdutos();
            foreach (Produto p in produtos)
            {
                cmbProduto.Items.Add(new ItemProduto(p));
            }

            cmbProduto.SelectedIndex = 0;

            if (_produtoIdInicial.HasValue)
            {
                foreach (object item in cmbProduto.Items)
                {
                    if (item is ItemProduto ip && ip.Produto.Id == _produtoIdInicial.Value)
                    {
                        cmbProduto.SelectedItem = ip;
                        break;
                    }
                }
            }
        }

        private void CarregarFornecedores()
        {
            cmbFornecedor.Items.Clear();
            cmbFornecedor.Items.Add(new ItemFornecedor(0, "-- Sem fornecedor --"));

            List<Fornecedor> fornecedores = _gestor.ListarFornecedores();
            foreach (Fornecedor f in fornecedores)
            {
                cmbFornecedor.Items.Add(new ItemFornecedor(f.Id, f.Nome));
            }

            cmbFornecedor.SelectedIndex = 0;
        }

        private void ActualizarTotal()
        {
            if (int.TryParse(txtQuantidade.Text, out int qtd) &&
                Validador.ParseDecimal(txtPreco.Text, out decimal preco))
            {
                lblTotal.Text = "Total: " + Formatador.Moeda(qtd * preco);
            }
        }

        private class ItemProduto
        {
            public Produto Produto { get; set; }

            public ItemProduto(Produto produto)
            {
                Produto = produto;
            }

            public override string ToString()
            {
                if (Produto.Id == 0) return Produto.Nome;
                return "[" + Produto.CodigoBarras + "] " + Produto.Nome + " - Stock: " + Produto.QuantidadeActual;
            }
        }

        private class ItemFornecedor
        {
            public int    Id   { get; set; }
            public string Nome { get; set; }

            public ItemFornecedor(int id, string nome)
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
