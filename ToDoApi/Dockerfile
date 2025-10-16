# Dockerfile (multi-stage for .NET 8)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy csproj and restore first to leverage layer caching
COPY *.sln .
COPY ["ToDoApi.csproj", "./"]
RUN dotnet restore "ToDoApi.csproj"

# Copy rest, build & publish
COPY . .
RUN dotnet publish "ToDoApi.csproj" -c Release -o /app/publish /p:PublishTrimmed=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# set non-root user (optional, adds security)
# RUN useradd -m appuser && chown -R appuser /app
# USER appuser

# copy compiled app from build stage
COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "ToDoApi.dll"]