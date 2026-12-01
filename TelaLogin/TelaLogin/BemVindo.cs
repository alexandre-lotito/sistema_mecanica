using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace TelaLogin
{
    public partial class BemVindo : Form
    {
        // Construtor que recebe o nome do usuário por parâmetro
        public BemVindo(string usuario)
        {
            InitializeComponent();

            // Define o texto da label com a mensagem de boas-vindas
            label1.Text = $"Bem Vindo {usuario}";
        }

        private void BemVindo_Load(object sender, EventArgs e)
        {

        }
    }
}