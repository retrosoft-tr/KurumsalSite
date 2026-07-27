namespace KurumsalSite.Common
{
    public class Tools
    {
        public static string GetYerelMetin(long id, YerelMetinKaynaklari kaynak)
        {
            return null;
        }
        private static string GetDigits(string text)
        {
            return string.Join("", text.Where(Char.IsDigit));
        }
        public static string TelNoTemizle(string tlf)
        {
            return GetDigits(tlf).TrimStart('9');
        }
    }
}
