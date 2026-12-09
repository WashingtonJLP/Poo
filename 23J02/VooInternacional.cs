using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23J02
{
    internal class VooInternacional : Voo
    {
        string pais;
        bool passaporte;

        public VooInternacional(string numero, string destino,DateTime horario, int portao, string status, bool passaporte, string pais)
            : base(numero, destino, horario, portao, status)
        {
            this.pais = pais;
            this.passaporte = passaporte;
        }

        public override string ToString()
        {
            if (passaporte)
            {
                return $"{base.ToString()} - {pais} [passaporte]";
            }

            return $"{base.ToString()} - {pais}";
        }
    }
}