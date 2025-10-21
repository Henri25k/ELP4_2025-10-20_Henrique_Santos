using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoELP4_Ativ01
{
    internal class CtrlPaises:Controller
    {
        ColPaises aColPaises;
        DaoPaises aDaoPaises;

        public CtrlPaises()
        {
            aColPaises = new ColPaises();
            aDaoPaises = new DaoPaises();
        }
        public override string Salvar(object obj)
        {
            return aDaoPaises.Salvar(obj);
        }
    }
}
