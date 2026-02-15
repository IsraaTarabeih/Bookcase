namespace Bookcase.Domain.Models
{
    /// <summary>
    /// Denna modell representerar en bok och motsvarar strukturen i XML-filen. Domain beskriver vad en Book är, inte hur den laddas eller presenteras.
    /// </summary>
    public class Book
    {
        public string Id { get; set; } = string.Empty; // ID är en string i XML-filen, så jag behåller den som string här
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
