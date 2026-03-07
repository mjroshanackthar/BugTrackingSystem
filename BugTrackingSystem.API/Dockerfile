# Use the official .NET 8 runtime as a parent image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["BugTrackingSystem.API.csproj", "./"]
RUN dotnet restore "./BugTrackingSystem.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/."
RUN dotnet publish "BugTrackingSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Build runtime image
FROM base AS final
WORKDIR /app

# Create non-root user for security
RUN addgroup --system --gid 1001 dotnet && \
    adduser --system --ingroup dotnet dotnet
# Copy published app from build stage
COPY --from=build /app/publish .

# Set ownership to non-root user
RUN chown -R dotnet:dotnet /app

# Switch to non-root user
USER dotnet

# Set environment variables for production
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production
ENV JWT_SECRET_KEY=${JWT_SECRET_KEY:-DefaultSecretKeyForProduction123456789}

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:80/health || exit 1

# Start the application
ENTRYPOINT ["dotnet", "BugTrackingSystem.API.dll"]
