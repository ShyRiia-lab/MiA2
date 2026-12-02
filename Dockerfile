FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Crowdfunding Platform2.csproj", "./"]
RUN dotnet restore "Crowdfunding Platform2.csproj"

COPY . .
RUN dotnet publish "Crowdfunding Platform2.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "Crowdfunding Platform2.dll"]
