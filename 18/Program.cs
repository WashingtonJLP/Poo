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
                Console.WriteLine("========== BIBLIOTECA ==========\r\n\r\n1 - Cadastrar livro\r\n2 - Cadastrar revista\r\n3 - Listar todos os itens\r\n4 - Buscar item pelo código\r\n5 - Emprestar item\r\n6 - Devolver item\r\n7 - Listar itens disponíveis\r\n8 - Relatórios com LINQ\r\n9 - Listar categorias\r\n0 - Sair");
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
                }
            }
        }
    }
}
