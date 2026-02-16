# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Marigold is a .NET 10.0 CLI tool for placing trade orders via Saxo Bank's OpenAPI. It uses **Spectre.Console.Cli** for command-line parsing and rich console output.

## Build & Run Commands

```bash
dotnet build Marigold/Marigold.csproj    # Build the project
dotnet run --project Marigold             # Run the CLI
```

No test framework or linter is currently configured.

## Architecture

- **Single-command CLI** using the Spectre.Console `AsyncCommand<TSettings>` pattern
- `Program.cs` — Entry point; registers the `place-order` command via `CommandApp`
- `PlaceOrderCommand.cs` — Core logic: validates input, builds an HTTP request to `https://gateway.saxobank.com/sim/openapi/trade/v2/orders`, and handles the response
- `PlaceOrderRequest.cs` — Immutable C# record used as the JSON request body
- Enums (`AssetType`, `OrderDirection`, `PlaceableOrderType`) — Constrain valid order parameters

## Key Conventions

- C# records with `required` properties for DTOs
- Nullable reference types enabled project-wide
- Command settings are defined as a nested `Settings` class inside the command, decorated with Spectre.Console option attributes
