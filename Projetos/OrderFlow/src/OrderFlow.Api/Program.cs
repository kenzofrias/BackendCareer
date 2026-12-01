using OrderFlow.Api.Requests;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(); //Adiciona um serviço para gerar documentação OpenAPI (Swagger) para a API.
builder.Services.AddValidation();

var app = builder.Build(); //Constrói a aplicação web com base nas configurações definidas no builder.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
} // Se a aplicação estiver em ambiente de desenvolvimento, mapeia o endpoint para a documentação OpenAPI (Swagger), permitindo que os desenvolvedores visualizem e testem a API.

app.UseHttpsRedirection(); // Adiciona um middleware que redireciona automaticamente solicitações HTTP para HTTPS, garantindo que a comunicação seja segura.

app.MapGet("/api/status", () =>
{
    return Results.Ok(new
    {
        application = "OrderFlow",
        status = "Online",
        message = "A API está funcionando!"
    });
});

app.MapPost("/api/products", (CreateProductRequest request) =>
{
    return Results.Created("/api/products/1", request);
});

app.Run();