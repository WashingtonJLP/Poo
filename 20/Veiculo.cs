using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20
{
    internal class Veiculo
    {
        string marca;
        string modelo;
        int ano;

        public Veiculo(string marca, string modelo, int ano)
        {
            this.marca = marca.ToLower();
            this.modelo = modelo.ToLower();
            this.ano = ano;
        }

        public string Modelo
        {
            get { return modelo; }
        }
            
           


    }
}
