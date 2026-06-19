# Pizzaria SENAI — Sistema MVC de Cadastro de Produtos

Professor, este documento explica as decisões que tomei no desenvolvimento deste trabalho, o que cada parte do código faz e como configurar o projeto para rodá-lo. Tentei ser o mais detalhado possível para facilitar a avaliação.

---

## O que foi desenvolvido

Desenvolvi um sistema web em **ASP.NET Core MVC** usando **C#** e **.NET 10**, com o objetivo de cadastrar e listar produtos de uma pizzaria. A entidade principal do sistema é a **Pizza**, que representa o "Produto" pedido no enunciado.

Para o visual do site, utilizei os arquivos `home.html`, `login.html` e `logado.html` que foram entregues junto com o trabalho, adaptando-os para o formato Razor (`.cshtml`) do ASP.NET Core. O tema visual usa **Tailwind CSS** (carregado via CDN), fonte **Montserrat** do Google Fonts e ícones **Material Symbols**.

A estrutura de pastas do projeto foi organizada seguindo o mesmo padrão ensinado em sala de aula, com base no projeto `Bibliotec_MVC_DEV` disponibilizado pelo senhor no GitHub.

---

## Estrutura de pastas

```
PizzariaSenaiMVC/
├── Contexts/
│   └── PizzariaContext.cs        # DbContext do Entity Framework Core
│
├── Models/                       # Entidades de domínio
│   ├── Pizza.cs                   # Entidade "Produto" (contém bool, int e string)
│   ├── Cliente.cs                 # Entidade Cliente (espelha a tabela do banco)
│   └── LoginViewModel.cs          # ViewModel usado na tela de login
│
├── Interfaces/                   # Contratos/abstrações das camadas
│   ├── IPizzaRepository.cs        # Define o que o Repository deve fazer
│   └── IPizzaService.cs           # Define o que o Service deve fazer
│
├── Repositories/                 # Acesso ao banco de dados via EF Core
│   └── PizzaRepository.cs         # Implementação do CRUD usando LINQ
│
├── Services/                     # Regras de negócio
│   └── PizzaService.cs            # Valida as regras antes de chamar o Repository
│
├── Controllers/                  # Recebem as requisições e devolvem as respostas
│   ├── HomeController.cs          # Controla a página inicial
│   ├── ContaController.cs         # Controla o login e logout
│   └── PizzaController.cs         # Controla o CRUD de produtos
│
├── Views/                        # Telas do sistema (Razor)
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Estrutura compartilhada (header, menu, footer)
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Home/
│   │   ├── Index.cshtml           # Página inicial da pizzaria
│   │   └── Erro.cshtml            # Página de erro genérica
│   ├── Conta/
│   │   └── Login.cshtml           # Tela de login
│   └── Pizza/
│       ├── Index.cshtml           # LISTAGEM dos produtos cadastrados
│       ├── Cadastrar.cshtml       # FORMULÁRIO de cadastro de produto
│       ├── Editar.cshtml          # Formulário de edição de produto
│       └── Excluir.cshtml         # Tela de confirmação de exclusão
│
├── wwwroot/
│   └── css/site.css              # Estilos complementares ao Tailwind
│
├── Database/
│   ├── bdpizzaria.sql             # Script original entregue (sintaxe MySQL)
│   └── bdpizzaria_sqlserver.sql   # Script adaptado para SQL Server (use este)
│
├── Properties/
│   └── launchSettings.json       # Perfis de execução (portas, ambiente)
│
├── Program.cs                    # Ponto de entrada e configuração da aplicação
├── appsettings.json               # Connection string e configurações gerais
└── PizzariaSenaiMVC.csproj        # Arquivo de projeto (.NET 10 + EF Core 10)
```

---

## A entidade Produto (Pizza.cs)

O enunciado pede uma entidade "Produto" com pelo menos um atributo de cada tipo: `bool`, `int` e `string`. Optei por usar a entidade **Pizza** como o Produto do sistema, já que o banco de dados entregue já tinha essa tabela estruturada. Os três tipos estão presentes da seguinte forma:

```csharp
public string Nome { get; set; }              // string — nome do produto
public string? Descricao { get; set; }        // string — descrição/ingredientes
public int TempoPreparoMinutos { get; set; }  // int    — tempo de preparo em minutos
public bool Disponivel { get; set; }          // bool   — se está disponível no cardápio
```

Também usei Data Annotations (`[Required]`, `[StringLength]`, `[Range]`, `[Table]`, `[Column]`) para validar os dados e mapear a classe para a tabela e colunas do banco. Como o banco usa nomes de coluna em **snake_case** (ex.: `tempo_preparo_minutos`) e o C# usa **PascalCase**, precisei usar o atributo `[Column("nome_da_coluna")]` em cada propriedade para fazer essa tradução. Aprendi que isso se chama "mapeamento explícito" e é a forma correta de conectar o EF Core a um banco já existente sem Migrations.

---

## A separação em camadas (Repository e Service)

Seguindo o que foi ensinado em sala, separei o acesso ao banco e as regras de negócio em camadas diferentes. Vou explicar a diferença com um exemplo prático do próprio sistema:

**Repository** (`Repositories/PizzaRepository.cs`): é responsável apenas por executar as operações no banco de dados. Ele não sabe nem questiona se os dados fazem sentido para o negócio — simplesmente recebe um objeto `Pizza` e executa o `INSERT`, `SELECT`, `UPDATE` ou `DELETE` correspondente via LINQ sobre o `PizzariaContext`.

**Service** (`Services/PizzaService.cs`): é responsável pelas regras de negócio. Antes de mandar o Repository salvar uma pizza, o Service verifica, por exemplo, se já existe outra pizza cadastrada com o mesmo nome. Se a regra falhar, o Repository nunca chega a ser chamado — o banco não é tocado.

O Controller conversa apenas com o Service, nunca diretamente com o Repository:

```
PizzaController → IPizzaService → IPizzaRepository → PizzariaContext → Banco
```

Isso facilita a manutenção: se amanhã a regra de "nome duplicado" mudar, só o Service precisa ser alterado — o Controller e o Repository continuam sem mudanças.

---

## O DbContext (Contexts/PizzariaContext.cs)

O `PizzariaContext` é a classe que o Entity Framework Core usa para se comunicar com o banco. Ela herda de `DbContext` e expõe um `DbSet<Pizza>`, que é a forma como o EF Core representa a tabela `pizza` em C#. É através desse `DbSet` que o Repository faz as consultas LINQ.

Optei por não usar Migrations (assim como o projeto-base ensinado em sala). O banco é criado manualmente pelo script SQL que está em `Database/bdpizzaria_sqlserver.sql`, e o EF Core apenas se conecta ao banco já existente.

---

## As Interfaces (Interfaces/)

Criei interfaces para o Repository e para o Service seguindo o princípio de programar para abstrações. Isso significa que o Controller não depende diretamente da classe `PizzaService`, mas sim da interface `IPizzaService` — ele só sabe que existe um "algo" que tem os métodos `CadastrarAsync`, `ListarTodasAsync`, etc., sem precisar saber como esses métodos são implementados por dentro.

Essa separação também facilita a injeção de dependência que é configurada no `Program.cs`.

---

## A injeção de dependência (Program.cs)

No `Program.cs` registrei todas as dependências do sistema:

```csharp
// Registra o banco de dados via EF Core
builder.Services.AddDbContext<PizzariaContext>(options =>
    options.UseSqlServer(connectionString));

// Registra o Repository e o Service
builder.Services.AddScoped<IPizzaRepository, PizzaRepository>();
builder.Services.AddScoped<IPizzaService, PizzaService>();
```

O `AddScoped` significa que o sistema cria uma nova instância de cada classe a cada requisição HTTP — que é o ciclo de vida correto para classes que abrem conexão com banco de dados, evitando que dados de uma requisição "vazem" para outra.

---

## O banco de dados

O script original entregue (`bdpizzaria.sql`) usa sintaxe **MySQL** (`AUTO_INCREMENT`, `BOOLEAN`). Como este projeto usa **SQL Server**, precisei adaptar o script. As diferenças aplicadas foram:

| MySQL (original)    | SQL Server (adaptado)    |
|---------------------|--------------------------|
| `AUTO_INCREMENT`    | `IDENTITY(1,1)`          |
| `BOOLEAN`           | `BIT`                    |
| `CURRENT_TIMESTAMP` | `GETDATE()`              |

O arquivo adaptado está em `Database/bdpizzaria_sqlserver.sql` e deve ser usado para criar o banco antes de rodar o sistema. Ele já inclui 4 pizzas de exemplo para facilitar os testes.

---

## Sobre o login

A tela de login foi implementada para reaproveitar o arquivo `login.html` que foi entregue, mas de forma simplificada: o sistema aceita qualquer e-mail e senha não vazios e guarda o estado de "logado" na **Session** do ASP.NET Core. Não há verificação contra uma tabela de usuários no banco com senhas criptografadas, porque o enunciado do trabalho foca no CRUD de Produto e não exigiu um sistema de autenticação real.

A entidade `Cliente.cs` foi criada para espelhar a tabela `cliente` do banco original, mas não está conectada ao fluxo de login atual. Deixei ela no projeto como documentação da tabela, caso o sistema seja expandido futuramente.

---

## Como configurar e rodar o projeto

### 1. Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado na máquina
- SQL Server acessível (pode ser o LocalDB que vem com o Visual Studio, ou SQL Server Express)

> **Sobre o editor**: como estou usando **VS Code com a extensão C# Dev Kit**, não há necessidade de Visual Studio 2026 para trabalhar com .NET 10 — o VS Code usa diretamente o SDK instalado na máquina. Ao abrir a pasta do projeto no VS Code, o C# Dev Kit detecta o `.csproj` automaticamente e cria o arquivo `.sln` nos bastidores, sem precisar criar manualmente. Para depurar, basta pressionar **F5** com um arquivo `.cs` aberto — ele usa os perfis já configurados em `Properties/launchSettings.json`. Também é possível rodar com `dotnet watch run` no terminal, que recompila e reinicia automaticamente ao salvar alterações.

### 2. Criar o banco de dados
Abrir o arquivo `Database/bdpizzaria_sqlserver.sql` no SQL Server Management Studio (SSMS) ou na extensão SQL Server do VS Code e executar o script. Ele cria o banco `bdpizzaria`, as 3 tabelas e insere 4 pizzas de exemplo.

### 3. Configurar a connection string
Editar o arquivo `appsettings.json` e substituir pelos dados do seu SQL Server:

```json
"ConnectionStrings": {
  "ConexaoPizzaria": "Server=localhost;Database=bdpizzaria;User Id=sa;Password=SuaSenha;TrustServerCertificate=True;"
}
```

Para quem usa o **LocalDB** do Visual Studio:
```
Server=(localdb)\mssqllocaldb;Database=bdpizzaria;Trusted_Connection=True;TrustServerCertificate=True;
```

### 4. Rodar o projeto
No terminal, dentro da pasta do projeto:

```bash
dotnet restore
dotnet watch run
```

O terminal vai mostrar o endereço (algo como `http://localhost:5234`). Abrir no navegador.

### 5. Páginas disponíveis
| Endereço | O que faz |
|---|---|
| `/` | Página inicial com destaques do cardápio |
| `/Pizza` | **Listagem** de todos os produtos cadastrados |
| `/Pizza/Cadastrar` | **Formulário** de cadastro de novo produto |
| `/Pizza/Editar/{id}` | Formulário de edição de um produto existente |
| `/Pizza/Excluir/{id}` | Tela de confirmação antes de excluir |
| `/Conta/Login` | Tela de login |

---

## Como o trabalho atende ao enunciado

| Requisito | Como foi atendido |
|---|---|
| Sistema no padrão MVC | Pastas `Models/`, `Views/`, `Controllers/`, com camadas extras `Contexts/`, `Interfaces/`, `Repositories/`, `Services/` conforme ensinado em sala |
| Formulário de cadastro de produtos | `PizzaController.Cadastrar()` [GET e POST] + `Views/Pizza/Cadastrar.cshtml` |
| Tela de listagem dos produtos | `PizzaController.Index()` + `Views/Pizza/Index.cshtml` |
| Orientação a objetos para representar Produto | Classe `Models/Pizza.cs` com encapsulamento, propriedades e Data Annotations |
| Atributo do tipo `bool` | `Pizza.Disponivel` |
| Atributo do tipo `int` | `Pizza.TempoPreparoMinutos` |
| Atributo do tipo `string` | `Pizza.Nome` e `Pizza.Descricao` |
| Persistência em banco de dados SQL | `Repositories/PizzaRepository.cs` usando Entity Framework Core + SQL Server |
| Armazenamento e recuperação das informações | CRUD completo funcionando: cadastrar, listar, editar e excluir |

---

## Uma observação sobre este projeto

Professor, este projeto foi desenvolvido com auxílio de inteligência artificial (Claude, da Anthropic), que me ajudou a escrever e revisar o código. Durante a revisão, foi identificado e corrigido um problema técnico real relacionado ao comportamento do Entity Framework Core: quando o Service listava todas as pizzas para verificar nomes duplicados, as entidades ficavam "rastreadas" pelo EF Core, e uma chamada posterior de `Update()` com uma instância diferente mas de mesmo Id causaria um erro de `InvalidOperationException`. A correção foi adicionar `.AsNoTracking()` na consulta de listagem, informando ao EF Core que aquelas entidades são somente leitura e não devem ser rastreadas. Isso me ajudou a entender melhor como o ciclo de vida das entidades funciona no EF Core.

#   P i z z a r i a S e n a i M V C  
 