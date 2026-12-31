// <copyright file="YearEndPreconditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// A subledger is closed in a period that carries its lock. The revaluation is done when every open foreign-currency group of the
/// day was revalued at that day, or a currency revaluation run of that day was posted.
/// </summary>
/// <param name="locks">The period lock repository.</param>
/// <param name="openItems">The open foreign-currency items.</param>
/// <param name="revaluations">The open-item revaluations.</param>
/// <param name="currencyRevaluations">The currency revaluation runs.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class YearEndPreconditions(
    IRepository<PeriodLock> locks,
    FxOpenItemReader openItems,
    IRepository<FxRevaluation> revaluations,
    IRepository<CurrencyFxRevaluation> currencyRevaluations,
    AccountingCurrency currency) : IYearEndPreconditions
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> OpenSubledgersAsync(IReadOnlyList<FiscalPeriod> periods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periods);
        return OpenSubledgersCoreAsync(periods, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> IsRevaluationPendingAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var groups = await openItems.ReadGroupsAsync(accounting, date, currency: null, cancellationToken).ConfigureAwait(false);
        if (groups.Count == 0
            || await currencyRevaluations.AnyAsync(r => r.PeriodEnd == date && r.Status == CurrencyRevaluationStatuses.Posted, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        var done = await revaluations.ListAsync(r => r.RevaluationDate == date, cancellationToken).ConfigureAwait(false);
        return groups.Any(g => !done.Any(r =>
            r.AccountId == g.AccountId
            && string.Equals(r.Side, g.Side, StringComparison.Ordinal)
            && string.Equals(r.Currency, g.Currency, StringComparison.OrdinalIgnoreCase)));
    }

    private async Task<IReadOnlyList<string>> OpenSubledgersCoreAsync(IReadOnlyList<FiscalPeriod> periods, CancellationToken cancellationToken)
    {
        var ids = periods.Select(p => p.Id).ToList();
        var held = (await locks.ListAsync(l => ids.Contains(l.FiscalPeriodId) && l.IsLocked, cancellationToken).ConfigureAwait(false))
            .Select(l => (l.FiscalPeriodId, l.SubledgerModule))
            .ToHashSet();
        return [.. FiscalCalendarRules.ControlledSubledgers.Where(module => ids.Exists(id => !held.Contains((id, module))))];
    }
}
