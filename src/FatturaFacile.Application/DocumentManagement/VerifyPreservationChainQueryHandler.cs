// <copyright file="VerifyPreservationChainQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="VerifyPreservationChainQuery"/>.</summary>
/// <param name="chain">The chain.</param>
public sealed class VerifyPreservationChainQueryHandler(DmsPreservationChain chain) : IRequestHandler<VerifyPreservationChainQuery, DmsPreservationVerificationDto>
{
    /// <inheritdoc/>
    public Task<DmsPreservationVerificationDto> Handle(VerifyPreservationChainQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return chain.VerifyAsync(cancellationToken);
    }
}
