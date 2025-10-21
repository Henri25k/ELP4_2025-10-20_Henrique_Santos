using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class Banco
    {
        public static SqlConnection Abrir()
        {
            string strcnn = @"Data Source =(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\henrique santos\source\repos\ProjetoELP4_Ativ01\ProjetoELP4_Ativ01\ELP4_Santos_2025.mdf;Integrated Security=True";

            SqlConnection cnn = new SqlConnection(strcnn);
            
            cnn.Open();
            
            return cnn;

        }
    }
}
