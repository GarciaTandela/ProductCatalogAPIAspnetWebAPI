using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.MicrosoftExtensions;

namespace ProductCatalogAPI.Utils.Exceptions
{
    public static class DbExceptionMapper
    {
        public static string errorMessage {get; set;}
        public static ApiException ToApiException(this DbUpdateException ex, string message = null)
        {
            if (ex.IsUniqueViolation())
                return ApiException.Conflict(
                    message ?? "Violação de índice único (registro duplicado).");

            if (ex.IsForeignKeyViolation())
                return ApiException.BadRequest(
                    message ?? "Violação de chave estrangeira (registro relacionado não encontrado ou em uso).");

            if (ex.IsNotNullViolation() || ex.IsStringTooLong())
                return ApiException.BadRequest(
                    message ?? "Dados fora dos limites permitidos (nulo ou tamanho excedido).");

            if (ex.IsDeadlock())
                return ApiException.TooManyRequests(
                    message ?? "Deadlock detectado no banco de dados. Tente novamente mais tarde.");

            // fallback genérico para outras DbUpdateException
            return ApiException.BadRequest(
                message ?? "Erro ao salvar dados.");
        }
    }
}
