using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Revista : ItemBiblioteca, IEmprestavel
    {
        int numeroEdicao;
        int exemplaresDisponiveis;
        int totalExemplares;

        public Revista(int codigo, string titulo, int anoPublicacao, int numeroEdicao, int exemplaresDisponiveis) : base(codigo, titulo, anoPublicacao)
        {
            this.numeroEdicao = numeroEdicao;
            this.exemplaresDisponiveis = exemplaresDisponiveis;
            this.totalExemplares = exemplaresDisponiveis;
        }

        public override string ExibirDetalhes()
        {
            return $"Codigo: {Codigo}\n" +
                $"Titulo: {Titulo}\n" +
                $"Ano de Publicação: {AnoPublicacao}\n" +
                $"Numero da Edicação: {numeroEdicao}\n" +
                $"Exemplares Disponiveis: {exemplaresDisponiveis}";
        }

        public bool Emprestar()
        {
            if (this.exemplaresDisponiveis > 0 )
            {
                this.exemplaresDisponiveis--;

                return true;
            }

            else { return false; }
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
            return diasAtraso <= 0 ? 0 : diasAtraso * 1m;
        }
        public override int ExemplaresDisponiveis
        {
            get { return exemplaresDisponiveis; }
        }

    }
}
