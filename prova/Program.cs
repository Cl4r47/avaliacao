using prova.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
        
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.WebHost.UseUrls("http://0.0.0.0:8000");

var app = builder.Build();

app.UseCors("AllowAll");

var listaMusica = new List<CadastroMusica>();
var random = new Random();

app.MapGet("/", () => Results.Ok("API SkyMoon funcionando com sucesso!"));

app.MapPost("/musicas", (JsonElement body) =>
{
    var musica = new CadastroMusica
    {
        Id = random.Next(1000, 9999),
        Titulo = body.GetProperty("titulo").GetString(),
        Artista = body.TryGetProperty("artista", out var artistaProp) ? artistaProp.GetString() : null,
        Compositor = body.GetProperty("compositor").GetString(),
        Genero = body.GetProperty("genero").GetString(),
        Ano = body.GetProperty("ano").GetString()
    };

    listaMusica.Add(musica);
    return Results.Created($"/musicas/{musica.Id}", musica);
});

app.MapGet("/musicas", () => Results.Ok(listaMusica));

app.MapGet("/musicas/busca", (string titulo) =>
{
    var resultados = listaMusica
        .Where(m => !string.IsNullOrEmpty(m.Titulo) && m.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return resultados.Count > 0
        ? Results.Ok(resultados)
        : Results.NotFound(new { message = "Nenhuma música encontrada para este título." });
});

app.MapGet("/musicas/busca/artista", (string artista) =>
{
    var resultados = listaMusica
        .Where(m => !string.IsNullOrEmpty(m.Artista) && m.Artista.Contains(artista, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return resultados.Count > 0
        ? Results.Ok(resultados)
        : Results.NotFound(new { message = "Nenhuma música encontrada para este artista." });
});

app.MapGet("/musicas/busca/compositor", (string compositor) =>
{
    var resultados = listaMusica
        .Where(m => !string.IsNullOrEmpty(m.Compositor) && m.Compositor.Contains(compositor, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return resultados.Count > 0
        ? Results.Ok(resultados)
        : Results.NotFound(new { message = "Nenhuma música encontrada para este compositor." });
});

app.MapGet("/musicas/busca/genero", (string genero) =>
{
    var resultados = listaMusica
        .Where(m => !string.IsNullOrEmpty(m.Genero) && m.Genero.Contains(genero, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return resultados.Count > 0
        ? Results.Ok(resultados)
        : Results.NotFound(new { message = "Nenhuma música encontrada para este gênero." });
});

app.MapGet("/musicas/busca/ano", (string ano) =>
{
    var resultados = listaMusica
        .Where(m => !string.IsNullOrEmpty(m.Ano) && m.Ano.Contains(ano, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return resultados.Count > 0
        ? Results.Ok(resultados)
        : Results.NotFound(new { message = "Nenhuma música encontrada para este ano." });
});

app.MapPatch("/musicas/{id}", (int id, JsonElement body) =>
{
    var musica = listaMusica.FirstOrDefault(m => m.Id == id);
    if (musica is null)
    {
        return Results.NotFound(new { message = "Música não encontrada." });
    }

    if (body.TryGetProperty("titulo", out var tituloProp) && tituloProp.ValueKind != JsonValueKind.Null)
    {
        musica.Titulo = tituloProp.GetString();
    }

    if (body.TryGetProperty("artista", out var artistaProp) && artistaProp.ValueKind != JsonValueKind.Null)
    {
        musica.Artista = artistaProp.GetString();
    }

    if (body.TryGetProperty("compositor", out var compositorProp) && compositorProp.ValueKind != JsonValueKind.Null)
    {
        musica.Compositor = compositorProp.GetString();
    }

    if (body.TryGetProperty("genero", out var generoProp) && generoProp.ValueKind != JsonValueKind.Null)
    {
        musica.Genero = generoProp.GetString();
    }

    if (body.TryGetProperty("ano", out var anoProp) && anoProp.ValueKind != JsonValueKind.Null)
    {
        musica.Ano = anoProp.GetString();
    }

    return Results.Ok(musica);
});

app.MapDelete("/musicas/{id}", (int id) =>
{
    var musica = listaMusica.FirstOrDefault(m => m.Id == id);
    if (musica is null)
    {
        return Results.NotFound(new { message = "Música não encontrada." });
    }

    listaMusica.Remove(musica);
    return Results.Ok(new { message = "Música removida com sucesso.", musica });
});

app.Run();
