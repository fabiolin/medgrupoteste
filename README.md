# Medgrupo - Sistema de Gestão de Contatos

API RESTful para gerenciamento de contatos desenvolvida em .NET 8 com Entity Framework Core.

## 📋 Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) - Versão 8.0 ou superior
- [Git](https://git-scm.com/downloads) - Para clonar o repositório
- Editor de código (recomendado):
  - [Visual Studio 2022](https://visualstudio.microsoft.com/) (Community, Professional ou Enterprise)
  - [Visual Studio Code](https://code.visualstudio.com/)

### Verificar instalação do .NET

Abra o **Prompt de Comando** e execute:
dotnet --version

Deve exibir a versão 8.0.x ou superior.

## 🚀 Como instalar e executar o projeto

### 1. Clonar o repositório

Abra o **Prompt de Comando** e navegue até a pasta onde deseja clonar o projeto:
cd C:\projetos
git clone https://github.com/fabiolin/medgrupoteste.git
cd Medgrupo

### 2. Restaurar as dependências

Execute o comando para restaurar todos os pacotes NuGet:
dotnet restore

### 3. Compilar o projeto
dotnet build

### 4. Executar a API

Navegue até a pasta do projeto API e execute:
cd Medgrupo.API
dotnet run

A API estará disponível em:
- **HTTP:** `http://localhost:5000`
- **HTTPS:** `https://localhost:5001`
- **Swagger UI:** `https://localhost:5001/swagger`

### 5. Executar os testes

Em uma nova janela do **Prompt de Comando**, navegue até a raiz da solução e execute:
cd C:\projetos\Medgrupo dotnet test

Para executar os testes com detalhes:
dotnet test --verbosity detailed

Para verificar a cobertura de código:
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

## 🏗️ Estrutura do Projeto
Medgrupo/ ├── Medgrupo.API/              
# Camada de apresentação (Controllers, DTOs) 
├── Medgrupo.Application/      
# Camada de aplicação (DTOs) 
├── Medgrupo.Domain/           
# Camada de domínio (Entidades, Extensions) 
├── Medgrupo.Persistence/      
# Camada de persistência (DbContext) 
└── Medgrupo.Test/             
# Testes unitários (xUnit)

## 📚 Tecnologias Utilizadas

- **.NET 8** - Framework principal
- **ASP.NET Core** - API REST
- **Entity Framework Core** - ORM
- **Entity Framework Core InMemory** - Banco de dados em memória para testes
- **xUnit** - Framework de testes
- **Moq** - Biblioteca de mock para testes
- **FluentAssertions** - Asserções fluentes para testes
- **Swagger/OpenAPI** - Documentação da API
- **ULID** - Identificadores únicos ordenáveis

## 🔌 Endpoints da API

### Contatos

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/Contato` | Lista todos os contatos ativos |
| `GET` | `/Contato/{id}` | Busca um contato por ID |
| `POST` | `/Contato` | Cria um novo contato |
| `DELETE` | `/Contato/{id}` | Desativa um contato (soft delete) |
| `DELETE` | `/Contato/{id}/permanent` | Exclui permanentemente um contato |

### Exemplo de requisição POST
{ "nome": "João Silva", "dataNascimento": "1990-01-15", "sexo": "M" }

## 🧪 Executar testes específicos

### Executar apenas testes do Controller
dotnet test --filter "FullyQualifiedName~ContatoControllerTests"

### Executar apenas testes de DTOs
dotnet test --filter "FullyQualifiedName~CreateContatoDtoTests"

### Executar apenas testes de Entidades
dotnet test --filter "FullyQualifiedName~BaseEntityTests"

## 🔧 Configuração do Banco de Dados

Por padrão, o projeto está configurado para usar o banco de dados em memória para desenvolvimento. Para usar um banco de dados real:

### SQL Server

1. Crie um database no SQLServer chamado MedgrupoDB

2. Execute as migrações:
cd Medgrupo.Persistence
dotnet ef migrations add InitialCreate --project Medgrupo.Persistence --startup-project Medgrupo.API --context Medgrupo.Persistence.Context.MedgrupoDbContext
dotnet ef database update --project Medgrupo.Persistence --startup-project Medgrupo.API --context Medgrupo.Persistence.Context.MedgrupoDbContext

## 📊 Cobertura de Testes

O projeto possui **28 testes unitários** cobrindo:

- ✅ **15 testes** do `ContatoController`
- ✅ **4 testes** do `CreateContatoDto`
- ✅ **7 testes** do `BaseEntity`
- ✅ **3 testes** da entidade `Contato`