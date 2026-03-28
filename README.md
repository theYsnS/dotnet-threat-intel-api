# Threat Intelligence API

[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

RESTful threat intelligence API built with ASP.NET Core. Aggregates, normalizes, and serves indicators of compromise (IoCs) including malicious IPs, domains, file hashes, and URLs. Supports STIX/TAXII format and provides reputation scoring.

## Features

- **IoC Management**: CRUD for IPs, domains, hashes, URLs
- **Reputation Scoring**: Automated threat scoring (0-100)
- **Bulk Operations**: Import/export IoC lists in CSV, JSON, STIX
- **Search & Filter**: Full-text search with severity and type filters
- **Rate Limiting**: API key-based rate limiting
- **Caching**: Redis-compatible in-memory cache for frequent lookups
- **Swagger/OpenAPI**: Interactive API documentation

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/ioc` | List indicators with pagination |
| GET | `/api/ioc/{id}` | Get specific indicator |
| POST | `/api/ioc` | Add new indicator |
| GET | `/api/ioc/search?q=` | Search indicators |
| GET | `/api/ioc/check/{value}` | Quick reputation check |
| POST | `/api/ioc/bulk` | Bulk import indicators |
| GET | `/api/stats` | Threat statistics |

## Getting Started

```bash
git clone https://github.com/theYsnS/dotnet-threat-intel-api.git
cd dotnet-threat-intel-api
dotnet restore
dotnet run
```

Swagger UI: `https://localhost:5001/swagger`

## License

MIT License - see [LICENSE](LICENSE) for details.
