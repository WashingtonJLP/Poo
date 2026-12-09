using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24J03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Validador<Cliente> validador = new Validador<Cliente>();

            validador.AdicionarRegra(
                c => c.Nome.Length >= 3,
                "Nome deve ter ao menos 3 letras");

            validador.AdicionarRegra(
                c => c.Cpf.Count(char.IsDigit) == 11,
                "CPF deve ter 11 dígitos");

            validador.AdicionarRegra(
                c => c.Email.Contains("@") && c.Email.Contains("."),
                "E-mail inválido");

            validador.AdicionarRegra(
                c => c.Nascimento <= DateTime.Today.AddYears(-16),
                "Idade mínima: 16 anos");

            bool cadastrado = false;

            while (!cadastrado)
            {
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("CPF: ");
                string cpf = Console.ReadLine();

                Console.Write("E-mail: ");
                string email = Console.ReadLine();

                DateTime nascimento;

                while (true)
                {
                    Console.Write("Nascimento (dd/mm/aaaa): ");

                    try
                    {
                        nascimento = DateTime.ParseExact(
                            Console.ReadLine(),
                            "dd/MM/yyyy",
                            null);

                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Data inválida.");
                    }
                }

                Cliente cliente = new Cliente(
                    nome, cpf, email, nascimento);

                try
                {
                    validador.Validar(cliente);

                    Console.WriteLine("Cadastro realizado com sucesso!");
                    cadastrado = true;
                }
                catch (ValidacaoException ex)
                {
                    Console.WriteLine(
                        $"Cadastro recusado ({ex.Erros.Count} problemas):");

                    foreach (string erro in ex.Erros)
                    {
                        Console.WriteLine("- " + erro);
                    }

                    Console.WriteLine();
                }
            }
        }
    }
}