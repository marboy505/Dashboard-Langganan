# Build stage
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY SubscriptionDashboard.API/SubscriptionDashboard.API/*.csproj ./SubscriptionDashboard.API/
COPY SubscriptionDashboard.API/SubscriptionDashboard.API.Tests/*.csproj ./SubscriptionDashboard.API.Tests/
RUN dotnet restore ./SubscriptionDashboard.API/SubscriptionDashboard.API.csproj
RUN dotnet restore ./SubscriptionDashboard.API/SubscriptionDashboard.API.Tests.csproj

# Copy everything else
COPY . .

# Build the application
WORKDIR /app/SubscriptionDashboard.API/SubscriptionDashboard.API
RUN dotnet publish -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app/SubscriptionDashboard.API/SubscriptionDashboard.API/out .
EXPOSE 5000
ENTRYPOINT ["dotnet", "SubscriptionDashboard.API.dll"]