FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/HealthcareManagment.Web.Host/HealthcareManagment.Web.Host.csproj", "src/HealthcareManagment.Web.Host/"]
COPY ["src/HealthcareManagment.Web.Core/HealthcareManagment.Web.Core.csproj", "src/HealthcareManagment.Web.Core/"]
COPY ["src/HealthcareManagment.Application/HealthcareManagment.Application.csproj", "src/HealthcareManagment.Application/"]
COPY ["src/HealthcareManagment.Core/HealthcareManagment.Core.csproj", "src/HealthcareManagment.Core/"]
COPY ["src/HealthcareManagment.EntityFrameworkCore/HealthcareManagment.EntityFrameworkCore.csproj", "src/HealthcareManagment.EntityFrameworkCore/"]
WORKDIR "/src/src/HealthcareManagment.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/HealthcareManagment.Web.Host", "src/HealthcareManagment.Web.Host"]
COPY ["src/HealthcareManagment.Web.Core", "src/HealthcareManagment.Web.Core"]
COPY ["src/HealthcareManagment.Application", "src/HealthcareManagment.Application"]
COPY ["src/HealthcareManagment.Core", "src/HealthcareManagment.Core"]
COPY ["src/HealthcareManagment.EntityFrameworkCore", "src/HealthcareManagment.EntityFrameworkCore"]
WORKDIR "/src/src/HealthcareManagment.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "HealthcareManagment.Web.Host.dll"]
