// <copyright file="RotateApiKeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Handles <see cref="RotateApiKeyCommand"/>: the caller must still hold every scope of the key.</summary>
/// <param name="keys">The keys.</param>
/// <param name="issuer">The key issuer.</param>
/// <param name="scopes">The scope guard.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class RotateApiKeyCommandHandler(
    IRepository<ApiKey> keys,
    ApiKeyIssuer issuer,
    ApiKeyScopeGuard scopes,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider time)
    : IRequestHandler<RotateApiKeyCommand, IssuedApiKeyDto>
{
    /// <inheritdoc/>
    public Task<IssuedApiKeyDto> Handle(RotateApiKeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<IssuedApiKeyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var old = await keys.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntegrationsErrors.ApiKeyNotFound();
        var now = time.GetUtcNow().UtcDateTime;
        if (!old.IsUsable(now))
        {
            throw RequestValidationException.ForField(nameof(id), "A revoked or expired key cannot be rotated.");
        }

        foreach (var scope in old.Scopes)
        {
            if (!await scopes.HoldsAsync(scope, cancellationToken).ConfigureAwait(false))
            {
                throw RequestValidationException.ForField("scopes", $"You no longer hold the scope {scope}.");
            }
        }

        old.RevokedAt = now;
        keys.Update(old);
        var (key, token) = await issuer.IssueAsync(old.Name, [.. old.Scopes], old.ExpiresAt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IssuedApiKeyDto>(key) with { Token = token, Replaces = old.Id };
    }
}
