using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class CtrlCidades : Controller
    {
        ColCidades aColCidades;
        DaoCidades aDaoCidades;

        public CtrlCidades()
        {
            aColCidades = new ColCidades();
        }
        public override string Salvar(object obj)
        {
            return aDaoCidades.Salvar(obj);

        }
    }
}