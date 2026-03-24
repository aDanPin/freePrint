FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
WORKDIR /app
RUN mkdir -p /app/uploads
EXPOSE 8080

FROM node:22-alpine AS frontend
WORKDIR /app
COPY frontend/package*.json ./
RUN npm install
COPY frontend/ .
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OpenPrint.Server/OpenPrint.Server.csproj", "OpenPrint.Server/"]
RUN dotnet restore "./OpenPrint.Server/OpenPrint.Server.csproj"
COPY . .
WORKDIR "/src/OpenPrint.Server"
RUN dotnet build "./OpenPrint.Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OpenPrint.Server.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false
COPY --from=frontend /app/dist /app/publish/wwwroot

FROM base AS final
WORKDIR /app
ENV PORT=8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OpenPrint.Server.dll"]