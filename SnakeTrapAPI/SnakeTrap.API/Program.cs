using SnakeTrap.Business;
using SnakeTrap.Common;
using SnakeTrap.DataAccess;

// ════════════════════════════════════════════════════════════════
//  SnakeTrap API — ASP.NET Core Minimal API
//  Cada endpoint aquí es un "servicio web" que el frontend consume
// ════════════════════════════════════════════════════════════════

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ────────────────────────────────────────────────────
builder.Services.AddSingleton<GameService>();

// CORS: permite que el frontend (browser) llame a esta API
// En producción, reemplazar "*" por el dominio real de Netlify
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ── Inicializar SQLite ───────────────────────────────────────────
Database.Initialize();

app.UseCors();

// ── Leaderboard público (sin autenticación) ──────────────────────
// GET /leaderboard — página HTML con el top 10
app.MapGet("/leaderboard", (GameService svc) =>
{
    var entries = svc.GetLeaderboard();
    var rows = string.Join("", entries.Select((e, i) =>
        $"<tr><td>{i+1}</td><td>{e.Username}</td><td>{e.Score}</td></tr>"));

    var css = "body{font-family:system-ui;background:#0F172A;color:#E2E8F0;display:flex;flex-direction:column;align-items:center;padding:40px 20px}" +
              "h1{font-size:36px;margin-bottom:8px;color:#22C55E}" +
              "p{color:#64748B;margin-bottom:32px}" +
              "table{border-collapse:collapse;width:100%;max-width:480px}" +
              "th{background:#1E293B;padding:12px 16px;text-align:left;font-size:12px;text-transform:uppercase;letter-spacing:1.5px;color:#64748B}" +
              "td{padding:12px 16px;border-bottom:1px solid #1E293B}" +
              "tr:first-child td{color:#F59E0B;font-weight:700}" +
              "tr:nth-child(2) td{color:#94A3B8}" +
              "tr:nth-child(3) td{color:#B45309}";

    var html = "<!DOCTYPE html><html lang='es'><head>" +
               "<meta charset='UTF-8'>" +
               "<title>SnakeTrap Leaderboard</title>" +
               "<meta http-equiv='refresh' content='30'>" +
               $"<style>{css}</style></head><body>" +
               "<h1>SnakeTrap</h1>" +
               "<p>Se actualiza cada 30 segundos</p>" +
               "<table><tr><th>#</th><th>Jugador</th><th>Puntaje</th></tr>" +
               rows +
               "</table></body></html>";

    return Results.Content(html, "text/html");
});

// ── Endpoints de la API (consumidos por el juego en JS) ──────────

// POST /api/register — registrar un jugador, devuelve sessionId
app.MapPost("/api/register", (RegisterRequest req, GameService svc) =>
{
    try
    {
        var sessionId = svc.RegisterPlayer(req.Username);
        return Results.Ok(new { sessionId });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// POST /api/checkpoint — guardar progreso del jugador
app.MapPost("/api/checkpoint", (CheckpointRequest req, GameService svc) =>
{
    try
    {
        svc.SaveCheckpoint(req.SessionId, req.Level, req.Score);
        return Results.Ok(new { saved = true });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// GET /api/checkpoint/{sessionId} — recuperar checkpoint guardado
app.MapGet("/api/checkpoint/{sessionId}", (string sessionId, GameService svc) =>
{
    var cp = svc.GetCheckpoint(sessionId);
    return cp is null ? Results.NotFound() : Results.Ok(cp);
});

// POST /api/leaderboard — guardar puntaje final
app.MapPost("/api/leaderboard", (LeaderboardRequest req, GameService svc) =>
{
    svc.SaveScore(req.SessionId, req.Username, req.Score);
    return Results.Ok(new { saved = true });
});

// GET /api/leaderboard — top 10 en JSON (para el sidebar del juego)
app.MapGet("/api/leaderboard", (GameService svc) =>
    Results.Ok(svc.GetLeaderboard()));

// DELETE /api/checkpoints/{sessionId} — limpiar checkpoints al terminar
app.MapDelete("/api/checkpoints/{sessionId}", (string sessionId, GameService svc) =>
{
    svc.DeleteCheckpoints(sessionId);
    return Results.NoContent();
});

app.Run();
