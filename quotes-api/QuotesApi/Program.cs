var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var quotes = new List<Quote>
{
    new(1, "Ada Lovelace", "That brain of mine is something more than merely mortal.")
};
var nextId = 2;

app.MapGet("/api/quotes", (int page = 1, int size = 10) =>
    quotes.Skip((page - 1) * size).Take(size));

app.MapGet("/api/quotes/{id}", (int id) =>
{
    var quote = quotes.FirstOrDefault(q => q.Id == id);
    return quote is null ? Results.NotFound() : Results.Ok(quote);
});

app.MapPost("/api/quotes", (CreateQuoteRequest request) =>
{
    var quote = new Quote(nextId++, request.Author, request.Text);
    quotes.Add(quote);
    return Results.Created($"/api/quotes/{quote.Id}", quote);
});

app.MapDelete("/api/quotes/{id}", (int id) =>
{
    var quote = quotes.FirstOrDefault(q => q.Id == id);
    if (quote is null) return Results.NotFound();

    quotes.Remove(quote);
    return Results.NoContent();
});

app.Run();

record Quote(int Id, string Author, string Text);
record CreateQuoteRequest(string Author, string Text);