namespace SCSS_MERCADO.Vistas
{
    partial class FrmListaProdutos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Label        lblPesquisa;
        private System.Windows.Forms.TextBox      txtPesquisa;
        private System.Windows.Forms.Button       btnNovo;
        private System.Windows.Forms.Button       btnEditar;
        private System.Windows.Forms.Button       btnEliminar;
        private System.Windows.Forms.Button       btnEntrada;
        private System.Windows.Forms.Button       btnSaida;
        private System.Windows.Forms.Button       btnActualizar;
        private System.Windows.Forms.DataGridView dgvProdutos;
        private System.Windows.Forms.Panel        pnlRodape;
        private System.Windows.Forms.Label        lblInfo;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlTopo = new Panel();
            lblPesquisa = new Label();
            txtPesquisa = new TextBox();
            btnNovo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnEntrada = new Button();
            btnSaida = new Button();
            btnActualizar = new Button();
            dgvProdutos = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            pnlRodape = new Panel();
            lblInfo = new Label();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(245, 247, 250);
            pnlTopo.Controls.Add(lblPesquisa);
            pnlTopo.Controls.Add(txtPesquisa);
            pnlTopo.Controls.Add(btnNovo);
            pnlTopo.Controls.Add(btnEditar);
            pnlTopo.Controls.Add(btnEliminar);
            pnlTopo.Controls.Add(btnEntrada);
            pnlTopo.Controls.Add(btnSaida);
            pnlTopo.Controls.Add(btnActualizar);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(980, 50);
            pnlTopo.TabIndex = 1;
            // 
            // lblPesquisa
            // 
            lblPesquisa.AutoSize = true;
            lblPesquisa.Font = new Font("Segoe UI", 9F);
            lblPesquisa.Location = new Point(8, 16);
            lblPesquisa.Name = "lblPesquisa";
            lblPesquisa.Size = new Size(60, 15);
            lblPesquisa.TabIndex = 0;
            lblPesquisa.Text = "Pesquisar:";
            // 
            // txtPesquisa
            // 
            txtPesquisa.Font = new Font("Segoe UI", 9F);
            txtPesquisa.Location = new Point(78, 12);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.PlaceholderText = "Nome ou codigo de barras...";
            txtPesquisa.Size = new Size(220, 23);
            txtPesquisa.TabIndex = 1;
            txtPesquisa.TextChanged += txtPesquisa_TextChanged;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = Color.FromArgb(0, 123, 255);
            btnNovo.Cursor = Cursors.Hand;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 8F);
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(310, 11);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(80, 28);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(40, 167, 69);
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 8F);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(396, 11);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(80, 28);
            btnEditar.TabIndex = 3;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(128, 128, 255);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 8F);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(482, 11);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(80, 28);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEntrada
            // 
            btnEntrada.BackColor = Color.FromArgb(23, 162, 184);
            btnEntrada.Cursor = Cursors.Hand;
            btnEntrada.FlatAppearance.BorderSize = 0;
            btnEntrada.FlatStyle = FlatStyle.Flat;
            btnEntrada.Font = new Font("Segoe UI", 8F);
            btnEntrada.ForeColor = Color.White;
            btnEntrada.Location = new Point(574, 11);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(80, 28);
            btnEntrada.TabIndex = 5;
            btnEntrada.Text = "Entrada";
            btnEntrada.UseVisualStyleBackColor = false;
            btnEntrada.Click += btnEntrada_Click;
            // 
            // btnSaida
            // 
            btnSaida.BackColor = Color.FromArgb(255, 140, 0);
            btnSaida.Cursor = Cursors.Hand;
            btnSaida.FlatAppearance.BorderSize = 0;
            btnSaida.FlatStyle = FlatStyle.Flat;
            btnSaida.Font = new Font("Segoe UI", 8F);
            btnSaida.ForeColor = Color.White;
            btnSaida.Location = new Point(660, 11);
            btnSaida.Name = "btnSaida";
            btnSaida.Size = new Size(80, 28);
            btnSaida.TabIndex = 6;
            btnSaida.Text = "Saida";
            btnSaida.UseVisualStyleBackColor = false;
            btnSaida.Click += btnSaida_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(108, 117, 125);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 8F);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(746, 11);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(90, 28);
            btnActualizar.TabIndex = 7;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.BackgroundColor = Color.White;
            dgvProdutos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 84, 166);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProdutos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProdutos.ColumnHeadersHeight = 30;
            dgvProdutos.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9 });
            dgvProdutos.Dock = DockStyle.Fill;
            dgvProdutos.EnableHeadersVisualStyles = false;
            dgvProdutos.Font = new Font("Segoe UI", 9F);
            dgvProdutos.GridColor = Color.FromArgb(220, 220, 220);
            dgvProdutos.Location = new Point(0, 50);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.RowTemplate.Height = 26;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(980, 482);
            dgvProdutos.TabIndex = 0;
            dgvProdutos.CellDoubleClick += dgvProdutos_CellDoubleClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Cod. Barras";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Nome do Produto";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Categoria";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Preco Custo";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Preco Venda";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Stock";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Minimo";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Estado";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Controls.Add(lblInfo);
            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Location = new Point(0, 532);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(980, 28);
            pnlRodape.TabIndex = 2;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Location = new Point(0, 0);
            lblInfo.Name = "lblInfo";
            lblInfo.Padding = new Padding(6, 0, 0, 0);
            lblInfo.Size = new Size(980, 28);
            lblInfo.TabIndex = 0;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmListaProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 560);
            Controls.Add(dgvProdutos);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name = "FrmListaProdutos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lista de Produtos";
            WindowState = FormWindowState.Maximized;
            Load += FrmListaProdutos_Load;
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    }
}
