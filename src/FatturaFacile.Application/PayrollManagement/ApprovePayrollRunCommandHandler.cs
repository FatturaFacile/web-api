// <copyright file="ApprovePayrollRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ApprovePayrollRunCommand"/>.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="shared">The shared steps of the run routes.</param>
/// <param name="presenter">The presenter of the runs.</param>
public sealed class ApprovePayrollRunCommandHandler(IRepository<PayrollRunRecord> runs, PayrollRuns shared, PayrollRunPresenter presenter)
    : IRequestHandler<ApprovePayrollRunCommand, PayrollRunDto>
{
    /// <inheritdoc/>
    public Task<PayrollRunDto> Handle(ApprovePayrollRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollRunDto> HandleCoreAsync(ApprovePayrollRunCommand request, CancellationToken cancellationToken)
    {
        var run = await shared.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PayrollRunStatuses.Calculated, StringComparison.Ordinal))
        {
            throw PayrollErrors.RunNotCalculated();
        }

        var (now, user) = shared.Stamp();
        run.Status = PayrollRunStatuses.Approved;
        run.ApprovedAt = now;
        run.ApprovedBy = user;
        runs.Update(run);
        var totals = PayrollRunTotals.Of(await shared.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false));
        await shared.RecordAsync(run, PayrollRunEventActions.Approved, reason: null, totals, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([run], detail: false, cancellationToken).ConfigureAwait(false))[run.Id];
    }
}
