# Hungry Monster Catering Analysis

ASP.NET Core Razor Pages application for entering catering records and finding the year in which the largest number of different companies used catering services at least once.

## Requirements

- .NET 8 SDK
- Any modern web browser

## Run the application

From this folder:

```bash
dotnet run
```

Then open:

```text
http://localhost:5168
```

From the repository root, you can also run:

```bash
dotnet run --project KOLOKWIUM/HungryMonsterCatering/HungryMonsterCatering.csproj
```

## How the analysis works

The application groups records by year. For each year, it counts unique client names only when the number of meals is greater than zero. Client names are trimmed and compared without case differences, so `Google`, ` google `, and `GOOGLE` count as one company in the same year.

If several years have the same highest company count, the smallest year is selected and all tied years are shown. If there are no records, the application displays `Please enter data before analysis.`

## Data storage

All data is stored only in memory in `List<CateringRecord>`. There is no database, file storage, or serialization. Data is lost when the application stops.

## Main concepts demonstrated

- classes and objects
- encapsulation and property validation
- generic collection `List<T>`
- interface-based service usage
- dependency injection
- LINQ grouping and filtering
- Razor Pages forms and validation
