using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23J02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedDictionary<DateTime, List<Voo>> voosPorHorario =
                new SortedDictionary<DateTime, List<Voo>>();

            Dictionary<string, Voo> voosPorNumero =
                new Dictionary<string, Voo>();

            DateTime hoje = DateTime.Today;

            Voo voo1 = new Voo("G3 1042", "Recife",
                hoje.AddHours(14).AddMinutes(20), 5, "Embarque");

            VooInternacional voo2 = new VooInternacional(
                "G7 8810", "Lisboa",
                hoje.AddHours(15).AddMinutes(10),
                8, "Confirmado", true, "Portugal");

            Voo voo3 = new Voo("G3 2210", "Salvador",
                hoje.AddHours(15).AddMinutes(30), 5, "Atrasado");

            VooInternacional voo4 = new VooInternacional(
                "AA 1500", "Buenos Aires",
                hoje.AddHours(16), 9, "Confirmado", false, "Argentina");

            List<Voo> voos = new List<Voo>
            {
                voo1, voo2, voo3, voo4
            };

            foreach (Voo voo in voos)
            {
                voosPorNumero.Add(voo.Numero, voo);

                if (!voosPorHorario.ContainsKey(voo.Horario))
                {
                    voosPorHorario.Add(voo.Horario, new List<Voo>());
                }

                voosPorHorario[voo.Horario].Add(voo);
            }

            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n===== PAINEL DE VOOS =====");
                Console.WriteLine("1 - Próximos voos");
                Console.WriteLine("2 - Voos atrasados");
                Console.WriteLine("3 - Buscar voos por portão");
                Console.WriteLine("4 - Voos internacionais");
                Console.WriteLine("5 - Alterar status");
                Console.WriteLine("6 - Alterar horário");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        Console.Write("Informe o horário (HH:mm): ");

                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan hora))
                        {
                            Console.WriteLine("Horário inválido.");
                            break;
                        }

                        DateTime horarioConsulta = hoje.Add(hora);

                        var proximos = voosPorHorario
                            .Where(v => v.Key >= horarioConsulta);

                        Console.WriteLine("\nPróximos voos:");

                        foreach (var grupo in proximos)
                        {
                            foreach (Voo voo in grupo.Value)
                            {
                                Console.WriteLine(voo);
                            }
                        }

                        break;

                    case 2:
                        Console.WriteLine("\nVoos atrasados:");

                        var atrasados = voosPorNumero.Values
                            .Where(v => v.Status == "Atrasado");

                        foreach (Voo voo in atrasados)
                        {
                            Console.WriteLine(voo);
                        }

                        break;

                    case 3:
                        Console.Write("Digite o portão: ");

                        if (!int.TryParse(Console.ReadLine(), out int portao))
                        {
                            Console.WriteLine("Portão inválido.");
                            break;
                        }

                        var porPortao = voosPorNumero.Values
                            .Where(v => v.Portao == portao);

                        Console.WriteLine("\nVoos do portão:");

                        foreach (Voo voo in porPortao)
                        {
                            Console.WriteLine(voo);
                        }

                        break;

                    case 4:
                        Console.WriteLine("\nVoos internacionais:");

                        var internacionais = voosPorNumero.Values
                            .OfType<VooInternacional>();

                        foreach (VooInternacional voo in internacionais)
                        {
                            Console.WriteLine(voo);
                        }

                        break;

                    case 5:
                        Console.Write("Número do voo: ");
                        string numero = Console.ReadLine() ?? "";

                        if (voosPorNumero.ContainsKey(numero))
                        {
                            Console.Write("Novo status: ");
                            string status = Console.ReadLine() ?? "";

                            voosPorNumero[numero].Status = status;

                            Console.WriteLine("Status atualizado!");
                        }
                        else
                        {
                            Console.WriteLine("Voo não encontrado.");
                        }

                        break;

                    case 6:
                        Console.Write("Número do voo: ");
                        string numeroVoo = Console.ReadLine() ?? "";

                        if (!voosPorNumero.ContainsKey(numeroVoo))
                        {
                            Console.WriteLine("Voo não encontrado.");
                            break;
                        }

                        Console.Write("Novo horário (HH:mm): ");

                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan novaHora))
                        {
                            Console.WriteLine("Horário inválido.");
                            break;
                        }

                        Voo vooAlterado = voosPorNumero[numeroVoo];

                        DateTime horarioAntigo = vooAlterado.Horario;
                        DateTime novoHorario = hoje.Add(novaHora);

                
                        voosPorHorario[horarioAntigo].Remove(vooAlterado);

                       
                        if (voosPorHorario[horarioAntigo].Count == 0)
                        {
                            voosPorHorario.Remove(horarioAntigo);
                        }

                      
                        vooAlterado.Horario = novoHorario;

                      
                        if (!voosPorHorario.ContainsKey(novoHorario))
                        {
                            voosPorHorario.Add(novoHorario, new List<Voo>());
                        }

                        voosPorHorario[novoHorario].Add(vooAlterado);

                        Console.WriteLine("Horário atualizado!");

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