using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class ColCidades : Colecoes<Cidades>
    {
        public Cidades BuscarPorDdd(String Ddd)
        {
            foreach (var ocidade in aLista)
            {
                if (ocidade.Ddd.Equals(Ddd, StringComparison.OrdinalIgnoreCase))
                {
                    return ocidade;
                }
            }
            return null;
        }
        public override void Imprimir()
        {
            foreach (var oCidade in aLista)
            {
                Console.WriteLine($"Cidade : {oCidade.Cidade}");
                Console.WriteLine($"DDD : {oCidade.Ddd}");
                Console.WriteLine($"Estado : {oCidade.OEstado.Estado}");
            }
        }
    }
}