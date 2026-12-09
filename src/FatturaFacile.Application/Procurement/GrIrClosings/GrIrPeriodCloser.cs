// <copyright file="GrIrPeriodCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Month-end closing of GR/IR (Laravel "GrIrPeriodClosingService"): previews what the closing would accrue and runs it, one
/// closing per tenant and period (running it again returns the existing one). The accrual is stored with its lines; the accrual
/// is booked in the general ledger (see <see cref="GrIrJournalPoster"/>) and saved with the closing in one step. When the reversal
/// date has come the accrual is reversed at once; a reversal the ledger refuses stays pending.
/// </summary>
/// <param name="reader">The open-item reader.</param>
/// <param name="accounts">The account resolver.</param>
/// <param name="loader">The closing finder.</param>
/// <param name="journal">The ledger entries of the closing.</param>
/// <param name="reverser">The accrual reverser.</param>
/// <param name="runs">The closings.</param>
/// <param name="lines">The closing lines.</param>
/// <param name="context">The tenant, the clock and the calendar.</param>
/// <param name="unitOfWork">The unit of work: the closing is saved before its reversal, which reads the stored accrual.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the month-end closing.")]
public sealed class GrIrPeriodCloser(
    GrIrOpenItemReader reader,
    GrIrAccountMappingResolver accounts,
    GrIrClosingLoader loader,
    IGrIrJournalPoster journal,
    GrIrClosingReverser reverser,
    IRepository<GrIrClosingRun> runs,
    IRepository<GrIrClosingLine> lines,
    FulfilmentContext context,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// What the closing of the period would accrue, without writing anything.
    /// </summary>
    /// <param name="period">The period, as "yyyy-MM" (already validated).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    public Task<GrIrClosingPreviewDto> PreviewAsync(string period, CancellationToken cancellationToken) =>
        PreviewCoreAsync(period, cancellationToken);

    /// <summary>
    /// Closes the period and saves the closing; the changes of an immediate reversal are saved by the caller.
    /// </summary>
    /// <param name="period">The period, as "yyyy-MM" (already validated).</param>
    /// <param name="user">The user who runs the closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing with its lines and whether it was created now.</returns>
    public Task<RunGrIrClosingResult> RunAsync(string period, Guid? user, CancellationToken cancellationToken) =>
        RunCoreAsync(period, user, cancellationToken);

    /// <summary>
    /// The closing a concurrent request stored for the period (the winner of a race on the unique period index).
    /// </summary>
    /// <param name="period">The period, as "yyyy-MM" (already validated).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The existing closing with its lines, never reported as created.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No closing exists for the period after all (422).</exception>
    public Task<RunGrIrClosingResult> ExistingAsync(string period, CancellationToken cancellationToken) =>
        ExistingCoreAsync(period, cancellationToken);

    private static DateOnly EndOf(string period) =>
        GrIrPeriod.TryEnd(period, out var end) ? end : throw ProcurementErrors.RuleViolation("period", "The period field must match the format Y-m.");

    private async Task<RunGrIrClosingResult> ExistingCoreAsync(string period, CancellationToken cancellationToken)
    {
        var existing = await loader.FindByPeriodAsync(GrIrPeriod.Key(EndOf(period)), cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("period", "The period is being closed.");
        return new RunGrIrClosingResult(GrIrClosingPresenter.MapRun(existing, await loader.LinesAsync(existing.Id, cancellationToken).ConfigureAwait(false)), Created: false);
    }

    private async Task<GrIrClosingPreviewDto> PreviewCoreAsync(string period, CancellationToken cancellationToken)
    {
        var end = EndOf(period);
        var tenant = context.TenantId ?? throw new UnauthenticatedException();
        var accrual = GrIrAccrualCalculator.Calculate(await reader.ReadAsync(tenant, end, cancellationToken).ConfigureAwait(false));
        var set = await accounts.ResolveAsync(tenant, cancellationToken).ConfigureAwait(false);
        var currency = await accounts.CurrencyAsync(tenant, cancellationToken).ConfigureAwait(false);
        var existing = await loader.FindByPeriodAsync(GrIrPeriod.Key(end), cancellationToken).ConfigureAwait(false);
        var existingDto = existing is null ? null : GrIrClosingPresenter.MapRun(existing, await loader.LinesAsync(existing.Id, cancellationToken).ConfigureAwait(false));
        return new GrIrClosingPreviewDto(
            GrIrPeriod.Key(end),
            end,
            end.AddDays(1),
            set,
            currency,
            ProcurementDecimal.Text(GrIrAccrualCalculator.Total(accrual)),
            accrual.Count,
            [.. accrual.Select(GrIrClosingPresenter.MapAccrual)],
            existingDto);
    }

    private async Task<RunGrIrClosingResult> RunCoreAsync(string period, Guid? user, CancellationToken cancellationToken)
    {
        var end = EndOf(period);
        var key = GrIrPeriod.Key(end);
        var existing = await loader.FindByPeriodAsync(key, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return new RunGrIrClosingResult(GrIrClosingPresenter.MapRun(existing, await loader.LinesAsync(existing.Id, cancellationToken).ConfigureAwait(false)), Created: false);
        }

        var tenant = context.TenantId ?? throw new UnauthenticatedException();
        var set = await accounts.ResolveAsync(tenant, cancellationToken).ConfigureAwait(false);
        var accrual = GrIrAccrualCalculator.Calculate(await reader.ReadAsync(tenant, end, cancellationToken).ConfigureAwait(false));
        var run = new GrIrClosingRun(key, end, await accounts.CurrencyAsync(tenant, cancellationToken).ConfigureAwait(false));
        run.AssignTenant(tenant);
        run.Close((set.AccountingStandard, set.ClearingAccountCode, set.AccruedAccountCode), GrIrAccrualCalculator.Total(accrual), accrual.Count, context.UtcNow, user);

        // The closing is added after the accrual: an account the posting creates is saved at once and must not take the closing with it.
        run.LinkJournalEntry(await journal.PostAccrualAsync(run, cancellationToken).ConfigureAwait(false));
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);

        var written = new List<GrIrClosingLine>();
        foreach (var line in accrual)
        {
            written.Add(await AddLineAsync(run, line, tenant, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await reverser.ReverseWhenDueAsync(run, await context.TodayAsync(cancellationToken).ConfigureAwait(false), user, cancellationToken).ConfigureAwait(false);
        return new RunGrIrClosingResult(GrIrClosingPresenter.MapRun(run, written), Created: true);
    }

    private async Task<GrIrClosingLine> AddLineAsync(GrIrClosingRun run, GrIrAccrualLine accrual, Guid tenant, CancellationToken cancellationToken)
    {
        var item = accrual.Item;
        var line = new GrIrClosingLine(run.Id, item.PurchaseOrderId, item.PurchaseOrderLineId);
        line.AssignTenant(tenant);
        line.Record(
            item.SupplierId,
            item.Currency,
            accrual.ExchangeRate,
            (item.OrderedQuantity, item.ReceivedQuantity, item.ReturnedQuantity, item.InvoicedQuantity, accrual.OpenQuantity, accrual.OverInvoicedQuantity),
            item.UnitPrice,
            accrual.Amount,
            accrual.AmountBase);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        return line;
    }
}
