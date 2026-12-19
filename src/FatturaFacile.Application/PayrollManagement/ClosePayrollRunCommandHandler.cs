// <copyright file="ClosePayrollRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ClosePayrollRunCommand"/>.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="shared">The shared steps of the run routes.</param>
/// <param name="presenter">The presenter of the runs.</param>
public sealed class ClosePayrollRunCommandHandler(IRepository<PayrollRunRecord> runs, PayrollRuns shared, PayrollRunPresenter presenter)
    : IRequestHandler<ClosePayrollRunCommand, PayrollRunDto>
{
    /// <inheritdoc/>
    public Task<PayrollRunDto> Handle(ClosePayrollRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollRunDto> HandleCoreAsync(ClosePayrollRunCommand request, CancellationToken cancellationToken)
    {
        var run = await shared.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PayrollRunStatuses.Approved, StringComparison.Ordinal))
        {
            throw PayrollErrors.RunNotApproved();
        }

        var (now, user) = shared.Stamp();
        run.Status = PayrollRunStatuses.Final;
        run.FinalizedAt = now;
        run.FinalizedBy = user;
        runs.Update(run);
        var totals = PayrollRunTotals.Of(await shared.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false));
        await shared.RecordAsync(run, PayrollRunEventActions.Finalized, reason: null, totals, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([run], detail: false, cancellationToken).ConfigureAwait(false))[run.Id];
    }
}
