// <copyright file="GetOaiInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiInvoiceQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
public sealed class GetOaiInvoiceQueryHandler(OaiInvoices invoices) : IRequestHandler<GetOaiInvoiceQuery, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(GetOaiInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(GetOaiInvoiceQuery request, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await invoices.DetailAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
