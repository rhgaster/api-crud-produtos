# API CRUD de Produtos

API RESTful desenvolvida em **C#** usando **ASP.NET Core Minimal APIs**, **Entity Framework Core** e **SQLite**, com autenticação **JWT**, hash de senhas com **BCrypt** e documentação interativa usando o **Scalar**.

## Stack Utilizada
* **C# / .NET**
* **ASP.NET Core Minimal API's**
* **Entity Framework Core** (ORM)
* **SQLite** (Banco de Dados)
* **BCrypt.Net-Next** (Hash de senhas)
* **JWT Bearer** (Autenticação e autorização)
* **Scalar** (Documentação interativa da API)

## Documentação interativa da API (Scalar)
Com a aplicação rodando em ambiente de desenvolvimento, acesse a interface do **Scalar** no navegador para explorar e testar os endpoints:

* `http://localhost:<porta>/scalar/v1` (confira a porta exibida no terminal ao rodar `dotnet run`)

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

*Nota: A chave JWT configurada no appsettings.json deste repositório é apenas de exemplo para desenvolvimento local. Não utilize essa mesma chave em produção!*
