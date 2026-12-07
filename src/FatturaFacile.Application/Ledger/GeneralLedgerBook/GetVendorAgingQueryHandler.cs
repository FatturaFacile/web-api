// <copyright file="GetVendorAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Handles <see cref="GetVendorAgingQuery"/>: the payables aging in the accounting currency of the tenant, one line per supplier. A
/// supplier that is not a contact of the tenant is a validation error on "supplier_id".
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="reader">The payables aging reader.</param>
/// <param name="calendar">The tenant calendar, for the default day.</param>
public sealed class GetVendorAgingQueryHandler(IRepository<Contact> contacts, PayablesAgingReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetVendorAgingQuery, PayablesAgingDto>
{
    /// <inheritdoc/>
    public Task<PayablesAgingDto> Handle(GetVendorAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayablesAgingDto> HandleCoreAsync(GetVendorAgingQuery request, CancellationToken cancellationToken)
    {
        if (request.SupplierId is { } supplierId && await contacts.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RequestValidationException.ForField("supplier_id", "The selected supplier id is invalid.");
        }

        var asOf = request.AsOfDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var report = await reader.ReportAsync(asOf, request.SupplierId, currency: null, withDetail: false, cancellationToken).ConfigureAwait(false);
        return PayablesAgingPresenter.Map(report);
    }
}
