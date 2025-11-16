# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore as distinct layers
COPY ["MicroEcom.Orders.csproj", "./"]
RUN dotnet restore "MicroEcom.Orders.csproj"

# copy everything else and publish
COPY . .
RUN dotnet publish "MicroEcom.Orders.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish /app
EXPOSE 80
ENTRYPOINT ["dotnet", "MicroEcom.Orders.dll"]
