FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS base
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS builder
ARG BUILD_CONFIGURATION=Release
WORKDIR /source

COPY Directory.Packages.props .
COPY nuget.config .

COPY src/Core/*.csproj src/Core/
COPY src/ServiceDefaults/*.csproj src/ServiceDefaults/
COPY src/TomeApi/*.csproj src/TomeApi/

RUN dotnet restore src/TomeApi/TomeApi.csproj

COPY src/ src/

RUN dotnet build src/TomeApi/TomeApi.csproj -c $BUILD_CONFIGURATION --no-restore

FROM builder AS publisher
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish src/TomeApi/TomeApi.csproj \
    -c $BUILD_CONFIGURATION \
    --no-build \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS runner
WORKDIR /app
COPY --from=publisher /app/publish .

ENTRYPOINT ["dotnet", "VictorFrye.Arcanum.TomeApi.dll"]
