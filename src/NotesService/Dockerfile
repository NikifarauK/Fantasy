FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/NotesService/NotesService.csproj", "src/NotesService/"]
RUN dotnet restore "src/NotesService/NotesService.csproj"

COPY . .
WORKDIR "/src/src/NotesService"
RUN dotnet publish "NotesService.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NotesService.dll"]
