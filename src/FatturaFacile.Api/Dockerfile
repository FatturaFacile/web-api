# Fattura Facile API container image. Build from the repository root:
#   docker build -f src/FatturaFacile.Api/Dockerfile -t fatturafacile-api .

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Shared build settings first, so the restore layer is cached until a project or package version changes.
COPY ["global.json", "Directory.Build.props", "Directory.Packages.props", ".editorconfig", "README.md", "./"]
COPY ["assets/", "assets/"]
COPY ["schemas/", "schemas/"]
COPY ["src/FatturaFacile.Domain/FatturaFacile.Domain.csproj", "src/FatturaFacile.Domain/"]
COPY ["src/FatturaFacile.Application/FatturaFacile.Application.csproj", "src/FatturaFacile.Application/"]
COPY ["src/FatturaFacile.Infrastructure/FatturaFacile.Infrastructure.csproj", "src/FatturaFacile.Infrastructure/"]
COPY ["src/FatturaFacile.Migrations.PostgreSql/FatturaFacile.Migrations.PostgreSql.csproj", "src/FatturaFacile.Migrations.PostgreSql/"]
COPY ["src/FatturaFacile.Migrations.Sqlite/FatturaFacile.Migrations.Sqlite.csproj", "src/FatturaFacile.Migrations.Sqlite/"]
COPY ["src/FatturaFacile.Api/FatturaFacile.Api.csproj", "src/FatturaFacile.Api/"]
RUN dotnet restore "src/FatturaFacile.Api/FatturaFacile.Api.csproj"
COPY ["src/FatturaFacile.Domain/", "src/FatturaFacile.Domain/"]
COPY ["src/FatturaFacile.Application/", "src/FatturaFacile.Application/"]
COPY ["src/FatturaFacile.Infrastructure/", "src/FatturaFacile.Infrastructure/"]
COPY ["src/FatturaFacile.Migrations.PostgreSql/", "src/FatturaFacile.Migrations.PostgreSql/"]
COPY ["src/FatturaFacile.Migrations.Sqlite/", "src/FatturaFacile.Migrations.Sqlite/"]
COPY ["src/FatturaFacile.Api/", "src/FatturaFacile.Api/"]

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# The CI build that precedes every deploy runs the analyzers and the code style rules: running them again here took the
# image build past 40 minutes. Compiler warnings still fail the build.
RUN dotnet publish "src/FatturaFacile.Api/FatturaFacile.Api.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish \
    /p:UseAppHost=false /p:RunAnalyzers=false /p:EnforceCodeStyleInBuild=false
RUN mkdir -p /app/empty

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# The app runs as a non-root user: it needs to own the folders it writes to, which deployments keep in volumes.
COPY --from=publish --chown=$APP_UID /app/empty ./App_Data
COPY --from=publish --chown=$APP_UID /app/empty /home/app/.aspnet
ENTRYPOINT ["dotnet", "FatturaFacile.Api.dll"]
