# Образ asp.net для выполнения приложения
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# Образ sdk для сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Копируем файлы проектов
COPY ["src/Backend/WebApi/WebApi.csproj", "src/Backend/WebApi/"]
COPY ["src/Backend/Services/Services.csproj", "src/Backend/Services/"]
COPY ["src/Backend/Repositories/Repositories.csproj", "src/Backend/Repositories/"]
COPY ["src/Backend/Datasources/Datasources.csproj", "src/Backend/Datasources/"]

# Восстанавливаем зависимости
RUN dotnet restore "src/Backend/WebApi/WebApi.csproj"

# Копируем остальные файлы
COPY . .

# Сборка проекта
WORKDIR "/src/src/Backend/WebApi"
RUN dotnet build "WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Публикация проекта
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Копируем результат публикации
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish/ .
ENTRYPOINT ["dotnet", "WebApi.dll"]
