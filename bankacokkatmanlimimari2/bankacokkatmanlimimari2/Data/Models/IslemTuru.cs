using bankacokkatmanlimimari2.Data.Dal;
using Microsoft.Data.SqlClient;
using System.Data;

namespace bankacokkatmanlimimari2.Data.Repositories
{
    public class IslemTuruRepository
    {
        public DataTable TumIslemTurleriniGetir()
        {
            string sql = "SELECT turid, turad FROM tbislemturu";
            return DatabaseHelper.ExecuteDataTable(sql);
        }
    }
}