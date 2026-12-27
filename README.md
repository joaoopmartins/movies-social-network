# Movies Social Network

An academic movie social network developed with ASP.NET Core MVC, Entity Framework Core, SQL Server and the TMDb API.

The application allows users to discover movies, publish reviews, participate in discussions and manage public and private movie lists.

The project originated as the second practical assignment for the Web Programming and Databases curricular unit. It was subsequently refactored to improve code organisation, security, database management, external API integration and containerised deployment.

## Academic Context

- **Institution:** Instituto Politécnico de Portalegre
- **School:** Escola Superior de Tecnologia e Gestão (ESTG)
- **Course:** CTeSP – Tecnologias e Programação de Sistemas de Informação (TPSI)
- **Curricular Unit:** Programação Web e Bases de Dados (PWBD)
- **Academic Year:** 2023/2024
- **Project:** Practical Assignment 2

## Overview

Movies Social Network combines a movie catalogue with social networking features.

Movie information is retrieved from the TMDb API, while reviews, discussions and personal lists are stored in SQL Server.

ASP.NET Core Identity manages user accounts and authentication. Protected operations require authentication, and list management is restricted to the list owner.

## Technologies

| Technology | Purpose |
|---|---|
| .NET 6 | Application runtime |
| ASP.NET Core MVC | Web application |
| ASP.NET Core Identity | Account management and authentication |
| Entity Framework Core | Database access |
| SQL Server 2022 | Relational databases |
| TMDb API | Movie information and search |
| Razor | Server-rendered views |
| Bootstrap | Responsive interface |
| JavaScript | Client-side interactions |
| Docker | Container images |
| Docker Compose | Container orchestration |
| xUnit | Unit testing |

## Features

### Movie Catalogue

- Browse now playing movies
- Browse popular movies
- Browse top-rated movies
- Browse upcoming movies
- Search movies by title
- View movie details
- View available trailers

### Account Management

- User registration
- User login and logout
- Authentication with ASP.NET Core Identity
- Protected actions for authenticated users

### Movie Reviews

- Publish movie reviews
- Rate movies from 1 to 5
- View movie reviews
- Calculate average ratings

### Discussions

- Create movie discussions
- Reply to discussions
- Reply to existing replies
- View nested discussion threads

### Movie Lists

- Create personal movie lists
- Set lists as public or private
- Add movies to lists
- Remove movies from lists
- Edit and delete personal lists
- Browse public lists
- Restrict modification to the list owner

### Social Feed

- Browse recent movie reviews
- Browse recent discussions
- Navigate between feed pages
- Open associated movie details

## Screenshots

### Movie Catalogue

![Movie Catalogue](docs/images/home.png)

### Movie Search

![Movie Search](docs/images/search.png)

### Movie Details

![Movie Details](docs/images/movie-details.png)

### Social Feed

![Social Feed](docs/images/feed.png)

### Movie Lists

![Movie Lists](docs/images/lists.png)

### Threaded Discussions

![Threaded Discussions](docs/images/discussion.png)

## User Permissions

| Feature | Guest | Authenticated User |
|---|---|---|
| Browse movies | Yes | Yes |
| Search movies | Yes | Yes |
| View movie details | Yes | Yes |
| View reviews | Yes | Yes |
| View discussions | Yes | Yes |
| Browse public lists | Yes | Yes |
| Publish reviews | No | Yes |
| Create discussions | No | Yes |
| Reply to discussions | No | Yes |
| Create personal lists | No | Yes |
| Access own private lists | No | Yes |
| Modify own lists | No | Yes |
| Modify another user's lists | No | No |

## Architecture

The application follows the Model-View-Controller (MVC) pattern.

The web application communicates with two SQL Server databases and the external TMDb API.

```mermaid
flowchart TD
    U["Browser"] --> W["ASP.NET Core MVC"]
    W --> A["ASP.NET Core Identity"]
    W --> S["Movies Database Context"]
    W --> T["TMDb Service"]
    A --> I["Identity Database"]
    S --> D["Movies Database"]
    T --> API["TMDb API"]
```

### Database Organisation

| Database | Responsibility |
|---|---|
| MoviesSocialNetwork_Db | Reviews, discussions, movie lists and ratings |
| MoviesSocialNetworkIdentity_Db | User accounts and authentication |

Movie metadata is retrieved from TMDb. Movie identifiers are stored locally to associate films with reviews, discussions and lists.

## Project Structure

```text
movies-social-network/
├── ESTG-Movies-Social-Network/
│   └── ESTG-Movies-Social-Network/
│       ├── Areas/
│       │   └── Identity/
│       ├── Controllers/
│       ├── Migrations/
│       ├── Models/
│       ├── Services/
│       ├── Views/
│       ├── wwwroot/
│       ├── appsettings.json
│       ├── Program.cs
│       └── ESTG-Movies-Social-Network.csproj
├── tests/
│   └── MoviesSocialNetwork.Tests/
├── docs/
│   └── images/
├── .dockerignore
├── .env.example
├── .gitignore
├── compose.yaml
├── Dockerfile
└── README.md
```

## Requirements

### Docker Deployment

- Docker Engine or Docker Desktop
- Docker Compose
- A compatible environment for SQL Server 2022
- A TMDb API Read Access Token

### Local Development

- A compatible .NET SDK for .NET 6
- SQL Server
- A TMDb API Read Access Token

## Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/joaoopmartins/movies-social-network.git
cd movies-social-network
```

### 2. Configure Environment Variables

Copy the example environment file.

```bash
cp .env.example .env
```

Set the following variables in `.env`.

```dotenv
SQL_PASSWORD=
TMDB_READ_ACCESS_TOKEN=
```

Use a strong SQL Server password and a valid TMDb Read Access Token.

The TMDb token must be provided without the `Bearer` prefix.

Never commit the `.env` file.

### 3. Start the Application

```bash
docker compose up --build -d
```

Docker Compose builds the web application and starts SQL Server.

### 4. Open the Application

Visit

http://localhost:8080

### 5. Check Container Status

```bash
docker compose ps
```

View application logs

```bash
docker compose logs -f web
```

View SQL Server logs

```bash
docker compose logs -f sql
```

## Docker Services

| Service | Purpose |
|---|---|
| `web` | ASP.NET Core MVC application |
| `sql` | SQL Server 2022 |

| Service | Address |
|---|---|
| Web application | `http://localhost:8080` |
| SQL Server | Internal Docker network, port 1433 |

The SQL Server data is stored in the `sql-data` Docker volume.

## Configuration

| Variable | Description |
|---|---|
| `SQL_PASSWORD` | SQL Server administrator password |
| `TMDB_READ_ACCESS_TOKEN` | TMDb API authentication token |

Inside the Docker network, the SQL Server hostname is `sql`.

## Database Initialisation

When database initialisation is enabled, the application creates the required databases if they do not exist.

The startup process also includes a compatibility check for the list visibility column.

Existing database schemas may require additional migration steps when the application model changes.

The Docker volume preserves SQL Server data between container restarts.

## Local Development

Restore NuGet dependencies.

```bash
dotnet restore ESTG-Movies-Social-Network/ESTG-Movies-Social-Network/ESTG-Movies-Social-Network.csproj
```

Build the application.

```bash
dotnet build ESTG-Movies-Social-Network/ESTG-Movies-Social-Network/ESTG-Movies-Social-Network.csproj
```

Run the application.

```bash
dotnet run --project ESTG-Movies-Social-Network/ESTG-Movies-Social-Network/ESTG-Movies-Social-Network.csproj
```

For local execution outside Docker, configure both database connection strings to use an accessible SQL Server instance.

Configure the TMDb token through environment variables or .NET user secrets.

## Automated Tests

The test project uses xUnit to validate the TMDb service.

The tests use a simulated HTTP handler, allowing the service to be tested without connecting to the external API.

### Run Unit Tests

```bash
dotnet test tests/MoviesSocialNetwork.Tests/MoviesSocialNetwork.Tests.csproj
```

Run tests in Release configuration.

```bash
dotnet test tests/MoviesSocialNetwork.Tests/MoviesSocialNetwork.Tests.csproj -c Release
```

### Unit Test Coverage

- Successful movie searches
- Bearer authentication headers
- Query encoding
- Missing and invalid tokens
- HTTP error responses
- Invalid JSON responses
- Network failures
- Movie detail deserialisation
- Duplicate movie identifiers
- YouTube trailer filtering

### HTTP Testing

The HTTP collection validates public pages and protected routes.

The following areas are covered

- Movie catalogue
- Movie search
- Movie details
- Reviews
- Discussions
- Social feed
- Public lists
- Login and registration
- Unauthenticated access restrictions

Movie-related HTTP checks require a valid TMDb token and internet access.

## Portainer Deployment

The application can also be deployed through Portainer.

### 1. Build the Web Image

On the Docker host, from the repository root, run

```bash
docker build -t movies-social-network:1.0 .
```

### 2. Create a Stack

In Portainer, open **Stacks** and select **Add stack**.

Use the project's Compose configuration.

When deploying through the Web editor, replace the `build: .` entry with

```yaml
image: movies-social-network:1.0
```

The image must be available on the Docker endpoint where the stack is deployed.

### 3. Configure Environment Variables

Add the following variables in the stack configuration

- `SQL_PASSWORD`
- `TMDB_READ_ACCESS_TOKEN`

### 4. Deploy the Stack

Deploy the stack and verify that both services are running.

Open

http://localhost:8080

For a remote Docker host, replace `localhost` with the host address.

## Docker Data Management

Stop the services while retaining database data.

```bash
docker compose down
```

To remove the containers and their associated named volumes

```bash
docker compose down -v
```

**Warning:** Removing the SQL Server volume permanently deletes the databases stored in that volume.

## Security

- ASP.NET Core Identity manages user passwords.
- Protected actions require authentication.
- List modifications are restricted to the list owner.
- Public and private lists have separate access rules.
- State-changing forms use antiforgery protection.
- API tokens are supplied through configuration.
- Local environment files must remain outside version control.

The included configuration is intended for local development and academic demonstrations.

Before public deployment, upgrade the unsupported .NET 6 runtime and configure HTTPS, secure secret storage, production authentication settings and a least-privilege database account.

## Troubleshooting

### Movies Are Not Loading

Verify that `TMDB_READ_ACCESS_TOKEN` contains a valid TMDb Read Access Token.

Check the web container logs

```bash
docker compose logs web
```

Confirm that the container has internet access.

### SQL Server Connection Failed

Verify that SQL Server has started successfully.

```bash
docker compose logs sql
```

Check that the configured password matches the SQL Server password.

An existing SQL Server volume may retain the password from its initial configuration.

### Port 8080 Is Already in Use

Check whether another container is using the port.

```bash
docker ps
```

Change the host port in `compose.yaml` if necessary.

### Authentication Problems After Restarting Containers

Try signing in again using a private browser window.

Container recreation can invalidate existing authentication or antiforgery cookies when data protection keys are not persisted.

### Unit Tests Fail to Restore

Check the installed SDK and NuGet configuration.

```bash
dotnet --list-sdks
dotnet restore tests/MoviesSocialNetwork.Tests/MoviesSocialNetwork.Tests.csproj
```

## Project Status

The application supports movie discovery, authenticated social interactions, public and private lists, and local containerised deployment.

The project includes HTTP checks and unit tests for the TMDb integration.

## Attribution

This product uses the [TMDB API](https://www.themoviedb.org/) but is not endorsed or certified by TMDB.

## Author

João Martins

Computer Engineering Student
