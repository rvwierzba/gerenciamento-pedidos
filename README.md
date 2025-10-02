# Gerenciamento de Pedidos com .NET 8 (ASP.NET Core MVC & Dapper)

Este projeto é um sistema de gerenciamento de pedidos robusto, implementado em **ASP.NET Core MVC** utilizando **.NET 8**. Ele segue o padrão de repositórios (Repository Pattern) com **Dapper** para acesso a dados, garantindo a integridade transacional na criação de pedidos.

## 🚀 Tecnologias e Arquitetura

* **Backend:** C# (.NET 8)
* **Framework:** ASP.NET Core MVC
* **Acesso a Dados (ORM):** Dapper
* **Banco de Dados:** SQL Server (LocalDB ou Express)
* **Frontend:** HTML5, CSS (Bootstrap 5), JavaScript (**jQuery** para criação dinâmica de pedidos)
* **Padrões:** Injeção de Dependência (DI), Repository Pattern, Testes Unitários (xUnit/Moq)

## 🛠️ Pré-requisitos

Para rodar e testar este projeto, você precisará ter instalado:

1.  **SDK do .NET 8**
2.  **Visual Studio** (recomendado) ou **Visual Studio Code**
3.  **SQL Server** (LocalDB, SQL Express ou Azure SQL)

## ⚙️ Configuração e Instalação

### 1. Configuração do Banco de Dados

Verifique a string de conexão no arquivo `GerenciamentoPedidos.Web/appsettings.json`. O sistema foi configurado para usar o **SQL Server LocalDB**:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PedidoDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}

```

## Desenvolvido por [Rafael V. Wierzba](https://linkedin.com/in/rvwierzba)