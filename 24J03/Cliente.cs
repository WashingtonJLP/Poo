using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24J03
{
    internal class Cliente
    {
        string nome;
        string cpf;
        string email;
        DateTime nascimento;

        public Cliente(string nome, string cpf, string email, DateTime nascimento)
        {
            this.nome = nome;
            this.cpf = cpf;
            this.email = email;
            this.nascimento = nascimento;
        }

        public string Nome
        {
            get { return nome; }
        }

        public string Cpf
        {
            get { return cpf; }
        }

        public string Email
        {
            get { return email; }
        }

        public DateTime Nascimento
        {
            get { return nascimento; }
        }
    }
}