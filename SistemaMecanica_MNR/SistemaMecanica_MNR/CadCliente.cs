using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            //validação txtbox
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCódigo.Text))
            {
                MessageBox.Show("O campo Código é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCódigo.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo Telefone é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefone.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("O campo E-mail é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCEP.Text))
            {
                MessageBox.Show("O campo CEP é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCEP.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo Rua é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRua.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNúmero.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNúmero.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo Bairro é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBairro.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo Cidade é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPaís.Text))
            {
                MessageBox.Show("O campo País é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaís.Focus();
                return;
            }
            //validação da seleção de genero
            if (!rbMasc.Checked && !rbFem.Checked && !rbOutro.Checked)
            { 
                MessageBox.Show("Selecione uma opção de gênero","Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            //validação de seleção de estado
            if (cbEstadoCliente.SelectedIndex == -1 ||
                 string.IsNullOrWhiteSpace(cbEstadoCliente.Text)) ;
        }
    }
}
