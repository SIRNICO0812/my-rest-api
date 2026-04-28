# === 1. Build-Stage ===
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Projektdateien kopieren
COPY *.csproj ./
COPY ./Controllers ./Controllers
COPY ./Properties ./Properties
COPY ./Program.cs ./
COPY ./appsettings*.json ./

# Abhängigkeiten wiederherstellen
RUN dotnet restore

# Restlichen Code kopieren
COPY . ./

# Projekt bauen
RUN dotnet publish -c Release -o /out

# === 2. Runtime-Stage ===
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Aus dem Build-Stage veröffentlichen
COPY --from=build /out ./

# Standard-Port
EXPOSE 5046

# Die API starten
ENTRYPOINT ["dotnet", "Anime-Manga-Manwha-Web-API.dll"]
