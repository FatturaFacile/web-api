// <copyright file="CreateApiKeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Handles <see cref="CreateApiKeyCommand"/>.</summary>
/// <param name="issuer">The key issuer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateApiKeyCommandHandler(ApiKeyIssuer issuer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateApiKeyCommand, IssuedApiKeyDto>
{
    /// <inheritdoc/>
    public Task<IssuedApiKeyDto> Handle(CreateApiKeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IssuedApiKeyDto> HandleCoreAsync(CreateApiKeyCommand request, CancellationToken cancellationToken)
    {
        var (key, token) = await issuer.IssueAsync(
            request.Name!.Trim(),
            [.. request.Scopes!.Distinct(StringComparer.Ordinal)],
            request.ExpiresAt?.UtcDateTime,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IssuedApiKeyDto>(key) with { Token = token };
    }
}
