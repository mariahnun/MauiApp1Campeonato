using MauiApp1Campeonato.Models;

namespace MauiApp1Campeonato.Views;

public partial class EventoXadrez : ContentPage
{
    public EventoXadrez(Eventos evento)
    {
        InitializeComponent();

        BindingContext = evento;
    }
    private async void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
