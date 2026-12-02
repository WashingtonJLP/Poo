using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal abstract class  ItemBiblioteca
    {
        int codigo;
        string titulo;
        int anoPublicacao;
        


        public ItemBiblioteca(int codigo, string titulo, int anoPublicacao)
        {
            this.codigo = codigo;
            this.titulo = titulo;
            this.anoPublicacao = anoPublicacao;
        }

        public int Codigo
        {
            get { return codigo; }
        }

        public string Titulo
        {
            get { return titulo; }
        }

        public int AnoPublicacao
        {
            get { return anoPublicacao; }
        }

        public abstract string ExibirDetalhes();

        public abstract decimal CalcularMulta(int diasAtraso);

        public abstract int ExemplaresDisponiveis { get; }
    }
}
