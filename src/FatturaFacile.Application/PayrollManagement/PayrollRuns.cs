// <copyright file="PayrollRuns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Shared steps of the payroll run routes: the run of the company, its payslips and the trail.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="events">The trail of the runs.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenant">The tenant.</param>
public sealed class PayrollRuns(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollRunEvent> events,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    ITenantProvider tenant)
{
    /// <summary>Finds a run of the company.</summary>
    /// <param name="id">The identifier of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="EntityNotFoundException">The run does not exist.</exception>
    public async Task<PayrollRunRecord> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.RunNotFound();

    /// <summary>Lists the payslips of a run.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payslips, by employee name.</returns>
    public async Task<IReadOnlyList<PayrollPayslip>> PayslipsOfAsync(Guid runId, CancellationToken cancellationToken) =>
        [.. (await payslips.ListAsync(p => p.PayrollRunId == runId, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.EmployeeName, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.EmployeeId)];

    /// <summary>Appends a step to the trail of a run with the current totals.</summary>
    /// <param name="run">The run.</param>
    /// <param name="action">The action (see <see cref="PayrollRunEventActions"/>).</param>
    /// <param name="reason">The reason, when one was given.</param>
    /// <param name="totals">The totals of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the step is added.</returns>
    public Task RecordAsync(PayrollRunRecord run, string action, string? reason, PayrollRunTotals totals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(totals);
        var step = new PayrollRunEvent
        {
            PayrollRunId = run.Id,
            Action = action,
            Reason = reason,
            Totals = totals.ToJson(),
            ActorId = currentUser.UserId,
            ActorName = currentUser.Email,
            OccurredAt = clock.UtcNow,
        };
        step.AssignTenant(tenant.TenantId);
        return events.AddAsync(step, cancellationToken);
    }

    /// <summary>Gets the moment now and the user now, for the stamps of a run.</summary>
    /// <returns>The time and the user.</returns>
    public (DateTime Now, Guid? UserId) Stamp() => (clock.UtcNow, currentUser.UserId);
}
