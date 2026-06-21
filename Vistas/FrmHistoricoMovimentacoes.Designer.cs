namespace SCSS_MERCADO.Vistas
{
    partial class FrmHistoricoMovimentacoes
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel            pnlTopo;
        private System.Windows.Forms.Label            lblDe;
        private System.Windows.Forms.DateTimePicker   dtpInicio;
        private System.Windows.Forms.Label            lblAte;
        private System.Windows.Forms.DateTimePicker   dtpFim;
        private System.Windows.Forms.Button           btnFiltrar;
        private System.Windows.Forms.Button           btnLimpar;
        private System.Windows.Forms.DataGridView     dgvMovimentacoes;
        private System.Windows.Forms.Panel            pnlRodape;
        private System.Windows.Forms.Label            lblInfo;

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
            components       = new System.ComponentModel.Container();
            pnlTopo          = new System.Windows.Forms.Panel();
            lblDe            = new System.Windows.Forms.Label();
            dtpInicio        = new System.Windows.Forms.DateTimePicker();
            lblAte           = new System.Windows.Forms.Label();
            dtpFim           = new System.Windows.Forms.DateTimePicker();
            btnFiltrar       = new System.Windows.Forms.Button();
            btnLimpar        = new System.Windows.Forms.Button();
            dgvMovimentacoes = new System.Windows.Forms.DataGridView();
            pnlRodape        = new System.Windows.Forms.Panel();
            lblInfo          = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)dgvMovimentacoes).BeginInit();
            pnlTopo.SuspendLayout();
            pnlRodape.SuspendLayout();
            SuspendLayout();

            // pnlTopo
            pnlTopo.BackColor = Color.FromArgb(245, 247, 250);
            pnlTopo.Dock      = DockStyle.Top;
            pnlTopo.Height    = 50;
            pnlTopo.Name      = "pnlTopo";

            lblDe.AutoSize = true;
            lblDe.Location = new Point(8, 16);
            lblDe.Font     = new Font("Segoe UI", 9F);
            lblDe.Name     = "lblDe";
            lblDe.Text     = "De:";

            dtpInicio.Format   = DateTimePickerFormat.Short;
            dtpInicio.Location = new Point(36, 12);
            dtpInicio.Size     = new Size(110, 23);
            dtpInicio.Name     = "dtpInicio";

            lblAte.AutoSize = true;
            lblAte.Location = new Point(158, 16);
            lblAte.Font     = new Font("Segoe UI", 9F);
            lblAte.Name     = "lblAte";
            lblAte.Text     = "Ate:";

            dtpFim.Format   = DateTimePickerFormat.Short;
            dtpFim.Location = new Point(190, 12);
            dtpFim.Size     = new Size(110, 23);
            dtpFim.Name     = "dtpFim";

            btnFiltrar.Location  = new Point(314, 11);
            btnFiltrar.Size      = new Size(80, 28);
            btnFiltrar.Font      = new Font("Segoe UI", 8F);
            btnFiltrar.BackColor = Color.FromArgb(0, 123, 255);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Cursor    = Cursors.Hand;
            btnFiltrar.Name      = "btnFiltrar";
            btnFiltrar.Text      = "Filtrar";
            btnFiltrar.Click    += btnFiltrar_Click;

            btnLimpar.Location  = new Point(402, 11);
            btnLimpar.Size      = new Size(80, 28);
            btnLimpar.Font      = new Font("Segoe UI", 8F);
            btnLimpar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.FlatAppearance.BorderSize = 0;
            btnLimpar.Cursor    = Cursors.Hand;
            btnLimpar.Name      = "btnLimpar";
            btnLimpar.Text      = "Limpar";
            btnLimpar.Click    += btnLimpar_Click;

            pnlTopo.Controls.Add(lblDe);
            pnlTopo.Controls.Add(dtpInicio);
            pnlTopo.Controls.Add(lblAte);
            pnlTopo.Controls.Add(dtpFim);
            pnlTopo.Controls.Add(btnFiltrar);
            pnlTopo.Controls.Add(btnLimpar);

            // dgvMovimentacoes
            dgvMovimentacoes.AllowUserToAddRows    = false;
            dgvMovimentacoes.AllowUserToDeleteRows = false;
            dgvMovimentacoes.ReadOnly              = true;
            dgvMovimentacoes.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimentacoes.MultiSelect           = false;
            dgvMovimentacoes.RowHeadersVisible     = false;
            dgvMovimentacoes.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimentacoes.BackgroundColor       = Color.White;
            dgvMovimentacoes.BorderStyle           = BorderStyle.None;
            dgvMovimentacoes.Dock                  = DockStyle.Fill;
            dgvMovimentacoes.Font                  = new Font("Segoe UI", 9F);
            dgvMovimentacoes.Name                  = "dgvMovimentacoes";
            dgvMovimentacoes.RowTemplate.Height    = 26;

            dgvMovimentacoes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 84, 166);
            dgvMovimentacoes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMovimentacoes.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvMovimentacoes.EnableHeadersVisualStyles               = false;
            dgvMovimentacoes.ColumnHeadersHeight                     = 30;

            dgvMovimentacoes.Columns.Add("colId",     "ID");
            dgvMovimentacoes.Columns.Add("colData",   "Data/Hora");
            dgvMovimentacoes.Columns.Add("colTipo",   "Tipo");
            dgvMovimentacoes.Columns.Add("colProd",   "Produto");
            dgvMovimentacoes.Columns.Add("colQtd",    "Qtd");
            dgvMovimentacoes.Columns.Add("colPreco",  "Preco Unit.");
            dgvMovimentacoes.Columns.Add("colTotal",  "Total");
            dgvMovimentacoes.Columns.Add("colForn",   "Fornecedor");
            dgvMovimentacoes.Columns.Add("colFact",   "Factura");
            dgvMovimentacoes.Columns.Add("colObs",    "Observacoes");

            dgvMovimentacoes.Columns["colId"].FillWeight    = 30;
            dgvMovimentacoes.Columns["colData"].FillWeight  = 100;
            dgvMovimentacoes.Columns["colTipo"].FillWeight  = 55;
            dgvMovimentacoes.Columns["colProd"].FillWeight  = 160;
            dgvMovimentacoes.Columns["colQtd"].FillWeight   = 40;
            dgvMovimentacoes.Columns["colPreco"].FillWeight = 75;
            dgvMovimentacoes.Columns["colTotal"].FillWeight = 80;
            dgvMovimentacoes.Columns["colForn"].FillWeight  = 100;
            dgvMovimentacoes.Columns["colFact"].FillWeight  = 70;
            dgvMovimentacoes.Columns["colObs"].FillWeight   = 80;

            // pnlRodape
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Dock      = DockStyle.Bottom;
            pnlRodape.Height    = 30;
            pnlRodape.Name      = "pnlRodape";

            lblInfo.Dock      = DockStyle.Fill;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.Padding   = new Padding(6, 0, 0, 0);
            lblInfo.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Name      = "lblInfo";
            pnlRodape.Controls.Add(lblInfo);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(1000, 560);
            Controls.Add(dgvMovimentacoes);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name  = "FrmHistoricoMovimentacoes";
            Text  = "Historico de Movimentacoes";
            Load += FrmHistoricoMovimentacoes_Load;

            ((System.ComponentModel.ISupportInitialize)dgvMovimentacoes).EndInit();
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
