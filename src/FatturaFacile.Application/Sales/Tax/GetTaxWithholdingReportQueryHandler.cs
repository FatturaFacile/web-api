// <copyright file="GetTaxWithholdingReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Handles <see cref="GetTaxWithholdingReportQuery"/>: income tax withholdings (RT01, RT02) by the year of the last
/// payment of a fully paid invoice (cash principle).
/// </summary>
/// <param name="withholdings">The supplier invoice withholdings.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="payments">The supplier payments.</param>
/// <param name="contacts">The contacts.</param>
public sealed class GetTaxWithholdingReportQueryHandler(
    IRepository<PassiveInvoiceWithholding> withholdings,
    IRepository<PassiveInvoice> invoices,
    IRepository<SupplierPayment> payments,
    IRepository<Contact> contacts) : IRequestHandler<GetTaxWithholdingReportQuery, TaxWithholdingReportDto>
{
    /// <inheritdoc />
    public Task<TaxWithholdingReportDto> Handle(GetTaxWithholdingReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year!.Value, cancellationToken);
    }

    private static string Name(Contact? contact) => contact?.DisplayName ?? string.Empty;

    private async Task<TaxWithholdingReportDto> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await withholdings.ListAsync(
            w => (w.Type == "RT01" || w.Type == "RT02") && (w.WithheldYear == null || w.WithheldYear <= year),
            cancellationToken).ConfigureAwait(false);
        var invoiceIds = rows.Select(w => w.PassiveInvoiceId).Distinct().ToList();
        var byInvoice = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var paidOn = (await payments.ListAsync(p => invoiceIds.Contains(p.PassiveInvoiceId) && p.Type == SupplierPayment.PaymentType, cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.PassiveInvoiceId)
            .ToDictionary(g => g.Key, g => g.Max(p => p.PaidAt));
        var supplierIds = rows.Select(w => w.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);

        List<(PassiveInvoiceWithholding Withholding, PassiveInvoice Invoice)> paid = [];
        List<TaxUnpaidWithholdingDto> unpaid = [];
        foreach (var withholding in rows.OrderBy(w => w.Id))
        {
            if (!byInvoice.TryGetValue(withholding.PassiveInvoiceId, out var invoice))
            {
                continue;
            }

            int? paidYear = string.Equals(invoice.PaymentStatus, PassiveInvoiceStatuses.Paid, StringComparison.Ordinal) && paidOn.TryGetValue(invoice.Id, out var day)
                ? day.Year
                : null;
            if (paidYear == year)
            {
                paid.Add((withholding, invoice));
            }
            else if (paidYear is null && (withholding.WithheldYear ?? invoice.Date.Year) == year)
            {
                var sign = invoice.IsCreditNote ? -1m : 1m;
                unpaid.Add(new TaxUnpaidWithholdingDto(
                    invoice.Id,
                    invoice.InvoiceNumber,
                    invoice.Date,
                    withholding.SupplierId,
                    Name(suppliers.GetValueOrDefault(withholding.SupplierId)),
                    withholding.Reason,
                    sign * (withholding.TaxableAmount ?? 0m),
                    sign * withholding.Amount));
            }
        }

        List<TaxWithholdingSupplierDto> result =
        [
            .. paid
                .GroupBy(p => (p.Withholding.SupplierId, Reason: p.Withholding.Reason ?? string.Empty))
                .Select(g =>
                {
                    var supplier = suppliers.GetValueOrDefault(g.Key.SupplierId);

                    // The compensation of an invoice is counted once per group, even with several withholdings.
                    var documents = g.Select(p => p.Invoice).DistinctBy(i => i.Id).ToList();
                    return new TaxWithholdingSupplierDto(
                        g.Key.SupplierId,
                        Name(supplier),
                        supplier?.FiscalCode,
                        supplier?.VatNumber,
                        g.First().Withholding.Reason,
                        documents.Count,
                        documents.Sum(i => i.IsCreditNote ? -i.TotalNet : i.TotalNet),
                        g.Sum(p => (p.Invoice.IsCreditNote ? -1m : 1m) * (p.Withholding.TaxableAmount ?? 0m)),
                        g.Sum(p => (p.Invoice.IsCreditNote ? -1m : 1m) * p.Withholding.Amount));
                })
                .OrderBy(s => s.Name, StringComparer.Ordinal)
                .ThenBy(s => s.Reason ?? string.Empty, StringComparer.Ordinal),
        ];
        var totals = new TaxWithholdingTotalsDto(result.Sum(s => s.GrossPaid), result.Sum(s => s.Taxable), result.Sum(s => s.Withheld));
        return new TaxWithholdingReportDto(year, result, totals, unpaid);
    }
}
