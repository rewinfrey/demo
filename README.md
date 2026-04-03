# DocFlow

A demo document processing API for learning AI-assisted development workflows.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (10.0 or later)

### Installing the .NET SDK

**macOS (Homebrew):**
```bash
brew install dotnet
```

**Windows:**

Download and run the installer from https://dotnet.microsoft.com/download

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update && sudo apt-get install -y dotnet-sdk-10.0
```

Verify your installation:
```bash
dotnet --version
```

## Getting Started

```bash
git clone https://github.com/rewinfrey/demo.git
cd demo
dotnet build
dotnet test
```

## Running the App

The app has two components: an **API server** and a **CLI client**.

### 1. Start the API server

In one terminal:
```bash
dotnet run --project src/DocFlow.Api
```

The server will start on `http://localhost:5035`. On first run, it automatically creates a SQLite database and seeds it with sample document data.

### 2. Use the CLI client

In a separate terminal, use the CLI to interact with the API:

**List all documents:**
```bash
dotnet run --project src/DocFlow.Cli -- list
```

**Get a document by ID:**
```bash
dotnet run --project src/DocFlow.Cli -- get 1
```

**Submit a new document:**
```bash
dotnet run --project src/DocFlow.Cli -- submit invoice-042.pdf
```

You can also specify content type and file size:
```bash
dotnet run --project src/DocFlow.Cli -- submit report.docx application/vnd.openxmlformats 204800
```

**Get a processing summary for a date range:**
```bash
dotnet run --project src/DocFlow.Cli -- summary --from 2026-03-01 --to 2026-04-02
```

### CLI Help

```bash
dotnet run --project src/DocFlow.Cli
```

## Running Tests

```bash
dotnet test
```

Tests are integration tests that run against a real in-memory SQLite database.

## API Reference

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/documents` | List all documents |
| `GET` | `/api/documents/{id}` | Get a document by ID |
| `POST` | `/api/documents` | Submit a new document |
| `GET` | `/api/summary?from=...&to=...` | Processing summary for a date range |

## Project Structure

```
demo/
├── src/
│   ├── DocFlow.Api/          # Web API server
│   │   ├── Models/           # Domain types (Document, ProcessingSummary, ApiError)
│   │   ├── Data/             # EF Core DbContext and seed data
│   │   ├── Services/         # Business logic (IDocumentService)
│   │   └── Endpoints/        # HTTP endpoint definitions
│   └── DocFlow.Cli/          # CLI client
└── tests/
    └── DocFlow.Api.Tests/    # Integration tests (xUnit)
```
