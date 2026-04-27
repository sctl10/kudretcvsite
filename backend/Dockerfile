FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CvPortfolio.API/CvPortfolio.API.csproj", "CvPortfolio.API/"]
COPY ["CvPortfolio.Application/CvPortfolio.Application.csproj", "CvPortfolio.Application/"]
COPY ["CvPortfolio.Core/CvPortfolio.Core.csproj", "CvPortfolio.Core/"]
COPY ["CvPortfolio.Infrastructure/CvPortfolio.Infrastructure.csproj", "CvPortfolio.Infrastructure/"]
RUN dotnet restore "CvPortfolio.API/CvPortfolio.API.csproj"

COPY . .
WORKDIR "/src/CvPortfolio.API"
RUN dotnet build "CvPortfolio.API.csproj" -c Release -o /app/build
RUN dotnet publish "CvPortfolio.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CvPortfolio.API.dll"]
