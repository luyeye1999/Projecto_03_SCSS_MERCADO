namespace SCSS_MERCADO.Vistas
{
    partial class FrmCadastrarUtilizador
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label    lblTitulo;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblNome;
        private System.Windows.Forms.TextBox  txtNome;
        private System.Windows.Forms.Label    lblUsername;
        private System.Windows.Forms.TextBox  txtUsername;
        private System.Windows.Forms.Label    lblSenha;
        private System.Windows.Forms.TextBox  txtSenha;
        private System.Windows.Forms.Label    lblConfirmar;
        private System.Windows.Forms.TextBox  txtConfirmar;
        private System.Windows.Forms.Button   btnCriar;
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
            lblNome = new Label();
            txtNome = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblSenha = new Label();
            txtSenha = new TextBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            btnCriar = new Button();
            btnCancelar = new Button();
            grpDados.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 84, 166);
            lblTitulo.Location = new Point(0, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(485, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Configuracao Inicial do Sistema";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDados
            // 
            grpDados.Controls.Add(lblNome);
            grpDados.Controls.Add(txtNome);
            grpDados.Controls.Add(lblUsername);
            grpDados.Controls.Add(txtUsername);
            grpDados.Controls.Add(lblSenha);
            grpDados.Controls.Add(txtSenha);
            grpDados.Controls.Add(lblConfirmar);
            grpDados.Controls.Add(txtConfirmar);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 88);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(460, 210);
            grpDados.TabIndex = 2;
            grpDados.TabStop = false;
            grpDados.Text = "Dados do Administrador";
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Segoe UI", 9F);
            lblNome.Location = new Point(10, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(140, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome Completo: *";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 9F);
            txtNome.Location = new Point(155, 28);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome e apelido";
            txtNome.Size = new Size(290, 23);
            txtNome.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(10, 66);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(140, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username: *";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(155, 64);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "sem espacos";
            txtUsername.Size = new Size(290, 23);
            txtUsername.TabIndex = 3;
            // 
            // lblSenha
            // 
            lblSenha.Font = new Font("Segoe UI", 9F);
            lblSenha.Location = new Point(10, 102);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(140, 20);
            lblSenha.TabIndex = 4;
            lblSenha.Text = "Senha: *";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.Location = new Point(155, 100);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Minimo 6 caracteres";
            txtSenha.Size = new Size(290, 23);
            txtSenha.TabIndex = 5;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // lblConfirmar
            // 
            lblConfirmar.Font = new Font("Segoe UI", 9F);
            lblConfirmar.Location = new Point(10, 138);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(140, 20);
            lblConfirmar.TabIndex = 6;
            lblConfirmar.Text = "Confirmar Senha: *";
            // 
            // txtConfirmar
            // 
            txtConfirmar.Font = new Font("Segoe UI", 9F);
            txtConfirmar.Location = new Point(155, 136);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PlaceholderText = "Repetir senha";
            txtConfirmar.Size = new Size(290, 23);
            txtConfirmar.TabIndex = 7;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // btnCriar
            // 
            btnCriar.BackColor = Color.FromArgb(0, 123, 255);
            btnCriar.Cursor = Cursors.Hand;
            btnCriar.FlatAppearance.BorderSize = 0;
            btnCriar.FlatStyle = FlatStyle.Flat;
            btnCriar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCriar.ForeColor = Color.White;
            btnCriar.Location = new Point(92, 304);
            btnCriar.Name = "btnCriar";
            btnCriar.Size = new Size(159, 36);
            btnCriar.TabIndex = 3;
            btnCriar.Text = "Criar Administrador";
            btnCriar.UseVisualStyleBackColor = false;
            btnCriar.Click += btnCriar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(257, 304);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmCadastrarUtilizador
            // 
            AcceptButton = btnCriar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(484, 368);
            Controls.Add(lblTitulo);
            Controls.Add(grpDados);
            Controls.Add(btnCriar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCadastrarUtilizador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCSS-MERCADO - Configuracao Inicial";
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            ResumeLayout(false);
        }
    }
}
