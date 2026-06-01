using SimpleEDMS.dto;
using SimpleEDMS.dto.request;
using SimpleEDMS.dto.response;
using SimpleEDMS.interfaces;

namespace SimpleEDMS.api;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth").AllowAnonymous();

        group.MapPost("/register", async (
                RegisterWorkerRequest request,
                IAuthService authService,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var worker = await authService.RegisterAsync(request, cancellationToken);
                    return Results.Created($"/workers/{worker.Id}", mapper.Map(worker));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Регистрация работника")
            .Produces<WorkerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("/login", async (
                LoginRequest request,
                IAuthService authService,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var result = await authService.LoginAsync(request, cancellationToken);
                    return Results.Ok(mapper.Map(result.Worker, result.Token));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status401Unauthorized);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Вход в систему")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        return app;
    }
}
