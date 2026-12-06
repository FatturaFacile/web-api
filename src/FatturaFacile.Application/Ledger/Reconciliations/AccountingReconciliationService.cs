// <copyright file="AccountingReconciliationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Reconciles a control account of the ledger with its subledger (Laravel "AccountingReconciliationService"). It records the run and a
/// summary item. Callers run it inside a transaction.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="items">The item repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="reader">The control account reader.</param>
/// <param name="actor">The acting user and clock.</param>
public sealed class AccountingReconciliationService(
    IRepository<ReconciliationRun> runs,
    IRepository<ReconciliationItem> items,
    IRepository<FiscalPeriod> periods,
    IRepository<LedgerAccount> accounts,
    ControlAccountReader reader,
    ClosingActor actor)
{
    private const string GrIrCode = "2010";
    private const string GrIrName = "GR/IR Clearing Account";
    private const string GrIrType = "gr_ir";

    /// <summary>
    /// Reconciles one control account for a period.
    /// </summary>
    /// <param name="type">The kind of reconciliation.</param>
    /// <param name="periodId">The fiscal period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The control account does not exist.</exception>
    public Task<ReconciliationRun> RunAsync(string type, Guid periodId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return RunCoreAsync(type, periodId, cancellationToken);
    }

    private static decimal Round4(decimal value) => decimal.Round(value, ReconciliationRun.AmountDecimals, MidpointRounding.AwayFromZero);

    private static LedgerAccount? ByTypeOrCode(IReadOnlyList<LedgerAccount> all, string reconciliationType, string code) =>
        all.FirstOrDefault(a => string.Equals(a.ReconciliationType, reconciliationType, StringComparison.Ordinal)) ?? all.FirstOrDefault(a => string.Equals(a.AccountCode, code, StringComparison.Ordinal));

    private async Task<ReconciliationRun> RunCoreAsync(string type, Guid periodId, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw ReconciliationErrors.PeriodMissing();
        var account = await ResolveAccountAsync(type, period, cancellationToken).ConfigureAwait(false);
        var isGrIr = string.Equals(type, ReconciliationTypes.GrIr, StringComparison.Ordinal);
        var (gl, sub) = await BalancesAsync(type, account, cancellationToken).ConfigureAwait(false);
        var variance = Round4(gl - sub);
        var balanced = Math.Abs(variance) < 0.0001m;
        var notes = isGrIr
            ? "GR/IR clearing reconciliation in " + period.PeriodName
            : "Reconciliation run for " + type + " in " + period.PeriodName;
        var run = new ReconciliationRun(
            type,
            periodId,
            account.Id,
            balanced ? ReconciliationTypes.Balanced : ReconciliationTypes.Discrepancy,
            Round4(gl),
            Round4(sub),
            variance,
            actor.UtcNow,
            notes);
        run.AssignCompany(period.CompanyId);
        run.RecordUser(actor.Id);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        var reference = isGrIr ? "GRIR-NET-CLEARING" : "SUMMARY-" + type.ToUpperInvariant();
        await items.AddAsync(new ReconciliationItem(run.Id, reference, Round4(gl), variance, balanced, ReconciliationTypes.Automatic), cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<(decimal Gl, decimal Sub)> BalancesAsync(string type, LedgerAccount account, CancellationToken cancellationToken)
    {
        var withoutFx = string.Equals(type, ReconciliationTypes.SubledgerAr, StringComparison.Ordinal) || string.Equals(type, ReconciliationTypes.SubledgerAp, StringComparison.Ordinal);
        var (debit, credit) = await reader.PostedBalanceAsync(account.Id, withoutFx, cancellationToken).ConfigureAwait(false);
        return type switch
        {
            ReconciliationTypes.SubledgerAr => (debit - credit, await reader.OpenCustomerItemsAsync(cancellationToken).ConfigureAwait(false)),
            ReconciliationTypes.SubledgerAp => (credit - debit, await reader.OpenSupplierItemsAsync(cancellationToken).ConfigureAwait(false)),
            ReconciliationTypes.GrIr => (credit - debit, 0m),
            _ => (debit - credit, 0m),
        };
    }

    private async Task<LedgerAccount> ResolveAccountAsync(string type, FiscalPeriod period, CancellationToken cancellationToken)
    {
        var all = await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var found = type switch
        {
            ReconciliationTypes.SubledgerAr => ByTypeOrCode(all, "customer", "1100"),
            ReconciliationTypes.SubledgerAp => ByTypeOrCode(all, "supplier", "2000"),
            ReconciliationTypes.GrIr => ByTypeOrCode(all, GrIrType, GrIrCode),
            _ => all.FirstOrDefault(a => string.Equals(a.ReconciliationType, type, StringComparison.Ordinal)) ?? all.OrderBy(a => a.AccountCode, StringComparer.Ordinal).FirstOrDefault(),
        };
        if (found is not null)
        {
            return found;
        }

        if (!string.Equals(type, ReconciliationTypes.GrIr, StringComparison.Ordinal))
        {
            throw ReconciliationErrors.AccountMissing(type);
        }

        var created = new LedgerAccount(GrIrCode, GrIrName, LedgerAccountTypes.Liability, NormalBalances.Credit);
        created.SetAccountClass(LedgerAccountTypes.Liability);
        created.SetReconciliation(isReconciliation: true, GrIrType);
        created.AssignCompany(period.CompanyId);
        await accounts.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
