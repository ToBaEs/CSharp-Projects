using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace GorselProgramlamaProje
{
    internal class SqlBaglantisi
    {
        internal SqlConnection Baglanti() 
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Database=OTOMOTIV;Integrated Security=True");

            baglan.Open();
            return baglan;
        }
    }
}
