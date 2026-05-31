using MauiCadastroEvento.Models;
using MauiCadastroEvento.Views;

namespace MauiCadastroEvento;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento evento = new Evento
            {
                NomeEvento = txt_nome.Text,

                DataInicio = dt_inicio.Date.GetValueOrDefault(),

                DataFim = dt_fim.Date.GetValueOrDefault(),

                NumeroParticipantes =
                    Convert.ToInt32(txt_participantes.Text),

                LocalEvento = txt_local.Text,

                CustoPorParticipante =
                    Convert.ToDouble(txt_custo.Text)
            };

            await Navigation.PushAsync(
                new ResumoEvento()
                {
                    BindingContext = evento
                });
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                ex.Message,
                "OK");
        }
    }
}