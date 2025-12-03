# FluxoCaixa.OCDS

FluxoCaixa.OCDS é uma API backend em .NET 8 para gerenciamento de fluxo de caixa, receitas, despesas e categorias. O projeto usa Clean Architecture com separação entre Camadas Domain, Application, Infrastructure e Api.

## Principais tecnologias

- .NET 8
- C# 12
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- FluentValidation (v11+)

## Estrutura do repositório

- `FluxoCaixa.OCDS.Domain` - Entidades de domínio, interfaces e contratos.
- `FluxoCaixa.OCDS.Application` - Lógica de aplicação, DTOs, serviços e validadores.
- `FluxoCaixa.OCDS.Infrastructure` - Implementações de persistência, IoC e integrações.
- `FluxoCaixa.OCDS.Api` - Projeto Web API e configurações de middleware.

## Configuração

1. Clone o repositório:

   ```bash
   git clone https://github.com/PSThiago/OCDS.Backend.git
   cd FluxoCaixa.OCDS
   ```

2. Atualize as configurações em `FluxoCaixa.OCDS.Api/appsettings.json`:

   - `ConnectionStrings:DefaultConnection` - string de conexão do banco de dados.
   - `JwtSettings` - `Issuer`, `Audience` e `Secret` (use um segredo forte).
   - `StorageSettings` - configurações de armazenamento se aplicável.

3. Instale dependências e faça build:

   ```bash
   dotnet restore
   dotnet build
   ```

## Execução

Para executar a API em ambiente de desenvolvimento:

```bash
cd FluxoCaixa.OCDS.Api
dotnet run
```

A API será exposta em `https://localhost:5001` (ou a porta configurada). Swagger estará disponível em `https://localhost:5001/swagger` quando em desenvolvimento.

## Autenticação

O projeto usa ASP.NET Core Identity com JWT.

- Registre um usuário via endpoint de `AuthController`.
- Obtenha um token JWT e forneça no cabeçalho `Authorization: Bearer <token>` para endpoints protegidos.

## Validação

O projeto usa `FluentValidation` (v11+). Adicione validadores em `FluxoCaixa.OCDS.Application.Validators` e registre-os em `Program.cs` com `builder.Services.AddFluentValidation(...)`.

## Contribuição

- Abra issues para bugs ou melhorias.
- Faça forks e PRs para contribuições. Siga o estilo atual do código e adicione testes quando possível.