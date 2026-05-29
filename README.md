# Task Manager 

O sistema é composto por uma **API RESTful** em **.NET 8 (C#)** seguindo os princípios da **Clean Architecture**, e um **Frontend** responsivo construído com **HTML, CSS (Bootstrap 5) e JavaScript puro (Vanilla JS)**.

## Tecnologias e Ferramentas Utilizadas

**Backend:**
* C# / .NET 8 (ASP.NET Core Web API)
* Entity Framework Core
* Arquitetura em Camadas (Clean Architecture / DDD)

**Frontend:**
* HTML5 & CSS3
* Bootstrap 5 (Estilização e Componentes UI via CDN)
* Vanilla JavaScript (Consumo da API via Fetch)

**Infraestrutura e Banco de Dados:**
* SQL Server 

## Estrutura e Arquitetura do Projeto

* `/src` 
  * **Domain:** Contém as Entidades (`TaskItem`), Enums e Interfaces (regras de negócio e contratos isolados).
  * **Infrastructure:** Implementação do DbContext (EF Core), mapeamento das tabelas e Repositórios.
  * **Application:** (Preparada para futura escalabilidade de regras de negócios complexas).
  * **API (Presentation):** Controllers, injeção de dependências e configuração de CORS.
* `/frontend` 
  * Contém a aplicação web (`index.html`, `style.css`, `app.js`).
* `docker-compose.yml`: Orquestra a subida simultânea da API e do Banco de Dados SQL Server.