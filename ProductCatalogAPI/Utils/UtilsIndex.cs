

namespace ProductCatalogAPI.Utils
{
    public class UtilsIndex
    {
        public Date Date { get; set; }
        public Format Format { get; set; }

        public Security Security { get; set; }

        // O construtor recebe as dependências via DI
        public UtilsIndex(Date date, Format format, Security security)
        {
            Date = date;
            Format = format;
            Security = security;
        }
    }
}
