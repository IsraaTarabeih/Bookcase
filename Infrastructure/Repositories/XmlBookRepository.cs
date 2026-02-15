using System.Globalization;
using System.Xml.Linq;
using Bookcase.Domain.Models;

namespace Bookcase.Infrastructure.Repositories
{
    /// <summary>
    /// Repository som läser böcker från en XML-fil och mappar dem till Book-modellen.
    /// Infrastructure sköter "hur datan hämtas" (XML nu), medan resten av appen bara använder IBookRepository.
    /// </summary>

    public sealed class XmlBookRepository : IBookRepository
    {
        // Sökvägen till XML-filen, som är placerad i "Data" mappen i projektet. 
        private readonly string _xmlFilePath;

        public XmlBookRepository(IWebHostEnvironment webHostEnvironment)
        {
            _xmlFilePath = Path.Combine(webHostEnvironment.ContentRootPath, "Data", "books.xml");

            // Fail-fast: om filen saknas ska vi få ett tydligt fel direkt. 
            if (!File.Exists(_xmlFilePath))
            {
                throw new FileNotFoundException("The XML data file was not found.", _xmlFilePath);
            }
        }

        // Metod för att hämta alla böcker från XML-filen. Den läser in filen, parsar varje "book" element och mappar det till en Book-objekt.
        public IReadOnlyList<Book> GetAll()
        {
            var doc = XDocument.Load(_xmlFilePath);
            var books = doc.Root?.Elements("book").Select(b => new Book
            {
                Id = (string?)b.Attribute("id") ?? string.Empty,
                Title = ((string?)b.Element("title") ?? string.Empty).Trim(),
                Author = ((string?)b.Element("author") ?? string.Empty).Trim(),
                Genre = ((string?)b.Element("genre") ?? string.Empty).Trim(),
                Price = ParseDecimal((string?)b.Element("price")),
                PublishDate = ParseDate((string?)b.Element("publish_date")),
                Description = ((string?)b.Element("description") ?? string.Empty).Trim()
            })
                .ToList() ?? [];

            return books;
        }

        // Parsar pris från XML (använder InvariantCulture för punkt som decimaltecken)
        private static decimal ParseDecimal(string? value)
        {
            return decimal.Parse(value!, CultureInfo.InvariantCulture);
        }

        // Parsar datum från XML (förväntar formatet "yyyy-MM-dd")
        private static DateTime ParseDate(string? value)
        {
            return DateTime.ParseExact(value!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}