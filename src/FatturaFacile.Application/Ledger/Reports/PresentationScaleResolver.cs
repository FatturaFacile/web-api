// <copyright file="PresentationScaleResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Chooses the <see cref="PresentationScale"/> of a report: the amounts are translated only when a presentation currency other than
/// the accounting currency is asked for and the exchange rate service has a positive rate for it on the date of the report.
/// </summary>
/// <param name="currency">The accounting currency and the exchange rates.</param>
public sealed class PresentationScaleResolver(AccountingCurrency currency)
{
    /// <summary>
    /// Resolves the scale of a report.
    /// </summary>
    /// <param name="presentation">The presentation currency asked for, if any.</param>
    /// <param name="date">The date whose rate applies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scale.</returns>
    public async Task<PresentationScale> ResolveAsync(string? presentation, DateOnly date, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(presentation) || string.Equals(presentation.Trim(), accounting, StringComparison.OrdinalIgnoreCase))
        {
            return PresentationScale.None(accounting);
        }

        var code = presentation.Trim().ToUpperInvariant();
        var rate = await currency.RateOnAsync(code, date, cancellationToken).ConfigureAwait(false);
        return rate > 0m ? new PresentationScale(accounting, code, rate, Converted: true) : PresentationScale.None(accounting);
    }
}
