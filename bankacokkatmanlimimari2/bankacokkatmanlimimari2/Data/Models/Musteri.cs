using bankacokkatmanlimimari2.Data.Dal;
using bankacokkatmanlimimari2.Data.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace bankacokkatmanlimimari2.Data.Repositories
{
    public class MusteriRepository
    {
        public DataTable TumMusterileriGetir()
        {
            string sql = "SELECT Musid, Musad FROM tbmusteri";
            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public DataTable MusteriHesaplariniGetir(int musid)
        {
            string sql = "SELECT hesapid, musid, bakiye FROM tbhesap WHERE musid = @musid";
            SqlParameter[] parameters = { new SqlParameter("@musid", musid) };
            return DatabaseHelper.ExecuteDataTable(sql, parameters);
        }
    }
}