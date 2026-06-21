namespace SCSS_MERCADO.Vistas
{
    partial class FrmFornecedor
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblNome;
        private System.Windows.Forms.TextBox  txtNome;
        private System.Windows.Forms.Label    lblNif;
        private System.Windows.Forms.TextBox  txtNif;
        private System.Windows.Forms.Label    lblTelefone;
        private System.Windows.Forms.TextBox  txtTelefone;
        private System.Windows.Forms.Label    lblEmail;
        private System.Windows.Forms.TextBox  txtEmail;
        private System.Windows.Forms.Label    lblEndereco;
        private System.Windows.Forms.TextBox  txtEndereco;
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
            lblNif = new Label();
            txtNif = new TextBox();
            lblTelefone = new Label();
            txtTelefone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblEndereco = new Label();
            txtEndereco = new TextBox();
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
            grpDados.Controls.Add(lblNif);
            grpDados.Controls.Add(txtNif);
            grpDados.Controls.Add(lblTelefone);
            grpDados.Controls.Add(txtTelefone);
            grpDados.Controls.Add(lblEmail);
            grpDados.Controls.Add(txtEmail);
            grpDados.Controls.Add(lblEndereco);
            grpDados.Controls.Add(txtEndereco);
            grpDados.Controls.Add(chkAtivo);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(440, 272);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados do Fornecedor";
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
            txtNome.PlaceholderText = "Nome ou Razao Social";
            txtNome.Size = new Size(280, 23);
            txtNome.TabIndex = 1;
            // 
            // lblNif
            // 
            lblNif.Font = new Font("Segoe UI", 9F);
            lblNif.Location = new Point(10, 66);
            lblNif.Name = "lblNif";
            lblNif.Size = new Size(130, 20);
            lblNif.TabIndex = 2;
            lblNif.Text = "NIF:";
            // 
            // txtNif
            // 
            txtNif.Font = new Font("Segoe UI", 9F);
            txtNif.Location = new Point(145, 64);
            txtNif.Name = "txtNif";
            txtNif.PlaceholderText = "000000000";
            txtNif.Size = new Size(150, 23);
            txtNif.TabIndex = 3;
            // 
            // lblTelefone
            // 
            lblTelefone.Font = new Font("Segoe UI", 9F);
            lblTelefone.Location = new Point(10, 102);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(130, 20);
            lblTelefone.TabIndex = 4;
            lblTelefone.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            txtTelefone.Font = new Font("Segoe UI", 9F);
            txtTelefone.Location = new Point(145, 100);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "9xx xxx xxx";
            txtTelefone.Size = new Size(160, 23);
            txtTelefone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(10, 138);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(130, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(145, 136);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "email@empresa.ao";
            txtEmail.Size = new Size(280, 23);
            txtEmail.TabIndex = 7;
            // 
            // lblEndereco
            // 
            lblEndereco.Font = new Font("Segoe UI", 9F);
            lblEndereco.Location = new Point(10, 174);
            lblEndereco.Name = "lblEndereco";
            lblEndereco.Size = new Size(130, 20);
            lblEndereco.TabIndex = 8;
            lblEndereco.Text = "Endereco:";
            // 
            // txtEndereco
            // 
            txtEndereco.Font = new Font("Segoe UI", 9F);
            txtEndereco.Location = new Point(145, 172);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.PlaceholderText = "Rua, numero, cidade";
            txtEndereco.Size = new Size(280, 23);
            txtEndereco.TabIndex = 9;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Font = new Font("Segoe UI", 9F);
            chkAtivo.Location = new Point(145, 208);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(123, 19);
            chkAtivo.TabIndex = 10;
            chkAtivo.Text = "Fornecedor Activo";
            // 
            // pnlBotoes
            // 
            pnlBotoes.BackColor = Color.FromArgb(245, 247, 250);
            pnlBotoes.Controls.Add(btnGuardar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Location = new Point(0, 298);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(464, 52);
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
            btnGuardar.Location = new Point(248, 11);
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
            btnCancelar.Location = new Point(356, 11);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmFornecedor
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(464, 350);
            Controls.Add(grpDados);
            Controls.Add(pnlBotoes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmFornecedor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Fornecedor";
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
