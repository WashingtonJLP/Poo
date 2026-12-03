using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19
{
    internal class Produto
    {
        string nome;
        int quantidade;

       public Produto(string nome, int quantidade)
        {
            this.nome = nome;
            this.quantidade = quantidade;
        }

        public string ExibirDetalhes()
        {
            return $"Nome: {nome} Quantidade {quantidade}";
        }

        public string Nome
        {
            get { return nome; }
        }

        public int Quantidade
        {
            get { return quantidade; }
        }
    }
}
