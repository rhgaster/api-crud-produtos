# API CRUD de Produtos

API RESTful desenvolvida em **C#** usando o **ASP.NET Core Minimal API's** para gerenciamento completo de produtos, utilizando Entity Framework Core e o banco de dados SQLite.

## Stack Utilizada
* **C# / .NET**
* **ASP.NET Core Minimal API's**
* **Entity Framework Core** (ORM)
* **SQLite** (Banco de Dados)

## Rotas Disponíveis (Endpoints)

| Métodos | Rotas | Descrições |
| :--- | :--- | :--- | 
| GET | / | Mensagem de boas vindas da API! |
| GET | /produtos | Busca todos os produtos cadastrados |
| GET | /produtos/{id} | Busca um produto específico por ID |
| POST | /produtos | Cria um novo produto |
| PUT | /produtos/{id} | Atualiza os dados de um produto existente pelo ID |
| DELETE | /produtos/{id} | Deleta um produto pelo ID |

## Pré-requisito
Antes de continuar, você precisa ter instalado em sua máquina:

* [.NET 11 SDK] https://dotnet.microsoft.com/pt-br/download/dotnet/11.0
* Ferramenta de linha de comando do Entity Framework Core (dotnet-ef):
   ```bash
   dotnet tool install --global dotnet-ef
   ```


## Como rodar o projeto
1. Clone o repositório e entra na pasta local:
   ```bash
   git clone https://github.com/rhgaster/api-crud-produtos.git
   cd api-crud-produtos
   ```
2. Restaure as dependências:
   ```
   dotnet restore
   ```
3. Crie o banco de dados local:
   ```bash
   dotnet ef database update
   ```

4. Execute o projeto:
   ```
   dotnet run
   ```