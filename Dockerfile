# Use the official .NET 9.0 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the official .NET 9.0 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["CityInfoAPI.csproj", "./"]
COPY ["appsettings.json", "./"]
COPY ["README.md", "./"]
COPY [".gitignore", "./"]

# Copy source code
COPY ["Controllers/", "Controllers/"]
COPY ["Models/", "Models/"]
COPY ["Services/", "Services/"]
COPY ["Data/", "Data/"]
COPY ["Middleware/", "Middleware/"]
COPY ["Properties/", "Properties/"]

# Restore packages
RUN dotnet restore "CityInfoAPI.csproj"

# Copy the rest of the files
COPY . .

# Build the application
RUN dotnet build "CityInfoAPI.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "CityInfoAPI.csproj" -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/logs

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80

# Create a non-root user
RUN adduser --disabled-password --gecos '' --uid 1000 appuser && chown -R appuser /app
USER appuser

# Start the application
ENTRYPOINT ["dotnet", "CityInfoAPI.dll"]