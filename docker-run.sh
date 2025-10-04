#!/bin/bash

# CityInfo API Docker Startup Script
echo "🏙️ Starting CityInfo API with Docker..."

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker is not running. Please start Docker and try again."
    exit 1
fi

# Check if .NET SDK is installed for local development
if ! command -v dotnet &> /dev/null; then
    echo "⚠️ .NET SDK not found. You can only run the Docker version."
    echo "For local development, install .NET 9.0 SDK from: https://dotnet.microsoft.com/download"
fi

echo "🐳 Building and starting containers..."

# Stop existing containers
echo "🛑 Stopping existing containers..."
docker-compose down > /dev/null 2>&1

# Build and start containers
echo "🔨 Building containers..."
docker-compose build --no-cache

echo "🚀 Starting services..."
docker-compose up -d

# Wait for SQL Server to be ready
echo "⏳ Waiting for SQL Server to be ready..."
sleep 15

# Check if containers are running
if docker-compose ps | grep -q "Up"; then
    echo "✅ Services started successfully!"
    echo ""
    echo "📊 Container Status:"
    docker-compose ps
    echo ""
    echo "🔗 Access URLs:"
    echo "  • API Documentation (Swagger): http://localhost:5000/swagger"
    echo "  • Health Check: http://localhost:5000/api/health"
    echo "  • API Base URL: http://localhost:5000/api/"
    echo ""
    echo "🔑 Default Credentials:"
    echo "  • Username: admin"
    echo "  • Password: Admin@123"
    echo ""
    echo "🛑 To stop: docker-compose down"
    echo "📝 To view logs: docker-compose logs -f"
else
    echo "❌ Failed to start services. Check logs with: docker-compose logs"
    exit 1
fi