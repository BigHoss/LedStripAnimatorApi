# LED Strip Animator API

A .NET 10 Minimal API for controlling WLED devices via Art-Net/sACN protocols with configurable effects, playlists, and a Blazor WebUI.

## Features

- **WLED Device Management**: Configure multiple WLED devices with IP address, pixel count, and RGB channel order
- **Segment Support**: Define logical segments on LED strips for independent control
- **Effect Engine**: 20+ built-in effects including Wipe, Rainbow, Fire, Chase, and more
- **Playlists**: Chain effects together with configurable durations and transitions
- **Art-Net/sACN Support**: Industry-standard protocols for LED control
- **API Key Authentication**: Secure your API with key-based authentication
- **Identity Management**: Built-in user management with optional OIDC support
- **Blazor WebUI**: Modern web interface built with MudBlazor
- **.NET Aspire**: Cloud-native application orchestration
- **Docker Support**: Easy deployment with Docker Compose

## Quick Start

### Using Docker Compose (Recommended)

```bash
# Clone the repository
git clone <repository-url>
cd LedStripAnimatorApi

# Start all services
docker-compose up -d

# Access the services
# API: http://localhost:5000
# Web UI: http://localhost:5001
# Swagger: http://localhost:5000/swagger
```

### Using .NET Aspire

```bash
# Prerequisites: .NET 10 SDK, Docker

# Run with Aspire
cd src/LedAnimator.AppHost
dotnet run
```

### Manual Development

```bash
# Start PostgreSQL
docker run -d --name postgres \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=ledanimator \
  -p 5432:5432 \
  postgres:16-alpine

# Run the API
cd src/LedAnimator.Api
dotnet run

# Run the Web UI (in another terminal)
cd src/LedAnimator.Web
dotnet run
```

## First-Time Setup

On first startup, an admin user is automatically created and the password is logged to the console:

```
========================================
ADMIN USER CREATED
Username: admin
Password: <randomly-generated>
Please change this password immediately!
========================================
```

## API Usage

### Authentication

All API endpoints require authentication. Use one of these methods:

1. **API Key (Header)**: `X-Api-Key: your-api-key`
2. **API Key (Query)**: `?api_key=your-api-key`
3. **Bearer Token**: `Authorization: Bearer <token>` (when using OIDC)

### Main Animation Endpoint

```
GET /api/animate?deviceId={id}&effectId={id}&runtimeInMs={ms}
```

**Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `deviceId` | int | Yes | Target WLED device ID |
| `effectId` | int | No* | Effect to run |
| `playlistId` | int | No* | Playlist to run |
| `runtimeInMs` | double | Yes | Animation duration in milliseconds |
| `segmentId` | int | No | Target specific segment |
| `brightness` | byte | No | Override brightness (0-255) |
| `speed` | double | No | Override speed (0.1-10.0) |
| `color` | string | No | Override color (#RRGGBB) |

*Either `effectId` or `playlistId` must be provided

**Example:**
```bash
curl "http://localhost:5000/api/animate?deviceId=1&effectId=2&runtimeInMs=5000&api_key=YOUR_KEY"
```

**Response:**
```json
{
  "success": true,
  "message": "Animation started",
  "animationId": "550e8400-e29b-41d4-a716-446655440000",
  "deviceName": "Living Room LEDs",
  "animationName": "Color Wipe",
  "estimatedCompletion": "2024-01-15T12:00:05Z"
}
```

## Available Effects

| Effect Type | Description |
|-------------|-------------|
| Off | Turn off all LEDs |
| FullOn | Solid color |
| Wipe | Light up from start to end |
| WipeReverse | Light up from end to start |
| WipeCenter | Light up from center outward |
| WipeEdges | Light up from edges to center |
| Fade | Fade all LEDs in |
| Breathe | Smooth breathing/pulsing |
| Rainbow | Static rainbow across strip |
| RainbowFlow | Moving rainbow |
| Chase | Running light |
| TheaterChase | Theater marquee pattern |
| Sparkle | Random sparkling |
| Fire | Fire simulation |
| Comet | Comet with tail |
| Gradient | Color gradient |
| Strobe | Flash on/off |
| Scanner | Back and forth (KITT/Cylon) |
| Twinkle | Random fading |
| Wave | Sine wave pattern |

## Effect Options

Effects support these modifiers:
- **Mirror**: Start effect from both ends simultaneously
- **Reverse**: Reverse the direction (right-to-left or outside-to-center)

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__ledanimatordb` | PostgreSQL connection string | - |
| `Authentication__OIDC__Authority` | OIDC provider URL (optional) | - |
| `Authentication__OIDC__Audience` | OIDC audience | ledanimator-api |

### WLED Device Setup

1. In WLED, enable Art-Net or sACN:
   - Go to Settings > Sync Interfaces
   - Enable "Realtime" with Art-Net or E1.31 (sACN)
   - Note the universe number (default: 1)
   - Art-Net port is typically 6454

2. Add the device in LED Animator:
   - Enter the WLED device's IP address
   - Set the pixel count to match your LED strip
   - Configure the correct RGB order (most WS2812B use GRB)
   - Set the protocol and universe to match WLED settings

## Project Structure

```
LedStripAnimatorApi/
├── src/
│   ├── LedAnimator.Api/           # Minimal API backend
│   │   ├── ArtNet/                # Art-Net/sACN protocol implementation
│   │   ├── Authentication/        # API key & Identity authentication
│   │   ├── Data/                  # EF Core DbContext & models
│   │   ├── Effects/               # Effect engine & implementations
│   │   ├── Endpoints/             # API endpoint definitions
│   │   └── Services/              # Animation service
│   ├── LedAnimator.Web/           # Blazor Server WebUI
│   │   ├── Components/            # Razor components
│   │   └── Services/              # API client
│   ├── LedAnimator.Shared/        # Shared models, DTOs, enums
│   ├── LedAnimator.AppHost/       # .NET Aspire orchestrator
│   └── LedAnimator.ServiceDefaults/ # Shared service configuration
├── tests/
│   └── LedAnimator.Tests/         # Unit tests
├── docker-compose.yml             # Docker deployment
└── README.md
```

## API Endpoints

### Animation
- `GET /api/animate` - Trigger animation
- `DELETE /api/animate/{deviceId}` - Stop animation on device
- `GET /api/animate/active` - Get active animations

### Devices
- `GET /api/devices` - List all devices
- `GET /api/devices/{id}` - Get device details
- `POST /api/devices` - Create device
- `PUT /api/devices/{id}` - Update device
- `DELETE /api/devices/{id}` - Delete device

### Segments
- `GET /api/segments/device/{deviceId}` - List segments for device
- `POST /api/segments` - Create segment
- `DELETE /api/segments/{id}` - Delete segment

### Effects
- `GET /api/effects` - List all effects
- `GET /api/effects/types` - Get available effect types
- `POST /api/effects` - Create effect
- `PUT /api/effects/{id}` - Update effect
- `DELETE /api/effects/{id}` - Delete effect

### Playlists
- `GET /api/playlists` - List all playlists
- `POST /api/playlists` - Create playlist
- `POST /api/playlists/{id}/items` - Add item to playlist
- `DELETE /api/playlists/{id}` - Delete playlist

### API Keys
- `GET /api/apikeys` - List your API keys
- `POST /api/apikeys` - Create API key
- `DELETE /api/apikeys/{id}` - Delete API key

## Integration Examples

### Home Assistant

```yaml
rest_command:
  led_animation:
    url: "http://ledanimator:5000/api/animate"
    method: GET
    headers:
      X-Api-Key: "YOUR_API_KEY"
    content_type: "application/json"

automation:
  - alias: "LED Animation on Motion"
    trigger:
      - platform: state
        entity_id: binary_sensor.motion
        to: "on"
    action:
      - service: rest_command.led_animation
        data:
          deviceId: 1
          effectId: 6
          runtimeInMs: 5000
```

### cURL

```bash
# Trigger a wipe effect
curl "http://localhost:5000/api/animate?deviceId=1&effectId=6&runtimeInMs=5000" \
  -H "X-Api-Key: YOUR_KEY"

# Trigger with color override
curl "http://localhost:5000/api/animate?deviceId=1&effectId=1&runtimeInMs=10000&color=%23FF0000" \
  -H "X-Api-Key: YOUR_KEY"
```

## Development

### Prerequisites
- .NET 10 SDK (Preview)
- Docker & Docker Compose
- PostgreSQL (or use Docker)

### Building

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Database Migrations

```bash
cd src/LedAnimator.Api
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

## License

MIT License - see LICENSE file for details.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request
