using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Livro : ItemBiblioteca, IEmprestavel
    {
        string autor;
        int exemplaresDisponiveis;
        int totalExemplares;


        public Livro(int codigo, string titulo, int anoPublicacao, string autor, int exemplaresDisponiveis) : base(codigo, titulo, anoPublicacao)
        {
            this.autor = autor;
            this.exemplaresDisponiveis = exemplaresDisponiveis;
            this.totalExemplares = exemplaresDisponiveis;
        }

        public override string ExibirDetalhes()
        {
            return $"Codigo: {Codigo}\n" +
                $"Titulo: {Titulo}\n" +
                $"Ano de Publicação: {AnoPublicacao}\n" +
                $"Autor: {autor}\n" +
                $"Exemplares Disponiveis: {exemplaresDisponiveis}";
        }

        public bool Emprestar()
        {
            if (this.exemplaresDisponiveis > 0)
            {
                this.exemplaresDisponiveis--;

                return true;
            }

            else
            {
                return false;
            }

        }
        public void Devolver()
        {
            if (this.exemplaresDisponiveis < this.totalExemplares)
            {
                this.exemplaresDisponiveis++;
            }
        }


        public override decimal CalcularMulta(int diasAtraso)
        {
            return diasAtraso <= 0 ? 0 : diasAtraso * 2m;
        }

        public override int ExemplaresDisponiveis
        {
            get { return exemplaresDisponiveis; }
        }
    }
}
