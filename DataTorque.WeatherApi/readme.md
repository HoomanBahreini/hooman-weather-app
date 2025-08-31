# Datatorque Weather API 🌦️

A simple **.NET 8 Web API** built for the DataTorque technical test.  
It fetches live weather data from **OpenWeatherMap** and provides clothing recommendations based on the forecast.

---

## Features

- `GET /weather?lat=&lon=` endpoint
- Fetches real data from [OpenWeatherMap](https://openweathermap.org/)
- Returns:
  - Temperature (°C)
  - Wind speed (km/h)
  - Simple condition (Sunny, Windy, Rainy, Snowing)
  - Clothing recommendation
- Simulates upstream failure: **every 5th request returns 503**

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- An [OpenWeatherMap API key](https://home.openweathermap.org/users/sign_up)

---

## Setup

1. Clone or unzip the project:
   ```bash
   git clone https://github.com/your-username/datatorque-weather-api.git
   cd datatorque-weather-api
