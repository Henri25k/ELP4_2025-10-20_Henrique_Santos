using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class DaoCidades:DAO
    {
        public override string Salvar(object obj)
        {
            Cidades oCidade = (Cidades)obj;
            string mSql = "", mOk = "";

            if (oCidade.Codigo == 0)
            {
                mSql = "Insert into cidades(Cidade, Ddd) values (@cidades, @ddd)";

            }
            else
            {
                mSql = "update cidades set cidade = @cidade, ddd = @ddd where codigo = @codigo";

            }
            using (SqlCommand cmd = new SqlCommand(mSql, cnn))
            {
                cmd.Parameters.AddWithValue("@Cidade", oCidade.Cidade);
                cmd.Parameters.AddWithValue("@Sigla", oCidade.Ddd);
                cmd.Parameters.AddWithValue("@Codigo", oCidade.Codigo);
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
