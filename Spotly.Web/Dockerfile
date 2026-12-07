FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Spotly.Shared/Spotly.Shared.csproj Spotly.Shared/
COPY Spotly.Web/Spotly.Web.csproj Spotly.Web/
RUN dotnet restore Spotly.Web/Spotly.Web.csproj
COPY Spotly.Shared/ Spotly.Shared/
COPY Spotly.Web/ Spotly.Web/
RUN dotnet publish Spotly.Web/Spotly.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Spotly.Web.dll"]