namespace pryInversionBancoAct2
{
    public partial class InversionDelBanco : Form
    {
        public InversionDelBanco()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcularInversion_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCapital.Text, out double capital))
            {
                double ganancia = capital * 0.02 * 12;
                double total = capital + ganancia;

                lblResultadoInversion.Text = "Ganancia en 1 año: $" + ganancia.ToString("N2") + "\nTotal acumulado: $" + total.ToString("N2");
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un valor numérico válido para el capital.");
            }
        }
    }
}