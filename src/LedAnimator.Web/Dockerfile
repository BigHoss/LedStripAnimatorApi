FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files
COPY ["src/LedAnimator.Web/LedAnimator.Web.csproj", "src/LedAnimator.Web/"]
COPY ["src/LedAnimator.Shared/LedAnimator.Shared.csproj", "src/LedAnimator.Shared/"]
COPY ["src/LedAnimator.ServiceDefaults/LedAnimator.ServiceDefaults.csproj", "src/LedAnimator.ServiceDefaults/"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Restore dependencies
RUN dotnet restore "src/LedAnimator.Web/LedAnimator.Web.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/src/LedAnimator.Web"
RUN dotnet build "LedAnimator.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LedAnimator.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LedAnimator.Web.dll"]
