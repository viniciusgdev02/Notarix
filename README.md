# NotariX

> Sistema desktop para gestão de atos notariais em cartórios de notas. Controla o ciclo de vida de cada ato — da entrada do cliente à conclusão ou arquivamento — com log imutável de eventos, checklist dinâmico de documentos e relatórios gerenciais.

**Status:** em fase de implantação no primeiro cartório-cliente, no interior de Minas Gerais.

> ⚠️ Este repositório é uma **vitrine técnica** do projeto, não o código-fonte completo. O sistema é comercial e privado. Aqui estão trechos representativos de código, README, e screenshots — pra demonstrar arquitetura, padrões e qualidade.

---

## Sumário

- [O problema](#o-problema)
- [A solução](#a-solução)
- [Funcionalidades](#funcionalidades)
- [Stack técnica](#stack-técnica)
- [Arquitetura](#arquitetura)
- [Decisões técnicas relevantes](#decisões-técnicas-relevantes)
- [Trechos de código](#trechos-de-código)
- [Impacto](#impacto)
- [Sobre](#sobre)

---

## O problema

Cartórios de notas, na maioria dos casos do interior, controlam o andamento dos atos em **planilhas de Excel** ou no **papel**. Os problemas concretos disso:

- **Perda de prazo** — atos com prazo legal vencem sem ninguém notar. Risco de responsabilização do tabelião.
- **Falta de visibilidade** — "em que pé está aquele ato?" exige perguntar pra três pessoas ou abrir três planilhas.
- **Sobrecarga de pessoas-chave** — só um escrevente sabe onde está cada papel. Se ele falta, o atendimento para.
- **Histórico inexistente** — não dá pra saber quem fez o quê, quando, com qual justificativa. Difícil auditar.
- **Documentação espalhada** — PDFs escaneados ficam num drive de rede sem padronização, achados na base de "abre uns 5 até achar o certo".
- **Relatórios manuais** — produção do mês, atrasados, distribuição entre escreventes — tudo precisa ser tabulado à mão.

Esses problemas se acumulam justamente nos cartórios de **médio porte** — 10 a 30 atendentes, 100-500 atos/mês — onde planilha não escala mais mas comprar um ERP grande não justifica.

## A solução

**NotariX** é um sistema desktop instalado no servidor do cartório, com estações puxando o `.exe` via pasta de rede compartilhada. **Não usa nuvem** — os dados ficam no servidor do cartório, sob controle do tabelião, em conformidade com as preocupações do setor sobre soberania de dados.

[adicionar screenshot da tela inicial aqui]

### O que o sistema entrega

- **Lista única de todos os atos** com filtros por estado, escrevente, tipo, cliente, prazo
- **Faixa de alertas** logo na entrada do sistema: atos atrasados, em risco de vencer, retornos pendentes
- **Ficha completa de cada ato** com checklist de documentos, histórico de contatos com cliente, anotações, link direto pro PDF escaneado
- **Máquina de estados** — cada ato passa por estados bem definidos (Recebido → Em análise → Aguardando documentação → Concluído etc), com transições controladas
- **Log imutável de eventos** — toda alteração registrada com timestamp, usuário e justificativa. Auditoria pronta.
- **9 relatórios gerenciais** com gráficos, exportáveis em XLSX e PDF
- **Perfis de acesso** — Balcão, Análise, Tabelião, Gerência. Cada um vê e faz só o que é da função.
- **Sistema "marca branca"** — nome, logo e ícone do cartório são configuráveis por instalação, permitindo revenda

---

## Funcionalidades

### Operacional

| Funcionalidade | Descrição |
|---|---|
| **Cadastro de ato** | Protocolo gerado automaticamente (formato configurável), cliente, tipo, prazo padrão por tipo |
| **Checklist de documentos** | Cada tipo de ato tem checklist pré-cadastrado; aparece automaticamente na ficha do ato novo |
| **Histórico de contatos** | Registra cada tentativa de contato com o cliente (telefone, WhatsApp, email) com resultado |
| **Anexar PDF escaneado** | Busca automática no drive de rede pelo número do protocolo |
| **Passagem de responsabilidade** | Troca de responsável entre escreventes, registrada no histórico |
| **Mudança de estado** | Combo dinâmico oferece só os destinos válidos a partir do estado atual |
| **Impressão de pendentes** | PDF entregável ao cliente com checkboxes vazios pros docs faltantes |

### Relatórios

- **Atos por período** — listagem filtrável e exportável
- **Histórico de produção** — comparativo mês a mês
- **Log de eventos** — auditoria completa
- **Produtividade por colaborador** — criados/concluídos/pendentes, com gráfico de barras agrupadas
- **Atos atrasados / em risco** — filtros por prazo e tipo
- **Tempo médio por tipo de ato** — média, mín, máx; identifica gargalos
- **Volume por tipo de ato** — gráfico de barras horizontais
- **Distribuição de carga** — gráfico de barras empilhadas mostrando quebra por estado
- **Atos cancelados com motivo** — extrai motivo dos eventos de cancelamento

[adicionar screenshot da central de relatórios aqui]

---

## Stack técnica

| Componente | Tecnologia |
|---|---|
| Linguagem | **C# 12** |
| Runtime | **.NET 8 (LTS)** |
| UI | **Windows Forms** (escolhido por simplicidade de deploy em ambiente cartoriário — instalação self-contained sem dependências) |
| Banco de dados | **MySQL 8** |
| Acesso a dados | **Dapper** (micro-ORM, queries explícitas, performance previsível) + **MySqlConnector** |
| Hash de senhas | **BCrypt.Net-Next** |
| Exportação XLSX | **ClosedXML** |
| Exportação PDF | **QuestPDF** (licença Community) |
| Visualização PDF | **Microsoft WebView2** |
| Gráficos | **Renderização própria com GDI+** (sem dependência de Chart.js etc — controle total sobre layout exportado) |
| Testes | **xUnit + FluentAssertions + Moq** |
| Auth | Sessão local, senha hash + salt (BCrypt), troca obrigatória no primeiro login |

---

## Arquitetura

Solution com **5 projetos** em camadas, com dependência unidirecional `UI → Business → Data → Core`:

```
NotariX.sln
├── src/
│   ├── Cartorio.Core      → Entidades, enums, interfaces de repositório
│   │                        Sem dependências externas (POCO + abstrações)
│   ├── Cartorio.Data      → Implementações dos repositórios (Dapper)
│   │                        Owns connection factory, transações
│   ├── Cartorio.Business  → Services, regras de negócio, máquina de estados
│   │                        Auth, validações, orquestração de transações
│   ├── Cartorio.Reports   → Catálogo de relatórios, exportação XLSX/PDF
│   │                        Renderização de gráficos
│   └── Cartorio.UI        → WinForms (projeto executável)
│                            Formulários, telas, navegação
├── tests/
│   └── Cartorio.Tests     → xUnit + Moq
└── database/
    └── 01_criar_banco.sql → Schema, FKs, índices, seeds iniciais
```

### Banco de dados

Schema relacional MySQL 8 com **8 tabelas principais**, FKs explícitas e índices nos campos de filtro mais comuns:

```
usuarios ────────┬──> atos <─── tipos_ato
                 │     │
                 │     ├──> ato_documentos <── tipos_documento
                 │     ├──> ato_contatos
                 │     └──> ato_eventos (log imutável)
                 │
configuracoes    │
                 │
tipos_ato_documentos (n×n de tipo_ato × tipo_documento)
```

**Log imutável:** a tabela `ato_eventos` registra cada alteração (mudança de estado, troca de responsável, contato registrado, etc.) com timestamp, usuário, descrição e dados em JSON. Há **trigger no banco** que impede UPDATE/DELETE nessa tabela — auditoria forte por design.

---

## Decisões técnicas relevantes

### 1. Por que WinForms (e não WPF, MAUI, Web)?

Cartórios são ambientes corporativos antigos: máquinas com Windows 10/11, redes internas com antivírus, baixa banda externa, técnicos locais que sabem mexer em Windows. **Instalação self-contained** com WinForms cabe nesse cenário melhor que web (não exige hospedagem) ou MAUI (overhead de runtime mobile-first). WPF seria razoável mas WinForms tem menos atrito de deploy.

### 2. Por que Dapper e não EF Core?

Queries explícitas, performance previsível em volumes pequenos a médios, controle total de transações. Para um sistema com ~10 tabelas e queries específicas (relatórios complexos), o overhead conceitual do EF não compensa.

### 3. Por que máquina de estados explícita?

O fluxo notarial tem **transições válidas e inválidas bem definidas** (não dá pra ir de "Recebido" direto pra "Arquivado", por exemplo). Modelar como máquina de estados explícita (com validação no service) evita estados inconsistentes no banco e dá clareza pra UI sobre quais ações oferecer em cada momento.

### 4. Por que log imutável com trigger?

Auditoria notarial pode ser exigida pelo Tribunal de Justiça. Garantir que eventos não podem ser editados depois de gravados — nem pelos próprios admins do sistema — protege a integridade do histórico.

### 5. Por que sistema configurável por instalação ("marca branca")?

O sistema foi desenhado pra um cartório específico, mas a partir de feedback do mercado virou um produto vendável pra outros cartórios. A identidade do cartório (nome, logo, ícone) é configurável por `appsettings.json` + pasta `assets/`, sem precisar recompilar.

### 6. Sistema de perfis (Balcão / Análise / Tabelião / Gerência)

Cada perfil tem permissões distintas. Por exemplo: só **Gerência** pode mexer em usuários; só **Gerência e Tabelião** podem cancelar atos; **Tabelião** não pode ser responsável por atos (decisão de negócio do cartório). Regras centralizadas em `PerfilUsuarioRegras` evitam espalhar `if (perfil == X)` pela base.

---

## Trechos de código

Esta pasta tem 7 arquivos representativos, com comentários no topo de cada explicando o que demonstram. Veja **[`exemplos-codigo/`](./exemplos-codigo/)**.

| Arquivo | O que demonstra |
|---|---|
| `CartorioIdentidade.cs` | Padrão de configuração estática para multi-instalação ("marca branca") |
| `IconeProvider.cs` | Gestão thread-safe de recursos compartilhados (GDI) com dispose seguro |
| `ValidacaoException.cs` | Exceptions tipadas pra erros de negócio (distinção de erros técnicos) |
| `TabelaRelatorio.cs` | Modelo neutro pra estrutura tabular, alimenta diversos exportadores |
| `RelatorioInfo.cs` | Catálogo extensível com metadados — padrão "registro de plugins" |
| `LogoProvider.cs` | Renderização programática com GDI+ + fallback gracioso |
| `FormHelpers.cs` | Helpers de UI dinâmicos (respeitam configuração runtime) |

---

## Impacto

Métricas estimadas para o primeiro cartório-cliente (10 atendentes, 300 atos/mês):

| Antes (planilha + papel) | Depois (NotariX) |
|---|---|
| Saber estado de um ato: abrir 3 planilhas ou perguntar | 1 clique na busca por protocolo |
| Identificar atrasados: tabular manualmente | Faixa de alerta na tela inicial |
| Relatório mensal de produção: ~2h de trabalho manual | Geração em < 5 segundos, exportável em XLSX/PDF |
| Histórico de quem fez o quê | Auditoria completa, imutável, com justificativa |
| Sucessão de responsável: planilha "última versão final2 ok.xlsx" | Registrado no histórico, com data e usuário |
| PDFs do cliente: "deixei na pasta XYZ" | Anexado direto na ficha, link clicável |

[adicionar imagem comparativa antes/depois aqui]

---

## Sobre

Sistema desenvolvido por **Vinícius Bento Aristóteles** — desenvolvedor C#/.NET sediado no Rio de Janeiro.

Contato:
- LinkedIn: [adicionar URL aqui]
- Email: [adicionar email aqui]

### Sobre este repositório

Como mencionado no topo, este é um **repositório de apresentação** — não o código completo. O propósito é demonstrar:

- Arquitetura de uma solução .NET em camadas
- Padrões aplicados (configuração centralizada, exceptions tipadas, helpers reutilizáveis)
- Cuidado com qualidade técnica em projeto real

O código completo é privado e está em uso em ambiente de cliente.

### Outras tecnologias que uso

[adicionar suas outras stacks aqui]
