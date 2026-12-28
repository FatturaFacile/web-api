// <copyright file="ListCustomsDossierQuotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using MediatR;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Handles <see cref="ListCustomsDossierQuotesQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="quotes">The quotes.</param>
public sealed class ListCustomsDossierQuotesQueryHandler(CustomsDossierStore dossiers, CustomsQuoteStore quotes)
    : IRequestHandler<ListCustomsDossierQuotesQuery, IReadOnlyList<CustomsQuoteDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsQuoteDto>> Handle(ListCustomsDossierQuotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomsQuoteDto>> HandleCoreAsync(ListCustomsDossierQuotesQuery request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.RequireAsync(request.DossierId, cancellationToken).ConfigureAwait(false);
        return await quotes.OfDossierAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
    }
}
