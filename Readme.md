## .NET 9 API Gateway (YARP) + 3 Microservices

This repo contains a **YARP-based API Gateway** plus three minimal **.NET 9** microservices that the gateway routes to.

### Projects

- `src/ApiGateway`: YARP reverse proxy (gateway)
- `src/ShipmentsService`: sample upstream service for `/api/shipments/*`
- `src/StocksService`: sample upstream service for `/api/stocks/*`
- `src/UsersService`: sample upstream service for `/api/users/*`

### Ports (Development)

- **Gateway**: `http://localhost:7000` (also `https://localhost:5000`)
- **Shipments**: `https://localhost:5001`
- **Stocks**: `https://localhost:5002`
- **Users**: `https://localhost:5003`

### Run locally

Start each service (in separate terminals):

```bash
dotnet run --project src/ShipmentsService --launch-profile https
dotnet run --project src/StocksService --launch-profile https
dotnet run --project src/UsersService --launch-profile https
```

Then start the gateway:

```bash
dotnet run --project src/ApiGateway --launch-profile http
```

### Try it

```bash
curl http://localhost:7000/api/shipments
curl http://localhost:7000/api/stocks
curl http://localhost:7000/api/users
```

### YARP config

Gateway routes/clusters are configured in `src/ApiGateway/appsettings.json` under `ReverseProxy`.
