// <copyright file="EfFiscalCorrispettiviRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>
/// Writes the "daily_corrispettivi" rows of the printers. They carry the gateway "fiscal_printers", so a second device closing the same day adds to
/// them; a row the commercial documents closed already for the day is left as it is. The values are set through the change tracker because the
/// entity belongs to the fiscal retail module.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfFiscalCorrispettiviRegister(ApplicationDbContext context) : IFiscalCorrispettiviRegister
{
    private const string Gateway = "fiscal_printers";
    private const string Registered = "registered";

    /// <inheritdoc/>
    public Task<Guid?> RegisterAsync(DailyCorrispettiviClosure closure, IReadOnlyList<VatBreakdownRow> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(closure);
        ArgumentNullException.ThrowIfNull(rows);
        return RegisterCoreAsync(closure, rows, cancellationToken);
    }

    private async Task<Guid?> RegisterCoreAsync(DailyCorrispettiviClosure closure, IReadOnlyList<VatBreakdownRow> rows, CancellationToken cancellationToken)
    {
        var date = closure.ClosureDate;
        Guid? first = null;
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var rate = row.Rate;
            var nature = row.Nature ?? string.Empty;
            var documents = index == 0 ? closure.ReceiptsCount : 0;
            var existing = await context.Set<DailyCorrispettivo>()
                .FirstOrDefaultAsync(d => d.BusinessDate == date && d.TaxRate == rate && d.VatNature == nature, cancellationToken)
                .ConfigureAwait(false);
            if (existing is null)
            {
                existing = new DailyCorrispettivo(date, rate, nature);
                var added = context.Add(existing);
                added.Property(d => d.Gateway).CurrentValue = Gateway;
                added.Property(d => d.GatewayStatus).CurrentValue = Registered;
                added.Property(d => d.GatewayReference).CurrentValue = closure.Id.ToString("D");
                added.Property(d => d.ClosedAt).CurrentValue = closure.ClosedAt ?? DateTime.UtcNow;
                Add(existing, row, documents);
            }
            else if (string.Equals(existing.Gateway, Gateway, StringComparison.Ordinal))
            {
                Add(existing, row, documents);
            }

            first ??= existing.Id;
        }

        return first;
    }

    private void Add(DailyCorrispettivo day, VatBreakdownRow row, int documents)
    {
        var entry = context.Entry(day);
        entry.Property(d => d.SalesNet).CurrentValue = day.SalesNet + row.Net;
        entry.Property(d => d.SalesTax).CurrentValue = day.SalesTax + row.Vat;
        entry.Property(d => d.SalesGross).CurrentValue = day.SalesGross + row.Gross;
        entry.Property(d => d.TotalNet).CurrentValue = day.TotalNet + row.Net;
        entry.Property(d => d.TotalTax).CurrentValue = day.TotalTax + row.Vat;
        entry.Property(d => d.TotalGross).CurrentValue = day.TotalGross + row.Gross;
        entry.Property(d => d.DocumentCount).CurrentValue = day.DocumentCount + documents;
    }
}
