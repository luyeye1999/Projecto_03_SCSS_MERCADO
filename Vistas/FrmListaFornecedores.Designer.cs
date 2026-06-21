namespace SCSS_MERCADO.Vistas
{
    partial class FrmListaFornecedores
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Button       btnNovo;
        private System.Windows.Forms.Button       btnEditar;
        private System.Windows.Forms.Button       btnEliminar;
        private System.Windows.Forms.DataGridView dgvFornecedores;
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
            components      = new System.ComponentModel.Container();
            pnlTopo         = new System.Windows.Forms.Panel();
            btnNovo         = new System.Windows.Forms.Button();
            btnEditar       = new System.Windows.Forms.Button();
            btnEliminar     = new System.Windows.Forms.Button();
            dgvFornecedores = new System.Windows.Forms.DataGridView();
            pnlRodape       = new System.Windows.Forms.Panel();
            lblInfo         = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)dgvFornecedores).BeginInit();
            pnlTopo.SuspendLayout();
            pnlRodape.SuspendLayout();
            SuspendLayout();

            // pnlTopo
            pnlTopo.BackColor = Color.FromArgb(245, 247, 250);
            pnlTopo.Dock      = DockStyle.Top;
            pnlTopo.Height    = 50;
            pnlTopo.Name      = "pnlTopo";

            // btnNovo
            btnNovo.Location  = new Point(8, 11);
            btnNovo.Size      = new Size(80, 28);
            btnNovo.Font      = new Font("Segoe UI", 8F);
            btnNovo.BackColor = Color.FromArgb(0, 123, 255);
            btnNovo.ForeColor = Color.White;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.Cursor    = Cursors.Hand;
            btnNovo.Name      = "btnNovo";
            btnNovo.Text      = "Novo";
            btnNovo.Click    += btnNovo_Click;

            // btnEditar
            btnEditar.Location  = new Point(96, 11);
            btnEditar.Size      = new Size(80, 28);
            btnEditar.Font      = new Font("Segoe UI", 8F);
            btnEditar.BackColor = Color.FromArgb(40, 167, 69);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor    = Cursors.Hand;
            btnEditar.Name      = "btnEditar";
            btnEditar.Text      = "Editar";
            btnEditar.Click    += btnEditar_Click;

            // btnEliminar
            btnEliminar.Location  = new Point(184, 11);
            btnEliminar.Size      = new Size(80, 28);
            btnEliminar.Font      = new Font("Segoe UI", 8F);
            btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor    = Cursors.Hand;
            btnEliminar.Name      = "btnEliminar";
            btnEliminar.Text      = "Eliminar";
            btnEliminar.Click    += btnEliminar_Click;

            pnlTopo.Controls.Add(btnNovo);
            pnlTopo.Controls.Add(btnEditar);
            pnlTopo.Controls.Add(btnEliminar);

            // dgvFornecedores
            dgvFornecedores.AllowUserToAddRows    = false;
            dgvFornecedores.AllowUserToDeleteRows = false;
            dgvFornecedores.ReadOnly              = true;
            dgvFornecedores.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvFornecedores.MultiSelect           = false;
            dgvFornecedores.RowHeadersVisible     = false;
            dgvFornecedores.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFornecedores.BackgroundColor       = Color.White;
            dgvFornecedores.BorderStyle           = BorderStyle.None;
            dgvFornecedores.Dock                  = DockStyle.Fill;
            dgvFornecedores.Font                  = new Font("Segoe UI", 9F);
            dgvFornecedores.Name                  = "dgvFornecedores";
            dgvFornecedores.RowTemplate.Height    = 26;

            dgvFornecedores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 84, 166);
            dgvFornecedores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFornecedores.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvFornecedores.EnableHeadersVisualStyles               = false;
            dgvFornecedores.ColumnHeadersHeight                     = 30;

            dgvFornecedores.Columns.Add("colId",      "ID");
            dgvFornecedores.Columns.Add("colNome",    "Nome");
            dgvFornecedores.Columns.Add("colNif",     "NIF");
            dgvFornecedores.Columns.Add("colTel",     "Telefone");
            dgvFornecedores.Columns.Add("colEmail",   "Email");
            dgvFornecedores.Columns.Add("colEnd",     "Endereco");
            dgvFornecedores.Columns.Add("colAtivo",   "Activo");

            dgvFornecedores.Columns["colId"].FillWeight    = 30;
            dgvFornecedores.Columns["colNome"].FillWeight  = 150;
            dgvFornecedores.Columns["colNif"].FillWeight   = 70;
            dgvFornecedores.Columns["colTel"].FillWeight   = 90;
            dgvFornecedores.Columns["colEmail"].FillWeight = 120;
            dgvFornecedores.Columns["colEnd"].FillWeight   = 180;
            dgvFornecedores.Columns["colAtivo"].FillWeight = 40;

            dgvFornecedores.CellDoubleClick += dgvFornecedores_CellDoubleClick;

            // pnlRodape
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Dock      = DockStyle.Bottom;
            pnlRodape.Height    = 28;
            pnlRodape.Name      = "pnlRodape";

            lblInfo.Dock      = DockStyle.Fill;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.Padding   = new Padding(6, 0, 0, 0);
            lblInfo.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Name      = "lblInfo";
            pnlRodape.Controls.Add(lblInfo);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(900, 480);
            Controls.Add(dgvFornecedores);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name  = "FrmListaFornecedores";
            Text  = "Fornecedores";
            Load += FrmListaFornecedores_Load;

            ((System.ComponentModel.ISupportInitialize)dgvFornecedores).EndInit();
            pnlTopo.ResumeLayout(false);
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
