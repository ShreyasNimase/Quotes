var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var quotes = new List<Quote>
{
    new(1, "Ada Lovelace", "That brain of mine is something more than merely mortal.")
};
var nextId = 2;

app.MapGet("/api/quotes", (int page = 1, int size = 10) =>
{
    var errors = new Dictionary<string, string[]>();
    if (page < 1) errors["page"] = ["page must be 1 or greater."];
    if (size < 1 || size > 100) errors["size"] = ["size must be between 1 and 100."];
    if (errors.Count > 0) return Results.ValidationProblem(errors);

    return Results.Ok(quotes.Skip((page - 1) * size).Take(size));
});

app.MapGet("/api/quotes/{id}", (int id) =>
{
    var quote = quotes.FirstOrDefault(q => q.Id == id);
    return quote is null ? Results.NotFound() : Results.Ok(quote);
});

app.MapPost("/api/quotes", (CreateQuoteRequest request) =>
{
    var errors = ValidateRequest(request);
    if (errors.Count > 0) return Results.ValidationProblem(errors);

    var quote = new Quote(nextId++, request.Author!.Trim(), request.Text!.Trim());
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

static Dictionary<string, string[]> ValidateRequest(CreateQuoteRequest request)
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

record Quote(int Id, string Author, string Text);
record CreateQuoteRequest(string? Author, string? Text);