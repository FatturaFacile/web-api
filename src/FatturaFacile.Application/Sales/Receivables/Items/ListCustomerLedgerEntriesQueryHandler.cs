// <copyright file="ListCustomerLedgerEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the ledger entries of a customer after synchronizing the ledger with the invoices.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="synchronizer">The ledger synchronizer.</param>
/// <param name="ledger">The ledger repository.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomerLedgerEntriesQueryHandler(
    IRepository<Contact> contacts,
    CustomerLedgerSynchronizer synchronizer,
    IRepository<CustomerLedgerEntry> ledger,
    IGridQuery gridQuery)
    : IRequestHandler<ListCustomerLedgerEntriesQuery, GridResult<CustomerLedgerEntryDto>>
{
    /// <inheritdoc />
    public Task<GridResult<CustomerLedgerEntryDto>> Handle(ListCustomerLedgerEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomerLedgerEntryDto>> HandleCoreAsync(ListCustomerLedgerEntriesQuery request, CancellationToken cancellationToken)
    {

        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var customerId = request.CustomerId;
        var result = await gridQuery.ExecuteAsync(
            ledger.Query().Where(e => e.CustomerId == customerId).OrderBy(e => e.EntryDate).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id),
            CustomerLedgerListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(ReceivableProjection.ToDto);
    }
}
