# Sistema de Compra Programada de Ações — Itaú Corretora

API REST para o produto de compra programada automatizada em carteira recomendada **Top Five**, desenvolvida com **ASP.NET Core 8**, seguindo os princípios de **Domain-Driven Design (DDD)** e padrão **CQRS**.

---

## Arquitetura

```
src/
├── ComprasProgramadas.Domain/          # Camada de Domínio (DDD)
│   ├── Clientes/                       # Bounded Context: Clientes
│   ├── Cestas/                         # Bounded Context: Cesta Top Five
│   ├── Custodias/                      # Bounded Context: Custódias
│   ├── Ordens/                         # Bounded Context: Ordens e Distribuições
│   ├── Cotacoes/                       # Bounded Context: Cotações B3
│   ├── Fiscal/                         # Bounded Context: Eventos IR
│   └── Shared/                         # Abstrações: Entity, AggregateRoot, ValueObject
│
├── ComprasProgramadas.Application/     # Camada de Aplicação (CQRS + MediatR)
│   ├── Clientes/Commands|Queries/
│   ├── Cestas/Commands|Queries/
│   ├── Motor/Commands|Services/
│   ├── Rebalanceamento/Services/
│   └── Admin/Queries/
│
├── ComprasProgramadas.Infrastructure/  # Camada de Infraestrutura
│   ├── Persistence/                    # EF Core + MySQL + Repositórios
│   ├── Messaging/                      # Kafka (Confluent.Kafka)
│   ├── Cotacoes/                       # Parser COTAHIST B3
│   └── BackgroundJobs/                 # Motor de Compra + Rebalanceamento + Quartz
│
└── ComprasProgramadas.API/             # Camada de Apresentação
    ├── Controllers/                    # REST API
    ├── Middleware/                     # Tratamento de exceções global
    └── Extensions/                    # Injeção de dependências

tests/
├── ComprasProgramadas.Domain.Tests/    # Testes unitários de domínio
├── ComprasProgramadas.Application.Tests/ # Testes unitários de aplicação
└── ComprasProgramadas.Integration.Tests/ # Testes de integração

cotacoes/                               # Arquivos COTAHIST da B3 (COTAHIST_D*.TXT)
```

---

## Decisões Técnicas

| Decisão | Justificativa |
|---|---|
| **DDD com Bounded Contexts** | Cada contexto (Clientes, Cestas, Custódias, Ordens, Fiscal) tem suas próprias regras e limites claros |
| **CQRS com MediatR** | Separação de responsabilidades entre escrita (Commands) e leitura (Queries), facilitando evolução independente |
| **Value Objects** | CPF, Email, ValorMensal, Ticker, Percentual e PrecoMedio encapsulam regras de validação e comparação |
| **Aggregate Root com Domain Events** | Cliente e CestaTopFive publicam eventos de domínio (adesão, saída, alteração) |
| **EF Core + Pomelo MySQL** | ORM maduro com mapeamento por configuração (Fluent API), sem poluir o domínio com atributos |
| **Kafka via Confluent.Kafka** | Mensageria robusta para publicação assíncrona do IR Dedo-Duro à Receita Federal |
| **Quartz.NET** | Agendamento do motor de compra (dias 5, 15 e 25 úteis) com controle de concorrência (`DisallowConcurrentExecution`) |
| **FluentValidation** | Validações de entrada na camada de Application, separadas das regras de domínio |
| **Serilog** | Logs estruturados em console e arquivo com correlação por request |

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) e Docker Compose
- Arquivo COTAHIST da B3 na pasta `cotacoes/`

---

## Como rodar

### 1. Subir infraestrutura (MySQL + Kafka)

```bash
docker-compose up -d mysql zookeeper kafka kafka-ui
```

### 2. Rodar a API localmente

```bash
cd src/ComprasProgramadas.API
dotnet run
```

Acesse o Swagger em: **http://localhost:5000**  
Kafka UI em: **http://localhost:8080**

### 3. Rodar via Docker Compose completo

```bash
docker-compose up -d
```

---

## Importar Cotações COTAHIST

1. Baixe o arquivo diário da B3 em: https://www.b3.com.br/pt_br/market-data-e-indices/servicos-de-dados/market-data/historico/mercado-a-vista/cotacoes-historicas/
2. Coloque o arquivo na pasta `cotacoes/` com o nome `COTAHIST_D{DATA}.TXT` (ex: `COTAHIST_D20260225.TXT`)
3. Chame o endpoint:

```http
POST /api/motor/importar-cotacoes
```

---

## Endpoints Principais

### Clientes
| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/clientes/adesao` | Aderir ao produto |
| POST | `/api/clientes/{id}/saida` | Sair do produto |
| PUT | `/api/clientes/{id}/valor-mensal` | Alterar valor de aporte |
| GET | `/api/clientes/{id}/carteira` | Consultar carteira |
| GET | `/api/clientes/{id}/rentabilidade` | Consultar rentabilidade |

### Admin
| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/admin/cesta` | Cadastrar/alterar cesta Top Five |
| GET | `/api/admin/cesta/atual` | Visualizar cesta atual |
| GET | `/api/admin/cesta/historico` | Histórico de cestas |
| GET | `/api/admin/conta-master/custodia` | Custódia da conta master |

### Motor
| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/motor/executar-compra` | Executar compra manualmente |
| POST | `/api/motor/importar-cotacoes` | Importar último COTAHIST |

---

## Testes

```bash
# Rodar todos os testes
dotnet test

# Com cobertura
dotnet test --collect:"XPlat Code Coverage"
```

---

## Regras de Negócio Implementadas

- **Lote Padrão vs. Fracionário**: compras ≥ 100 ações → lote padrão (múltiplos de 100) + fracionário (restante)
- **IR Dedo-Duro**: 0,005% sobre o valor de cada distribuição, publicado no Kafka (`ir-dedo-duro`)
- **Isenção IR Vendas PF**: vendas ≤ R$ 20.000/mês = isentos; acima = 20% sobre o lucro líquido
- **Preço Médio**: recalculado a cada compra pela fórmula de custo médio ponderado
- **Resíduos**: sobras de arredondamento ficam na custódia master para a próxima data de compra
- **Rebalanceamento**: disparado automaticamente ao alterar a cesta ou quando um ativo desvia ≥ 5% da proporção alvo
- **Motor Agendado**: executa nos dias úteis ≥ 5, ≥ 15 e ≥ 25 de cada mês (via Quartz.NET)
