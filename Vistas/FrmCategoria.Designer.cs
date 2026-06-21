namespace SCSS_MERCADO.Vistas
{
    partial class FrmCategoria
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblNome;
        private System.Windows.Forms.TextBox  txtNome;
        private System.Windows.Forms.Label    lblDescricao;
        private System.Windows.Forms.TextBox  txtDescricao;
        private System.Windows.Forms.CheckBox chkAtivo;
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
            lblNome = new Label();
            txtNome = new TextBox();
            lblDescricao = new Label();
            txtDescricao = new TextBox();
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
            grpDados.Controls.Add(lblNome);
            grpDados.Controls.Add(txtNome);
            grpDados.Controls.Add(lblDescricao);
            grpDados.Controls.Add(txtDescricao);
            grpDados.Controls.Add(chkAtivo);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(430, 200);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados da Categoria";
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Segoe UI", 9F);
            lblNome.Location = new Point(10, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(130, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome: *";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 9F);
            txtNome.Location = new Point(145, 28);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome da categoria";
            txtNome.Size = new Size(272, 23);
            txtNome.TabIndex = 1;
            // 
            // lblDescricao
            // 
            lblDescricao.Font = new Font("Segoe UI", 9F);
            lblDescricao.Location = new Point(10, 66);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(130, 20);
            lblDescricao.TabIndex = 2;
            lblDescricao.Text = "Descricao:";
            // 
            // txtDescricao
            // 
            txtDescricao.Font = new Font("Segoe UI", 9F);
            txtDescricao.Location = new Point(145, 64);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.ScrollBars = ScrollBars.Vertical;
            txtDescricao.Size = new Size(272, 80);
            txtDescricao.TabIndex = 3;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Font = new Font("Segoe UI", 9F);
            chkAtivo.Location = new Point(145, 155);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(113, 19);
            chkAtivo.TabIndex = 4;
            chkAtivo.Text = "Categoria Activa";
            // 
            // pnlBotoes
            // 
            pnlBotoes.BackColor = Color.FromArgb(245, 247, 250);
            pnlBotoes.Controls.Add(btnGuardar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Location = new Point(0, 228);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(454, 52);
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
            btnGuardar.Location = new Point(234, 11);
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
            btnCancelar.Location = new Point(342, 11);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmCategoria
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(454, 280);
            Controls.Add(grpDados);
            Controls.Add(pnlBotoes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCategoria";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Categoria";
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
