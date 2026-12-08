using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal class PedidoRestaurante : IEntregavel
    {
        public int Id { get; set; }
        public double DistanciaKm { get; set; }
        public int TempoDecorrido { get; set; }
        public StatusPedido Status { get; set; }

        public PedidoRestaurante(int id, double distanciaKm, int tempoDecorrido)
        {
            Id = id;
            DistanciaKm = distanciaKm;
            TempoDecorrido = tempoDecorrido;
            Status = StatusPedido.Recebido;
        }

        public decimal CalcularTaxa()
        {
            return 5m + (decimal)DistanciaKm * 2m;
        }

        public int TempoEstimado()
        {
            return 15 + (int)DistanciaKm * 5;
        }
    }
}