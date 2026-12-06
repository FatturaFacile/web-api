// <copyright file="GetCustomerLedgerAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Computes the aging of the invoices of a customer ledger.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="synchronizer">The ledger synchronizer.</param>
/// <param name="ledger">The ledger repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="tenantProvider">The current tenant.</param>
public sealed class GetCustomerLedgerAgingQueryHandler(
    IRepository<Contact> contacts,
    CustomerLedgerSynchronizer synchronizer,
    IRepository<CustomerLedgerEntry> ledger,
    ITenantCalendar calendar,
    ITenantProvider tenantProvider)
    : IRequestHandler<GetCustomerLedgerAgingQuery, CustomerLedgerAgingDto>
{
    /// <inheritdoc />
    public Task<CustomerLedgerAgingDto> Handle(GetCustomerLedgerAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerLedgerAgingDto> HandleCoreAsync(GetCustomerLedgerAgingQuery request, CancellationToken cancellationToken)
    {

        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var customerId = request.CustomerId;
        var entries = await ledger.ListAsync(e => e.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new CustomerLedgerAgingDto(customerId, tenantProvider.TenantId, CustomerLedgerAging.Compute(entries, today));
    }
}
