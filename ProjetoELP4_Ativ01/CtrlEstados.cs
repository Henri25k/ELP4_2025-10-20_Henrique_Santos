using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class CtrlEstados : Controller
    {
        ColEstados aColEstados;
        DaoEstados aDaoEstados;

        public CtrlEstados()
        {
            aColEstados = new ColEstados();
        }
        public override string Salvar(object obj)
        {
            return aDaoEstados.Salvar(obj);

        }
    }
}
