namespace AppHotelPremium;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            await DisplayAlert("Erro", "Digite seu nome.", "OK");
            return;
        }

        if (checkout.Date <= checkin.Date)
        {
            await DisplayAlert("Erro", "A data de Check-out deve ser maior que o Check-in.", "OK");
            return;
        }

        int dias = checkout.Date.Value.Subtract(checkin.Date.Value).Days;

        lblResultado.Text =
            $"Reserva realizada com sucesso para {txtNome.Text}.\n" +
            $"Quantidade de diárias: {dias}";
    }
}