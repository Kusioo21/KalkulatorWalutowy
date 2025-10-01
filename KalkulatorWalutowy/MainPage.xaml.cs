namespace KalkulatorWalutowy;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(AmountEntry.Text.Replace(",", "."), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out double amount))
        {
            double rate = 0;

            if (EurRadio.IsChecked && double.TryParse(EurRate.Text.Replace(",", "."), out double eur))
                rate = eur;
            else if (UsdRadio.IsChecked && double.TryParse(UsdRate.Text.Replace(",", "."), out double usd))
                rate = usd;
            else if (GbpRadio.IsChecked && double.TryParse(GbpRate.Text.Replace(",", "."), out double gbp))
                rate = gbp;

            if (rate > 0)
                ResultEntry.Text = (amount / rate).ToString("F2");
        }
    }
}
