using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22J01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IEntregavel> pedidos = new List<IEntregavel>();

            PedidoRestaurante p1 = new PedidoRestaurante(1, 3, 10);
            PedidoMercado p2 = new PedidoMercado(2, 5, 50);
            PedidoRestaurante p3 = new PedidoRestaurante(3, 2, 5);
            PedidoMercado p4 = new PedidoMercado(4, 7.2, 20);

            p1.Status = StatusPedido.Preparando;
            p2.Status = StatusPedido.EmRota;
            p3.Status = StatusPedido.Recebido;
            p4.Status = StatusPedido.EmRota;

            pedidos.Add(p1);
            pedidos.Add(p2);
            pedidos.Add(p3);
            pedidos.Add(p4);

            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n===== DELIVERY =====");
                Console.WriteLine("1 - Exibir painel");
                Console.WriteLine("2 - Avançar status");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("\n===== PEDIDOS POR STATUS =====");

                        var grupos = pedidos.GroupBy(p => p.Status);

                        foreach (var grupo in grupos)
                        {
                            Console.WriteLine($"\n{grupo.Key}:");

                            foreach (IEntregavel pedido in grupo)
                            {
                                Console.WriteLine($"Pedido #{pedido.Id}");
                            }
                        }

                        decimal totalTaxas = pedidos.Sum(p => p.CalcularTaxa());

                        Console.WriteLine($"\nTaxas do dia: R$ {totalTaxas:F2}");

                        var maisDistante = pedidos
                            .OrderByDescending(p => p.DistanciaKm)
                            .FirstOrDefault();

                        if (maisDistante != null)
                        {
                            Console.WriteLine(
                                $"Mais distante: #{maisDistante.Id} " +
                                $"({maisDistante.DistanciaKm} km)");
                        }

                        var atrasados = pedidos
                            .Where(p => p.Status != StatusPedido.Entregue
                                     && p.TempoDecorrido > p.TempoEstimado());

                        Console.WriteLine("\nPedidos atrasados:");

                        if (!atrasados.Any())
                        {
                            Console.WriteLine("Nenhum pedido atrasado.");
                        }
                        else
                        {
                            foreach (IEntregavel pedido in atrasados)
                            {
                                Console.WriteLine(
                                    $"#{pedido.Id} - {pedido.TempoDecorrido} min " +
                                    $"(previsto: {pedido.TempoEstimado()} min)");
                            }
                        }

                        break;

                    case 2:
                        Console.Write("Digite o número do pedido: ");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Número inválido.");
                            break;
                        }

                        var encontrado = pedidos
                            .FirstOrDefault(p => p.Id == id);

                        if (encontrado == null)
                        {
                            Console.WriteLine("Pedido não encontrado.");
                        }
                        else if (encontrado.Status == StatusPedido.Entregue)
                        {
                            Console.WriteLine("Pedido já foi entregue.");
                        }
                        else
                        {
                            if (encontrado.Status == StatusPedido.Recebido)
                            {
                                encontrado.Status = StatusPedido.Preparando;
                            }
                            else if (encontrado.Status == StatusPedido.Preparando)
                            {
                                encontrado.Status = StatusPedido.EmRota;
                            }
                            else if (encontrado.Status == StatusPedido.EmRota)
                            {
                                encontrado.Status = StatusPedido.Entregue;
                            }

                            Console.WriteLine(
                                $"Pedido #{encontrado.Id} agora está {encontrado.Status}.");
                        }

                        break;

                    case 0:
                        Console.WriteLine("Encerrando..."); 
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}