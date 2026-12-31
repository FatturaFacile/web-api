// <copyright file="SetCustomsQuoteStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Handles <see cref="SetCustomsQuoteStatusCommand"/>; a sent quote marks an open dossier as quoted.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="tenantLock">The lock that keeps two answers apart.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class SetCustomsQuoteStatusCommandHandler(CustomsQuoteStore quotes, CustomsDossierStore dossiers, ISdiProgressiveSequence tenantLock, ITenantProvider tenantProvider)
    : IRequestHandler<SetCustomsQuoteStatusCommand, CustomsQuoteDto>
{
    /// <inheritdoc/>
    public Task<CustomsQuoteDto> Handle(SetCustomsQuoteStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsAnswered(string status) =>
        string.Equals(status, CustomsQuoteStatuses.Accepted, StringComparison.Ordinal) || string.Equals(status, CustomsQuoteStatuses.Rejected, StringComparison.Ordinal);

    private async Task<CustomsQuoteDto> HandleCoreAsync(SetCustomsQuoteStatusCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var quote = await quotes.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (IsAnswered(quote.Status))
        {
            throw CustomsErrors.QuoteAnswered();
        }

        quote.Status = request.Status.Value!;
        if (string.Equals(quote.Status, CustomsQuoteStatuses.Sent, StringComparison.Ordinal))
        {
            var dossier = await dossiers.RequireAsync(quote.DossierId, cancellationToken).ConfigureAwait(false);
            if (string.Equals(dossier.Status, CustomsDossierStatuses.Open, StringComparison.Ordinal))
            {
                dossier.Status = CustomsDossierStatuses.Quoted;
            }
        }

        var lines = await quotes.LinesAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return quotes.Present(quote, lines);
    }
}
