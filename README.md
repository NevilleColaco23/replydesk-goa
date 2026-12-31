# ReplyDesk Goa

ReplyDesk Goa helps the owner of a small Goan guesthouse answer guest messages. It will draft each reply from the owner's own rates and house rules, and send nothing until the owner approves it.

This is a personal learning project. All guesthouse data in it is made up.

## Status

Step 1 of 6: the API saves and lists guest messages for one demo guesthouse. There is no AI, web page or login yet, so don't put it online.

1. **Basics:** API, MongoDB, sample guesthouse ← done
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
docker compose up -d mongo
dotnet run --project src/ReplyDesk.Api
```

`src/ReplyDesk.Api/requests.http` has example requests you can send from Visual Studio, Rider or VS Code (with the REST Client extension).

## Test it

Docker must be running, because the tests start their own MongoDB.

```
dotnet test
```

## API

| Request | What it does |
| --- | --- |
| `GET /api/businesses/{businessId}` | Shows a guesthouse with its rooms and rates |
| `POST /api/businesses/{businessId}/messages` | Saves a guest message (`guestName`, `text`) |
| `GET /api/businesses/{businessId}/messages` | Lists messages, newest first. Optional: `status`, `limit` |
| `GET /api/businesses/{businessId}/messages/{messageId}` | Shows one message |
| `GET /health/live`, `GET /health/ready` | Health checks for Kubernetes |

## Where things are

- `src/ReplyDesk.Api/Messages`: message model and endpoints
- `src/ReplyDesk.Api/Businesses`: guesthouse, rooms, rates and the demo data
- `src/ReplyDesk.Api/Data`: all MongoDB access
- `tests/ReplyDesk.Api.Tests`: tests that run the real API against a real MongoDB
