// ─────────────────────────────────────────────────────────────────────
// FormHelpers.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Padronização de UI através de helpers — em vez de cada Form
//   chamar MessageBox.Show com 5 parâmetros, chamar 1 método claro.
//
//   Os 4 tipos cobertos:
//     - MostrarInfo (azul, "ℹ")    — sucesso/aviso neutro
//     - MostrarAviso (amarelo, "⚠") — problema previsível (validação)
//     - MostrarErro (vermelho, "✕") — erro inesperado/técnico
//     - Confirmar (Sim/Não)         — confirmação destrutiva
//
//   Detalhe técnico relevante: o título dos diálogos vem dinamicamente
//   de CartorioIdentidade.NomeCurto — que é populado na inicialização
//   do programa a partir do appsettings.json. Resultado: o sistema
//   instalado no Cartório Jacuí mostra "Jacuí" como título; instalado
//   no Cartório de Lavras mostra "Lavras". Mesmo binário, branding
//   diferente.
//
//   Notar o uso de **propriedade** em vez de const — `private const`
//   captura no momento da compilação; propriedade lê a cada chamada.
// ─────────────────────────────────────────────────────────────────────

using System.Windows.Forms;

namespace Cartorio.UI.Common;

/// <summary>
/// Utilitários de UI para padronizar caixas de diálogo e confirmações
/// em todo o sistema. O título das caixas é o nome curto do cartório
/// configurado em <c>appsettings.json</c>.
/// </summary>
public static class FormHelpers
{
    // Usa propriedade (não const) pra resolver dinamicamente o nome
    // que tiver sido carregado pela CartorioIdentidade no startup.
    private static string TituloPadrao => CartorioIdentidade.NomeCurto;

    public static void MostrarInfo(string mensagem, IWin32Window? owner = null)
    {
        MessageBox.Show(owner, mensagem, TituloPadrao,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void MostrarAviso(string mensagem, IWin32Window? owner = null)
    {
        MessageBox.Show(owner, mensagem, TituloPadrao,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void MostrarErro(string mensagem, IWin32Window? owner = null)
    {
        MessageBox.Show(owner, mensagem, TituloPadrao,
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Exibe diálogo de confirmação. Retorna true se o usuário disse "Sim".
    /// O default é em "Não" — pra evitar Enter acidental disparando ação
    /// destrutiva.
    /// </summary>
    public static bool Confirmar(string pergunta, IWin32Window? owner = null)
    {
        var r = MessageBox.Show(owner, pergunta, TituloPadrao,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2); // defaults em "Não"
        return r == DialogResult.Yes;
    }
}
