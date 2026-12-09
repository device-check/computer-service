using application.Exceptions;
using domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dependency_injection.ErrorHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                InvalidInputException ex => (
                    StatusCodes.Status400BadRequest,
                    "Valor inválido de entrada",
                    ex.Message),

                DuplicateEntityException ex => (
                    StatusCodes.Status409Conflict,
                    "Conflito entre registros",
                    ex.Message),

                EntityNotFoundException ex => (
                    StatusCodes.Status404NotFound,
                    "Recurso não encontrado",
                    ex.Message),

                BusinessRuleViolationException ex => (
                    StatusCodes.Status422UnprocessableEntity,
                    "Violação de regra de negócio",
                    ex.Message),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Erro interno do servidor",
                    "Ocorreu um erro inesperado ao processar a solicitação.")
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;

            var written = await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

            if (!written)
            {
                httpContext.Response.ContentType = "application/problem+json";

                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            }

            return true;
        }
    }
}
