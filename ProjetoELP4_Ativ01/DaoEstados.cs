using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class DaoEstados:DAO
    {
        public override string Salvar(object obj)
        {
            Estados oEstado = (Estados)obj;
            string mSql = "", mOk = "";

            if (oEstado.Codigo == 0)
            {
                mSql = "Insert into estados(Estado, Uf) values (@estado, @uf)";

            }
            else
            {
                mSql = "update estados set estado = @estado, uf = @uf where codigo = @codigo";

            }
            using (SqlCommand cmd = new SqlCommand(mSql, cnn))
            {
                cmd.Parameters.AddWithValue("@Pais", oEstado.Estado);
                cmd.Parameters.AddWithValue("@Sigla", oEstado.Uf);
                cmd.Parameters.AddWithValue("@Codigo", oEstado.Codigo);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "Select @@IDENTITY";

                cmd.ExecuteScalar().ToString();
            }

            return mOk;
        }
        public override string Excluir(object obj)
        {
            return null;
        }

        public override List<object> Listar()
        {
            return null;
        }
        public override Object CarregaObj(int chave)
        {
            return null;
        }
        public override List<object> Pesquisar(string chave)
        {
            return null;
        }
    }
}
