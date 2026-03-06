# ===============================
# Stage 0: Base (runtime)
# ===============================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ===============================
# Stage 1: Build
# ===============================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files first (restore cache)
COPY ["Ecommerce.API/Ecommerce.API.csproj", "Ecommerce.API/"]
COPY ["eCommerce.Core/eCommerce.Core.csproj", "eCommerce.Core/"]
COPY ["eCommerce.Infra/eCommerce.Infra.csproj", "eCommerce.Infra/"]

# Restore API project (brings Core & Infra)
RUN dotnet restore "Ecommerce.API/Ecommerce.API.csproj"

# Copy remaining source
COPY . .

# Build API
WORKDIR /src/Ecommerce.API
RUN dotnet build "Ecommerce.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ===============================
# Stage 2: Publish
# ===============================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Ecommerce.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# ===============================
# Stage 3: Final
# ===============================
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV SQLSERVER_HOST=host.docker.internal
ENV SQLSERVER_PORT=1433
ENV SQLSERVER_DB=Users
ENV SQLSERVER_USER=sa
ENV SQLSERVER_PASSWORD=Test@123
ENV TrustServerCertificate=true;
ENTRYPOINT ["dotnet", "Ecommerce.API.dll"]
