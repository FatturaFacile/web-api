// <copyright file="RevokeApiKeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Handles <see cref="RevokeApiKeyCommand"/>; revoking twice keeps the first moment.</summary>
/// <param name="keys">The keys.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class RevokeApiKeyCommandHandler(IRepository<ApiKey> keys, IUnitOfWork unitOfWork, IMapper mapper, TimeProvider time)
    : IRequestHandler<RevokeApiKeyCommand, ApiKeyDto>
{
    /// <inheritdoc/>
    public Task<ApiKeyDto> Handle(RevokeApiKeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ApiKeyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var key = await keys.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntegrationsErrors.ApiKeyNotFound();
        if (key.RevokedAt is null)
        {
            key.RevokedAt = time.GetUtcNow().UtcDateTime;
            keys.Update(key);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<ApiKeyDto>(key);
    }
}
