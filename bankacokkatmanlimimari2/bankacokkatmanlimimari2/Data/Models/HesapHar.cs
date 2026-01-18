using bankacokkatmanlimimari2.Data.Dal;
using Microsoft.Data.SqlClient;
using System.Data;

namespace bankacokkatmanlimimari2.Data.Repositories
{
    public class HesapHarRepository
    {
        public int HesapHareketEkle(int gonhesap, int alhesap, int islemturu, decimal tutar)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@gonhesap", gonhesap),
                new SqlParameter("@alhesap", alhesap),
                new SqlParameter("@islemturu", islemturu),
                new SqlParameter("@tutar", tutar)
            };

            return DatabaseHelper.ExecuteNonQuery("usp_HesapHareketEkle", parameters, CommandType.StoredProcedure);
        }

        public DataTable GonderenHareketleriGetir(int musid)
        {
            SqlParameter[] parameters = { new SqlParameter("@musid", musid) };
            return DatabaseHelper.ExecuteDataTable("usp_GonderenHareketListele", parameters, CommandType.StoredProcedure);
        }

        public DataTable TarihAraligiHareketleriGetir(DateTime baslangic, DateTime bitis)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@start", baslangic),
                new SqlParameter("@end", bitis)
            };
            return DatabaseHelper.ExecuteDataTable("usp_TarihAraligiListele", parameters, CommandType.StoredProcedure);
        }
    }
}