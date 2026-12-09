using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24J03
{
    internal class Validador<T>
    {
        List<(Func<T, bool> Regra, string Mensagem)> regras =
            new List<(Func<T, bool> Regra, string Mensagem)>();

        public void AdicionarRegra(Func<T, bool> regra, string mensagem)
        {
            regras.Add((regra, mensagem));
        }


        public void Validar(T obj)
        {
            List<string> erros = new List<string>();

            foreach (var item in regras)
            {
                if (!item.Regra(obj))
                {
                    erros.Add(item.Mensagem);
                }
            }

            if (erros.Count > 0)
            {
                throw new ValidacaoException(erros);
            }
        }

    }
}