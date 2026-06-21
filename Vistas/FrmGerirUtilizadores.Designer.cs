namespace SCSS_MERCADO.Vistas
{
    partial class FrmGerirUtilizadores
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Label        lblTitulo;
        private System.Windows.Forms.Button       btnNovo;
        private System.Windows.Forms.Button       btnEditar;
        private System.Windows.Forms.Button       btnDesactivar;
        private System.Windows.Forms.DataGridView dgvUtilizadores;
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
            btnNovo = new Button();
            btnEditar = new Button();
            btnDesactivar = new Button();
            dgvUtilizadores = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            pnlRodape = new Panel();
            lblInfo = new Label();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUtilizadores).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(245, 247, 250);
            pnlTopo.Controls.Add(lblTitulo);
            pnlTopo.Controls.Add(btnNovo);
            pnlTopo.Controls.Add(btnEditar);
            pnlTopo.Controls.Add(btnDesactivar);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(780, 50);
            pnlTopo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 84, 166);
            lblTitulo.Location = new Point(42, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(160, 19);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestao de Utilizadores";
            // 
            // btnNovo
            // 
            btnNovo.BackColor = Color.FromArgb(0, 123, 255);
            btnNovo.Cursor = Cursors.Hand;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 8F);
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(244, 11);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(80, 28);
            btnNovo.TabIndex = 1;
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
            btnEditar.Location = new Point(332, 11);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(80, 28);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(220, 53, 69);
            btnDesactivar.Cursor = Cursors.Hand;
            btnDesactivar.FlatAppearance.BorderSize = 0;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 8F);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(420, 11);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(100, 28);
            btnDesactivar.TabIndex = 3;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // dgvUtilizadores
            // 
            dgvUtilizadores.AllowUserToAddRows = false;
            dgvUtilizadores.AllowUserToDeleteRows = false;
            dgvUtilizadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUtilizadores.BackgroundColor = Color.White;
            dgvUtilizadores.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 84, 166);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUtilizadores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUtilizadores.ColumnHeadersHeight = 30;
            dgvUtilizadores.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            dgvUtilizadores.Dock = DockStyle.Fill;
            dgvUtilizadores.EnableHeadersVisualStyles = false;
            dgvUtilizadores.Font = new Font("Segoe UI", 9F);
            dgvUtilizadores.Location = new Point(0, 50);
            dgvUtilizadores.MultiSelect = false;
            dgvUtilizadores.Name = "dgvUtilizadores";
            dgvUtilizadores.ReadOnly = true;
            dgvUtilizadores.RowHeadersVisible = false;
            dgvUtilizadores.RowTemplate.Height = 26;
            dgvUtilizadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtilizadores.Size = new Size(780, 400);
            dgvUtilizadores.TabIndex = 0;
            dgvUtilizadores.CellDoubleClick += dgvUtilizadores_CellDoubleClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Nome Completo";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Username";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Nivel";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Estado";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Criado em";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Ultimo Login";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Controls.Add(lblInfo);
            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Location = new Point(0, 450);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(780, 30);
            pnlRodape.TabIndex = 2;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Location = new Point(0, 0);
            lblInfo.Name = "lblInfo";
            lblInfo.Padding = new Padding(6, 0, 0, 0);
            lblInfo.Size = new Size(780, 30);
            lblInfo.TabIndex = 0;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmGerirUtilizadores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 480);
            Controls.Add(dgvUtilizadores);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name = "FrmGerirUtilizadores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Utilizadores do Sistema";
            WindowState = FormWindowState.Maximized;
            Load += FrmGerirUtilizadores_Load;
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUtilizadores).EndInit();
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
    }
}
