using MauiApp1Campeonato.Models;

namespace MauiApp1Campeonato.Views;

public partial class CampeonatoXadrez : ContentPage
{
    Eventos evento = new Eventos();

    public CampeonatoXadrez()
    {
        InitializeComponent();

        evento = new Eventos
        {
            DataInicio = new DateTime(2026, 07, 11),
            DataTermino = new DateTime(2026, 07, 18),
        };

        BindingContext = evento;
    }

    private async void CadastrarEvento_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new EventoXadrez(evento));
    }
}

