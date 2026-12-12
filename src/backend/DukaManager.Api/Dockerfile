FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/backend/DukaManager.Api/DukaManager.Api.csproj", "src/backend/DukaManager.Api/"]
RUN dotnet restore "src/backend/DukaManager.Api/DukaManager.Api.csproj"
COPY . .
WORKDIR /src/src/backend/DukaManager.Api
RUN dotnet publish "DukaManager.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DukaManager.Api.dll"]
