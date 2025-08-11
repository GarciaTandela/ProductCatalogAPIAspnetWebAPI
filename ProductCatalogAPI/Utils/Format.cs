using System.Globalization;

namespace ProductCatalogAPI.Utils
{
    public class Format
    {
        public string Money(decimal value)
        {
            // Formata como moeda de acordo com a cultura atual
            return value.ToString("C", CultureInfo.CurrentCulture);
        }
    }
}
