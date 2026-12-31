# ReplyDesk Goa

ReplyDesk Goa helps the owner of a small Goan guesthouse answer guest messages. It will draft each reply from the owner's own rates and house rules, and send nothing until the owner approves it.

This is a personal learning project. All guesthouse data in it is made up.

## Status

Step 2 of 6: the API saves guest messages and draft replies, and records the reply the owner approves. There is no AI, web page or login yet, and approved replies are only stored, not sent. Don't put it online.

1. **Basics:** API, SQL Server, sample guesthouse ← done
2. Inbox: Angular guest chat and owner approval screen
3. AI drafts: Azure OpenAI with Azure AI Search in .NET, plus a small Python (FastAPI) service that sorts messages
4. Live demo: Terraform and Azure Container Apps
5. Kubernetes on a local cluster
6. Azure Kubernetes Service proof run

## Run it

You need [Docker Desktop](https://www.docker.com/products/docker-desktop/).

```
docker compose up --build
```

Then open <http://localhost:5107/api/businesses/casa-mango> to see the demo guesthouse.

To run the API from your editor instead, install the [.NET 10 SDK](https://dotnet.microsoft.com/download) and start only the database:

```
docker compose up -d --wait sql
dotnet run --project src/ReplyDesk.Api
```

`src/ReplyDesk.Api/requests.http` has example requests you can send from Visual Studio, Rider or VS Code (with the REST Client extension).

## Test it

Docker must be running, because the tests start their own SQL Server.

```
dotnet test
```

## How changes are made

1. Each change starts on its own branch. Much of the code is written with Claude, an AI coding tool.
2. A bot opens a pull request, and the tests run on it.
3. Nev reviews the code. `main` only accepts a pull request that Nev has approved and that passes the tests.

## API

| Request | What it does |
| --- | --- |
| `GET /api/businesses/{businessId}` | Shows a guesthouse with its rooms and rates |
| `POST /api/businesses/{businessId}/messages` | Saves a guest message (`guestName`, `text`) |
| `GET /api/businesses/{businessId}/messages` | Lists messages, newest first. Optional: `status`, `limit` |
| `GET /api/businesses/{businessId}/messages/{messageId}` | Shows one message |
| `PUT .../messages/{messageId}/draft` | Saves a draft reply (`text`), or replaces it |
| `DELETE .../messages/{messageId}/draft` | Rejects the draft |
| `POST .../messages/{messageId}/reply` | Approves a reply. `text` is the draft, with any edits by the owner |
| `GET /health/live`, `GET /health/ready` | Health checks for Kubernetes |

## Architecture

The code follows Clean Architecture. Each layer only knows the ones below it in this list:

1. `src/ReplyDesk.Api`: HTTP endpoints, request checks and health checks. It also connects the layers at startup.
2. `src/ReplyDesk.Infrastructure`: SQL Server access with Entity Framework Core, migrations and the demo data
3. `src/ReplyDesk.Application`: what the app can do, and the interfaces it needs from Infrastructure
4. `src/ReplyDesk.Domain`: the guesthouse, rooms, rates and messages, with no dependencies

`tests/ReplyDesk.Api.Tests` runs the real API against a real SQL Server.

## Change the database

After changing a class that is stored in the database, create a migration:

```
dotnet tool restore
dotnet ef migrations add NameOfTheChange -p src/ReplyDesk.Infrastructure -s src/ReplyDesk.Api -o Persistence/Migrations
```

The API applies migrations when it starts on your computer. That is off by default elsewhere (`Database:MigrateOnStartup`).
