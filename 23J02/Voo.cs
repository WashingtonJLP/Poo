using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23J02
{
    internal class Voo
    {
        string numero;
        string destino;
        DateTime horario;
        int portao;
        string status;

        public Voo(string numero, string destino, DateTime horario, int portao, string status)
        {
            this.numero = numero;
            this.destino = destino;
            this.horario = horario;
            this.portao = portao;
            this.status = status;
        }

        public string Numero
        {
            get { return numero; }
        }

        public DateTime Horario
        {
            get { return horario; }
            set { horario = value; }
        }

        public int Portao
        {
            get { return portao; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public string Destino
        {
            get { return destino; }
        }

        public override string ToString()
        {
            return $"{Horario:HH:mm} {Numero} {Destino} - {Status}";
        }
    }
}
