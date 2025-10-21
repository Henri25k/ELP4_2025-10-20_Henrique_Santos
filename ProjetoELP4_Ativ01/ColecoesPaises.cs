using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class ColPaises : Colecoes<Paises>
    {
        public Paises BuscarPorSigla(String Sigla)
        {
            foreach(var opais in aLista)
            {
                if (opais.Sigla.Equals(Sigla, StringComparison.OrdinalIgnoreCase))
                {
                    return opais;
                }

            }
            return null;
        }
        public override void Imprimir()
        {
            foreach( var oPais in aLista)
            {
                Console.WriteLine($"Pais : {oPais.Pais}");
                Console.WriteLine($"Sigla : {oPais.Sigla}");
                Console.WriteLine($"DDI : {oPais.Ddi}");
                Console.WriteLine($"Moeda : {oPais.Moeda}");
            }
            
        }

    }
}
