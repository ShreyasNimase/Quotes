using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.Models;

namespace QuotesApi.Repositories;

public class QuoteRepository : IQuoteRepository
{
    private readonly QuoteDbContext _db;

    public QuoteRepository(QuoteDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Quote>> GetPageAsync(int page, int size)
    {
        return await _db.Quotes
            .AsNoTracking()
            .OrderBy(q => q.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<Quote?> GetByIdAsync(int id)
    {
        return await _db.Quotes.AsNoTracking().FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Quote> AddAsync(Quote quote)
    {
        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync();
        return quote;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var quote = await _db.Quotes.FindAsync(id);
        if (quote is null) return false;

        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();
        return true;
    }
}