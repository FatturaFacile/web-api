// <copyright file="ListSignatureTrustListsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ListSignatureTrustListsQuery"/>.</summary>
/// <param name="lists">The trusted lists.</param>
public sealed class ListSignatureTrustListsQueryHandler(SignatureTrustLists lists) : IRequestHandler<ListSignatureTrustListsQuery, SignatureTrustListsDto>
{
    /// <inheritdoc/>
    public Task<SignatureTrustListsDto> Handle(ListSignatureTrustListsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return lists.StatusAsync(cancellationToken);
    }
}
