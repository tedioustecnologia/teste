#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/OrderService.WebApi/OrderService.WebApi.csproj", "src/OrderService.WebApi/"]
COPY ["src/OrderService.Application/OrderService.Application.csproj", "src/OrderService.Application/"]
COPY ["src/OrderService.Infrastructure/OrderService.Infrastructure.csproj", "src/OrderService.Infrastructure/"]
COPY ["src/OrderService.Domain/OrderService.Domain.csproj", "src/OrderService.Domain/"]
RUN dotnet restore "src/OrderService.WebApi/OrderService.WebApi.csproj"
COPY . .
WORKDIR "/src/src/OrderService.WebApi"
RUN dotnet build "OrderService.WebApi.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/build .
ENTRYPOINT ["dotnet", "OrderService.WebApi.dll"]
