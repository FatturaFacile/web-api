// <copyright file="GetPreservationStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetPreservationStatusQuery"/>.</summary>
/// <param name="chain">The chain.</param>
public sealed class GetPreservationStatusQueryHandler(DmsPreservationChain chain) : IRequestHandler<GetPreservationStatusQuery, DmsPreservationStatusDto>
{
    /// <inheritdoc/>
    public Task<DmsPreservationStatusDto> Handle(GetPreservationStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return chain.StatusAsync(cancellationToken);
    }
}
