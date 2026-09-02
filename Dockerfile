# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/PersonalAssistant.Api/PersonalAssistant.Api.csproj", "src/PersonalAssistant.Api/"]
COPY ["src/PersonalAssistant.Core/PersonalAssistant.Core.csproj", "src/PersonalAssistant.Core/"]
COPY ["src/PersonalAssistant.Data/PersonalAssistant.Data.csproj", "src/PersonalAssistant.Data/"]
COPY ["src/PersonalAssistant.Workers/PersonalAssistant.Workers.csproj", "src/PersonalAssistant.Workers/"]

# Restore dependencies
RUN dotnet restore "src/PersonalAssistant.Api/PersonalAssistant.Api.csproj"

# Copy source code
COPY . .
WORKDIR "/src/src/PersonalAssistant.Api"

# Build
RUN dotnet build "PersonalAssistant.Api.csproj" -c Release -o /app/build

# Publish
RUN dotnet publish "PersonalAssistant.Api.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# Expose port
EXPOSE 5000

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

# Set environment
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "PersonalAssistant.Api.dll"]
