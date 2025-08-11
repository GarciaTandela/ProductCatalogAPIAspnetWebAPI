using System.Net;

namespace ProductCatalogAPI.Utils.Exceptions
{
    public class ApiException : Exception
    {
        /// <summary>Código HTTP que será retornado.</summary>
        public HttpStatusCode StatusCode { get; }
        /// <summary>Identificador interno do tipo de erro.</summary>
        public string ErrorCode { get; }

        private ApiException(HttpStatusCode statusCode, string errorCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }

        // 🏷️ 400 Bad Request
        public static ApiException BadRequest(string message) =>
            new(HttpStatusCode.BadRequest, "BAD_REQUEST", message);

        // 🏷️ 401 Unauthorized
        public static ApiException Unauthorized(string message = "Não autorizado.") =>
            new(HttpStatusCode.Unauthorized, "UNAUTHORIZED", message);

        // 🏷️ 403 Forbidden
        public static ApiException Forbidden(string message = "Acesso proibido.") =>
            new(HttpStatusCode.Forbidden, "FORBIDDEN", message);

        // 🏷️ 404 Not Found
        public static ApiException NotFound(string message) =>
            new(HttpStatusCode.NotFound,
                "NOT_FOUND",
                message);

        // 🏷️ 409 Conflict
        public static ApiException Conflict(string message) =>
            new(HttpStatusCode.Conflict, "CONFLICT", message);

        // 🏷️ 429 Too Many Requests
        public static ApiException TooManyRequests(string message = "Muitas requisições.") =>
            new(HttpStatusCode.TooManyRequests, "TOO_MANY_REQUESTS", message);

        // 🏷️ 422 Unprocessable Entity (ex.: validação de negócio)
        public static ApiException UnprocessableEntity(string message) =>
            new(HttpStatusCode.UnprocessableEntity,
                "UNPROCESSABLE_ENTITY",
                message);

        // Você pode adicionar mais aqui: 402, 405, 501, etc.
    }

}
