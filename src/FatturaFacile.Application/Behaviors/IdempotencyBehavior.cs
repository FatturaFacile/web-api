// <copyright file="IdempotencyBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// De-duplicates <see cref="IIdempotentRequest"/> requests carrying a key, for hosts without HTTP (the same rules as the
/// Laravel "EnforceIdempotency" middleware): a retry with the same key and payload gets the stored result, a different
/// payload is refused with 422, a concurrent retry with 409. Failed requests are not stored.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="store">The idempotency store.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="logger">The logger.</param>
public sealed class IdempotencyBehavior<TRequest, TResponse>(
    IIdempotencyStore store,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    ILogger<IdempotencyBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const string InProcessMethod = "SEND";

    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return request is IIdempotentRequest { IdempotencyKey: { } key } && !string.IsNullOrWhiteSpace(key) && currentUser.UserId is { } userId
            ? HandleIdempotentAsync(request, key.Trim(), userId, next, cancellationToken)
            : next(cancellationToken);
    }

    private static string Fingerprint(TRequest request) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(request))));

    private async Task<TResponse> HandleIdempotentAsync(TRequest request, string key, Guid userId, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (key.Length > IdempotencyDefaults.MaxKeyLength)
        {
            throw RequestValidationException.ForField("idempotency_key", "The idempotency key must not be longer than 255 characters.");
        }

        var path = "mediatr/" + typeof(TRequest).FullName;
        var hash = Fingerprint(request);
        var now = clock.UtcNow;

        var existing = await store.FindAsync(userId, key, cancellationToken).ConfigureAwait(false);
        if (existing?.IsExpired(now) == true)
        {
            await store.RemoveAsync(existing, cancellationToken).ConfigureAwait(false);
            existing = null;
        }

        if (existing is not null)
        {
            return Replay(existing, path, hash);
        }

        var record = new IdempotencyRecord(userId, tenantProvider.TenantId, key, InProcessMethod, path, hash, now.Add(IdempotencyDefaults.Lifetime));
        if (!await store.TryBeginAsync(record, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException("idempotency_in_progress", "An operation with this idempotency key is still in progress.");
        }

        TResponse response;
        try
        {
            response = await next(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await store.RemoveAsync(record, CancellationToken.None).ConfigureAwait(false);
            throw;
        }

        record.Complete(200, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), JsonSerializer.Serialize(response));
        await store.CompleteAsync(record, cancellationToken).ConfigureAwait(false);
        return response;
    }

    private TResponse Replay(IdempotencyRecord existing, string path, string hash)
    {
        if (!existing.Matches(InProcessMethod, path, hash))
        {
            throw new BusinessRuleViolationException("idempotency_key_reused", "The idempotency key was already used for a different operation.");
        }

        if (existing.IsInProgress)
        {
            throw new ConflictException("idempotency_in_progress", "An operation with this idempotency key is still in progress.");
        }

        BehaviorLog.IdempotentReplay(logger, typeof(TRequest).Name);
        return JsonSerializer.Deserialize<TResponse>(existing.ResponseBody ?? "null")!;
    }
}
