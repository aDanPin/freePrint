FROM node:22-alpine AS frontend
WORKDIR /app
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ .
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY OpenPrint.Server/*.csproj .
RUN dotnet restore
COPY OpenPrint.Server/ .
RUN dotnet publish OpenPrint.Server.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=frontend /app/dist wwwroot
EXPOSE 8080
ENTRYPOINT ["dotnet", "OpenPrint.Server.dll"]
