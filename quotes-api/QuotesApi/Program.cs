var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var quotes = new List<Quote>
{
    new(1, "Ada Lovelace", "That brain of mine is something more than merely mortal.")
};

app.MapGet("/api/quotes", () => quotes);

app.Run();

record Quote(int Id, string Author, string Text);