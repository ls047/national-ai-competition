FROM node:22-bookworm-slim AS web
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build-only

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY backend/ ./backend/
RUN dotnet publish backend/src/NationalAICompetition.API/NationalAICompetition.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=web /src/frontend/dist ./wwwroot
EXPOSE 8080
ENTRYPOINT ["dotnet", "NationalAICompetition.API.dll"]
