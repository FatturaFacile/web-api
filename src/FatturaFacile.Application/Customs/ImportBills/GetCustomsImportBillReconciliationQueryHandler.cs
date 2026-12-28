// <copyright file="GetCustomsImportBillReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Handles <see cref="GetCustomsImportBillReconciliationQuery"/>.</summary>
/// <param name="store">The bills.</param>
/// <param name="invoices">The supplier invoices.</param>
public sealed class GetCustomsImportBillReconciliationQueryHandler(CustomsImportBillStore store, IRepository<PassiveInvoice> invoices)
    : IRequestHandler<GetCustomsImportBillReconciliationQuery, CustomsImportBillReconciliationDto>
{
    /// <inheritdoc/>
    public Task<CustomsImportBillReconciliationDto> Handle(GetCustomsImportBillReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsImportBillReconciliationDto> HandleCoreAsync(GetCustomsImportBillReconciliationQuery request, CancellationToken cancellationToken)
    {
        var bill = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var total = CustomsDossierCalculator.Round(CustomsDossierCalculator.Round(bill.DutyAmount) + CustomsDossierCalculator.Round(bill.ImportVatAmount));
        var invoice = bill.PassiveInvoiceId is { } id ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (invoice is not { IsDeleted: false })
        {
            return new CustomsImportBillReconciliationDto(total, SupplierTotal: null, Remainder: null, Matches: false);
        }

        var supplier = CustomsDossierCalculator.Round(invoice.TotalAmount);
        var remainder = supplier - total;
        return new CustomsImportBillReconciliationDto(total, supplier, remainder, remainder == 0m);
    }
}
