# Exemplos de Código

Trechos representativos do projeto NotariX. Cada arquivo tem um
**comentário no topo** explicando o que ele demonstra em termos de
arquitetura, padrões ou decisões técnicas.

> Estes arquivos foram **extraídos** do projeto real. Alguns precisaram
> de pequenos ajustes pra ficar legíveis fora do contexto da solution
> (remover usings internos, simplificar referências). A lógica essencial
> está preservada.

| Arquivo | Camada | Conceito principal |
|---|---|---|
| [`CartorioIdentidade.cs`](./CartorioIdentidade.cs) | Core | Configuração estática multi-instalação |
| [`ValidacaoException.cs`](./ValidacaoException.cs) | Business | Exceptions tipadas pra erros de negócio |
| [`IconeProvider.cs`](./IconeProvider.cs) | UI | Thread-safe lazy cache + clone pattern |
| [`FormHelpers.cs`](./FormHelpers.cs) | UI | Padronização de UI com config dinâmica |
| [`IniciaisDerivadas.cs`](./IniciaisDerivadas.cs) | UI | Parse pragmático de strings com fallback |
| [`TabelaRelatorio.cs`](./TabelaRelatorio.cs) | Reports | DTO neutro entre produtor e consumidor |
| [`RelatorioInfo.cs`](./RelatorioInfo.cs) | Reports | Catálogo extensível baseado em metadados |
| [`appsettings.example.json`](./appsettings.example.json) | Config | Template de configuração por instalação |

## O que NÃO está aqui

Propositalmente:

- Schema completo do banco (FKs, índices, triggers)
- Máquina de estados (transições — regra de negócio notarial)
- Services de aplicação (criação/cancelamento/conclusão de atos)
- Repositórios completos (queries SQL específicas)
- Telas inteiras (formulários, lógica de UI específica)
- Lógica de auditoria e log imutável

São o "miolo" do produto e ficam privados.
