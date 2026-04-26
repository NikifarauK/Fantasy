FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/CampaignService/CampaignService.csproj", "src/CampaignService/"]
RUN dotnet restore "src/CampaignService/CampaignService.csproj"

COPY . .
WORKDIR "/src/src/CampaignService"
RUN dotnet publish "CampaignService.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CampaignService.dll"]
