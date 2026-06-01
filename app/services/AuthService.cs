using Microsoft.EntityFrameworkCore;
using SimpleEDMS.database;
using SimpleEDMS.dto.request;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class AuthService(
    EdmsDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    TimeProvider timeProvider) : IAuthService
{
    public async Task<Worker> RegisterAsync(RegisterWorkerRequest request, CancellationToken cancellationToken = default)
    {
        ValidateRegisterRequest(request);

        var normalizedEmail = NormalizeEmail(request.Email);
        var emailExists = await db.Workers
            .AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException("Работник с таким email уже существует.");
        }

        Worker? manager = null;
        if (request.ManagerId.HasValue)
        {
            manager = await db.Workers
                .FirstOrDefaultAsync(x => x.Id == request.ManagerId.Value, cancellationToken);

            if (manager is null)
            {
                throw new InvalidOperationException("Указанный руководитель не найден.");
            }

            if (!manager.IsActive)
            {
                throw new InvalidOperationException("Нельзя назначить неактивного руководителя.");
            }

            if (manager.Position <= request.Position)
            {
                throw new InvalidOperationException("Руководитель должен быть выше по должности.");
            }
        }

        if (request.Position == WorkerPosition.Director && request.ManagerId.HasValue)
        {
            throw new ArgumentException("Director не должен иметь руководителя.");
        }

        if (request.Position != WorkerPosition.Director && !request.ManagerId.HasValue)
        {
            throw new ArgumentException("Для работника, кроме Director, нужно указать ManagerId.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var worker = new Worker
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            Position = request.Position,
            Department = request.Department.Trim(),
            ManagerId = request.ManagerId,
            CreatedAt = now,
            IsActive = true
        };

        db.Workers.Add(worker);
        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            WorkerId = worker.Id,
            Action = "WorkerRegistered",
            Timestamp = now,
            Details = $"Создан работник {worker.FullName} ({worker.Position})."
        });

        await db.SaveChangesAsync(cancellationToken);
        return worker;
    }

    public async Task<(Worker Worker, AuthToken Token)> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException("Email и пароль обязательны.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var worker = await db.Workers
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        if (worker is null || !passwordHasher.Verify(request.Password, worker.PasswordHash))
        {
            throw new UnauthorizedAccessException("Неверный email или пароль.");
        }

        if (!worker.IsActive)
        {
            throw new UnauthorizedAccessException("Учетная запись деактивирована.");
        }

        var token = jwtTokenService.CreateToken(worker);
        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            WorkerId = worker.Id,
            Action = "WorkerLoggedIn",
            Timestamp = timeProvider.GetUtcNow().UtcDateTime,
            Details = "Успешный вход в систему."
        });
        await db.SaveChangesAsync(cancellationToken);

        return (worker, token);
    }

    private static void ValidateRegisterRequest(RegisterWorkerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new ArgumentException("Поле FullName обязательно.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException("Поле Email обязательно.");
        }

        if (string.IsNullOrWhiteSpace(request.Department))
        {
            throw new ArgumentException("Поле Department обязательно.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
        {
            throw new ArgumentException("Пароль должен содержать минимум 6 символов.");
        }
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
