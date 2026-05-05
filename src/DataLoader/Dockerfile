FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY Directory.Packages.props .
COPY nuget.config .

COPY src/Core/*.csproj src/Core/
COPY src/DataLoader/*.csproj src/DataLoader/
COPY src/TomeApi/*.csproj src/TomeApi/
COPY src/ServiceDefaults/*.csproj src/ServiceDefaults/

ENV PATH="$PATH:/root/.dotnet/tools"
RUN dotnet tool install --global dotnet-ef

RUN dotnet restore src/DataLoader/DataLoader.csproj

COPY src/ src/

RUN dotnet build src/DataLoader/DataLoader.csproj -c Release --no-restore

FROM build AS publish
WORKDIR /source

RUN dotnet ef migrations bundle \
    --output /source/efbundle \
    --no-build \
    --configuration Release \
    --project src/Core \
    --startup-project src/DataLoader \
    --context TomesDbContext

FROM base AS run
WORKDIR /app

COPY --chmod=755 --from=publish /source/efbundle .
COPY --from=publish /source/src/DataLoader/appsettings.json .

ENTRYPOINT ["./efbundle"]
