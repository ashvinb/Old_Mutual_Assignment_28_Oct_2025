# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["CountryExplorer.sln", "./"]
COPY ["FE/CountryExplorer.BlazorApp/CountryExplorer.BlazorApp.csproj", "FE/CountryExplorer.BlazorApp/"]

# Restore dependencies
RUN dotnet restore "FE/CountryExplorer.BlazorApp/CountryExplorer.BlazorApp.csproj"

# Copy all source files
COPY ["FE/", "FE/"]

# Build the application
WORKDIR "/src/FE/CountryExplorer.BlazorApp"
RUN dotnet build "CountryExplorer.BlazorApp.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "CountryExplorer.BlazorApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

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
    CMD curl -f http://localhost:8080/ || exit 1

# Run the application
ENTRYPOINT ["dotnet", "CountryExplorer.BlazorApp.dll"]
