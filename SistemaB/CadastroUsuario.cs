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
    public partial class CadastroUsuario : Form
    {
        private static CadastroUsuario _instance;
        private CadastroUsuario()
        {
            InitializeComponent();
        }
        public static CadastroUsuario GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new CadastroUsuario();
            }
            return _instance;
        }
    }
}
