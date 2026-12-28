// <copyright file="FiscalClosureLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Posts a Z closure to the ledger: takings in debit, sales and output VAT in credit, the difference to rounding.</summary>
/// <param name="poster">The journal poster.</param>
/// <param name="accounts">The default accounts.</param>
public sealed class FiscalClosureLedgerPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts)
{
    /// <summary>The source type of the entry.</summary>
    public const string SourceType = "fiscal_z_closure";

    /// <summary>Books the entry once; callers run inside a transaction and save.</summary>
    /// <param name="closure">The closure.</param>
    /// <param name="currency">The currency of the device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or null when there is nothing to post.</returns>
    public Task<Guid?> PostAsync(DailyCorrispettiviClosure closure, string currency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(closure);
        return PostCoreAsync(closure, currency, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal signed, string description) =>
        new() { AccountId = account, DebitAmount = Math.Max(signed, 0m), CreditAmount = Math.Max(-signed, 0m), Description = description };

    private async Task<Guid?> PostCoreAsync(DailyCorrispettiviClosure closure, string currency, CancellationToken cancellationToken)
    {
        var rows = FiscalJson.Read<List<VatBreakdownRow>>(closure.TotalVatBreakdownJson) ?? [];
        var net = rows.Sum(r => r.Net);
        var vat = rows.Sum(r => r.Vat);
        var cash = closure.TotalCash;
        var electronic = closure.TotalElectronicPayment;
        var rounding = net + vat - cash - electronic;
        var text = string.Create(CultureInfo.InvariantCulture, $"Z closure {closure.ZReportNumber}");
        var lines = new List<JournalPostingLine>();
        if (cash != 0m)
        {
            lines.Add(Line(await accounts.CashAsync(cancellationToken).ConfigureAwait(false), cash, text));
        }

        if (electronic != 0m)
        {
            lines.Add(Line(await accounts.BankAsync(currency, iban: null, cancellationToken).ConfigureAwait(false), electronic, text));
        }

        if (net != 0m)
        {
            lines.Add(Line(await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false), -net, text));
        }

        if (vat != 0m)
        {
            lines.Add(Line(await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false), -vat, text));
        }

        if (rounding != 0m)
        {
            lines.Add(Line(await accounts.RoundingAsync(cancellationToken).ConfigureAwait(false), rounding, text));
        }

        if (lines.Count == 0)
        {
            return null;
        }

        var posted = await poster.PostAsync(
            new SourcePosting(
                SourceType,
                closure.Id,
                closure.ClosureDate,
                string.Create(CultureInfo.InvariantCulture, $"Daily takings, Z closure {closure.ZReportNumber} of {closure.ClosureDate:yyyy-MM-dd}"),
                lines,
                EntryNumber: "FPZ-" + closure.Id.ToString("N")[^12..].ToUpperInvariant()),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
