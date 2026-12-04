using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 9;
            List<Veiculo> veiculos = new List<Veiculo>();

            while (op != 0)
            {
                Console.WriteLine(" 1 para cadastrar veiculo 2 para consultar um veiculo  0 para sair do programa");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:

                        Console.WriteLine("Informe marca do carro");
                        string marca = Console.ReadLine();

                        Console.WriteLine("Informe o modelo do carro");
                        string modelo = Console.ReadLine();

                        Console.WriteLine("Informe o ano do caro");
                        int ano = int.Parse(Console.ReadLine());

                        Veiculo veiculo = new Veiculo(marca, modelo, ano);

                        veiculos.Add(veiculo);

                        break;

                    case 2:
                        Console.WriteLine("Digite o modelo do veiculo");
                        string opmodelo = Console.ReadLine().ToLower();

                        bool encontrado = veiculos
                            .Any(temveiculos => temveiculos.Modelo == opmodelo);

                        if (encontrado)
                        {
                            Console.WriteLine("Veiculo encontrado");
                        }

                        else { Console.WriteLine("Veiculo não encontrado"); }

                            break;

                }

            }
        }
    }
}
