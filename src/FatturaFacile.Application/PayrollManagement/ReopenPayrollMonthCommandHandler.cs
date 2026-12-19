// <copyright file="ReopenPayrollMonthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ReopenPayrollMonthCommand"/>: the run goes back to calculated and the approval and the closing are cleared.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="shared">The shared steps of the run routes.</param>
/// <param name="presenter">The presenter of the runs.</param>
public sealed class ReopenPayrollMonthCommandHandler(IRepository<PayrollRunRecord> runs, PayrollRuns shared, PayrollRunPresenter presenter)
    : IRequestHandler<ReopenPayrollMonthCommand, PayrollRunDto>
{
    /// <inheritdoc/>
    public Task<PayrollRunDto> Handle(ReopenPayrollMonthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollRunDto> HandleCoreAsync(ReopenPayrollMonthCommand request, CancellationToken cancellationToken)
    {
        var run = await shared.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (run.Status is not (PayrollRunStatuses.Approved or PayrollRunStatuses.Final))
        {
            throw PayrollErrors.RunNotReopenable();
        }

        var reason = request.Reason.Value!.Trim();
        var (now, user) = shared.Stamp();
        run.Status = PayrollRunStatuses.Calculated;
        run.ApprovedAt = null;
        run.ApprovedBy = null;
        run.FinalizedAt = null;
        run.FinalizedBy = null;
        run.ReopenedAt = now;
        run.ReopenedBy = user;
        run.ReopenReason = reason;
        run.ReopenCount++;
        runs.Update(run);
        var totals = PayrollRunTotals.Of(await shared.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false));
        await shared.RecordAsync(run, PayrollRunEventActions.Reopened, reason, totals, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([run], detail: false, cancellationToken).ConfigureAwait(false))[run.Id];
    }
}
