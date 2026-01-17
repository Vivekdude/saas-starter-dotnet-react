FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SaaSStarterKit.API/SaaSStarterKit.API.csproj", "SaaSStarterKit.API/"]
COPY ["SaaSStarterKit.Core/SaaSStarterKit.Core.csproj", "SaaSStarterKit.Core/"]
COPY ["SaaSStarterKit.Infrastructure/SaaSStarterKit.Infrastructure.csproj", "SaaSStarterKit.Infrastructure/"]
RUN dotnet restore "SaaSStarterKit.API/SaaSStarterKit.API.csproj"
COPY . .
WORKDIR "/src/SaaSStarterKit.API"
RUN dotnet build "SaaSStarterKit.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SaaSStarterKit.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SaaSStarterKit.API.dll"]
