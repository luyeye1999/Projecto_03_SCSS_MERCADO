namespace SCSS_MERCADO.Vistas
{
    partial class FrmUtilizador
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label    lblNomeCompleto;
        private System.Windows.Forms.TextBox  txtNomeCompleto;
        private System.Windows.Forms.Label    lblUsername;
        private System.Windows.Forms.TextBox  txtUsername;
        private System.Windows.Forms.GroupBox grpAcesso;
        private System.Windows.Forms.Label    lblNivel;
        private System.Windows.Forms.ComboBox cmbNivel;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.CheckBox chkAlterarSenha;
        private System.Windows.Forms.Panel    pnlSenha;
        private System.Windows.Forms.Label    lblSenha;
        private System.Windows.Forms.TextBox  txtSenha;
        private System.Windows.Forms.Label    lblConfirmarSenha;
        private System.Windows.Forms.TextBox  txtConfirmarSenha;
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
            lblNomeCompleto = new Label();
            txtNomeCompleto = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            grpAcesso = new GroupBox();
            lblNivel = new Label();
            cmbNivel = new ComboBox();
            chkAtivo = new CheckBox();
            chkAlterarSenha = new CheckBox();
            pnlSenha = new Panel();
            lblSenha = new Label();
            txtSenha = new TextBox();
            lblConfirmarSenha = new Label();
            txtConfirmarSenha = new TextBox();
            pnlBotoes = new Panel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            grpDados.SuspendLayout();
            grpAcesso.SuspendLayout();
            pnlSenha.SuspendLayout();
            pnlBotoes.SuspendLayout();
            SuspendLayout();
            // 
            // grpDados
            // 
            grpDados.Controls.Add(lblNomeCompleto);
            grpDados.Controls.Add(txtNomeCompleto);
            grpDados.Controls.Add(lblUsername);
            grpDados.Controls.Add(txtUsername);
            grpDados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDados.Location = new Point(12, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(434, 100);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados Pessoais";
            // 
            // lblNomeCompleto
            // 
            lblNomeCompleto.Font = new Font("Segoe UI", 9F);
            lblNomeCompleto.Location = new Point(10, 28);
            lblNomeCompleto.Name = "lblNomeCompleto";
            lblNomeCompleto.Size = new Size(130, 20);
            lblNomeCompleto.TabIndex = 0;
            lblNomeCompleto.Text = "Nome Completo: *";
            // 
            // txtNomeCompleto
            // 
            txtNomeCompleto.Font = new Font("Segoe UI", 9F);
            txtNomeCompleto.Location = new Point(145, 26);
            txtNomeCompleto.Name = "txtNomeCompleto";
            txtNomeCompleto.PlaceholderText = "Nome e apelido";
            txtNomeCompleto.Size = new Size(275, 23);
            txtNomeCompleto.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(10, 62);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(130, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username: *";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(145, 60);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "sem espacos";
            txtUsername.Size = new Size(275, 23);
            txtUsername.TabIndex = 3;
            // 
            // grpAcesso
            // 
            grpAcesso.Controls.Add(lblNivel);
            grpAcesso.Controls.Add(cmbNivel);
            grpAcesso.Controls.Add(chkAtivo);
            grpAcesso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAcesso.Location = new Point(12, 118);
            grpAcesso.Name = "grpAcesso";
            grpAcesso.Size = new Size(434, 80);
            grpAcesso.TabIndex = 1;
            grpAcesso.TabStop = false;
            grpAcesso.Text = "Nivel de Acesso";
            // 
            // lblNivel
            // 
            lblNivel.Font = new Font("Segoe UI", 9F);
            lblNivel.Location = new Point(10, 28);
            lblNivel.Name = "lblNivel";
            lblNivel.Size = new Size(130, 20);
            lblNivel.TabIndex = 0;
            lblNivel.Text = "Nivel de Acesso: *";
            // 
            // cmbNivel
            // 
            cmbNivel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNivel.Font = new Font("Segoe UI", 9F);
            cmbNivel.Items.AddRange(new object[] { "Administrador", "Gestor", "Operador" });
            cmbNivel.Location = new Point(145, 26);
            cmbNivel.Name = "cmbNivel";
            cmbNivel.Size = new Size(275, 23);
            cmbNivel.TabIndex = 1;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Font = new Font("Segoe UI", 9F);
            chkAtivo.Location = new Point(145, 54);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(113, 19);
            chkAtivo.TabIndex = 2;
            chkAtivo.Text = "Utilizador Activo";
            // 
            // chkAlterarSenha
            // 
            chkAlterarSenha.AutoSize = true;
            chkAlterarSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAlterarSenha.Location = new Point(20, 208);
            chkAlterarSenha.Name = "chkAlterarSenha";
            chkAlterarSenha.Size = new Size(102, 19);
            chkAlterarSenha.TabIndex = 2;
            chkAlterarSenha.Text = "Alterar Senha";
            chkAlterarSenha.CheckedChanged += chkAlterarSenha_CheckedChanged;
            // 
            // pnlSenha
            // 
            pnlSenha.BackColor = Color.FromArgb(248, 249, 255);
            pnlSenha.BorderStyle = BorderStyle.FixedSingle;
            pnlSenha.Controls.Add(lblSenha);
            pnlSenha.Controls.Add(txtSenha);
            pnlSenha.Controls.Add(lblConfirmarSenha);
            pnlSenha.Controls.Add(txtConfirmarSenha);
            pnlSenha.Location = new Point(12, 204);
            pnlSenha.Name = "pnlSenha";
            pnlSenha.Size = new Size(434, 96);
            pnlSenha.TabIndex = 3;
            // 
            // lblSenha
            // 
            lblSenha.Font = new Font("Segoe UI", 9F);
            lblSenha.Location = new Point(10, 28);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(130, 20);
            lblSenha.TabIndex = 0;
            lblSenha.Text = "Senha: *";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.Location = new Point(145, 25);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Minimo 6 caracteres";
            txtSenha.Size = new Size(275, 23);
            txtSenha.TabIndex = 1;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // lblConfirmarSenha
            // 
            lblConfirmarSenha.Font = new Font("Segoe UI", 9F);
            lblConfirmarSenha.Location = new Point(10, 59);
            lblConfirmarSenha.Name = "lblConfirmarSenha";
            lblConfirmarSenha.Size = new Size(130, 20);
            lblConfirmarSenha.TabIndex = 2;
            lblConfirmarSenha.Text = "Confirmar: *";
            // 
            // txtConfirmarSenha
            // 
            txtConfirmarSenha.Font = new Font("Segoe UI", 9F);
            txtConfirmarSenha.Location = new Point(145, 57);
            txtConfirmarSenha.Name = "txtConfirmarSenha";
            txtConfirmarSenha.PlaceholderText = "Repetir senha";
            txtConfirmarSenha.Size = new Size(275, 23);
            txtConfirmarSenha.TabIndex = 3;
            txtConfirmarSenha.UseSystemPasswordChar = true;
            // 
            // pnlBotoes
            // 
            pnlBotoes.BackColor = Color.FromArgb(245, 247, 250);
            pnlBotoes.Controls.Add(btnGuardar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Dock = DockStyle.Bottom;
            pnlBotoes.Location = new Point(0, 316);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(458, 52);
            pnlBotoes.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 123, 255);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(116, 3);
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
            btnCancelar.Location = new Point(222, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmUtilizador
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(458, 368);
            Controls.Add(grpDados);
            Controls.Add(grpAcesso);
            Controls.Add(chkAlterarSenha);
            Controls.Add(pnlSenha);
            Controls.Add(pnlBotoes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUtilizador";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Utilizador";
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            grpAcesso.ResumeLayout(false);
            grpAcesso.PerformLayout();
            pnlSenha.ResumeLayout(false);
            pnlSenha.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
