namespace SCSS_MERCADO
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // MenuStrip
        private System.Windows.Forms.MenuStrip        menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuProdutos;
        private System.Windows.Forms.ToolStripMenuItem   mnuListaProdutos;
        private System.Windows.Forms.ToolStripMenuItem   mnuNovoProduto;
        private System.Windows.Forms.ToolStripSeparator  mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem   mnuEntradaStock;
        private System.Windows.Forms.ToolStripMenuItem   mnuSaidaStock;
        private System.Windows.Forms.ToolStripMenuItem mnuCadastros;
        private System.Windows.Forms.ToolStripMenuItem   mnuCategorias;
        private System.Windows.Forms.ToolStripMenuItem   mnuFornecedores;
        private System.Windows.Forms.ToolStripMenuItem mnuMovimentacoes;
        private System.Windows.Forms.ToolStripMenuItem   mnuHistorico;
        private System.Windows.Forms.ToolStripMenuItem mnuRelatorios;
        private System.Windows.Forms.ToolStripMenuItem   mnuRelatorioRuptura;
        private System.Windows.Forms.ToolStripMenuItem   mnuValorInventario;
        private System.Windows.Forms.ToolStripMenuItem mnuUtilizadores;
        private System.Windows.Forms.ToolStripMenuItem mnuSistema;
        private System.Windows.Forms.ToolStripMenuItem   mnuSobre;
        private System.Windows.Forms.ToolStripSeparator  mnuSep2;
        private System.Windows.Forms.ToolStripMenuItem   mnuSair;

        // StatusStrip
        private System.Windows.Forms.StatusStrip          statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUtilizador;
        private System.Windows.Forms.ToolStripStatusLabel lblAlertas;
        private System.Windows.Forms.ToolStripStatusLabel lblSpring;
        private System.Windows.Forms.ToolStripStatusLabel lblHora;

        // Header
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTituloApp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            menuStrip1 = new MenuStrip();
            arquivosToolStripMenuItem = new ToolStripMenuItem();
            novToolStripMenuItem = new ToolStripMenuItem();
            novoProdutoArquivo = new ToolStripMenuItem();
            categoriasArquivo = new ToolStripMenuItem();
            fornecedoresArquivo = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            mnuProdutos = new ToolStripMenuItem();
            mnuListaProdutos = new ToolStripMenuItem();
            mnuNovoProduto = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuEntradaStock = new ToolStripMenuItem();
            mnuSaidaStock = new ToolStripMenuItem();
            mnuCadastros = new ToolStripMenuItem();
            mnuCategorias = new ToolStripMenuItem();
            mnuFornecedores = new ToolStripMenuItem();
            mnuMovimentacoes = new ToolStripMenuItem();
            mnuHistorico = new ToolStripMenuItem();
            mnuRelatorios = new ToolStripMenuItem();
            mnuRelatorioRuptura = new ToolStripMenuItem();
            mnuValorInventario = new ToolStripMenuItem();
            mnuUtilizadores = new ToolStripMenuItem();
            mnuSistema = new ToolStripMenuItem();
            mnuSobre = new ToolStripMenuItem();
            mnuSep2 = new ToolStripSeparator();
            mnuSair = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblUtilizador = new ToolStripStatusLabel();
            lblAlertas = new ToolStripStatusLabel();
            lblSpring = new ToolStripStatusLabel();
            lblHora = new ToolStripStatusLabel();
            pnlHeader = new Panel();
            lblTituloApp = new Label();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.SteelBlue;
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Items.AddRange(new ToolStripItem[] { arquivosToolStripMenuItem, mnuProdutos, mnuCadastros, mnuMovimentacoes, mnuRelatorios, mnuUtilizadores, mnuSistema });
            menuStrip1.Location = new Point(0, 56);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1280, 24);
            menuStrip1.TabIndex = 0;
            // 
            // arquivosToolStripMenuItem
            // 
            arquivosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novToolStripMenuItem, sairToolStripMenuItem });
            arquivosToolStripMenuItem.Name = "arquivosToolStripMenuItem";
            arquivosToolStripMenuItem.Size = new Size(66, 20);
            arquivosToolStripMenuItem.Text = "Arquivos";
            // 
            // novToolStripMenuItem
            // 
            novToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoProdutoArquivo, categoriasArquivo, fornecedoresArquivo });
            novToolStripMenuItem.Image = (Image)resources.GetObject("novToolStripMenuItem.Image");
            novToolStripMenuItem.Name = "novToolStripMenuItem";
            novToolStripMenuItem.Size = new Size(180, 22);
            novToolStripMenuItem.Text = "Novo";
            // 
            // novoProdutoArquivo
            // 
            novoProdutoArquivo.Image = (Image)resources.GetObject("novoProdutoArquivo.Image");
            novoProdutoArquivo.Name = "novoProdutoArquivo";
            novoProdutoArquivo.Size = new Size(145, 22);
            novoProdutoArquivo.Text = "Produtos";
            novoProdutoArquivo.Click += novoProdutoToolStripMenuItem_Click;
            // 
            // categoriasArquivo
            // 
            categoriasArquivo.Image = (Image)resources.GetObject("categoriasArquivo.Image");
            categoriasArquivo.Name = "categoriasArquivo";
            categoriasArquivo.Size = new Size(180, 22);
            categoriasArquivo.Text = "Categorias";
            categoriasArquivo.Click += categoriasToolStripMenuItem_Click;
            // 
            // fornecedoresArquivo
            // 
            fornecedoresArquivo.Image = (Image)resources.GetObject("fornecedoresArquivo.Image");
            fornecedoresArquivo.Name = "fornecedoresArquivo";
            fornecedoresArquivo.Size = new Size(180, 22);
            fornecedoresArquivo.Text = "Fornecedores";
            fornecedoresArquivo.Click += fornecedoresToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Image = (Image)resources.GetObject("sairToolStripMenuItem.Image");
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(180, 22);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // mnuProdutos
            // 
            mnuProdutos.DropDownItems.AddRange(new ToolStripItem[] { mnuListaProdutos, mnuNovoProduto, mnuSep1, mnuEntradaStock, mnuSaidaStock });
            mnuProdutos.ForeColor = Color.White;
            mnuProdutos.Name = "mnuProdutos";
            mnuProdutos.Size = new Size(67, 20);
            mnuProdutos.Text = "Produtos";
            // 
            // mnuListaProdutos
            // 
            mnuListaProdutos.Image = (Image)resources.GetObject("mnuListaProdutos.Image");
            mnuListaProdutos.Name = "mnuListaProdutos";
            mnuListaProdutos.Size = new Size(180, 22);
            mnuListaProdutos.Text = "Lista de Produtos";
            mnuListaProdutos.Click += mnuListaProdutos_Click;
            // 
            // mnuNovoProduto
            // 
            mnuNovoProduto.Image = (Image)resources.GetObject("mnuNovoProduto.Image");
            mnuNovoProduto.Name = "mnuNovoProduto";
            mnuNovoProduto.Size = new Size(180, 22);
            mnuNovoProduto.Text = "Novo Produto";
            mnuNovoProduto.Click += mnuNovoProduto_Click;
            // 
            // mnuSep1
            // 
            mnuSep1.Name = "mnuSep1";
            mnuSep1.Size = new Size(177, 6);
            // 
            // mnuEntradaStock
            // 
            mnuEntradaStock.Image = (Image)resources.GetObject("mnuEntradaStock.Image");
            mnuEntradaStock.Name = "mnuEntradaStock";
            mnuEntradaStock.Size = new Size(180, 22);
            mnuEntradaStock.Text = "Entrada de Stock";
            mnuEntradaStock.Click += mnuEntradaStock_Click;
            // 
            // mnuSaidaStock
            // 
            mnuSaidaStock.Image = (Image)resources.GetObject("mnuSaidaStock.Image");
            mnuSaidaStock.Name = "mnuSaidaStock";
            mnuSaidaStock.Size = new Size(180, 22);
            mnuSaidaStock.Text = "Saida de Stock";
            mnuSaidaStock.Click += mnuSaidaStock_Click;
            // 
            // mnuCadastros
            // 
            mnuCadastros.DropDownItems.AddRange(new ToolStripItem[] { mnuCategorias, mnuFornecedores });
            mnuCadastros.ForeColor = Color.White;
            mnuCadastros.Name = "mnuCadastros";
            mnuCadastros.Size = new Size(71, 20);
            mnuCadastros.Text = "Cadastros";
            // 
            // mnuCategorias
            // 
            mnuCategorias.Image = (Image)resources.GetObject("mnuCategorias.Image");
            mnuCategorias.Name = "mnuCategorias";
            mnuCategorias.Size = new Size(145, 22);
            mnuCategorias.Text = "Categorias";
            mnuCategorias.Click += mnuCategorias_Click;
            // 
            // mnuFornecedores
            // 
            mnuFornecedores.Image = (Image)resources.GetObject("mnuFornecedores.Image");
            mnuFornecedores.Name = "mnuFornecedores";
            mnuFornecedores.Size = new Size(145, 22);
            mnuFornecedores.Text = "Fornecedores";
            mnuFornecedores.Click += mnuFornecedores_Click;
            // 
            // mnuMovimentacoes
            // 
            mnuMovimentacoes.DropDownItems.AddRange(new ToolStripItem[] { mnuHistorico });
            mnuMovimentacoes.ForeColor = Color.White;
            mnuMovimentacoes.Name = "mnuMovimentacoes";
            mnuMovimentacoes.Size = new Size(104, 20);
            mnuMovimentacoes.Text = "Movimentações";
            // 
            // mnuHistorico
            // 
            mnuHistorico.Image = (Image)resources.GetObject("mnuHistorico.Image");
            mnuHistorico.Name = "mnuHistorico";
            mnuHistorico.Size = new Size(226, 22);
            mnuHistorico.Text = "Historico de Movimentações";
            mnuHistorico.Click += mnuHistorico_Click;
            // 
            // mnuRelatorios
            // 
            mnuRelatorios.DropDownItems.AddRange(new ToolStripItem[] { mnuRelatorioRuptura, mnuValorInventario });
            mnuRelatorios.ForeColor = Color.White;
            mnuRelatorios.Name = "mnuRelatorios";
            mnuRelatorios.Size = new Size(71, 20);
            mnuRelatorios.Text = "Relatórios";
            // 
            // mnuRelatorioRuptura
            // 
            mnuRelatorioRuptura.Image = (Image)resources.GetObject("mnuRelatorioRuptura.Image");
            mnuRelatorioRuptura.Name = "mnuRelatorioRuptura";
            mnuRelatorioRuptura.Size = new Size(187, 22);
            mnuRelatorioRuptura.Text = "Produtos em Ruptura";
            mnuRelatorioRuptura.Click += mnuRelatorioRuptura_Click;
            // 
            // mnuValorInventario
            // 
            mnuValorInventario.Image = (Image)resources.GetObject("mnuValorInventario.Image");
            mnuValorInventario.Name = "mnuValorInventario";
            mnuValorInventario.Size = new Size(187, 22);
            mnuValorInventario.Text = "Valor do Inventario";
            mnuValorInventario.Click += mnuValorInventario_Click;
            // 
            // mnuUtilizadores
            // 
            mnuUtilizadores.ForeColor = Color.White;
            mnuUtilizadores.Name = "mnuUtilizadores";
            mnuUtilizadores.Size = new Size(108, 20);
            mnuUtilizadores.Text = "Gerir Utilizadores";
            mnuUtilizadores.Click += mnuUtilizadores_Click;
            // 
            // mnuSistema
            // 
            mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuSobre, mnuSep2, mnuSair });
            mnuSistema.ForeColor = Color.White;
            mnuSistema.Name = "mnuSistema";
            mnuSistema.Size = new Size(60, 20);
            mnuSistema.Text = "Sistema";
            // 
            // mnuSobre
            // 
            mnuSobre.Image = (Image)resources.GetObject("mnuSobre.Image");
            mnuSobre.Name = "mnuSobre";
            mnuSobre.Size = new Size(104, 22);
            mnuSobre.Text = "Sobre";
            mnuSobre.Click += mnuSobre_Click;
            // 
            // mnuSep2
            // 
            mnuSep2.Name = "mnuSep2";
            mnuSep2.Size = new Size(101, 6);
            // 
            // mnuSair
            // 
            mnuSair.Image = (Image)resources.GetObject("mnuSair.Image");
            mnuSair.Name = "mnuSair";
            mnuSair.Size = new Size(104, 22);
            mnuSair.Text = "Sair";
            mnuSair.Click += mnuSair_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(64, 64, 64);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblUtilizador, lblAlertas, lblSpring, lblHora });
            statusStrip1.Location = new Point(0, 727);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1280, 22);
            statusStrip1.TabIndex = 2;
            // 
            // lblUtilizador
            // 
            lblUtilizador.ForeColor = Color.White;
            lblUtilizador.Name = "lblUtilizador";
            lblUtilizador.Size = new Size(81, 17);
            lblUtilizador.Text = "  Utilizador: —";
            // 
            // lblAlertas
            // 
            lblAlertas.ForeColor = Color.LightGreen;
            lblAlertas.Name = "lblAlertas";
            lblAlertas.Size = new Size(76, 17);
            lblAlertas.Text = "  A carregar...";
            // 
            // lblSpring
            // 
            lblSpring.ActiveLinkColor = Color.Navy;
            lblSpring.LinkColor = Color.FromArgb(0, 0, 255);
            lblSpring.Name = "lblSpring";
            lblSpring.Size = new Size(1010, 17);
            lblSpring.Spring = true;
            // 
            // lblHora
            // 
            lblHora.ActiveLinkColor = Color.Navy;
            lblHora.ForeColor = Color.LightGray;
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(98, 17);
            lblHora.Text = "  --/--/----  --:--  ";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 84, 166);
            pnlHeader.Controls.Add(lblTituloApp);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1280, 56);
            pnlHeader.TabIndex = 1;
            // 
            // lblTituloApp
            // 
            lblTituloApp.BackColor = Color.LightSlateGray;
            lblTituloApp.Dock = DockStyle.Fill;
            lblTituloApp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.White;
            lblTituloApp.Location = new Point(0, 0);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(1280, 56);
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "  SCS - SISTEMA DE CONTROLO DE STOCK | SUPER MERCADO";
            lblTituloApp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 749);
            Controls.Add(menuStrip1);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(900, 600);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCS - Sistema de Controlo de Stock";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolStripMenuItem arquivosToolStripMenuItem;
        private ToolStripMenuItem novToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem novoProdutoArquivo;
        private ToolStripMenuItem categoriasArquivo;
        private ToolStripMenuItem fornecedoresArquivo;
    }
}
