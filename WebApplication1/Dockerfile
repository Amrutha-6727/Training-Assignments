FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WebApplication1/FirstApiExample.csproj WebApplication1/
RUN dotnet restore WebApplication1/FirstApiExample.csproj

COPY WebApplication1/. WebApplication1/
RUN dotnet publish WebApplication1/FirstApiExample.csproj \
    --configuration Release \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:80
EXPOSE 80

CMD ["dotnet", "FirstApiExample.dll"]
