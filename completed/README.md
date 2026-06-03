# GitHub Copilot Lab - Music Store Completed Solution

## Prerequisites

- .NET 8 SDK (`dotnet --list-sdks` should include an 8.x SDK)

## Run the Console App

```bash
cd completed
dotnet run --project MusicStore/MusicStore.csproj
```

## Run the Test Suite

```bash
cd completed
dotnet test MusicStore.sln
```

## Notes

- The app reads album data from `MusicStore/albums.json`.
- `albums.json` is copied to the output directory at build time.
