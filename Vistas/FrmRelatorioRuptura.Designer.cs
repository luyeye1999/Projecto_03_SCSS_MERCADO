namespace SCSS_MERCADO.Vistas
{
    partial class FrmRelatorioRuptura
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Label        lblTitulo;
        private System.Windows.Forms.Button       btnActualizar;
        private System.Windows.Forms.DataGridView dgvRuptura;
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
            lblTitulo = new Label();
            btnActualizar = new Button();
            dgvRuptura = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            pnlRodape = new Panel();
            lblInfo = new Label();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRuptura).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(220, 53, 69);
            pnlTopo.Controls.Add(lblTitulo);
            pnlTopo.Controls.Add(btnActualizar);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(880, 46);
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
            lblTitulo.Size = new Size(766, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "RELATORIO DE RUPTURA DE STOCK";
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
            btnActualizar.ForeColor = Color.Black;
            btnActualizar.Location = new Point(766, 0);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(114, 46);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // dgvRuptura
            // 
            dgvRuptura.AllowUserToAddRows = false;
            dgvRuptura.AllowUserToDeleteRows = false;
            dgvRuptura.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRuptura.BackgroundColor = Color.White;
            dgvRuptura.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(180, 0, 0);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRuptura.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRuptura.ColumnHeadersHeight = 30;
            dgvRuptura.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvRuptura.Dock = DockStyle.Fill;
            dgvRuptura.EnableHeadersVisualStyles = false;
            dgvRuptura.Font = new Font("Segoe UI", 9F);
            dgvRuptura.Location = new Point(0, 46);
            dgvRuptura.MultiSelect = false;
            dgvRuptura.Name = "dgvRuptura";
            dgvRuptura.ReadOnly = true;
            dgvRuptura.RowHeadersVisible = false;
            dgvRuptura.RowTemplate.Height = 26;
            dgvRuptura.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRuptura.Size = new Size(880, 426);
            dgvRuptura.TabIndex = 0;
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
            dataGridViewTextBoxColumn5.HeaderText = "Stock Actual";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Stock Minimo";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Preco Venda";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Estado";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Controls.Add(lblInfo);
            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Location = new Point(0, 472);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(880, 28);
            pnlRodape.TabIndex = 2;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Location = new Point(0, 0);
            lblInfo.Name = "lblInfo";
            lblInfo.Padding = new Padding(6, 0, 0, 0);
            lblInfo.Size = new Size(880, 28);
            lblInfo.TabIndex = 0;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmRelatorioRuptura
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 500);
            Controls.Add(dgvRuptura);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name = "FrmRelatorioRuptura";
            Text = "Ruptura de Stock";
            Load += FrmRelatorioRuptura_Load;
            pnlTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRuptura).EndInit();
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
    }
}
