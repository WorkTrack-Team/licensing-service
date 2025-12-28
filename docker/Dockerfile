# Используем официальный образ .NET SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ARG для передачи GitHub токена
ARG GITHUB_TOKEN

# Копируем файлы конфигурации NuGet из Licensing
COPY ["WorkTrack.Licensing.New/NuGet.config", "WorkTrack.Licensing.New/"]
COPY ["WorkTrack.Licensing.New/Directory.Build.props", "WorkTrack.Licensing.New/"]
COPY ["WorkTrack.Licensing.New/Directory.Packages.props", "WorkTrack.Licensing.New/"]

# Копируем файлы конфигурации NuGet из Identity (нужны для Identity.Contracts)
COPY ["WorkTrack.Identity.New/Directory.Build.props", "WorkTrack.Identity.New/"]
COPY ["WorkTrack.Identity.New/Directory.Packages.props", "WorkTrack.Identity.New/"]
COPY ["WorkTrack.Identity.New/NuGet.config", "WorkTrack.Identity.New/"]

# Если токен предоставлен, настраиваем аутентификацию для GitHub Packages
RUN if [ -n "$GITHUB_TOKEN" ]; then \
    dotnet nuget remove source "github" 2>/dev/null || true; \
    dotnet nuget add source "https://nuget.pkg.github.com/WorkTrack-Team/index.json" \
      --name "github" \
      --username "WorkTrack-Team" \
      --password "$GITHUB_TOKEN" \
      --store-password-in-clear-text || true; \
    dotnet nuget list source || true; \
    fi

# Копируем Identity.Contracts (нужен для Licensing.Application)
RUN mkdir -p /src/WorkTrack.Identity.New/src/Identity.Contracts
COPY ["WorkTrack.Identity.New/src/Identity.Contracts/Identity.Contracts.csproj", "WorkTrack.Identity.New/src/Identity.Contracts/"]

# Копируем файлы проекта Licensing для восстановления зависимостей
COPY ["WorkTrack.Licensing.New/src/Licensing.Contracts/Licensing.Contracts.csproj", "WorkTrack.Licensing.New/src/Licensing.Contracts/"]
COPY ["WorkTrack.Licensing.New/src/Licensing.Api/Licensing.Api.csproj", "WorkTrack.Licensing.New/src/Licensing.Api/"]
COPY ["WorkTrack.Licensing.New/src/Licensing.Application/Licensing.Application.csproj", "WorkTrack.Licensing.New/src/Licensing.Application/"]
COPY ["WorkTrack.Licensing.New/src/Licensing.Domain/Licensing.Domain.csproj", "WorkTrack.Licensing.New/src/Licensing.Domain/"]
COPY ["WorkTrack.Licensing.New/src/Licensing.Infrastructure/Licensing.Infrastructure.csproj", "WorkTrack.Licensing.New/src/Licensing.Infrastructure/"]

# Восстанавливаем зависимости
RUN dotnet restore "WorkTrack.Licensing.New/src/Licensing.Api/Licensing.Api.csproj" \
    --verbosity normal \
    --ignore-failed-sources \
    --source "https://nuget.pkg.github.com/WorkTrack-Team/index.json" \
    --source "https://api.nuget.org/v3/index.json"

# Копируем весь исходный код Licensing
COPY ["WorkTrack.Licensing.New/src/", "WorkTrack.Licensing.New/src/"]
# Копируем Identity.Contracts полностью
COPY ["WorkTrack.Identity.New/src/Identity.Contracts/", "WorkTrack.Identity.New/src/Identity.Contracts/"]

# Собираем приложение
WORKDIR "/src/WorkTrack.Licensing.New/src/Licensing.Api"
RUN dotnet build "Licensing.Api.csproj" -c Release -o /app/build \
    /p:TreatWarningsAsErrors=false \
    /p:CodeAnalysisTreatWarningsAsErrors=false \
    /nowarn:IDE0040,CA1304

# Публикуем приложение
FROM build AS publish
WORKDIR "/src/WorkTrack.Licensing.New/src/Licensing.Api"
RUN dotnet publish "Licensing.Api.csproj" -c Release -o /app/publish \
    /p:UseAppHost=false \
    /p:TreatWarningsAsErrors=false \
    /p:CodeAnalysisTreatWarningsAsErrors=false \
    /nowarn:IDE0040,CA1304

# Используем образ .NET Runtime для запуска
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Копируем опубликованное приложение
COPY --from=publish /app/publish .

# Устанавливаем переменные окружения
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Открываем порт
EXPOSE 8080

# Запускаем приложение
ENTRYPOINT ["dotnet", "Licensing.Api.dll"]
