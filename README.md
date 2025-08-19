# GraphQL OAuth2 Demo

Uma API de demonstração desenvolvida em ASP.NET Core que integra **GraphQL** e **OAuth2** para demonstrar autenticação e consultas modernas.

## 🚀 Tecnologias

- **.NET 9.0**
- **ASP.NET Core Web API**
- **GraphQL** (HotChocolate)
- **OAuth2 / JWT Bearer Authentication**
- **C# 12**

## 📂 Estrutura do Projeto

```
graphql-oauth2-demo/
├── src/
│   └── Api/
│       ├── Controllers/         # Controllers REST tradicionais
│       ├── GraphQL/            # Queries e Types do GraphQL
│       ├── Models/             # Modelos de dados
│       ├── Services/           # Lógica de negócio
│       ├── Program.cs          # Configuração da aplicação
│       └── Api.csproj          # Dependências do projeto
└── README.md
```

## ⚡ Funcionalidades

- **API REST** tradicional com autenticação OAuth2
- **GraphQL** endpoint com queries tipadas
- **JWT Bearer Token** authentication
- **CRUD de Produtos** (demonstração)
- **Swagger/OpenAPI** documentation

## 🏃‍♂️ Como Executar

### Pré-requisitos

- .NET 9.0 SDK
- IDE de sua preferência (Visual Studio, VS Code, Rider)

### Passos

1. **Clone o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd graphql-oauth2-demo
   ```

2. **Restaure as dependências**
   ```bash
   dotnet restore
   ```

3. **Execute o projeto**
   ```bash
   cd src/Api
   dotnet run
   ```

4. **Acesse os endpoints**
   - **API REST**: `https://localhost:5001/api/products`
   - **GraphQL Playground**: `https://localhost:5001/graphql`
   - **Swagger UI**: `https://localhost:5001/swagger`

## 🔐 Autenticação

A API utiliza **JWT Bearer Token**. Para testar:

### Gerar Token JWT

Você pode usar ferramentas como [jwt.io](https://jwt.io) ou criar seu próprio token com a chave secreta:
```
super-secret-key-12345
```

### Exemplo de Request Autenticado

```bash
curl -H "Authorization: Bearer <seu-jwt-token>" \
     https://localhost:5001/api/products
```

## 📊 GraphQL

### Queries Disponíveis

```graphql
# Buscar todos os produtos
query {
  products {
    id
    name
    price
  }
}

# Buscar produto por ID
query {
  productById(id: 1) {
    id
    name
    price
  }
}
```

### Exemplo no GraphQL Playground

1. Acesse `https://localhost:5001/graphql`
2. Execute uma query:
   ```graphql
   {
     products {
       id
       name
       price
     }
   }
   ```

## 🛠️ API Endpoints

### REST Endpoints

| Método | Endpoint | Descrição | Auth |
|--------|----------|-----------|------|
| GET | `/api/products` | Lista todos os produtos | ✅ |
| GET | `/api/products/{id}` | Busca produto por ID | ✅ |

### GraphQL Endpoint

| Endpoint | Descrição |
|----------|-----------|
| `POST /graphql` | GraphQL queries e mutations |

## 🧪 Testando a API

### Usando curl (REST)

```bash
# GET todos os produtos (precisa de token)
curl -H "Authorization: Bearer <token>" \
     https://localhost:5001/api/products

# GET produto específico
curl -H "Authorization: Bearer <token>" \
     https://localhost:5001/api/products/1
```

### Usando GraphQL

```bash
curl -X POST \
  -H "Content-Type: application/json" \
  -d '{"query": "{ products { id name price } }"}' \
  https://localhost:5001/graphql
```

## 📦 Dependências Principais

- `HotChocolate.AspNetCore` - GraphQL server
- `HotChocolate.Data` - GraphQL data integration
- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT authentication
- `Microsoft.AspNetCore.OpenApi` - Swagger/OpenAPI

## 🔧 Configuração

### JWT Settings

A configuração de JWT está no `Program.cs`. Para produção, mova as configurações para `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "your-super-secret-key-here",
    "Issuer": "your-app",
    "Audience": "your-api"
  }
}
```

