namespace SCSS_MERCADO.Vistas
{
    partial class FrmValorInventario
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Label        lblTitulo;
        private System.Windows.Forms.Button       btnActualizar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.Panel        pnlRodape;
        private System.Windows.Forms.Label        lblTotalCusto;
        private System.Windows.Forms.Label        lblTotalVenda;
        private System.Windows.Forms.Label        lblTotalMargem;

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
            lblTitulo = new Label();
            btnActualizar = new Button();
            dgvInventario = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            pnlRodape = new Panel();
            lblTotalCusto = new Label();
            lblTotalVenda = new Label();
            lblTotalMargem = new Label();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(0, 84, 166);
            pnlTopo.Controls.Add(lblTitulo);
            pnlTopo.Controls.Add(btnActualizar);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(1000, 46);
            pnlTopo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(10, 0, 0, 0);
            lblTitulo.Size = new Size(880, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "VALOR DO INVENTARIO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.White;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Dock = DockStyle.Right;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.FromArgb(0, 84, 166);
            btnActualizar.Location = new Point(880, 0);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 46);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // dgvInventario
            // 
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.AllowUserToDeleteRows = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.BackgroundColor = Color.White;
            dgvInventario.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 84, 166);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInventario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventario.ColumnHeadersHeight = 30;
            dgvInventario.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvInventario.Dock = DockStyle.Fill;
            dgvInventario.EnableHeadersVisualStyles = false;
            dgvInventario.Font = new Font("Segoe UI", 9F);
            dgvInventario.Location = new Point(0, 46);
            dgvInventario.MultiSelect = false;
            dgvInventario.Name = "dgvInventario";
            dgvInventario.ReadOnly = true;
            dgvInventario.RowHeadersVisible = false;
            dgvInventario.RowTemplate.Height = 26;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.Size = new Size(1000, 476);
            dgvInventario.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Produto";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Categoria";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Qtd";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Preco Custo";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Total Custo";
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
            dataGridViewTextBoxColumn7.HeaderText = "Total Venda";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Margem Unit.";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(230, 240, 255);
            pnlRodape.Controls.Add(lblTotalCusto);
            pnlRodape.Controls.Add(lblTotalVenda);
            pnlRodape.Controls.Add(lblTotalMargem);
            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Location = new Point(0, 522);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(1000, 38);
            pnlRodape.TabIndex = 2;
            // 
            // lblTotalCusto
            // 
            lblTotalCusto.AutoSize = true;
            lblTotalCusto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCusto.ForeColor = Color.DarkBlue;
            lblTotalCusto.Location = new Point(10, 10);
            lblTotalCusto.Name = "lblTotalCusto";
            lblTotalCusto.Size = new Size(91, 19);
            lblTotalCusto.TabIndex = 0;
            lblTotalCusto.Text = "Total Custo: ";
            // 
            // lblTotalVenda
            // 
            lblTotalVenda.AutoSize = true;
            lblTotalVenda.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalVenda.ForeColor = Color.DarkGreen;
            lblTotalVenda.Location = new Point(280, 10);
            lblTotalVenda.Name = "lblTotalVenda";
            lblTotalVenda.Size = new Size(95, 19);
            lblTotalVenda.TabIndex = 1;
            lblTotalVenda.Text = "Total Venda: ";
            // 
            // lblTotalMargem
            // 
            lblTotalMargem.AutoSize = true;
            lblTotalMargem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalMargem.ForeColor = Color.DarkGreen;
            lblTotalMargem.Location = new Point(560, 10);
            lblTotalMargem.Name = "lblTotalMargem";
            lblTotalMargem.Size = new Size(111, 19);
            lblTotalMargem.TabIndex = 2;
            lblTotalMargem.Text = "Margem Total: ";
            // 
            // FrmValorInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 560);
            Controls.Add(dgvInventario);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name = "FrmValorInventario";
            Text = "Valor do Inventario";
            Load += FrmValorInventario_Load;
            pnlTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            pnlRodape.ResumeLayout(false);
            pnlRodape.PerformLayout();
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
    }
}
