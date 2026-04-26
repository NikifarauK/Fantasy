FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/CharacterService/CharacterService.csproj", "src/CharacterService/"]
RUN dotnet restore "src/CharacterService/CharacterService.csproj"

COPY . .
WORKDIR "/src/src/CharacterService"
RUN dotnet publish "CharacterService.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CharacterService.dll"]
