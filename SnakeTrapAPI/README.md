# SnakeTrap API

## Correr local

```bash
cd SnakeTrap.API
dotnet run
# API disponible en http://localhost:5000
```

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /leaderboard | Página HTML pública con el top 10 |
| POST   | /api/register | Registrar jugador → devuelve sessionId |
| POST   | /api/checkpoint | Guardar progreso |
| GET    | /api/checkpoint/{sessionId} | Recuperar progreso |
| POST   | /api/leaderboard | Guardar puntaje final |
| GET    | /api/leaderboard | Top 10 en JSON |
| DELETE | /api/checkpoints/{sessionId} | Limpiar checkpoints |

## Deploy en Railway

1. Crear cuenta en railway.app
2. New Project → Deploy from GitHub repo
3. Seleccionar la carpeta SnakeTrap.API como root
4. Railway detecta .NET automáticamente
5. Variables de entorno: ninguna necesaria (SQLite se crea automático)
6. Copiar el URL generado y pegarlo en index.html como API_URL
