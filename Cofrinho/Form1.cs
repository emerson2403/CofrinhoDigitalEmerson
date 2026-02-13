

namespace Cofrinho
{
    public partial class Form1 : Form
    {
        private CofrinhoDigital.Core.Cofrinho cofrinho = new CofrinhoDigital.Core.Cofrinho();

        public Form1()
        {
            InitializeComponent();
            lblSaldo.Text = "Saldo: R$0,00";

        }

        

        private void btnSacar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal valor))
            {   
                string resultado = cofrinho.Sacar(valor);
                MessageBox.Show(resultado);
                lblSaldo.Text = $"Saldo: R${cofrinho.Saldo:C2}";
            }
            else
            {
                MessageBox.Show("Valor inválido. Por favor, insira um número válido.");
            }

            textBox1.Clear();
            textBox1.Focus();
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal valor))
            {
                string resultado = cofrinho.Depositar(valor);
                MessageBox.Show(resultado);
                lblSaldo.Text = $"Saldo: R${cofrinho.Saldo:C2}";
            }
            else
            {
                MessageBox.Show("Valor inválido. Por favor, insira um número válido.");
            }

            textBox1.Clear();
            textBox1.Focus();
            }
        

    }
}
