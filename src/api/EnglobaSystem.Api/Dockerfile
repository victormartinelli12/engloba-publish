FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY ["src/api/EnglobaSystem.Api/EnglobaSystem.Api.csproj", "api/EnglobaSystem.Api/"]
COPY ["src/shared/EnglobaSystem.Shared/EnglobaSystem.Shared.csproj", "shared/EnglobaSystem.Shared/"]
RUN dotnet restore "api/EnglobaSystem.Api/EnglobaSystem.Api.csproj"

COPY src/ .
WORKDIR "/source/api/EnglobaSystem.Api"
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 5138
ENTRYPOINT ["dotnet", "EnglobaSystem.Api.dll"]