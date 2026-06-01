using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1Campeonato.Models
{
    public class Eventos
    {
        public string NomeEvento { get; set; }

        public DateTime DataInicio { get; set; }

        public DateTime DataTermino { get; set; }

        public int NumeroParticipantes { get; set; }

        public string LocalEvento { get; set; }

        public double CustoPorParticipante { get; set; }

        // TimeSpan para calcular diferença
        public TimeSpan DuracaoEvento
        {
            get
            {
                return DataTermino - DataInicio;
            }
        }

        public int TotalDias
        {
            get
            {
                return DuracaoEvento.Days;
            }
        }

        public double CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}

