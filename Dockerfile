FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
ADD . .

RUN dotnet restore "WebApp/WebApp.csproj"
RUN dotnet build WebApp -c Release -o /app/build

FROM build AS publish
RUN dotnet publish WebApp -c Release -r linux-x64 --no-self-contained -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "WebApp.dll"]

EXPOSE 8080
