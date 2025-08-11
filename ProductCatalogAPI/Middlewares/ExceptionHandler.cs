using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Utils.Exceptions;
using System.Text.Json;

namespace ProductCatalogAPI.Middlewares
{
    public class ExceptionHandler: IMiddleware
    {
        private readonly ILogger<ExceptionHandler> logger;
        private readonly IWebHostEnvironment env;

        public ExceptionHandler(IWebHostEnvironment env, ILogger<ExceptionHandler> logger)
        {
            this.env = env;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
        {
            try
            {
                await next(ctx);
            }
            catch (ApiException ex)
            {
                await WriteProblemAsync(ctx, (int)ex.StatusCode, ex.ErrorCode, ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro interno não controlado");

                var detail = env.IsDevelopment()
                    ? ex.ToString()
                    : "Ocorreu um erro interno no servidor.";

                await WriteProblemAsync(
                    ctx,
                    StatusCodes.Status500InternalServerError,
                    "INTERNAL_SERVER_ERROR",
                    detail);
            }
        }

        private async Task WriteProblemAsync(
            HttpContext ctx,
            int statusCode,
            string errorCode,
            string detail)
        {
            ctx.Response.ContentType = "application/problem+json";
            ctx.Response.StatusCode = statusCode;

            var problem = new
            {
                type = $"https://yourapi/errors/{errorCode}",
                title = errorCode,
                status = statusCode,
                detail
            };

            await ctx.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
