# FederationFootball

A .NET 8.0 application for managing a football federation, including teams, players, coaches, contracts, and trophies.

## Project Structure

This solution follows a Clean Architecture pattern with three main layers:

```
FederationFootball/
├── AM.ApplicationCore/          (Domain Layer)
│   └── Domain/
│       ├── Membre.cs           (Abstract class)
│       ├── Entraineur.cs       (Inherits from Membre)
│       ├── Joueur.cs           (Inherits from Membre)
│       ├── Equipe.cs
│       ├── Trophee.cs
│       └── Contrat.cs
│
├── AM.Infrastructure/           (Data Access Layer)
│   ├── Data/
│   │   └── FederationContext.cs (Entity Framework DbContext)
│   └── Migrations/              (EF Migrations)
│
└── AM.UI.Console/               (Presentation Layer)
    └── Program.cs
```

## Technologies Used

- .NET 8.0
- Entity Framework Core
- SQL Server (LocalDB)

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server LocalDB

### Building the Project

```bash
dotnet build FederationFootball.sln
```

### Running the Application

```bash
dotnet run --project AM.UI.Console
```

### Database Migrations

To create the initial database migration:

```bash
dotnet ef migrations add InitialCreate --project AM.Infrastructure
```

To apply migrations to the database:

```bash
dotnet ef database update --project AM.Infrastructure
```

## Domain Model

- **Membre**: Abstract base class for federation members
  - **Entraineur**: Coach/Manager
  - **Joueur**: Player
- **Equipe**: Football team
- **Contrat**: Contract between a player and a team
- **Trophee**: Trophy/Award (can be won by teams or players)

