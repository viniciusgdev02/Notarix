// ─────────────────────────────────────────────────────────────────────
// CartorioIdentidade.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Padrão de configuração estática para multi-instalação ("marca branca").
//   O sistema é vendido pra vários cartórios e cada instalação tem nome,
//   logo e cidade próprios. Esta classe é o "holder" central da identidade
//   da instalação, populado uma vez no startup (lendo do appsettings.json)
//   e consumido por toda a aplicação — UI, relatórios PDF/XLSX,
//   cabeçalhos de impressão, etc.
//
//   Decisões:
//   - Holder estático: identidade é constante durante a execução, não
//     muda runtime. Static evita boilerplate de DI pra valor "global".
//   - Defaults seguros: se a config não estiver presente, mantém valores
//     genéricos em vez de explodir.
//   - Sem dependência de Microsoft.Extensions.Configuration aqui: a
//     leitura do appsettings fica em outra classe (na camada UI), que
//     popula este holder. Mantém Cartorio.Core sem dependências externas.
//
//   Aparece em:
//     - Título da janela principal (NomeCurto)
//     - Cabeçalho de relatórios PDF/XLSX (Nome)
//     - Tela de login (Nome + Cidade)
//     - Caixas de MessageBox do sistema inteiro
// ─────────────────────────────────────────────────────────────────────

namespace Cartorio.Core.Configuracao;

/// <summary>
/// Identidade do cartório onde o sistema está instalado.
/// Holder estático populado uma vez no startup pelo Program.cs
/// (lendo do appsettings.json) e exposto pra toda a aplicação.
///
/// Para mudar a identidade de uma instalação, edite a seção
/// "Cartorio" do appsettings.json. Não há tela pra editar — é
/// deliberado: evita que a Gerência altere por engano e quebre
/// o branding.
/// </summary>
public static class CartorioIdentidade
{
    /// <summary>
    /// Nome completo (ex: "Cartório Jacuí", "2º Tabelionato de Notas de Lavras").
    /// Usado nos lugares com espaço — login, cabeçalhos de relatórios.
    /// </summary>
    public static string Nome { get; set; } = "Cartório de Notas";

    /// <summary>
    /// Nome curto (ex: "Jacuí", "Lavras"). Usado no título da janela
    /// principal, onde o nome completo + "— Sistema de Controle..." fica
    /// longo demais. E em caixas de mensagem.
    /// </summary>
    public static string NomeCurto { get; set; } = "Cartório";

    /// <summary>
    /// Cidade/UF (ex: "Jacuí - MG"). Aparece embaixo do nome no login
    /// e em cabeçalhos de relatórios. Pode ficar vazio.
    /// </summary>
    public static string Cidade { get; set; } = "";
}
