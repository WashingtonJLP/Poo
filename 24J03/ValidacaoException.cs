using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _24J03
{
    internal class ValidacaoException : Exception
    {
        public List<string> Erros { get; }

        public ValidacaoException(List<string> erros)
        {
            Erros = erros;
        }
    }
}