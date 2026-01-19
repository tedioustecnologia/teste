#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/OrderService.Projection.Worker/OrderService.Projection.Worker.csproj", "src/OrderService.Projection.Worker/"]
COPY ["src/OrderService.Application/OrderService.Application.csproj", "src/OrderService.Application/"]
COPY ["src/OrderService.Infrastructure/OrderService.Infrastructure.csproj", "src/OrderService.Infrastructure/"]
COPY ["src/OrderService.Domain/OrderService.Domain.csproj", "src/OrderService.Domain/"]
RUN dotnet restore "src/OrderService.Projection.Worker/OrderService.Projection.Worker.csproj"
COPY . .
WORKDIR "/src/src/OrderService.Projection.Worker"
RUN dotnet build "OrderService.Projection.Worker.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/build .
ENTRYPOINT ["dotnet", "OrderService.Projection.Worker.dll"]
