// <copyright file="ExecuteAllocationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Handles <see cref="ExecuteAllocationRunCommand"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="results">The results.</param>
/// <param name="builder">The inputs of the run.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteAllocationRunCommandHandler(
    IRepository<IndustrialAllocationRun> runs,
    IRepository<CostCenterPeriodResult> results,
    AllocationRunBuilder builder,
    AllocationRunPresenter presenter,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteAllocationRunCommand, AllocationRunDto>
{
    /// <inheritdoc/>
    public Task<AllocationRunDto> Handle(ExecuteAllocationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationRunDto> HandleCoreAsync(ExecuteAllocationRunCommand request, CancellationToken cancellationToken)
    {
        var run = new IndustrialAllocationRun
        {
            PeriodYear = request.PeriodYear.Value!.Value,
            PeriodMonth = request.PeriodMonth.Value!.Value,
            AccountingStandard = request.AccountingStandard.Value!,
            AllocationMethod = request.AllocationMethod.Value!,
            Status = request.Close ? AllocationRunStatuses.Closed : AllocationRunStatuses.Simulated,
            ExecutedBy = currentUser.UserId,
        };
        if (request.Close)
        {
            await CloseAsync(run, cancellationToken).ConfigureAwait(false);
        }

        var inputs = await builder.InputsAsync(run, request, cancellationToken).ConfigureAwait(false);
        var cascade = await builder.AllocateAsync(run, inputs, cancellationToken).ConfigureAwait(false);
        var date = new DateOnly(run.PeriodYear, run.PeriodMonth, 1).AddMonths(1).AddDays(-1);
        run.StepDownAllocationsJson = RunJson.Write(AllocationRunReport.Audit(run.AllocationMethod, inputs, cascade));
        run.ImputedAdjustmentsJson = RunJson.Write(AllocationRunReport.Adjustments(inputs));
        run.JournalEntriesJson = RunJson.Write(AllocationRunReport.Postings(date, inputs, cascade));

        await RemoveDraftsAsync(run, cancellationToken).ConfigureAwait(false);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var input in inputs)
        {
            await results.AddAsync(AllocationRunBuilder.ResultOf(run.Id, input, cascade), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }

    private async Task CloseAsync(IndustrialAllocationRun run, CancellationToken cancellationToken)
    {
        run.ClosedAt = clock.GetUtcNow().UtcDateTime;
        var key = string.Create(CultureInfo.InvariantCulture, $"{run.PeriodYear}-{run.PeriodMonth:00}-{run.AccountingStandard}");
        run.ClosedKey = key;
        if (await runs.AnyAsync(r => r.ClosedKey == key, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.PeriodClosed(run.PeriodYear, run.PeriodMonth);
        }
    }

    /// <summary>A simulation or a close replaces the previous simulations of the same period, standard and method.</summary>
    /// <param name="run">The new run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    private async Task RemoveDraftsAsync(IndustrialAllocationRun run, CancellationToken cancellationToken)
    {
        var year = run.PeriodYear;
        var month = run.PeriodMonth;
        var standard = run.AccountingStandard;
        var method = run.AllocationMethod;
        var ofPeriod = await runs.ListAsync(r => r.PeriodYear == year && r.PeriodMonth == month && r.AccountingStandard == standard, cancellationToken)
            .ConfigureAwait(false);
        string[] open = [AllocationRunStatuses.Draft, AllocationRunStatuses.Simulated];
        var drafts = ofPeriod.Where(r => string.Equals(r.AllocationMethod, method, StringComparison.Ordinal) && open.Contains(r.Status, StringComparer.Ordinal)).ToList();
        var ids = drafts.ConvertAll(r => r.Id);
        foreach (var result in await results.ListAsync(r => ids.Contains(r.RunId), cancellationToken).ConfigureAwait(false))
        {
            results.Remove(result);
        }

        foreach (var draft in drafts)
        {
            runs.Remove(draft);
        }
    }
}
