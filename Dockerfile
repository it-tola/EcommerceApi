From mcr.microsoft.com/dotnet/aspnet:8.0 AS build

WORKDIR /src

COPY ["EcommerceApi.csproj", "./"]

RUN dotnet restore "./EcommerceApi.csproj"

COPY . .

RUN dotnet publish "EcommerceApi.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false
    
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "EcommerceApi.dll"]