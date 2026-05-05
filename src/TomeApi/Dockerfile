FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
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

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish src/TomeApi/TomeApi.csproj \
    -c $BUILD_CONFIGURATION \
    --no-build \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "VictorFrye.Arcanum.TomeApi.dll"]
