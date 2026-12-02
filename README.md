# Estoque — controle de produtos

Trabalho prático de Desenvolvimento em C# e .NET Core — Sistemas de Informação, UNIPAM.

**Integrante:** Alexandre Henrique Pereira de Souza.

**Domínio:** controle de estoque de loja, com categorias e produtos.

## Funcionalidades

- Painel com total de categorias, produtos, unidades e valor de estoque; alerta de estoque baixo (até 5 unidades).
- CRUD de categorias e produtos em MVC/Razor, com seleção de categoria e nome da categoria na listagem.
- API REST JSON para produtos.
- PostgreSQL, EF Core Code-First, Repository Pattern e migration inicial versionada.

## Arquitetura

| Projeto | Responsabilidade |
|---|---|
| Estoque.Domain | Entidades, contratos de repositório e exceções. Sem dependências de outros projetos. |
| Estoque.Infrastructure | DbContext, relacionamento, repositórios EF Core e migrations. |
| Estoque.Application | Serviços e validações de negócio. |
| Estoque.Web | MVC, Razor, DTO, API e injeção de dependência. |

Relacionamento: `Categoria (1) ─── (N) Produto`.

Categoria: Id, Nome, Descricao, DataCadastro, Produtos (navegação).
Produto: Id, Nome, Preco, Quantidade, CategoriaId (FK), Categoria (navegação).

## Regras de negócio

1. Não excluir categoria com produtos vinculados.
2. Não permitir preço negativo, acima do limite decimal(12,2) ou com mais de duas casas decimais.
3. Não permitir quantidade negativa.
4. Produto deve pertencer a categoria existente.
5. Categoria não pode ter data de cadastro futura ou vazia.

As regras são executadas nos serviços. Os controllers tratam exceções e retornam mensagens adequadas na interface ou códigos HTTP na API.

## Como executar

Pré-requisitos: .NET SDK 8.0 e PostgreSQL (local ou Docker). Execute os comandos na raiz do repositório.

Se o SDK tiver sido instalado na pasta dedicada usada nesta validação, acrescente-o ao `PATH` da sessão do PowerShell antes de rodar os comandos.

```powershell
$env:PATH = (Join-Path $env:LOCALAPPDATA 'Estoque-Academico\dotnet') + ';' + $env:PATH
```

Se usar Docker, execute os comandos abaixo. O Compose cria uma instância dedicada ao trabalho e aguarda o status `healthy`.

```sh
docker compose up -d --wait
docker compose ps
```

Se usar PostgreSQL instalado diretamente, configure o usuário `postgres` e a senha de desenvolvimento ou ajuste `ConnectionStrings:Estoque` pela variável `ConnectionStrings__Estoque` na sessão do terminal. O banco padrão é `trabalho_dotnet`. A senha `postgres` é apenas um exemplo local; nunca publique credenciais reais. O EF pode criar o banco se o usuário tiver permissão.

```sh
dotnet restore
dotnet tool restore
dotnet build --no-restore
dotnet ef database update --no-build --project Estoque.Infrastructure --startup-project Estoque.Web
dotnet run --project Estoque.Web --launch-profile http --no-build
```

Abra http://localhost:5080. Cadastre uma categoria antes de cadastrar produtos. O arquivo de configuração usa `localhost:55432` para o PostgreSQL dedicado do Compose.

### Dados demonstrativos opcionais

Após aplicar a migration, execute este comando na raiz em outro terminal ou antes de iniciar o site:

```sh
dotnet run --project Estoque.Web --no-build -- --seed-demo=true
```

O comando carrega três categorias e seis produtos em um banco vazio, incluindo três produtos com até cinco unidades. Ele informa quantos registros inseriu e encerra. Aplique a mesma configuração de conexão usada para iniciar o site.

A carga identifica categorias pelo nome e produtos pelo nome dentro da categoria, ignorando maiúsculas, minúsculas e espaços nas extremidades. Ela preserva registros encontrados, incluindo preço, quantidade e descrição, e insere apenas os exemplos ausentes. Se você renomear ou excluir um exemplo, uma nova carga pode recriar o nome original. A inicialização normal do site mantém o banco como está.

## API REST

URL base: `http://localhost:5080/api/produtos`.

| Método | Rota | Resultado esperado |
|---|---|---|
| GET | /api/produtos | 200, lista |
| GET | /api/produtos/{id} | 200 ou 404 |
| POST | /api/produtos | 201 com Location, ou 400 |
| PUT | /api/produtos/{id} | 200, 400 ou 404 |
| DELETE | /api/produtos/{id} | 200 ou 404 |

Crie uma categoria pela interface MVC e substitua `categoriaId` pelo ID exibido na listagem. Exemplos para Postman ou cliente HTTP (arquivo `api.http` incluído).

### POST /api/produtos

```json
{"nome":"Teclado USB","preco":89.90,"quantidade":10,"categoriaId":1}
```

### PUT /api/produtos/1

```json
{"nome":"Teclado USB","preco":79.90,"quantidade":4,"categoriaId":1}
```

Use `Content-Type: application/json` e substitua o ID da rota por um produto cadastrado.

## Roteiro de testes

Veja `TESTES.md`. A aplicação é um projeto acadêmico local: não possui autenticação e não deve ser publicada diretamente na internet. Veja também `APRESENTACAO.md` para o roteiro de demonstração.
