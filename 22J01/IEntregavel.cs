using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal interface IEntregavel
    {
        int Id { get; set; }
        double DistanciaKm { get; set; }
        int TempoDecorrido { get; set; }
        StatusPedido Status { get; set; }

        decimal CalcularTaxa();
        int TempoEstimado();
    }
}