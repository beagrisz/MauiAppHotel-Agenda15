namespace MauiAppEventos.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public double CustoPorParticipante { get; set; }

        // 1) Duração do evento em dias (usa DateTime + TimeSpan)
        public int DuracaoEmDias
        {
            get
            {
                TimeSpan diferenca = DataTermino.Subtract(DataInicio); // TimeSpan
                return diferenca.Days; // número de dias
            }
        }

        // 2) Custo total com base no número de participantes
        public double CustoTotal
        {
            get
            {
                return CustoPorParticipante * NumeroParticipantes;
            }
        }
    }
}

