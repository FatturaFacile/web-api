# Fattura Facile API container image. Build from the repository root:
#   docker build -f FatturaFacile.Api/Dockerfile -t fatturafacile-api .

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
COPY ["FatturaFacile.Domain/FatturaFacile.Domain.csproj", "FatturaFacile.Domain/"]
COPY ["FatturaFacile.Application/FatturaFacile.Application.csproj", "FatturaFacile.Application/"]
COPY ["FatturaFacile.Infrastructure/FatturaFacile.Infrastructure.csproj", "FatturaFacile.Infrastructure/"]
COPY ["FatturaFacile.Api/FatturaFacile.Api.csproj", "FatturaFacile.Api/"]
RUN dotnet restore "FatturaFacile.Api/FatturaFacile.Api.csproj"
COPY ["FatturaFacile.Domain/", "FatturaFacile.Domain/"]
COPY ["FatturaFacile.Application/", "FatturaFacile.Application/"]
COPY ["FatturaFacile.Infrastructure/", "FatturaFacile.Infrastructure/"]
COPY ["FatturaFacile.Api/", "FatturaFacile.Api/"]
RUN dotnet build "FatturaFacile.Api/FatturaFacile.Api.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FatturaFacile.Api/FatturaFacile.Api.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FatturaFacile.Api.dll"]
