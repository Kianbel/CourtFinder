# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY global.json CourtFinder.sln ./
COPY CourtFinder/CourtFinder.csproj CourtFinder/
RUN dotnet restore CourtFinder/CourtFinder.csproj
COPY CourtFinder/ CourtFinder/
RUN dotnet publish CourtFinder/CourtFinder.csproj -c Release -o /app/publish --no-restore

# ---- run ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
# Hosts such as Render inject PORT; fall back to 8080 locally.
CMD ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet CourtFinder.dll"]
