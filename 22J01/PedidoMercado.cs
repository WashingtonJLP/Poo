using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal class PedidoMercado : IEntregavel
    {
        private int id;
        private double distanciaKm;
        private int tempoDecorrido;
        private StatusPedido status;

        public PedidoMercado(int id, double distanciaKm, int tempoDecorrido)
        {
            this.id = id;
            this.distanciaKm = distanciaKm;
            this.tempoDecorrido = tempoDecorrido;
            this.status = StatusPedido.Recebido;
        }

        public int Id
        {
            get { return id; }
        }

        public double DistanciaKm
        {
            get { return distanciaKm; }
        }

        public int TempoDecorrido
        {
            get { return tempoDecorrido; }
        }

        public StatusPedido Status
        {
            get { return status; }
            set { status = value; }
        }

        public decimal CalcularTaxa()
        {
            return 7m + (decimal)distanciaKm * 1.5m;
        }

        public int TempoEstimado()
        {
            return 25 + (int)distanciaKm * 4;
        }
    }
}