// <copyright file="ListEvidenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="ListEvidenceQuery"/>.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="vault">The evidence.</param>
public sealed class ListEvidenceQueryHandler(NonconformityBook book, EvidenceVault vault) : IRequestHandler<ListEvidenceQuery, IReadOnlyList<EvidenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EvidenceDto>> Handle(ListEvidenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EvidenceDto>> HandleCoreAsync(ListEvidenceQuery request, CancellationToken cancellationToken)
    {

        var record = await book.RequireAsync(request.NonconformityId, cancellationToken).ConfigureAwait(false);
        var found = await vault.OfAsync(record.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(vault.Describe)];
    }
}
