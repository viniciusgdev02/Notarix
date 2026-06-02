// ─────────────────────────────────────────────────────────────────────
// RelatorioInfo.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Catálogo extensível baseado em metadados — padrão "registro de
//   plugins" para relatórios.
//
//   Há uma única classe que lista todos os relatórios disponíveis no
//   sistema (CatalogoRelatorios), retornando List<RelatorioInfo>.
//   A Central de Relatórios da UI itera essa lista e gera os cards
//   automaticamente.
//
//   Quando preciso adicionar um relatório novo:
//     1. Adiciono uma entrada no CatalogoRelatorios com Disponivel=false
//        (o card já aparece, opaco, sinalizando "em breve")
//     2. Implemento o serviço que monta o TabelaRelatorio
//     3. Registro o handler na MainForm que abre o form correspondente
//     4. Flipo Disponivel=true
//
//   A UI nunca precisa ser modificada — o card aparece sozinho.
//   Resultado: 9 relatórios atualmente, fácil chegar a 15-20 sem
//   complicar a navegação.
//
//   Sem imagens externas: cada card usa um caractere Unicode como
//   ícone (📄, 📊, ⚠️). Mantém o projeto sem dependências de assets,
//   sem licenças de ícone, e funciona com qualquer DPI sem perda.
// ─────────────────────────────────────────────────────────────────────

namespace Cartorio.Reports.Comum;

/// <summary>
/// Metadados de um relatório disponível na Central de Relatórios.
/// A Central lê uma lista desses objetos e gera os cards visuais.
/// </summary>
public class RelatorioInfo
{
    public string Id { get; init; } = "";
    public string Titulo { get; init; } = "";
    public string Descricao { get; init; } = "";
    public CategoriaRelatorio Categoria { get; init; }

    /// <summary>
    /// Caractere unicode usado como ícone do card. Mantém o projeto livre
    /// de imagens/ícones binários (sem dependências, sem licenças).
    /// </summary>
    public string Icone { get; init; } = "📄";

    /// <summary>
    /// True quando o relatório já foi implementado. Cards com Disponivel=false
    /// aparecem opacos com aviso "em breve". Útil pra mostrar roadmap
    /// pro cliente sem precisar prometer prazo.
    /// </summary>
    public bool Disponivel { get; init; } = true;
}

public enum CategoriaRelatorio
{
    Operacional,
    Gerencial,
    Auditoria
}
