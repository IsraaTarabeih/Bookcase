using Bookcase.Domain.Models;

namespace Bookcase.Infrastructure.Repositories
{
    /// <summary>
    /// Kontrakt för dataåtkomst av böcker.
    /// Application använder detta interface för att hämta böcker utan att veta om datan kommer från XML, databas, API osv.
    /// Det gör det enkelt att byta ut datakällan i framtiden utan att påverka resten av applikationen.
    /// </summary>
    public interface IBookRepository
    {
        IReadOnlyList<Book> GetAll();
    }
}
