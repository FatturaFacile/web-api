// <copyright file="GetOaiInvoiceTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiInvoiceTimelineQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
public sealed class GetOaiInvoiceTimelineQueryHandler(OaiInvoices invoices)
    : IRequestHandler<GetOaiInvoiceTimelineQuery, IReadOnlyList<OaiInvoiceEventDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OaiInvoiceEventDto>> Handle(GetOaiInvoiceTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<OaiInvoiceEventDto>> HandleCoreAsync(GetOaiInvoiceTimelineQuery request, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await invoices.TimelineAsync(row.Id, cancellationToken).ConfigureAwait(false);
    }
}
