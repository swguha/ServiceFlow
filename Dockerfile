# STAGE 1: Build (The Kitchen)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Copy all .csproj files individually to preserve folder structure
COPY ["ServiceFlow.Web/ServiceFlow.Web.csproj", "ServiceFlow.Web/"]
COPY ["ServiceFlow.Application/ServiceFlow.Application.csproj", "ServiceFlow.Application/"]
COPY ["ServiceFlow.Domain/ServiceFlow.Domain.csproj", "ServiceFlow.Domain/"]
COPY ["ServiceFlow.Infrastructure/ServiceFlow.Infrastructure.csproj", "ServiceFlow.Infrastructure/"]

# 2. Restore dependencies for the entire solution
RUN dotnet restore "ServiceFlow.Web/ServiceFlow.Web.csproj"

# 3. Copy the rest of the source code
COPY . .

# 4. Build and publish the Web project
WORKDIR "/src/ServiceFlow.Web"
RUN dotnet publish "ServiceFlow.Web.csproj" -c Release -o /app/publish

# STAGE 2: Run (The Dining Room)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render's requirement for port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# The entry point for the application
ENTRYPOINT ["dotnet", "ServiceFlow.Web.dll"]