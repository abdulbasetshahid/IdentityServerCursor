# Use the official .NET 10 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["IdentityServer.sln", "."]
COPY ["src/IdentityServer.API/IdentityServer.API.csproj", "src/IdentityServer.API/"]
COPY ["src/IdentityServer.Application/IdentityServer.Application.csproj", "src/IdentityServer.Application/"]
COPY ["src/IdentityServer.Domain/IdentityServer.Domain.csproj", "src/IdentityServer.Domain/"]
COPY ["src/IdentityServer.Infrastructure/IdentityServer.Infrastructure.csproj", "src/IdentityServer.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "IdentityServer.sln"

# Copy all source files
COPY src/ ./src/

# Build the application
WORKDIR "/src/src/IdentityServer.API"
RUN dotnet build "IdentityServer.API.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "IdentityServer.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the official .NET 10 runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create a non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Copy published application
COPY --from=publish /app/publish .

# Change ownership to non-root user
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose port
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "IdentityServer.API.dll"]

