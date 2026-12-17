FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/TodoPro.Api/TodoPro.Api.csproj src/TodoPro.Api/
RUN dotnet restore src/TodoPro.Api/TodoPro.Api.csproj

COPY src/TodoPro.Api/ src/TodoPro.Api/
RUN dotnet publish src/TodoPro.Api/TodoPro.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "TodoPro.Api.dll"]
