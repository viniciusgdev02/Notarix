// ─────────────────────────────────────────────────────────────────────
// IconeProvider.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Gestão de recursos compartilhados (handles GDI do Windows) com
//   thread-safety e dispose seguro.
//
//   O sistema tem ~15 formulários, todos exibindo o mesmo ícone no
//   canto superior esquerdo. Carregar do disco a cada `new Form()` é
//   desperdício; mas compartilhar a *mesma instância* entre forms
//   quebra porque quando um Form é Disposed, ele tenta dispor o
//   próprio Icon — invalidando para os outros.
//
//   Solução: cache lazy thread-safe (double-checked lock) + clone
//   por uso. O clone é barato (handle GDI), mas evita o bug
//   sutil de dispose compartilhado entre janelas.
//
//   Padrões aqui:
//   - Double-checked locking pra lazy init thread-safe
//   - Resource cloning pra escape do dispose em cascata
//   - Fallback gracioso: se o ícone não existe ou erro, segue
//     com ícone padrão do Windows — nunca crashar por algo
//     puramente visual
// ─────────────────────────────────────────────────────────────────────

using System.Drawing;

namespace Cartorio.UI.Common;

/// <summary>
/// Fornece o ícone da aplicação para uso nas janelas (canto superior
/// esquerdo, barra de tarefas etc.).
///
/// Procura por <c>assets\icon.ico</c> na pasta do executável. Se
/// encontrar, carrega uma vez e devolve clones em todas as chamadas.
/// Se não encontrar (ou der erro), retorna null e os formulários
/// ficam com o ícone padrão do Windows (não dá erro).
///
/// Uso típico no construtor de cada Form:
/// <code>
///     IconeProvider.AplicarEm(this);
/// </code>
/// </summary>
public static class IconeProvider
{
    private static Icon? _cache;
    private static bool _tentouCarregar;
    private static readonly object _lock = new();

    /// <summary>
    /// Atalho que aplica o ícone padrão da aplicação no Form passado.
    /// Faz nada silenciosamente se não houver ícone disponível.
    /// </summary>
    public static void AplicarEm(System.Windows.Forms.Form form)
    {
        var icone = ObterIcone();
        if (icone == null) return;

        // Clona o ícone pra cada Form. Quando o Form é fechado/disposed,
        // ele tenta dispor o próprio Icon. Se compartilhássemos a mesma
        // instância entre forms, o primeiro a fechar quebraria o resto.
        // O custo do clone é desprezível — handle GDI leve.
        try
        {
            form.Icon = (Icon)icone.Clone();
        }
        catch
        {
            // Sem ícone customizado é melhor do que crash.
        }
    }

    /// <summary>
    /// Retorna o ícone do app. Pode ser null se o arquivo não existir
    /// ou houver erro ao carregar — nesse caso a janela usa o ícone
    /// padrão do Windows.
    /// </summary>
    public static Icon? ObterIcone()
    {
        // Double-checked locking: primeiro check sem lock (rápido,
        // happy path em ~99% das chamadas após o primeiro), segundo
        // check dentro do lock pra garantir que dois threads concorrentes
        // não fazem o load duas vezes.
        if (_tentouCarregar) return _cache;

        lock (_lock)
        {
            if (_tentouCarregar) return _cache;
            _tentouCarregar = true;

            try
            {
                var caminho = Path.Combine(
                    AppContext.BaseDirectory, "assets", "icon.ico");

                if (File.Exists(caminho))
                {
                    _cache = new Icon(caminho);
                }
            }
            catch
            {
                // Sem ícone customizado é melhor do que crash.
                _cache = null;
            }

            return _cache;
        }
    }
}
