// <copyright file="OaiInvoiceRefresher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads an invoice again from the service and fetches its attachments.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OaiInvoiceRefresher(OaiStore store, OaiGatewayClient gateway, OaiInvoices invoices, OaiAttachments attachments, IUnitOfWork unitOfWork)
{
    /// <summary>Refreshes a transmitted invoice and saves it.</summary>
    /// <param name="row">The tracked invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="OaiException">The invoice has not reached the service (409), or the service refused the call.</exception>
    public Task RefreshAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return RefreshCoreAsync(row, cancellationToken);
    }

    private async Task RefreshCoreAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        var remoteId = row.RemoteId ?? throw OaiErrors.InvoiceNotTransmitted();
        var target = gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.GetInvoice(row.Country, remoteId), cancellationToken).ConfigureAwait(false);
        await invoices.ApplyAndRecordAsync(row, reply.Record, OaiInvoiceEventSources.Api, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await attachments.StoreAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
