using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            Produto p1 = new Produto("Macarrão", 20);
            Produto p2 = new Produto("Feijao", 4);
            Produto p3 = new Produto("Cafe", 15);
            Produto p4 = new Produto("leite", 3);
            Produto p5 = new Produto("Açucar", 8);

            List<Produto> produtos = new List<Produto> { p1, p2, p3, p4, p5 };

            var estoquebaixo = produtos
                .Where(produto => produto.Quantidade < 10);

            Console.WriteLine("Produtos com estoque baixo");

            foreach (Produto produto in estoquebaixo)
            {
                Console.WriteLine(produto.ExibirDetalhes());
            }
        }
    }
}
