namespace SistemaB
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlPrincipal = new Panel();
            lblInvalida = new Label();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            lblSenha = new Label();
            lblUsuario = new Label();
            pnlPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPrincipal.Controls.Add(lblInvalida);
            pnlPrincipal.Controls.Add(txtSenha);
            pnlPrincipal.Controls.Add(txtUsuario);
            pnlPrincipal.Controls.Add(lblSenha);
            pnlPrincipal.Controls.Add(lblUsuario);
            pnlPrincipal.Location = new Point(12, 12);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new Size(293, 172);
            pnlPrincipal.TabIndex = 0;
            // 
            // lblInvalida
            // 
            lblInvalida.BackColor = Color.Yellow;
            lblInvalida.Font = new Font("Segoe UI", 18F);
            lblInvalida.ForeColor = Color.Red;
            lblInvalida.Location = new Point(0, 129);
            lblInvalida.Name = "lblInvalida";
            lblInvalida.Size = new Size(293, 43);
            lblInvalida.TabIndex = 4;
            lblInvalida.Text = "      Credencial Inválida";
            lblInvalida.Visible = false;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 16F);
            txtSenha.Location = new Point(92, 79);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '●';
            txtSenha.Size = new Size(187, 36);
            txtSenha.TabIndex = 3;
            txtSenha.TextChanged += txtSenha_TextChanged;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 16F);
            txtUsuario.Location = new Point(92, 21);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(187, 36);
            txtUsuario.TabIndex = 2;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            txtUsuario.KeyUp += txtUsuario_KeyUp;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 16F);
            lblSenha.Location = new Point(3, 82);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(72, 30);
            lblSenha.TabIndex = 1;
            lblSenha.Text = "Senha";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 16F);
            lblUsuario.Location = new Point(0, 27);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(86, 30);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuário";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(317, 196);
            Controls.Add(pnlPrincipal);
            Name = "Login";
            Text = "Login";
            pnlPrincipal.ResumeLayout(false);
            pnlPrincipal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPrincipal;
        private TextBox txtUsuario;
        private Label lblSenha;
        private Label lblUsuario;
        private TextBox txtSenha;
        private Label lblInvalida;
    }
}
