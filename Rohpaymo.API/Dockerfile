FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Rohpaymo.API/Rohpaymo.API.csproj", "Rohpaymo.API/"]
COPY ["Rohpaymo.Core/Rohpaymo.Core.csproj", "Rohpaymo.Core/"]
COPY ["Rohpaymo.Infrastructure/Rohpaymo.Infrastructure.csproj", "Rohpaymo.Infrastructure/"]
COPY ["Rohpaymo.Shared/Rohpaymo.Shared.csproj", "Rohpaymo.Shared/"]
RUN dotnet restore "Rohpaymo.API/Rohpaymo.API.csproj"
COPY . .
WORKDIR "/src/Rohpaymo.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Rohpaymo.API.dll"]
