using System.Configuration;

namespace bankacokkatmanlimimari2
{
    public static class AppConfig
    {
        public static string BaglantiStr
        {
            get
            {
                return @"Server=.\SQLEXPRESS;Database=BankaVT;Integrated Security=true;TrustServerCertificate=true;";
            }
        }
    }
}