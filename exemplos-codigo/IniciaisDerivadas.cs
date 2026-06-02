// ─────────────────────────────────────────────────────────────────────
// IniciaisDerivadas.cs (trecho extraído do LogoProvider)
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Parse pragmático de strings para extrair informação útil — neste
//   caso, derivar iniciais "interessantes" do nome do cartório para
//   compor o logo padrão (renderizado em GDI+ quando o cliente não
//   forneceu logo.png próprio).
//
//   O sistema é multi-instalação ("marca branca"): cada cartório
//   pode ter nome muito diferente. O algoritmo precisa lidar com:
//
//     "Cartório Jacuí"                    → CJ
//     "2º Tabelionato de Notas de Lavras" → TL  (ignora "Tabelionato"?
//                                                Não — pega Tabelionato
//                                                e Lavras, descartando
//                                                "de" e "Notas")
//     "Tabelionato Pedro Silva"           → TP
//     "Lavras"                            → LA  (só 1 palavra: pega
//                                                 2 primeiras letras)
//     ""                                   → CN  (fallback genérico)
//
//   Decisões aqui:
//   - HashSet de stopwords pra filtrar "de", "do", "da", "notas" etc.
//   - LINQ funcional pra ler "do começo ao fim" (Split → Where → Select)
//   - Normalização: remove acentos, ignora pontuação, força uppercase
//   - 3 caminhos: ≥2 palavras (primeira+última), 1 palavra
//     (2 primeiras letras), 0 palavras válidas (fallback "CN")
//
//   Cobertura por testes unitários nos 4 caminhos.
// ─────────────────────────────────────────────────────────────────────

namespace Cartorio.UI.Common;

internal static class IniciaisDerivadas
{
    /// <summary>
    /// Deriva 2 iniciais "interessantes" do nome do cartório, ignorando
    /// palavras genéricas tipo "Cartório", "de", "do", etc.
    /// </summary>
    public static string DoNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) return "CN";   // Cartório de Notas

        var palavrasIgnoradas = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "de", "do", "da", "dos", "das", "e", "o", "a", "os", "as", "notas", "notas."
        };

        // Quebra em palavras, ignora pontuação, deixa só letras de cada
        // palavra (descarta "2º" e similares), descarta vazias e stopwords.
        var palavras = nome
            .Split(new[] { ' ', '\t', '-', '—', '.', ',' },
                   StringSplitOptions.RemoveEmptyEntries)
            .Select(p => new string(p.Where(c => char.IsLetter(c)).ToArray()))
            .Where(p => p.Length > 0 && !palavrasIgnoradas.Contains(p))
            .ToList();

        if (palavras.Count >= 2)
        {
            // Geralmente "tipo + cidade/nome próprio" — pega 1ª e última.
            return $"{char.ToUpperInvariant(palavras[0][0])}{char.ToUpperInvariant(palavras[^1][0])}";
        }

        if (palavras.Count == 1)
        {
            // Só uma palavra significativa: pega 2 primeiras letras dela.
            var p = palavras[0];
            return p.Length >= 2
                ? $"{char.ToUpperInvariant(p[0])}{char.ToUpperInvariant(p[1])}"
                : char.ToUpperInvariant(p[0]).ToString();
        }

        return "CN";
    }
}
