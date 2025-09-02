# Deployment Guide

## Prerequisites
- .NET 6 SDK
- Node.js (v14 or later)
- MySQL Server
- PM2 (for process management)

## Backend Deployment

1. **Publish the API**:
```bash
cd SubscriptionDashboard.API/SubscriptionDashboard.API
dotnet publish -c Release -o ./publish
```

2. **Configure environment**:
- Update `appsettings.Production.json` with production database credentials
- Set environment variables if needed

3. **Run with PM2**:
```bash
pm2 start "dotnet SubscriptionDashboard.API.dll" --name subscription-api
```

## Frontend Deployment

1. **Build for production**:
```bash
cd SubscriptionDashboard.UI/subscription-dashboard-ui
npm run build
```

2. **Serve with nginx or similar**:
- Copy contents of `dist` folder to web server directory
- Configure nginx or other web server to serve static files

## Database Setup

1. **Create database**:
```sql
CREATE DATABASE subscription_dashboard;
```

2. **Run migrations**:
```bash
cd SubscriptionDashboard.API/SubscriptionDashboard.API
dotnet ef database update
```

## Environment Variables

Set the following environment variables in production:
- `ASPNETCORE_ENVIRONMENT=Production`
- Database connection string in `appsettings.Production.json`

## Monitoring

Use PM2 monitoring:
```bash
pm2 monit
pm2 logs
```