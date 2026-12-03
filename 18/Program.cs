using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opp = 9;

            List<ItemBiblioteca> itemBiblioteca = new List<ItemBiblioteca>();
            Dictionary<int, ItemBiblioteca> itensporCodigo = new Dictionary<int, ItemBiblioteca>();

            while (opp != 0)
            {
                Console.WriteLine("========== BIBLIOTECA ==========\r\n\r\n1 - Cadastrar livro\r\n2 - Cadastrar revista\r\n3 - Listar todos os itens\r\n4 - Buscar item pelo código\r\n5 - Emprestar item\r\n6 - Devolver item\r\n7 - Listar itens disponíveis\r\n8 - Relatórios com LINQ\r\n9 - Listar categorias\r\n - 10 listas itens indisponiveis \r\n - Sair");
                opp = int.Parse(Console.ReadLine());

                switch (opp)
                {
                    case 1:
                        Console.WriteLine("Informe o codigo do livro");
                        int codigo = int.Parse(Console.ReadLine());

                        while (itensporCodigo.ContainsKey(codigo) == true)
                        {
                            Console.WriteLine("Codigo ja existe em outro produto, informe um novo codigo");
                            codigo = int.Parse(Console.ReadLine());
                        }

                        Console.WriteLine("Informe o titulo do livro");
                        string titulo = Console.ReadLine().ToUpper();

                        Console.WriteLine("Informe o ano de publicação (exemplo 2020)");
                        int anodePublicacao = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o autor");
                        string autor = Console.ReadLine().ToUpper();

                        Console.WriteLine("Informe quantidade  de exemplares disponiveis");
                        int qtdExemplares = int.Parse(Console.ReadLine());

                        Livro livro = new Livro(codigo, titulo, anodePublicacao, autor, qtdExemplares);

                        itemBiblioteca.Add(livro);
                        itensporCodigo.Add(codigo, livro);

                        Console.WriteLine("Livro cadastrado");
                        break;


                    case 2:
                        Console.WriteLine("Informe o codigo da revista");
                        codigo = int.Parse(Console.ReadLine());

                        while (itensporCodigo.ContainsKey(codigo) == true)
                        {
                            Console.WriteLine("Codigo ja existe em outro produto, informe um novo codigo");
                            codigo = int.Parse(Console.ReadLine());
                        }

                        Console.WriteLine("Informe o titulo da revista");
                        titulo = Console.ReadLine().ToUpper();

                        Console.WriteLine("Informe o ano da publicação (exemplo: 2020)");
                        anodePublicacao = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o numero da edição");
                        int numeroEdicao = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe a quantidade de exemplares disponiveis");
                        qtdExemplares = int.Parse(Console.ReadLine());

                        Revista revista = new Revista(codigo, titulo, anodePublicacao, numeroEdicao, qtdExemplares);

                        itemBiblioteca.Add(revista);
                        itensporCodigo.Add(codigo, revista);

                        Console.WriteLine("Revista adicionada");
                        break;

                    case 3:

                        foreach (ItemBiblioteca item in itemBiblioteca)
                        {
                            if (itemBiblioteca.Count == 0)
                            {
                                Console.WriteLine("Nenhum item cadastrado na biblioteca");
                            }

                            else
                            {
                                Console.WriteLine(item.ExibirDetalhes());
                                Console.WriteLine("========================================");
                            }
                        }

                        break;

                    case 4:

                        Console.WriteLine("Informe o codigo que deseja procurar");
                        int codpesquisa = int.Parse(Console.ReadLine());

                        if (itensporCodigo.ContainsKey(codpesquisa))
                        {
                            ItemBiblioteca item = itensporCodigo[codpesquisa];

                            Console.WriteLine(item.ExibirDetalhes());
                        }
                        else
                        {
                            Console.WriteLine("Não existe o codigo informado.");
                        }
                        break;

                    case 5:

                        Console.WriteLine("Informe o codigo do item");
                        codpesquisa = int.Parse(Console.ReadLine());

                        if (itensporCodigo.ContainsKey(codpesquisa))
                        {
                            ItemBiblioteca item = itensporCodigo[codpesquisa];

                            if (item is IEmprestavel emprestavel)
                            {
                                if (emprestavel.Emprestar())
                                {
                                    Console.WriteLine("Item emprestado com sucesso!");
                                }

                                else
                                {
                                    Console.WriteLine(" Livro indisponivel");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("item não encontrado");
                        }
                        break;

                    case 6:
                        Console.WriteLine("Informe o codigo do item");
                        codpesquisa = int.Parse(Console.ReadLine());

                        if (itensporCodigo.ContainsKey(codpesquisa))
                        {
                            ItemBiblioteca item = itensporCodigo[codpesquisa];

                            if (item is IEmprestavel emprestavel)
                            {
                                emprestavel.Devolver();

                                Console.WriteLine("Item devolvido com sucesso");
                            }

                            else
                            {
                                Console.WriteLine("Erro");

                            }
                        }

                        else
                        {
                            Console.WriteLine("Item nao encontrado");
                        }
                        break;

                    case 7:

                        bool encontrouDisponivel = false;

                        foreach (ItemBiblioteca item in itemBiblioteca)
                        {
                            if (item.ExemplaresDisponiveis > 0)
                            {
                                encontrouDisponivel = true;

                                Console.WriteLine(item.ExibirDetalhes());
                            }
                        }
                        if (!encontrouDisponivel)
                        {
                            Console.WriteLine("Nenhum item disponivel");
                        }
                        break;

                        case 8:
{
                            Console.WriteLine("\n===== RELATÓRIO DA BIBLIOTECA =====");

                            int totalItens = itemBiblioteca.Count;

                            int totalDisponiveis = itemBiblioteca
                                .Count(item => item.ExemplaresDisponiveis > 0);

                            int totalIndisponiveis = itemBiblioteca
                                .Count(item => item.ExemplaresDisponiveis == 0);

                            int totalExemplares = itemBiblioteca
                                .Sum(item => item.ExemplaresDisponiveis);

                            Console.WriteLine($"Total de itens cadastrados: {totalItens}");
                            Console.WriteLine($"Itens disponíveis: {totalDisponiveis}");
                            Console.WriteLine($"Itens indisponíveis: {totalIndisponiveis}");
                            Console.WriteLine($"Total de exemplares disponíveis: {totalExemplares}");

                            Console.WriteLine("\n===== ITENS EM ORDEM ALFABÉTICA =====");

                            var itensOrdenados = itemBiblioteca
                                .OrderBy(item => item.Titulo);

                            foreach (ItemBiblioteca item in itensOrdenados)
                            {
                                Console.WriteLine(item.Titulo);
                            }

                            break;
                        }

                    case 9:
                        {
                            Console.WriteLine("\n===== CATEGORIAS DA BIBLIOTECA =====");

                            var categorias = itemBiblioteca
                                .Select(item => item.GetType().Name)
                                .Distinct()
                                .OrderBy(categoria => categoria);

                            if (categorias.Any())
                            {
                                foreach (string categoria in categorias)
                                {
                                    Console.WriteLine(categoria);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Nenhuma categoria cadastrada.");
                            }

                            break;
                        }

                    case 10:

                        var itensIndisponiveis = itemBiblioteca
                            .Where(item => item.ExemplaresDisponiveis == 0)
                            .ToList();

                        if (itensIndisponiveis.Any())
                        {
                            Console.WriteLine("\n===== ITENS INDISPONÍVEIS =====");

                            foreach (ItemBiblioteca item in itensIndisponiveis)
                            {
                                Console.WriteLine(item.ExibirDetalhes());
                                Console.WriteLine("==============================");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Não existem itens indisponíveis.");
                        }

                        break;
                }
            }
        }
    }
}
