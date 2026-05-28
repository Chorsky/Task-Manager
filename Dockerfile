# Etapa 1: Build (Usando o SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia a solution e os arquivos .csproj preservando a estrutura da pasta src
COPY src/*.sln ./src/
COPY src/TaskManager.API/*.csproj ./src/TaskManager.API/
COPY src/TaskManager.Domain/*.csproj ./src/TaskManager.Domain/
COPY src/TaskManager.Application/*.csproj ./src/TaskManager.Application/
COPY src/TaskManager.Infrastructure/*.csproj ./src/TaskManager.Infrastructure/

# Restaura as dependências (NuGet)
RUN dotnet restore ./src/TaskManager.sln

# Copia todo o resto do código da pasta src e compila a API
COPY src/ ./src/
WORKDIR /app/src/TaskManager.API
RUN dotnet publish -c Release -o /out

# Etapa 2: Runtime (Usando a imagem mais leve do ASP.NET)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /out .

# Expõe a porta 8080 (padrão do .NET 8 em contêiner)
EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]