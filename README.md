# Linq - Lab 8

API ASP.NET Core para consultas LINQ sobre clientes, productos, pedidos y detalle de pedidos.

## Requisitos

- .NET 9 SDK
- MySQL

## Configuracion

Actualiza la cadena de conexion `DefaultConnection` en `Lab8-AngelYucra/appsettings.json`.

## Ejecucion

```bash
dotnet run --project Lab8-AngelYucra/Lab8-AngelYucra.csproj
```

## Endpoints principales

- `GET /api/Client/Nombre`
- `GET /api/Client/MayorNumeroPedidos`
- `GET /api/Client/ClientesPorProducto`
- `GET /api/Product/PrecioMayor`
- `GET /api/Product/MasCaro`
- `GET /api/Product/PromedioPrecio`
- `GET /api/Product/SinDescripcion`
- `GET /api/Order/Cantidad_Total`
- `GET /api/Order/DespuesDe`
- `GET /api/Order/ProductosPorCliente`
- `GET /api/OrderDetail/Productos_Orden`
- `GET /api/OrderDetail/TodosPedidosDetalles`
