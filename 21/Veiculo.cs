using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21
{
    internal class Veiculo
    {
        string marca;
        string modelo;
        int ano;
        decimal diaria;
        bool disponivel;

        public Veiculo(string marca, string modelo, int ano, decimal diaria, bool disponivel)
        {
            this.marca = marca.ToLower();
            this.modelo = modelo.ToLower();
            this.diaria = diaria;
            this.disponivel = disponivel;

            if (ano <= DateTime.Now.Year)
            {
                this.ano = ano;
            }
            else
            {
                Console.WriteLine("Informe uma data valida");
            }


        }

        public string ExibirDetalhes()
        {
            return $"Marca: {marca} - Modelo: {modelo} - Ano de Fabricaçaõ {ano} - Diaria {diaria} - {(disponivel == true? "veiculo disponivel" : "veiculo não disponivel")}";
        }
    }
}
