namespace SCSS_MERCADO.Vistas
{
    partial class FrmListaCategorias
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel        pnlTopo;
        private System.Windows.Forms.Button       btnNovo;
        private System.Windows.Forms.Button       btnEditar;
        private System.Windows.Forms.Button       btnEliminar;
        private System.Windows.Forms.DataGridView dgvCategorias;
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
            components    = new System.ComponentModel.Container();
            pnlTopo       = new System.Windows.Forms.Panel();
            btnNovo       = new System.Windows.Forms.Button();
            btnEditar     = new System.Windows.Forms.Button();
            btnEliminar   = new System.Windows.Forms.Button();
            dgvCategorias = new System.Windows.Forms.DataGridView();
            pnlRodape     = new System.Windows.Forms.Panel();
            lblInfo       = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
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
            btnNovo.Text      = "Nova";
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

            // dgvCategorias
            dgvCategorias.AllowUserToAddRows    = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.ReadOnly              = true;
            dgvCategorias.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect           = false;
            dgvCategorias.RowHeadersVisible     = false;
            dgvCategorias.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor       = Color.White;
            dgvCategorias.BorderStyle           = BorderStyle.None;
            dgvCategorias.Dock                  = DockStyle.Fill;
            dgvCategorias.Font                  = new Font("Segoe UI", 9F);
            dgvCategorias.Name                  = "dgvCategorias";
            dgvCategorias.RowTemplate.Height    = 26;

            dgvCategorias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 84, 166);
            dgvCategorias.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategorias.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCategorias.EnableHeadersVisualStyles               = false;
            dgvCategorias.ColumnHeadersHeight                     = 30;

            dgvCategorias.Columns.Add("colId",   "ID");
            dgvCategorias.Columns.Add("colNome", "Nome");
            dgvCategorias.Columns.Add("colDesc", "Descricao");
            dgvCategorias.Columns.Add("colAtivo","Activo");

            dgvCategorias.Columns["colId"].FillWeight   = 30;
            dgvCategorias.Columns["colNome"].FillWeight = 130;
            dgvCategorias.Columns["colDesc"].FillWeight = 250;
            dgvCategorias.Columns["colAtivo"].FillWeight = 40;

            dgvCategorias.CellDoubleClick += dgvCategorias_CellDoubleClick;

            // pnlRodape
            pnlRodape.BackColor = Color.FromArgb(245, 247, 250);
            pnlRodape.Dock      = DockStyle.Bottom;
            pnlRodape.Height    = 28;
            pnlRodape.Name      = "pnlRodape";

            // lblInfo
            lblInfo.Dock      = DockStyle.Fill;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.Padding   = new Padding(6, 0, 0, 0);
            lblInfo.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInfo.Name      = "lblInfo";
            pnlRodape.Controls.Add(lblInfo);

            // FrmListaCategorias
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(720, 460);
            Controls.Add(dgvCategorias);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Name  = "FrmListaCategorias";
            Text  = "Categorias";
            Load += FrmListaCategorias_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            pnlTopo.ResumeLayout(false);
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
