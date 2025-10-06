namespace Imc
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

    
        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal imc = peso / (estatura * estatura);
            ImcLabel.Text = imc.ToString("G6");

            string situaciónNutricional = string.Empty;
            if (imc < 18.5m)
            {
                situaciónNutricional = "Peso bajo";
            }
            else if (imc < 25.0m)
            {
                situaciónNutricional = "Peso normal";
            }
            else if (imc < 30.0m)
            {
                situaciónNutricional = "Sobrepeso";
            }
            else if (imc < 40.0m)
            {
                situaciónNutricional = "Obesidad";
            }
            else
            {
                situaciónNutricional = "Obesidad extrema";
            }
            SituaciónNutricionalLabel.Text = situaciónNutricional;
        }

        

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituaciónNutricionalLabel.Text = string.Empty;

        }
    }
}
