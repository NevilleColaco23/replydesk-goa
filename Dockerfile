FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/ReplyDesk.Api/ReplyDesk.Api.csproj src/ReplyDesk.Api/
RUN dotnet restore src/ReplyDesk.Api
COPY src/ src/
RUN dotnet publish src/ReplyDesk.Api --no-restore -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ReplyDesk.Api.dll"]
