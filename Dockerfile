FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 10000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FloraGuide.API/FloraGuide.API.csproj", "FloraGuide.API/"]
RUN dotnet restore "FloraGuide.API/FloraGuide.API.csproj"
COPY . .
WORKDIR "/src/FloraGuide.API"
RUN dotnet build "FloraGuide.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FloraGuide.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FloraGuide.API.dll"]