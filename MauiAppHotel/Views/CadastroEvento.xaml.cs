using MauiAppEventos.Models;

namespace MauiAppEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Monta o objeto Evento a partir dos campos da tela
            Evento ev = new Evento
            {
                Nome = ent_nome.Text,
                DataInicio = dtp_inicio.Date,
                DataTermino = dtp_termino.Date,
                NumeroParticipantes = int.Parse(ent_participantes.Text),
                Local = ent_local.Text,
                CustoPorParticipante = double.Parse(ent_custo.Text)
            };

            // Navega para a tela de resumo passando o BindingContext
            await Navigation.PushAsync(new ResumoEvento()
            {
                BindingContext = ev
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}

