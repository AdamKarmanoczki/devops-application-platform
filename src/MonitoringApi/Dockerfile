
# ==========================================
# STAGE 1: BUILD
# ==========================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY *.csproj ./

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY . ./

# Build and publish application
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false


# ==========================================
# STAGE 2: RUNTIME
# ==========================================

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Configure HTTP port
ENV ASPNETCORE_URLS=http://+:8080

# Expose application port
EXPOSE 8080

# Start application
ENTRYPOINT ["dotnet", "MonitoringApi.dll"]
