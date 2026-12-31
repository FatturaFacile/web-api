// <copyright file="RefreshOaiInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RefreshOaiInvoiceCommand"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="refresher">The refresher.</param>
public sealed class RefreshOaiInvoiceCommandHandler(OaiInvoices invoices, OaiInvoiceRefresher refresher)
    : IRequestHandler<RefreshOaiInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(RefreshOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await refresher.RefreshAsync(row, cancellationToken).ConfigureAwait(false);
        return await invoices.DetailAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
