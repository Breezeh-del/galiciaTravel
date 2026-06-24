FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src
COPY TravelHubFactory.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish ./
USER app
EXPOSE 10000
ENTRYPOINT ["/bin/sh", "-c", "exec dotnet TravelHubFactory.dll --urls http://0.0.0.0:${PORT:-10000}"]
