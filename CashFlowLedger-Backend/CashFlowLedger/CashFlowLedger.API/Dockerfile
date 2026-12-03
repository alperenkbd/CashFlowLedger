FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CashFlowLedger.sln ./
COPY CashFlowLedger.API/CashFlowLedger.API.csproj CashFlowLedger.API/
COPY CashFlowLedger.Business/CashFlowLedger.Business.csproj CashFlowLedger.Business/
COPY CashFlowLedger.DataAccess/CashFlowLedger.DataAccess.csproj CashFlowLedger.DataAccess/
COPY CashFlowLedger.Entities/CashFlowLedger.Entities.csproj CashFlowLedger.Entities/
RUN dotnet restore CashFlowLedger.API/CashFlowLedger.API.csproj
COPY . .
RUN dotnet publish CashFlowLedger.API/CashFlowLedger.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CashFlowLedger.API.dll"]
