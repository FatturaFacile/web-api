// <copyright file="GetReceivableLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads the receivables ledger of a customer after synchronizing the items.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="sync">The item synchronization.</param>
/// <param name="reader">The ledger reader.</param>
public sealed class GetReceivableLedgerQueryHandler(
    IRepository<Contact> contacts,
    ReceivablesSync sync,
    ReceivableLedgerReader reader)
    : IRequestHandler<GetReceivableLedgerQuery, ReceivableLedgerDto>
{
    /// <inheritdoc />
    public Task<ReceivableLedgerDto> Handle(GetReceivableLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivableLedgerDto> HandleCoreAsync(GetReceivableLedgerQuery request, CancellationToken cancellationToken)
    {

        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var filter = request.Filter;
        var ledgerFilter = new ReceivableLedgerFilter(
            ReceivablesFilterParser.Text(filter.DocumentType),
            ReceivablesFilterParser.Text(filter.Currency),
            ReceivablesFilterParser.Text(filter.Status),
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To));
        return await reader.LoadAsync(request.CustomerId, ledgerFilter, cancellationToken).ConfigureAwait(false);
    }
}
