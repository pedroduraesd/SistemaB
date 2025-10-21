using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaB
{
    public partial class Sistema : Form
    {
        private static Sistema _instance;
        private Sistema(Usuario usuario)
        {
            InitializeComponent();
            Text = $"Sistema - {usuario.Nome}  v0.1";

            mnuCadastroAdministrador.Enabled = usuario.Credencial.Administrador;
        }
        public static Sistema GetInstance(Usuario usuario)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new Sistema(usuario);
            }
            return _instance;
        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login.GetInstance().Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Sistema_Load(object sender, EventArgs e)
        {

        }

        private void mnuCadastroUsuario_Click(object sender, EventArgs e)
        {
            CadastroUsuario cadastroUsuario = CadastroUsuario.GetInstance();
            cadastroUsuario.MdiParent = this;
            cadastroUsuario.WindowState = FormWindowState.Normal;
            cadastroUsuario.BringToFront();
            cadastroUsuario.Show();
        }
    }
}
