# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copy the project file
COPY ["FirstProjecct.csproj", "./"]

# Restore NuGet packages
RUN dotnet restore "FirstProjecct.csproj"

# Copy the rest of the project
COPY . .

# Build
RUN dotnet build "FirstProjecct.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "FirstProjecct.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

# Copy published application
COPY --from=publish /app/publish .

# Port used by the application
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

# Start application
ENTRYPOINT ["dotnet", "FirstProjecct.dll"]