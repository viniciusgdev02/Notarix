// ─────────────────────────────────────────────────────────────────────
// TabelaRelatorio.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Modelo de domínio "neutro" que serve como contrato entre quem
//   PRODUZ dados (services de relatório, cada um com sua lógica de
//   query) e quem CONSOME esses dados (exportadores XLSX, PDF, e o
//   próprio grid da UI).
//
//   Ao invés de cada exportador conhecer "Ato", "Usuário", "TipoAto"
//   etc., eles só conhecem TabelaRelatorio — colunas + linhas + tipo.
//   Quando preciso adicionar um novo relatório, só implemento o
//   serviço que MONTA a tabela; o XLSX e o PDF saem grátis.
//
//   Resultado: o projeto tem 9 relatórios e 2 exportadores, em vez
//   de 18 implementações cruzadas. Acoplamento mínimo.
//
//   Padrão aplicado: "Data Transfer Object" + Strategy implícito
//   (cada exportador é uma estratégia que sabe renderizar este
//   modelo num formato).
// ─────────────────────────────────────────────────────────────────────

namespace Cartorio.Reports.Comum;

/// <summary>
/// Modelo tabular genérico de relatório: colunas + linhas.
/// Cada relatório monta uma instância e os exportadores (XLSX/PDF)
/// só precisam saber renderizar isso aqui — não conhecem o domínio.
/// </summary>
public class TabelaRelatorio
{
    public List<ColunaRelatorio> Colunas { get; } = new();
    public List<List<object?>> Linhas { get; } = new();

    /// <summary>
    /// Linha de totais opcional (ex: "Total: 42 atos, R$ 12.500,00").
    /// Se preenchida, vai pintada/destacada no fim da tabela exportada.
    /// </summary>
    public List<object?>? LinhaTotal { get; set; }

    /// <summary>
    /// Imagem opcional (PNG bytes) que aparece ACIMA da tabela no PDF/XLSX.
    /// Usada por relatórios com gráfico (ex: Volume por tipo, Distribuição
    /// de carga, Produtividade por colaborador).
    /// Quando nula, os exportadores vão direto pra tabela.
    /// </summary>
    public byte[]? ImagemPng { get; set; }
}

public class ColunaRelatorio
{
    public string Titulo { get; init; } = "";

    /// <summary>
    /// Tipo dos valores na coluna. Influencia formatação (alinhamento,
    /// formato numérico, formato de data).
    /// </summary>
    public TipoColuna Tipo { get; init; } = TipoColuna.Texto;

    /// <summary>
    /// Largura proporcional. Ao exportar, a soma das larguras de todas
    /// as colunas é normalizada para a página/folha.
    /// </summary>
    public float LarguraRelativa { get; init; } = 1f;
}

public enum TipoColuna
{
    Texto,
    Numero,
    Data,
    DataHora,
    Dinheiro,
    Percentual
}
