using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace ProjetoELP4_Ativ01
{

    internal class Controller
    {
        
        public Controller()
        { 

        }
        public virtual string Salvar(object obj)
        {
            return null;
        }
        public virtual string Excluir(object obj)
        {
            return null;
        }

        public virtual List<object> Listar()
        {
            return null;
        }
        public virtual Object CarregaObj(int chave)
        {
            return null;
        }
        public virtual List<object> Pesquisar(string chave)
        {
            return null;
        }
    }
}
