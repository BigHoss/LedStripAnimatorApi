# LED Strip Animator API

## Project Overview

Write a dotnet 10 minimal API with 1 endpoint for LED strip animation via ArtNet.

## Specifications

### Configurable WLED Devices (connected via ArtNet/sACN)
- IP address
- Pixel count
- RGB configuration (RGB/GRB/BRG...)

### Configurable Segments per Device
- How many pixels
- Offset

### Configurable Effects
- Effect engine
- Runnable on segment or device
- Mirror (start from both ends or in the center)
- Invert (left to right or center to outside)
- Examples:
  - Wipe effect (start at pixel 0, light up one after the other)
  - Full on (with color management)

### Effect Playlists
- Configure effects to run sequential
- Loop
- End state effect (the hold after it's finished)

### Additional Requirements
- Blazor WebUI (MudBlazor) to manage all those configurations (easily copyable API URLs with all parameters)
- API key management
- Integrated Identity management and switchable to OIDC (by default the admin user is created on the first startup and password is logged to console)
- PostgreSQL database
- Aspire
- Documentation in README.md
- Easily runnable with docker-compose

## Endpoint Model

As JSON but properties should be query parameters. The `?` in the name shows optional parameters:

```json
{
  "DeviceId": 123,
  "EffectId?": 123,
  "PlaylistId?": 122,
  "RuntimeInMs": 420.5
}
```

## Usage

```bash
# Start with Docker Compose
docker-compose up -d

# API available at http://localhost:5000
# Web UI available at http://localhost:5001
# Swagger at http://localhost:5000/swagger
```

## Example API Call

```
GET /api/animate?deviceId=1&effectId=2&runtimeInMs=5000
```
