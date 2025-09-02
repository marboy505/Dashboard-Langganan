# Subscription Dashboard

A comprehensive dashboard application for managing company subscriptions with features for tracking, monitoring, and sending notifications about expiring subscriptions.

## Features

- **Subscription Management**: Create, read, update, and delete subscription records
- **Dashboard Analytics**: Visualize subscription data with charts and statistics
- **Expiring Subscriptions Alert**: Automatic detection and notification of soon-to-expire subscriptions
- **Category Tracking**: Organize subscriptions by category for better management
- **User Authentication**: Secure login and registration system
- **Data Export**: Export subscription data to CSV and JSON formats
- **Responsive UI**: Mobile-friendly interface built with Vue.js and Vuetify
- **Unit Testing**: Comprehensive test coverage for API endpoints
- **Production Deployment**: Ready for deployment with PM2 and nginx

## Technology Stack

### Backend (.NET 6 API)
- ASP.NET Core Web API
- Entity Framework Core with MySQL
- Swagger for API documentation
- JWT-based authentication
- Unit testing with xUnit
- CORS support for frontend integration

### Frontend (Vue.js 3)
- Vue 3 with Composition API
- Vuetify for Material Design components
- Chart.js for data visualization
- Axios for HTTP requests

## Prerequisites

- .NET 6 SDK
- Node.js (v14 or later)
- MySQL Server
- Visual Studio or Visual Studio Code

## Getting Started

### Backend Setup

1. **Database Configuration**:
   - Install MySQL Server
   - Create a database named `subscription_dashboard`
   - Update the connection string in `appsettings.json` with your MySQL credentials

2. **Apply Migrations**:
   ```bash
   cd SubscriptionDashboard.API/SubscriptionDashboard.API
   dotnet ef database update
   ```

3. **Run the API**:
   ```bash
   dotnet run
   ```
   The API will be available at `http://localhost:5000`

### Frontend Setup

1. **Install Dependencies**:
   ```bash
   cd SubscriptionDashboard.UI/subscription-dashboard-ui
   npm install
   ```

2. **Run the Development Server**:
   ```bash
   npm run dev
   ```
   The UI will be available at `http://localhost:5173`

## API Endpoints

### Subscription Management
- `GET /api/subscriptions` - Get all subscriptions
- `GET /api/subscriptions/{id}` - Get a specific subscription
- `POST /api/subscriptions` - Create a new subscription
- `PUT /api/subscriptions/{id}` - Update a subscription
- `DELETE /api/subscriptions/{id}` - Delete a subscription
- `GET /api/subscriptions/stats` - Get subscription statistics

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user

### Notifications
- `POST /api/notifications/check-expiring` - Check for expiring subscriptions

## Project Structure

```
SubscriptionDashboard/
├── SubscriptionDashboard.API/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Tests/
│   ├── appsettings.json
│   └── Program.cs
├── SubscriptionDashboard.UI/
│   ├── src/
│   │   ├── components/
│   │   ├── services/
│   │   └── App.vue
│   ├── package.json
│   └── vite.config.js
├── README.md
└── DEPLOYMENT.md
```

## Development

### Backend Development
- The API is configured to run on port 5000
- Swagger UI is available at `http://localhost:5000/swagger`
- Database migrations are managed with Entity Framework Core
- Unit tests can be run with `dotnet test`

### Frontend Development
- The UI is configured to communicate with the API on port 5000
- Vuetify components are used for the UI
- Chart.js is used for data visualization
- Authentication is implemented with JWT tokens

## Testing

Run backend unit tests:
```bash
cd SubscriptionDashboard.API/SubscriptionDashboard.API.Tests
dotnet test
```

## Deployment

See `DEPLOYMENT.md` for detailed deployment instructions.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a pull request

## License

This project is licensed under the MIT License.