using Bookcase.Domain.Models;
using Bookcase.Infrastructure.Repositories;

namespace Bookcase.Application
{
    public sealed class BookSearchService
    {
        private readonly IBookRepository _repo;

        public BookSearchService(IBookRepository repo)
        {
            _repo = repo;
        }

        public IReadOnlyList<Book> Search(string? title, string? author, string? genre, string? sort)
        {
            var query = _repo.GetAll().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(b => b.Title.Contains(title.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b => b.Author.Contains(author.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(b => b.Genre.Contains(genre.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            sort = (sort ?? "title").Trim().ToLowerInvariant();

            query = sort switch
            {
                "author" => query.OrderBy(b => b.Author).ThenBy(b => b.Title),
                "price" => query.OrderBy(b => b.Price).ThenBy(b => b.Title),
                "date" => query.OrderBy(b => b.PublishDate).ThenBy(b => b.Title),
                _ => query.OrderBy(b => b.Title)
            };

            return query.ToList();

        }
    }
}
