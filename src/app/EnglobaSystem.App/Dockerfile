FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY ["src/app/EnglobaSystem.App/EnglobaSystem.App.csproj", "app/EnglobaSystem.App/"]
COPY ["src/shared/EnglobaSystem.Shared/EnglobaSystem.Shared.csproj", "shared/EnglobaSystem.Shared/"]
RUN dotnet restore "app/EnglobaSystem.App/EnglobaSystem.App.csproj"

COPY src/ .
WORKDIR "/source/app/EnglobaSystem.App"
RUN dotnet publish -c Release -o /app

FROM nginx:alpine
WORKDIR /usr/share/nginx/html
COPY --from=build /app/wwwroot .

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]