FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY src/*.sln ./src/
COPY src/TaskManager.API/*.csproj ./src/TaskManager.API/
COPY src/TaskManager.Domain/*.csproj ./src/TaskManager.Domain/
COPY src/TaskManager.Application/*.csproj ./src/TaskManager.Application/
COPY src/TaskManager.Infrastructure/*.csproj ./src/TaskManager.Infrastructure/

RUN dotnet restore ./src/TaskManager.sln

COPY src/ ./src/
WORKDIR /app/src/TaskManager.API
RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /out .

EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]