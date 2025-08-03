# TripMetrics

TripMetrics is a driving analytics platform that allows users to track their driving habits, compete with friends, and earn achievements. The application captures speed, duration, and location data to create personalized driving insights and social competition features.

## Features

- **Trip Tracking**: Automatically records driving metrics including speed, distance, duration, and route
- **Interactive Heatmap**: Visualize your driving patterns with a heat map based on collected location data
- **Achievement System**: Earn achievements based on your driving activities and milestones
- **Global Leaderboards**: Compete in different categories such as:
  - Total trips completed
  - Total distance driven
  - Average speed
  - Driving hours
  - Highest speed reached
  - And more!
- **Friend System**: Add friends, view their online status, and compare achievements
- **Social Features**: Send and respond to friendship requests
- **Secure Authentication**: User accounts powered by Firebase authentication

## Architecture

### Backend
- RESTful API built with .NET and Azure Functions
- SQL Server database for data persistence
- CI/CD pipeline for automated deployment on Azure
- Timer-triggered functions for recurring achievements processing

### Frontend
- Kotlin Android application using Jetpack Compose
- Google Maps integration for heatmap visualization
- Firebase for authentication and user management

## Technologies Used

- **Backend**:
  - .NET 9
  - Kotlin
  - Azure Functions
  - Entity Framework Core
  - SQL Server
  - Azure DevOps CI/CD

- **Frontend**:
  - Kotlin
  - Jetpack Compose
  - Google Maps API
  - Firebase Authentication
  - Ktor client for API communication
