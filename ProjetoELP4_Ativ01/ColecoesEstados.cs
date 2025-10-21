using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class ColEstados : Colecoes<Estados>
    {
        public Estados BuscarPorUf(String Uf)
        {
            foreach (var oestado in aLista)
            {
                if (oestado.Uf.Equals(Uf, StringComparison.OrdinalIgnoreCase))
                {
                    return oestado;
                }

            }
            return null;
        }
        public override void Imprimir()
        {
            foreach (var oEstado in aLista)
            {
                Console.WriteLine($"Estado : {oEstado.Estado}");
                Console.WriteLine($"Uf : {oEstado.Uf}");
                Console.WriteLine($"Pais : {oEstado.OPais.Pais}");
            }

        }

    }
}
