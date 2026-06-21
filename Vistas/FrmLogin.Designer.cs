namespace SCSS_MERCADO.Vistas
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel   pnlTopo;
        private System.Windows.Forms.Label   lblAppNome;
        private System.Windows.Forms.Label   lblSubtitulo;
        private System.Windows.Forms.Panel   pnlCorpo;
        private System.Windows.Forms.Label   lblTituloLogin;
        private System.Windows.Forms.Label   lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label   lblSenha;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Label   lblMostrarSenha;
        private System.Windows.Forms.Label   lblErro;
        private System.Windows.Forms.Button  btnEntrar;
        private System.Windows.Forms.Button  btnCancelar;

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
            pnlTopo = new Panel();
            lblSubtitulo = new Label();
            lblAppNome = new Label();
            pnlCorpo = new Panel();
            lblTituloLogin = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblSenha = new Label();
            txtSenha = new TextBox();
            lblMostrarSenha = new Label();
            lblErro = new Label();
            btnEntrar = new Button();
            btnCancelar = new Button();
            pnlTopo.SuspendLayout();
            pnlCorpo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(0, 84, 166);
            pnlTopo.Controls.Add(lblSubtitulo);
            pnlTopo.Controls.Add(lblAppNome);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(400, 90);
            pnlTopo.TabIndex = 1;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSubtitulo.ForeColor = Color.Black;
            lblSubtitulo.Location = new Point(20, 67);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(360, 20);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Sistema de Controlo de Stock para Supermercado";
            lblSubtitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblAppNome
            // 
            lblAppNome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblAppNome.ForeColor = Color.White;
            lblAppNome.Location = new Point(20, 21);
            lblAppNome.Name = "lblAppNome";
            lblAppNome.Size = new Size(360, 36);
            lblAppNome.TabIndex = 1;
            lblAppNome.Text = "SCS Supermercado";
            lblAppNome.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlCorpo
            // 
            pnlCorpo.BackColor = Color.White;
            pnlCorpo.Controls.Add(lblTituloLogin);
            pnlCorpo.Controls.Add(lblUsername);
            pnlCorpo.Controls.Add(txtUsername);
            pnlCorpo.Controls.Add(lblSenha);
            pnlCorpo.Controls.Add(txtSenha);
            pnlCorpo.Controls.Add(lblMostrarSenha);
            pnlCorpo.Controls.Add(lblErro);
            pnlCorpo.Controls.Add(btnEntrar);
            pnlCorpo.Controls.Add(btnCancelar);
            pnlCorpo.Dock = DockStyle.Fill;
            pnlCorpo.Location = new Point(0, 90);
            pnlCorpo.Name = "pnlCorpo";
            pnlCorpo.Size = new Size(400, 310);
            pnlCorpo.TabIndex = 0;
            // 
            // lblTituloLogin
            // 
            lblTituloLogin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloLogin.ForeColor = Color.FromArgb(0, 84, 166);
            lblTituloLogin.Location = new Point(40, 20);
            lblTituloLogin.Name = "lblTituloLogin";
            lblTituloLogin.Size = new Size(320, 30);
            lblTituloLogin.TabIndex = 0;
            lblTituloLogin.Text = "Autenticação";
            lblTituloLogin.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(40, 65);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(320, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Utilizador:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(40, 88);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nome de utilizador";
            txtUsername.Size = new Size(320, 27);
            txtUsername.TabIndex = 2;
            // 
            // lblSenha
            // 
            lblSenha.Font = new Font("Segoe UI", 10F);
            lblSenha.Location = new Point(40, 135);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(320, 20);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha:";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 11F);
            txtSenha.Location = new Point(40, 158);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha";
            txtSenha.Size = new Size(292, 27);
            txtSenha.TabIndex = 4;
            txtSenha.UseSystemPasswordChar = true;
            txtSenha.KeyDown += txtSenha_KeyDown;
            // 
            // lblMostrarSenha
            // 
            lblMostrarSenha.Cursor = Cursors.Hand;
            lblMostrarSenha.Font = new Font("Segoe UI", 13F);
            lblMostrarSenha.Location = new Point(338, 162);
            lblMostrarSenha.Name = "lblMostrarSenha";
            lblMostrarSenha.Size = new Size(24, 22);
            lblMostrarSenha.TabIndex = 5;
            lblMostrarSenha.Text = "👁";
            lblMostrarSenha.TextAlign = ContentAlignment.MiddleCenter;
            lblMostrarSenha.Click += lblMostrarSenha_Click;
            // 
            // lblErro
            // 
            lblErro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblErro.ForeColor = Color.FromArgb(220, 53, 69);
            lblErro.Location = new Point(40, 200);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(320, 20);
            lblErro.TabIndex = 6;
            lblErro.Visible = false;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(0, 123, 255);
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(40, 232);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(148, 38);
            btnEntrar.TabIndex = 7;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 11F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(212, 232);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(148, 38);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmLogin
            // 
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(400, 400);
            Controls.Add(pnlCorpo);
            Controls.Add(pnlTopo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCS Supermercado - Login";
            Load += FrmLogin_Load;
            pnlTopo.ResumeLayout(false);
            pnlCorpo.ResumeLayout(false);
            pnlCorpo.PerformLayout();
            ResumeLayout(false);
        }
    }
}
