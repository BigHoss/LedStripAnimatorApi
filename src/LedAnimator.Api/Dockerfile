FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files
COPY ["src/LedAnimator.Api/LedAnimator.Api.csproj", "src/LedAnimator.Api/"]
COPY ["src/LedAnimator.Shared/LedAnimator.Shared.csproj", "src/LedAnimator.Shared/"]
COPY ["src/LedAnimator.ServiceDefaults/LedAnimator.ServiceDefaults.csproj", "src/LedAnimator.ServiceDefaults/"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Restore dependencies
RUN dotnet restore "src/LedAnimator.Api/LedAnimator.Api.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/src/LedAnimator.Api"
RUN dotnet build "LedAnimator.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LedAnimator.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LedAnimator.Api.dll"]
