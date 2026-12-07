FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Spotly.Shared/Spotly.Shared.csproj Spotly.Shared/
COPY Spotly.Api/Spotly.Api.csproj Spotly.Api/
RUN dotnet restore Spotly.Api/Spotly.Api.csproj
COPY Spotly.Shared/ Spotly.Shared/
COPY Spotly.Api/ Spotly.Api/
RUN dotnet publish Spotly.Api/Spotly.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Spotly.Api.dll"]