# Put this file in the repo root, next to Spotly.csproj.
# 1) Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Spotly.csproj", "./"]
RUN dotnet restore "./Spotly.csproj"
COPY . .
RUN dotnet publish "Spotly.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2) Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Spotly.dll"]
