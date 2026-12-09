using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal interface IEntregavel
    {
        int Id { get; }
        double DistanciaKm { get; }
        int TempoDecorrido { get; }
        StatusPedido Status { get; set; }

        decimal CalcularTaxa();
        int TempoEstimado();
    }
}