namespace SCSS_MERCADO.Vistas
{
    partial class FrmMovimentacao
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label    lblTitulo;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblProduto;
        private System.Windows.Forms.ComboBox cmbProduto;
        private System.Windows.Forms.Label    lblStockActual;
        private System.Windows.Forms.Label    lblQuantidade;
        private System.Windows.Forms.TextBox  txtQuantidade;
        private System.Windows.Forms.Label    lblPreco;
        private System.Windows.Forms.TextBox  txtPreco;
        private System.Windows.Forms.Label    lblFornecedor;
        private System.Windows.Forms.ComboBox cmbFornecedor;
        private System.Windows.Forms.Label    lblFactura;
        private System.Windows.Forms.TextBox  txtFactura;
        private System.Windows.Forms.Label    lblObservacoes;
        private System.Windows.Forms.TextBox  txtObservacoes;
        private System.Windows.Forms.Label    lblTotal;
        private System.Windows.Forms.Panel    pnlBotoes;
        private System.Windows.Forms.Button   btnConfirmar;
        private System.Windows.Forms.Button   btnCancelar;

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
            lblTitulo = new Label();
            grpDados = new GroupBox();
            lblProduto = new Label();
            cmbProduto = new ComboBox();
            lblStockActual = new Label();
            lblQuantidade = new Label();
            txtQuantidade = new TextBox();
            lblPreco = new Label();
            txtPreco = new TextBox();
            lblFornecedor = new Label();
            cmbFornecedor = new ComboBox();
            lblFactura = new Label();
            txtFactura = new TextBox();
            lblObservacoes = new Label();
            txtObservacoes = new TextBox();
            lblTotal = new Label();
            pnlBotoes = new Panel();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            grpDados.SuspendLayout();
            pnlBotoes.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = SystemColors.ButtonFace;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(488, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "MOVIMENTACAO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDados
            // 
            grpDados.Controls.Add(lblProduto);
            grpDados.Controls.Add(cmbProduto);
            grpDados.Controls.Add(lblStockActual);
            grpDados.Controls.Add(lblQuantidade);
            grpDados.Controls.Add(txtQuantidade);
            grpDados.Controls.Add(lblPreco);
            grpDados.Controls.Add(txtPreco);
            grpDados.Controls.Add(lblFornecedor);
            grpDados.Controls.Add(cmbFornecedor);
            grpDados.Controls.Add(lblFactura);
            grpDados.Controls.Add(txtFactura);
            grpDados.Controls.Add(lblObservacoes);
            grpDados.Controls.Add(txtObservacoes);
            grpDados.Controls.Add(lblTotal);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 54);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(464, 380);
            grpDados.TabIndex = 1;
            grpDados.TabStop = false;
            grpDados.Text = "Dados da Movimentacao";
            // 
            // lblProduto
            // 
            lblProduto.Font = new Font("Segoe UI", 9F);
            lblProduto.Location = new Point(10, 28);
            lblProduto.Name = "lblProduto";
            lblProduto.Size = new Size(140, 20);
            lblProduto.TabIndex = 0;
            lblProduto.Text = "Produto: *";
            // 
            // cmbProduto
            // 
            cmbProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduto.Font = new Font("Segoe UI", 9F);
            cmbProduto.Location = new Point(155, 26);
            cmbProduto.Name = "cmbProduto";
            cmbProduto.Size = new Size(294, 23);
            cmbProduto.TabIndex = 1;
            cmbProduto.SelectedIndexChanged += cmbProduto_SelectedIndexChanged;
            // 
            // lblStockActual
            // 
            lblStockActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockActual.ForeColor = Color.Black;
            lblStockActual.Location = new Point(155, 54);
            lblStockActual.Name = "lblStockActual";
            lblStockActual.Size = new Size(294, 20);
            lblStockActual.TabIndex = 2;
            lblStockActual.Text = "Stock actual: ";
            // 
            // lblQuantidade
            // 
            lblQuantidade.Font = new Font("Segoe UI", 9F);
            lblQuantidade.Location = new Point(10, 84);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(140, 20);
            lblQuantidade.TabIndex = 3;
            lblQuantidade.Text = "Quantidade: *";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Font = new Font("Segoe UI", 9F);
            txtQuantidade.Location = new Point(155, 82);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.PlaceholderText = "Ex: 10";
            txtQuantidade.Size = new Size(100, 23);
            txtQuantidade.TabIndex = 4;
            txtQuantidade.TextChanged += txtQuantidade_TextChanged;
            // 
            // lblPreco
            // 
            lblPreco.Font = new Font("Segoe UI", 9F);
            lblPreco.Location = new Point(10, 122);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(140, 20);
            lblPreco.TabIndex = 5;
            lblPreco.Text = "Preco Unit. (Kz):";
            // 
            // txtPreco
            // 
            txtPreco.Font = new Font("Segoe UI", 9F);
            txtPreco.Location = new Point(155, 120);
            txtPreco.Name = "txtPreco";
            txtPreco.PlaceholderText = "0,00";
            txtPreco.Size = new Size(120, 23);
            txtPreco.TabIndex = 6;
            txtPreco.TextChanged += txtPreco_TextChanged;
            // 
            // lblFornecedor
            // 
            lblFornecedor.Font = new Font("Segoe UI", 9F);
            lblFornecedor.Location = new Point(10, 160);
            lblFornecedor.Name = "lblFornecedor";
            lblFornecedor.Size = new Size(140, 20);
            lblFornecedor.TabIndex = 7;
            lblFornecedor.Text = "Fornecedor:";
            // 
            // cmbFornecedor
            // 
            cmbFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFornecedor.Font = new Font("Segoe UI", 9F);
            cmbFornecedor.Location = new Point(155, 158);
            cmbFornecedor.Name = "cmbFornecedor";
            cmbFornecedor.Size = new Size(294, 23);
            cmbFornecedor.TabIndex = 8;
            // 
            // lblFactura
            // 
            lblFactura.Font = new Font("Segoe UI", 9F);
            lblFactura.Location = new Point(10, 198);
            lblFactura.Name = "lblFactura";
            lblFactura.Size = new Size(140, 20);
            lblFactura.TabIndex = 9;
            lblFactura.Text = "No Factura:";
            // 
            // txtFactura
            // 
            txtFactura.Font = new Font("Segoe UI", 9F);
            txtFactura.Location = new Point(155, 196);
            txtFactura.Name = "txtFactura";
            txtFactura.PlaceholderText = "FAC-001";
            txtFactura.Size = new Size(160, 23);
            txtFactura.TabIndex = 10;
            // 
            // lblObservacoes
            // 
            lblObservacoes.Font = new Font("Segoe UI", 9F);
            lblObservacoes.Location = new Point(10, 236);
            lblObservacoes.Name = "lblObservacoes";
            lblObservacoes.Size = new Size(140, 20);
            lblObservacoes.TabIndex = 11;
            lblObservacoes.Text = "Observações:";
            // 
            // txtObservacoes
            // 
            txtObservacoes.Font = new Font("Segoe UI", 9F);
            txtObservacoes.Location = new Point(155, 234);
            txtObservacoes.Multiline = true;
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.ScrollBars = ScrollBars.Vertical;
            txtObservacoes.Size = new Size(294, 60);
            txtObservacoes.TabIndex = 12;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(0, 84, 166);
            lblTotal.Location = new Point(10, 308);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(440, 28);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "Total: ";
            // 
            // pnlBotoes
            // 
            pnlBotoes.BackColor = Color.FromArgb(245, 247, 250);
            pnlBotoes.Controls.Add(btnConfirmar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Location = new Point(0, 436);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(488, 52);
            pnlBotoes.TabIndex = 2;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.FromArgb(0, 123, 255);
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(258, 11);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(110, 30);
            btnConfirmar.TabIndex = 0;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(376, 11);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmMovimentacao
            // 
            AcceptButton = btnConfirmar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(488, 488);
            Controls.Add(lblTitulo);
            Controls.Add(grpDados);
            Controls.Add(pnlBotoes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMovimentacao";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Movimentacao de Stock";
            Load += FrmMovimentacao_Load;
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
