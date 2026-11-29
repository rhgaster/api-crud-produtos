# API CRUD de Produtos

API RESTful desenvolvida em **C#** usando o **ASP.NET Core Minimal API's** para gerenciamento completo de produtos na memoria

## Stack Utilizada
* **C# / .NET**
* **ASP.NET Core Minimal API's**
* **Estrutura de Dados:** 'Dictionary<int, Produtos>'.

## Rotas Disponíveis (Endpoints)

| Métodos | Rotas | Descrições |
| :--- | :--- | :--- | 
| GET | / | Mensagem de boas vindas da API! |
| GET | /produtos | Busca todos os produtos cadastrados |
| GET | /produtos/{id} | Busca um produto específico por ID |
| POST | /produtos | Cria um novo produto (valida ID's duplicados) |
| PUT | /produtos | Atualiza os dados de um produto existente |
| DELETE | /produtos/{id} | Deleta um produto pelo ID |

## Como rodar o projeto
1. Clone o repositório:
   ```bash git clone [https://github.com/rhgaster/api-crud-produtos.git](https://github.com/rhgaster/api-crud-produtos.git)```
