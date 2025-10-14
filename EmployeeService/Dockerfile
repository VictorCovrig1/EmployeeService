FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY *.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet build -c Release

RUN dotnet test --no-build

RUN dotnet publish -c Release -r linux-x64 --no-self-contained -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 8080

COPY --from=build /publish ./
ENTRYPOINT ["dotnet", "EmployeeService.dll"]