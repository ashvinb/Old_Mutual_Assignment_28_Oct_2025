# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["CountryExplorer.sln", "./"]
COPY ["API/CountryExplorer.API/CountryExplorer.API.csproj", "API/CountryExplorer.API/"]
COPY ["API/CountryExplorer.Application/CountryExplorer.Application.csproj", "API/CountryExplorer.Application/"]
COPY ["API/CountryExplorer.Domain/CountryExplorer.Domain.csproj", "API/CountryExplorer.Domain/"]
COPY ["API/CountryExplorer.Infrastructure/CountryExplorer.Infrastructure.csproj", "API/CountryExplorer.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "API/CountryExplorer.API/CountryExplorer.API.csproj"

# Copy all source files
COPY ["API/", "API/"]

# Build the application
WORKDIR "/src/API/CountryExplorer.API"
RUN dotnet build "CountryExplorer.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "CountryExplorer.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create a non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published files
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/api/countries || exit 1

# Run the application
ENTRYPOINT ["dotnet", "CountryExplorer.API.dll"]
