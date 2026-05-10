FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/ComprasProgramadas.API/ComprasProgramadas.API.csproj", "src/ComprasProgramadas.API/"]
COPY ["src/ComprasProgramadas.Application/ComprasProgramadas.Application.csproj", "src/ComprasProgramadas.Application/"]
COPY ["src/ComprasProgramadas.Domain/ComprasProgramadas.Domain.csproj", "src/ComprasProgramadas.Domain/"]
COPY ["src/ComprasProgramadas.Infrastructure/ComprasProgramadas.Infrastructure.csproj", "src/ComprasProgramadas.Infrastructure/"]

RUN dotnet restore "src/ComprasProgramadas.API/ComprasProgramadas.API.csproj"

COPY . .

RUN dotnet build "src/ComprasProgramadas.API/ComprasProgramadas.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/ComprasProgramadas.API/ComprasProgramadas.API.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ComprasProgramadas.API.dll"]
