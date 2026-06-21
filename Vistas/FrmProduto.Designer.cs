namespace SCSS_MERCADO.Vistas
{
    partial class FrmProduto
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblCodigo;
        private System.Windows.Forms.TextBox  txtCodigo;
        private System.Windows.Forms.Label    lblNome;
        private System.Windows.Forms.TextBox  txtNome;
        private System.Windows.Forms.Label    lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label    lblCusto;
        private System.Windows.Forms.TextBox  txtCusto;
        private System.Windows.Forms.Label    lblVenda;
        private System.Windows.Forms.TextBox  txtVenda;
        private System.Windows.Forms.Label    lblStockMin;
        private System.Windows.Forms.TextBox  txtStockMin;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Label    lblMargem;
        private System.Windows.Forms.Panel    pnlBotoes;
        private System.Windows.Forms.Button   btnGuardar;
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
            grpDados = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            lblCusto = new Label();
            txtCusto = new TextBox();
            lblVenda = new Label();
            txtVenda = new TextBox();
            lblMargem = new Label();
            lblStockMin = new Label();
            txtStockMin = new TextBox();
            chkAtivo = new CheckBox();
            pnlBotoes = new Panel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            grpDados.SuspendLayout();
            pnlBotoes.SuspendLayout();
            SuspendLayout();
            // 
            // grpDados
            // 
            grpDados.Controls.Add(lblCodigo);
            grpDados.Controls.Add(txtCodigo);
            grpDados.Controls.Add(lblNome);
            grpDados.Controls.Add(txtNome);
            grpDados.Controls.Add(lblCategoria);
            grpDados.Controls.Add(cmbCategoria);
            grpDados.Controls.Add(lblCusto);
            grpDados.Controls.Add(txtCusto);
            grpDados.Controls.Add(lblVenda);
            grpDados.Controls.Add(txtVenda);
            grpDados.Controls.Add(lblMargem);
            grpDados.Controls.Add(lblStockMin);
            grpDados.Controls.Add(txtStockMin);
            grpDados.Controls.Add(chkAtivo);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(462, 340);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados do Produto";
            // 
            // lblCodigo
            // 
            lblCodigo.Font = new Font("Segoe UI", 9F);
            lblCodigo.Location = new Point(10, 30);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(140, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo de Barras:";
            // 
            // txtCodigo
            // 
            txtCodigo.Font = new Font("Segoe UI", 9F);
            txtCodigo.Location = new Point(155, 28);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PlaceholderText = "PROD (opcional)";
            txtCodigo.Size = new Size(293, 23);
            txtCodigo.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Segoe UI", 9F);
            lblNome.Location = new Point(10, 66);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(140, 20);
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome do Produto: *";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 9F);
            txtNome.Location = new Point(155, 64);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome do produto";
            txtNome.Size = new Size(293, 23);
            txtNome.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.Font = new Font("Segoe UI", 9F);
            lblCategoria.Location = new Point(10, 102);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(140, 20);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoria: *";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 9F);
            cmbCategoria.Location = new Point(155, 100);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(293, 23);
            cmbCategoria.TabIndex = 5;
            // 
            // lblCusto
            // 
            lblCusto.Font = new Font("Segoe UI", 9F);
            lblCusto.Location = new Point(10, 138);
            lblCusto.Name = "lblCusto";
            lblCusto.Size = new Size(140, 20);
            lblCusto.TabIndex = 6;
            lblCusto.Text = "Preco Custo (Kz): *";
            // 
            // txtCusto
            // 
            txtCusto.Font = new Font("Segoe UI", 9F);
            txtCusto.Location = new Point(155, 136);
            txtCusto.Name = "txtCusto";
            txtCusto.PlaceholderText = "0,00";
            txtCusto.Size = new Size(120, 23);
            txtCusto.TabIndex = 7;
            txtCusto.Leave += txtCusto_Leave;
            // 
            // lblVenda
            // 
            lblVenda.Font = new Font("Segoe UI", 9F);
            lblVenda.Location = new Point(10, 174);
            lblVenda.Name = "lblVenda";
            lblVenda.Size = new Size(140, 20);
            lblVenda.TabIndex = 8;
            lblVenda.Text = "Preco Venda (Kz): *";
            // 
            // txtVenda
            // 
            txtVenda.Font = new Font("Segoe UI", 9F);
            txtVenda.Location = new Point(155, 172);
            txtVenda.Name = "txtVenda";
            txtVenda.PlaceholderText = "0,00";
            txtVenda.Size = new Size(120, 23);
            txtVenda.TabIndex = 9;
            txtVenda.Leave += txtVenda_Leave;
            // 
            // lblMargem
            // 
            lblMargem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMargem.ForeColor = Color.DarkGreen;
            lblMargem.Location = new Point(282, 175);
            lblMargem.Name = "lblMargem";
            lblMargem.Size = new Size(170, 20);
            lblMargem.TabIndex = 10;
            lblMargem.Text = "Margem: ";
            // 
            // lblStockMin
            // 
            lblStockMin.Font = new Font("Segoe UI", 9F);
            lblStockMin.Location = new Point(10, 210);
            lblStockMin.Name = "lblStockMin";
            lblStockMin.Size = new Size(140, 20);
            lblStockMin.TabIndex = 11;
            lblStockMin.Text = "Stock Minimo:";
            // 
            // txtStockMin
            // 
            txtStockMin.Font = new Font("Segoe UI", 9F);
            txtStockMin.Location = new Point(155, 208);
            txtStockMin.Name = "txtStockMin";
            txtStockMin.PlaceholderText = "5";
            txtStockMin.Size = new Size(80, 23);
            txtStockMin.TabIndex = 12;
            txtStockMin.Text = "5";
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Font = new Font("Segoe UI", 9F);
            chkAtivo.Location = new Point(155, 244);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(106, 19);
            chkAtivo.TabIndex = 13;
            chkAtivo.Text = "Produto Activo";
            // 
            // pnlBotoes
            // 
            pnlBotoes.BackColor = Color.FromArgb(245, 247, 250);
            pnlBotoes.Controls.Add(btnGuardar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Location = new Point(0, 366);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(488, 52);
            pnlBotoes.TabIndex = 1;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 123, 255);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(268, 11);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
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
            // FrmProduto
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(488, 418);
            Controls.Add(grpDados);
            Controls.Add(pnlBotoes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmProduto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Produto";
            Load += FrmEditarProduto_Load;
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
