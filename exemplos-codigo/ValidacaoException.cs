// ─────────────────────────────────────────────────────────────────────
// ValidacaoException.cs
//
// O QUE ESTE ARQUIVO DEMONSTRA
//   Exceptions tipadas para separar **erros de negócio** de **erros
//   técnicos**. Permite que a UI trate cada um de forma diferente:
//
//     try
//     {
//         _atoService.Cancelar(atoId, motivo, usuarioId);
//     }
//     catch (ValidacaoException ex)
//     {
//         // Regra de negócio violada — mensagem é segura pra mostrar
//         FormHelpers.MostrarAviso(ex.Message, this);
//     }
//     catch (Exception ex)
//     {
//         // Erro técnico (banco fora do ar, NullReference, etc.)
//         // — não vaza detalhes pro usuário
//         FormHelpers.MostrarErro("Erro inesperado: " + ex.Message, this);
//     }
//
//   Sem essa separação, o handler teria que inspecionar a mensagem
//   pra decidir o ícone (warning vs error) — frágil e propenso a bugs.
//
//   No projeto tem 3 exceptions tipadas: ValidacaoException,
//   AutenticacaoException, e ConflitoException — cada uma representa
//   uma classe semântica diferente de problema.
// ─────────────────────────────────────────────────────────────────────

namespace Cartorio.Business.Exceptions;

/// <summary>
/// Lançada quando uma regra de negócio é violada durante uma operação
/// (ex: login já em uso, nome obrigatório, transição de estado inválida,
/// tentativa de cancelar ato sem motivo).
///
/// A mensagem é SEMPRE segura para exibir ao usuário final — quem lança
/// é responsável por garantir que não contém detalhes técnicos.
/// </summary>
public class ValidacaoException : Exception
{
    public ValidacaoException(string mensagem) : base(mensagem) { }

    public ValidacaoException(string mensagem, Exception inner) : base(mensagem, inner) { }
}
