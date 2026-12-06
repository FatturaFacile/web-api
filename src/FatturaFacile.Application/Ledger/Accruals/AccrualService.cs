// <copyright file="AccrualService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Accruals and deferrals (ratei e risconti) at a cut-off date, computed by days of coverage (Laravel "AccrualService"):
/// accrued revenue (rateo attivo) is the share up to the cut-off of a revenue collected later, accrued expense (rateo passivo) of a
/// cost paid later, prepaid expense (risconto attivo) the share after the cut-off of a cost already booked, deferred revenue
/// (risconto passivo) of a revenue already booked. The entry is an adjusting manual journal dated on the cut-off date, subject to
/// the approval policy, and carries the day after as its automatic reversal date. Days are counted inclusively; the share is total
/// times days over coverage days, rounded half up to the cent. Callers run it inside a transaction.
/// </summary>
/// <param name="accruals">The accrual repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="poster">The entry poster.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class AccrualService(
    IRepository<Accrual> accruals,
    IRepository<LedgerAccount> accounts,
    AccrualJournalPoster poster,
    AccountingCurrency currency)
{
    /// <summary>
    /// Computes and posts an accrual or deferral.
    /// </summary>
    /// <param name="draft">The accrual.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accrual with its entry.</returns>
    /// <exception cref="RequestValidationException">The accounts do not fit the type, the cut-off is outside the coverage, the share is nil, or the entry is refused.</exception>
    public Task<CreatedAccrual> CreateAsync(AccrualDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(draft, cancellationToken);
    }

    private async Task<CreatedAccrual> CreateCoreAsync(AccrualDraft draft, CancellationToken cancellationToken)
    {
        if (draft.CutoffDate < draft.CoverageStart || draft.CutoffDate >= draft.CoverageEnd)
        {
            throw AccrualErrors.CutoffOutsideCoverage();
        }

        await AssertAccountsAsync(draft, cancellationToken).ConfigureAwait(false);
        var total = decimal.Round(draft.TotalAmount, Accrual.AmountDecimals, MidpointRounding.AwayFromZero);
        var coverageDays = AccrualCalculator.InclusiveDays(draft.CoverageStart, draft.CoverageEnd);
        var accruedDays = AccrualTypes.IsAccrual(draft.AccrualType)
            ? AccrualCalculator.InclusiveDays(draft.CoverageStart, draft.CutoffDate)
            : draft.CoverageEnd.DayNumber - draft.CutoffDate.DayNumber;
        var amount = AccrualAmounts.Round2(AccrualAmounts.Truncate8(AccrualAmounts.Truncate8(total * accruedDays) / coverageDays));
        if (amount <= 0m)
        {
            throw AccrualErrors.NothingToPost();
        }

        var periodDays = AccrualCalculator.OverlapDays(draft.CoverageStart, draft.CoverageEnd, new DateOnly(draft.CutoffDate.Year, 1, 1), draft.CutoffDate);
        var recognized = AccrualTypes.IsDeferral(draft.AccrualType) ? AccrualAmounts.Round2(total - amount) : amount;
        var accrual = new Accrual(
            draft.AccrualType,
            draft.Description,
            total,
            draft.CoverageStart,
            draft.CoverageEnd,
            draft.CutoffDate,
            coverageDays,
            accruedDays,
            amount,
            draft.IncomeStatementAccountId,
            draft.BalanceSheetAccountId,
            draft.CutoffDate.AddDays(1));
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        accrual.Describe(fiscalYearId: null, code, draft.CostCenterId, periodDays, recognized);

        var posted = await poster.PostAsync(accrual, cancellationToken).ConfigureAwait(false);
        accrual.LinkJournal(posted.Entry.Id);
        await accruals.AddAsync(accrual, cancellationToken).ConfigureAwait(false);
        return new CreatedAccrual(accrual, posted.Entry);
    }

    private async Task AssertAccountsAsync(AccrualDraft draft, CancellationToken cancellationToken)
    {
        var found = (await accounts.ListAsync(a => a.Id == draft.IncomeStatementAccountId || a.Id == draft.BalanceSheetAccountId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var incomeTypes = AccrualTypes.IncomeAccountTypes(draft.AccrualType);
        var balanceTypes = AccrualTypes.BalanceAccountTypes(draft.AccrualType);
        if (!found.TryGetValue(draft.IncomeStatementAccountId, out var income) || !incomeTypes.Contains(income.AccountType, StringComparer.Ordinal))
        {
            errors["income_statement_account_id"] = [AccrualErrors.IncomeAccountType(draft.AccrualType, incomeTypes)];
        }

        if (!found.TryGetValue(draft.BalanceSheetAccountId, out var balance) || !balanceTypes.Contains(balance.AccountType, StringComparer.Ordinal))
        {
            errors["balance_sheet_account_id"] = [AccrualErrors.BalanceAccountType(draft.AccrualType, balanceTypes)];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}
