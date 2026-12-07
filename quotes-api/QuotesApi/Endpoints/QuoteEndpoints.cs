using QuotesApi.Dtos;
using QuotesApi.Models;
using QuotesApi.Repositories;

namespace QuotesApi.Endpoints;

public static class QuoteEndpoints
{
    public static IEndpointRouteBuilder MapQuoteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/quotes");

        group.MapGet("/", async (IQuoteRepository repo, CancellationToken ct, int page = 1, int size = 10) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (page < 1) errors["page"] = ["page must be 1 or greater."];
            if (size < 1 || size > 100) errors["size"] = ["size must be between 1 and 100."];
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var quotes = await repo.GetPageAsync(page, size, ct);
            return Results.Ok(quotes.Select(ToResponse));
        });

        group.MapGet("/{id}", async (int id, IQuoteRepository repo, CancellationToken ct) =>
        {
            var quote = await repo.GetByIdAsync(id, ct);
            return quote is null ? Results.NotFound() : Results.Ok(ToResponse(quote));
        });

        group.MapPost("/", async (CreateQuoteRequest request, IQuoteRepository repo, CancellationToken ct) =>
        {
            var errors = ValidateRequest(request);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var quote = await repo.AddAsync(new Quote
            {
                Author = request.Author!.Trim(),
                Text = request.Text!.Trim()
            }, ct);
            return Results.Created($"/api/quotes/{quote.Id}", ToResponse(quote));
        });

        group.MapDelete("/{id}", async (int id, IQuoteRepository repo, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }

    private static QuoteResponse ToResponse(Quote q) => new(q.Id, q.Author, q.Text, q.CreatedAtUtc);

    private static Dictionary<string, string[]> ValidateRequest(CreateQuoteRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Author))
            errors["author"] = ["Author is required."];
        else if (request.Author.Trim().Length > 100)
            errors["author"] = ["Author must be 100 characters or fewer."];

        if (string.IsNullOrWhiteSpace(request.Text))
            errors["text"] = ["Text is required."];
        else if (request.Text.Trim().Length > 1000)
            errors["text"] = ["Text must be 1000 characters or fewer."];

        return errors;
    }
}