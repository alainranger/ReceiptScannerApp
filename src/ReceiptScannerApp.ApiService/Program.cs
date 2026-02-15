using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.AI;
using ReceiptScannerApp.ApiService.Model;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Chat client Ollama
// builder.Services.AddChatClient(
//     new OllamaApiClient(
//         new Uri("http://ollama:11434"),
//         "llama3.2-vision"));
builder.AddOllamaApiClient("llama")
       .AddChatClient();

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 10_000_000;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapGet("/", () => "API service is running. Navigate to /scan to upload a receipt.");

app.MapPost("/scan", async (
    IFormFile image,
    IChatClient chatClient) =>
{
    if (image == null || image.Length == 0)
        return Results.BadRequest("Image manquante");

    if (!image.ContentType.StartsWith("image/"))
        return Results.BadRequest("Format invalide");

    using var ms = new MemoryStream();
    await image.CopyToAsync(ms);

    var system = new ChatMessage(ChatRole.System,
    """
    Extract receipt data.
    Return JSON with items, subtotal, taxes, total.
    Don't hallucinate values.
    """);

    var user = new ChatMessage(ChatRole.User, "Scan receipt");
    user.Contents.Add(
        new DataContent(ms.ToArray(), image.ContentType));

    var result = await chatClient.GetResponseAsync<Receipt>(
        [system, user],
        new ChatOptions { Temperature = 0 });

    return Results.Ok(result.Result);
});

app.MapDefaultEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
