# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copy the project file
COPY ["FirstProjecct/FirstProjecct.csproj", "FirstProjecct/"]

# Restore NuGet packages
RUN dotnet restore "FirstProjecct/FirstProjecct.csproj"

# Copy the rest of the project
COPY FirstProjecct/ FirstProjecct/

# Build
WORKDIR "/src/FirstProjecct"
RUN dotnet build "FirstProjecct.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish

RUN dotnet publish "FirstProjecct.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=publish /app/publish .

# Render uses port 8080
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "FirstProjecct.dll"]