using QuotesApi.Models;

namespace QuotesApi.Repositories;

public interface IQuoteRepository
{
    Task<IReadOnlyList<Quote>> GetPageAsync(int page, int size);
    Task<Quote?> GetByIdAsync(int id);
    Task<Quote> AddAsync(Quote quote);
    Task<bool> DeleteAsync(int id);
}