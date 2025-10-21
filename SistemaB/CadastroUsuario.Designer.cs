namespace SistemaB
{
    partial class CadastroUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlPrincipal = new Panel();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblRepetir = new Label();
            lblSenha = new Label();
            lblUsuario = new Label();
            lblNome = new Label();
            pnlPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPrincipal.Controls.Add(textBox4);
            pnlPrincipal.Controls.Add(textBox3);
            pnlPrincipal.Controls.Add(textBox2);
            pnlPrincipal.Controls.Add(textBox1);
            pnlPrincipal.Controls.Add(lblRepetir);
            pnlPrincipal.Controls.Add(lblSenha);
            pnlPrincipal.Controls.Add(lblUsuario);
            pnlPrincipal.Controls.Add(lblNome);
            pnlPrincipal.Location = new Point(12, 12);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new Size(600, 284);
            pnlPrincipal.TabIndex = 0;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 16F);
            textBox4.Location = new Point(190, 143);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(314, 36);
            textBox4.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 16F);
            textBox3.Location = new Point(190, 101);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(314, 36);
            textBox3.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 16F);
            textBox2.Location = new Point(190, 59);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(314, 36);
            textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 16F);
            textBox1.Location = new Point(190, 13);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(314, 36);
            textBox1.TabIndex = 4;
            // 
            // lblRepetir
            // 
            lblRepetir.AutoSize = true;
            lblRepetir.Font = new Font("Segoe UI", 16F);
            lblRepetir.Location = new Point(23, 146);
            lblRepetir.Name = "lblRepetir";
            lblRepetir.Size = new Size(161, 30);
            lblRepetir.TabIndex = 3;
            lblRepetir.Text = "Repetir a senha";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 16F);
            lblSenha.Location = new Point(58, 104);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(72, 30);
            lblSenha.TabIndex = 2;
            lblSenha.Text = "Senha";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 16F);
            lblUsuario.Location = new Point(57, 65);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(86, 30);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuário";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 16F);
            lblNome.Location = new Point(57, 19);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(73, 30);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 308);
            Controls.Add(pnlPrincipal);
            Name = "CadastroUsuario";
            Text = "Form2";
            pnlPrincipal.ResumeLayout(false);
            pnlPrincipal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPrincipal;
        private Label lblNome;
        private Label lblRepetir;
        private Label lblSenha;
        private Label lblUsuario;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
    }
}