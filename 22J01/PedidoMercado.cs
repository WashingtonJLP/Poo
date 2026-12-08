using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal class PedidoMercado : IEntregavel
    {
        public int Id { get; set; }
        public double DistanciaKm { get; set; }
        public int TempoDecorrido { get; set; }
        public StatusPedido Status { get; set; }

        public PedidoMercado(int id, double distanciaKm, int tempoDecorrido)
        {
            Id = id;
            DistanciaKm = distanciaKm;
            TempoDecorrido = tempoDecorrido;
            Status = StatusPedido.Recebido;
        }

        public decimal CalcularTaxa()
        {
            return 7m + (decimal)DistanciaKm * 1.5m;
        }

        public int TempoEstimado()
        {
            return 25 + (int)DistanciaKm * 4;
        }
    }
}