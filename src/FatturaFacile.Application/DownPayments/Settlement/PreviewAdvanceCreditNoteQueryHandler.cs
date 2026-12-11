// <copyright file="PreviewAdvanceCreditNoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Handles <see cref="PreviewAdvanceCreditNoteQuery"/> (Laravel "AdvanceCreditNoteService::preview").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="creditNotes">The credit notes of the advances.</param>
public sealed class PreviewAdvanceCreditNoteQueryHandler(ChainLoader loader, AdvanceCreditNoter creditNotes)
    : IRequestHandler<PreviewAdvanceCreditNoteQuery, CreditNotePreviewDto>
{
    /// <inheritdoc/>
    public Task<CreditNotePreviewDto> Handle(PreviewAdvanceCreditNoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditNotePreviewDto> HandleCoreAsync(PreviewAdvanceCreditNoteQuery query, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(query.ChainId, cancellationToken).ConfigureAwait(false);
        var link = await loader.LinkAsync(chain, query.LinkId, cancellationToken).ConfigureAwait(false);
        return await creditNotes.PreviewAsync(chain, link, query.Credit.ToRequest(), cancellationToken).ConfigureAwait(false);
    }
}
