# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/Backend/Domain/HealthcareApp.Domain/HealthcareApp.Domain.csproj", "Domain/"]
COPY ["src/Backend/Application/HealthcareApp.Application/HealthcareApp.Application.csproj", "Application/"]
COPY ["src/Backend/Infrastructure/HealthcareApp.Infrastructure/HealthcareApp.Infrastructure.csproj", "Infrastructure/"]
COPY ["src/Backend/Presentation/HealthcareApp.API/HealthcareApp.API.csproj", "Presentation/"]

# Restore dependencies
RUN dotnet restore "Presentation/HealthcareApp.API.csproj"

# Copy source code
COPY src/Backend/Domain/ Domain/
COPY src/Backend/Application/ Application/
COPY src/Backend/Infrastructure/ Infrastructure/
COPY src/Backend/Presentation/HealthcareApp.API/ Presentation/

# Build
WORKDIR "/src/Presentation"
RUN dotnet build "HealthcareApp.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "HealthcareApp.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5000 5001

ENTRYPOINT ["dotnet", "HealthcareApp.API.dll"]

