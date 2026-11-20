# API-Naruto

API REST de ninjas do universo de Naruto, construída com **ASP.NET Core Minimal API** (.NET 10), **Entity Framework Core** e **SQLite**.

**Tema:** Naruto
**Objetivo:** gerenciar uma lista de ninjas com suas informações básicas — nome, clã, aldeia, idade e nível de poder (fictício) — permitindo consultar, cadastrar, atualizar e remover registros via HTTP, com os dados persistidos em banco.

---

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Ferramenta `dotnet-ef` (para aplicar as migrations)
- [Bruno](https://www.usebruno.com/) (para executar a Collection de testes)

```bash
dotnet --version
dotnet tool install --global dotnet-ef
```

---

## Preparação e execução

Na raiz do repositório:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

- `dotnet ef database update` cria o arquivo `ninjas.db` aplicando a migration `CriarTabelaNinjas`, que já insere os 10 ninjas iniciais. O projeto usa **migrations** (não usa criação automática do banco).
- O banco é local e **não é versionado** (`*.db` está no `.gitignore`); cada pessoa o recria com o comando acima.
- A API sobe em `http://localhost:5107` (definido em `Properties/launchSettings.json`). Confira a porta exibida no terminal.
- Abrindo essa URL no navegador, a interface web (`wwwroot/index.html`) é carregada pela própria aplicação.

---

## Estrutura de pastas

```text
ApiNaruto/
├── Program.cs              # Inicialização, registro do contexto, middleware de erros e rotas
├── ApiNaruto.csproj        # Projeto e pacotes (EF Core + SQLite)
├── appsettings.json        # String de conexão "Padrao" (Data Source=ninjas.db)
├── Models/
│   └── Ninja.cs            # Entidade persistida no banco (com Id)
├── Dtos/
│   └── NinjaEntradaDto.cs  # Dados recebidos no POST/PUT (sem Id)
├── Data/
│   └── AppDbContext.cs     # Ligação com o banco via EF Core e dados iniciais (seed)
├── Migrations/             # Migration que cria a tabela Ninjas
├── wwwroot/
│   └── index.html          # Interface web que consome a API
└── bruno/
    └── Api Ninjas/         # Collection do Bruno com o ambiente Local
```

Cada tipo fica em seu próprio arquivo, com namespace igual ao da pasta (`ApiNaruto.Models`, `ApiNaruto.Dtos`, `ApiNaruto.Data`). O `Program.cs` importa esses namespaces com `using` e não declara nenhum tipo.

---

## Rotas

| Método | Rota | Descrição | Sucesso | Erro |
| --- | --- | --- | --- | --- |
| `GET` | `/api` | Verifica se a API está no ar | `200` | — |
| `GET` | `/api/ninjas` | Lista todos os ninjas | `200` | — |
| `GET` | `/api/ninjas/{id}` | Busca um ninja pelo id | `200` | `404` |
| `POST` | `/api/ninjas` | Cadastra um ninja (id gerado pelo banco) | `201` | — |
| `PUT` | `/api/ninjas/{id}` | Atualiza todos os dados do ninja | `200` | `404` |
| `DELETE` | `/api/ninjas/{id}` | Remove o ninja | `204` | `404` |

---

## Exemplos de JSON

### POST `/api/ninjas`

```json
{
  "nome": "Rock Lee",
  "cla": "Lee",
  "aldeia": "Konohagakure",
  "idade": 18,
  "nivelDePoder": 7600
}
```

Resposta `201 Created` (o `id` é gerado pelo banco):

```json
{
  "id": 11,
  "nome": "Rock Lee",
  "cla": "Lee",
  "aldeia": "Konohagakure",
  "idade": 18,
  "nivelDePoder": 7600
}
```

### PUT `/api/ninjas/{id}`

```json
{
  "nome": "Rock Lee",
  "cla": "Lee",
  "aldeia": "Konohagakure",
  "idade": 19,
  "nivelDePoder": 8200
}
```

O `id` vem apenas da rota; o corpo não tem `id`.

### Ninja não encontrado — `404 Not Found`

```json
{ "mensagem": "Ninja com ID 999 não encontrado." }
```

### Erro interno — `500 Internal Server Error`

```json
{ "mensagem": "Ocorreu um erro interno. Tente novamente mais tarde." }
```

---

## Tratamento de erros

O `Program.cs` registra `UseExceptionHandler` logo depois de `builder.Build()` e antes dos arquivos estáticos e das rotas. Qualquer exceção não tratada vira um `500` com a mensagem genérica acima, sem expor detalhes técnicos ao cliente. Um ninja inexistente **não** é exceção: continua retornando `404`.

---

## Persistência

Os dados ficam no banco SQLite `ninjas.db`, acessado pelo Entity Framework Core. Cada cadastro, atualização ou remoção é gravado com `SaveChangesAsync()`, então os registros não excluídos continuam disponíveis depois que a API é parada e iniciada de novo.

---

## Collection do Bruno

A Collection está em [`bruno/Api Ninjas`](bruno/Api%20Ninjas). Para usar:

1. No Bruno, abra a pasta `bruno/Api Ninjas`.
2. Selecione o ambiente **Local** (`baseUrl = http://localhost:5107`). Se a API subir em outra porta, ajuste o valor.
3. Execute as requisições na ordem:

| # | Requisição | Esperado |
| --- | --- | --- |
| 1 | api no ar | `200` |
| 2 | Listar | `200` e a listagem |
| 3 | cadastrar | `201`; guarda o id retornado em `idCriado` |
| 4 | buscar por id | `200` e os dados criados |
| 5 | atualizar | `200` e os dados atualizados (rode o 4 de novo para confirmar) |
| 6 | remover | `204` sem corpo |
| 7 | confirmar remoção | `404` |
| 8 | cadastrar para persistência | `201`; guarda o id em `idPersistencia` |
| 9 | consultar persistência | pare a API, rode `dotnet run` de novo e envie: `200`, o registro continua no banco |

Os ids não são fixos: as requisições de cadastro salvam o id retornado e as seguintes usam `{{idCriado}}` / `{{idPersistencia}}`.

---

## Vídeo de demonstração — AS

<!-- Substitua pelo link público do vídeo (teste em janela anônima). -->
[Assistir ao vídeo de demonstração](COLE_AQUI_O_LINK_DO_VIDEO)
