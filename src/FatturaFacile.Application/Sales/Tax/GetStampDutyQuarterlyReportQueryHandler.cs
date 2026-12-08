// <copyright file="GetStampDutyQuarterlyReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;
using MediatR;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Handles <see cref="GetStampDutyQuarterlyReportQuery"/>: by invoice date, credit notes and pro-forma excluded.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="contacts">The contacts.</param>
public sealed class GetStampDutyQuarterlyReportQueryHandler(IRepository<Invoice> invoices, IRepository<Contact> contacts)
    : IRequestHandler<GetStampDutyQuarterlyReportQuery, StampDutyReportDto>
{
    /// <inheritdoc />
    public Task<StampDutyReportDto> Handle(GetStampDutyQuarterlyReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year!.Value, request.Quarter!.Value, cancellationToken);
    }

    private static StampDutyF24Dto F24(int year, int quarter, decimal total)
    {
        var (code, due) = quarter switch
        {
            1 => ("2521", new DateOnly(year, 5, 31)),
            2 => ("2522", new DateOnly(year, 9, 30)),
            3 => ("2523", new DateOnly(year, 11, 30)),
            _ => ("2524", new DateOnly(year + 1, 2, 28)),
        };
        return new StampDutyF24Dto(code, due, quarter <= 2 && total < ItalianFiscalCatalog.StampDutyDeferralThreshold);
    }

    private async Task<StampDutyReportDto> HandleCoreAsync(int year, int quarter, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, ((quarter - 1) * 3) + 1, 1);
        var last = first.AddMonths(3).AddDays(-1);
        string[] excluded = [InvoiceTypes.CreditNote, InvoiceTypes.Proforma];
        var found = await invoices.ListAsync(
            i => i.StampDutyApplied && !excluded.Contains(i.InvoiceType) && i.Date >= first && i.Date <= last,
            cancellationToken).ConfigureAwait(false);
        var contactIds = found.Select(i => i.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        List<StampDutyInvoiceDto> rows =
        [
            .. found
                .OrderBy(i => i.Date)
                .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
                .Select(i => new StampDutyInvoiceDto(i.Id, i.InvoiceNumber, i.Date, names.GetValueOrDefault(i.ContactId) ?? string.Empty, i.StampDutyAmount ?? ItalianFiscalCatalog.StampDutyAmount)),
        ];
        var total = rows.Sum(r => r.Amount);
        return new StampDutyReportDto(year, quarter, rows.Count, total, F24(year, quarter, total), rows);
    }
}
