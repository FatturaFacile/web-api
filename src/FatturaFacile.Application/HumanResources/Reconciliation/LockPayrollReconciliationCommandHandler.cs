// <copyright file="LockPayrollReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// Handles <see cref="LockPayrollReconciliationCommand"/>: checks the month, closes the working time with the monthly closing and
/// keeps the snapshot. An earlier active snapshot of the same month is superseded.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="checker">The reconciliation.</param>
/// <param name="periods">The closed months.</param>
/// <param name="sender">The mediator, to close the month.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="closings">The monthly closings.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="clock">The clock.</param>
public sealed class LockPayrollReconciliationCommandHandler(
    TimeActors actors,
    PayrollReconciliationChecker checker,
    TimePeriods periods,
    ISender sender,
    IRepository<PayrollReconciliation> snapshots,
    IRepository<TimePeriodClosing> closings,
    TimeHistory history,
    TimeProvider clock) : IRequestHandler<LockPayrollReconciliationCommand, PayrollReconciliationLockDto>
{
    private const string EntityType = "PayrollReconciliation";

    /// <inheritdoc/>
    public Task<PayrollReconciliationLockDto> Handle(LockPayrollReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollReconciliationLockDto> HandleCoreAsync(LockPayrollReconciliationCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var (year, month) = (request.Year, request.Month);
        if (await periods.IsClosedAsync(year, month, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.ClosingAlreadyClosed(year, month);
        }

        var report = await checker.CheckAsync(year, month, cancellationToken).ConfigureAwait(false);
        var blocking = report.BlockingCount;
        var reason = (request.OverrideReason.Or(fallback: null) ?? string.Empty).Trim();
        var acknowledged = request.AcknowledgeBlockingAnomalies.Or(fallback: null) == true;
        if (blocking > 0 && (!acknowledged || reason.Length < ReconciliationLimits.OverrideReasonMinimumLength))
        {
            throw ReconciliationErrors.Blocked(blocking, ReconciliationLimits.OverrideReasonMinimumLength);
        }

        var closing = await sender.Send(
            new CloseTimePeriodCommand { Year = new Optional<int?>(year), Month = new Optional<int?>(month), TransferToPayroll = request.TransferToPayroll },
            cancellationToken).ConfigureAwait(false);
        var overridden = blocking > 0;
        foreach (var active in await snapshots.ListAsync(x => x.Year == year && x.Month == month && x.Status == PayrollReconciliationStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            active.Status = PayrollReconciliationStatuses.Superseded;
            snapshots.Update(active);
        }

        var snapshot = new PayrollReconciliation
        {
            Year = year,
            Month = month,
            TimePeriodClosingId = closing.Id,
            Status = PayrollReconciliationStatuses.Active,
            BlockingCount = blocking,
            WarningCount = report.WarningCount,
            OverrideReason = overridden ? reason : null,
            LockedAt = clock.GetUtcNow().UtcDateTime,
            LockedBy = actor,
            Totals = ReconciliationJson.Write(report.Totals),
            Employees = ReconciliationJson.Write(report.Employees),
            Anomalies = ReconciliationJson.Write(report.Anomalies),
        };
        await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        await NoteInClosingAsync(closing.Id, snapshot, overridden, cancellationToken).ConfigureAwait(false);
        await history.AppendAsync(
            new TimeAuditDraft(
                actor,
                EntityType,
                snapshot.Id,
                overridden ? "LockedWithOverride" : "Locked",
                Before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year, ["month"] = month, ["blocking_anomalies"] = blocking, ["warning_anomalies"] = report.WarningCount },
                overridden ? reason : null),
            cancellationToken).ConfigureAwait(false);
        return new PayrollReconciliationLockDto
        {
            Id = snapshot.Id,
            Year = year,
            Month = month,
            Status = snapshot.Status,
            TimePeriodClosingId = snapshot.TimePeriodClosingId,
            LockedAt = snapshot.LockedAt,
            LockedBy = snapshot.LockedBy,
            BlockingAnomalies = blocking,
            WarningAnomalies = snapshot.WarningCount,
            Overridden = overridden,
            OverrideReason = snapshot.OverrideReason,
            Totals = report.Totals,
            Employees = report.Employees.Count,
        };
    }

    private async Task NoteInClosingAsync(Guid closingId, PayrollReconciliation snapshot, bool overridden, CancellationToken cancellationToken)
    {
        var closing = await closings.GetByIdAsync(closingId, cancellationToken).ConfigureAwait(false);
        if (closing is null)
        {
            return;
        }

        var summary = JsonNode.Parse(closing.Summary ?? "{}") as JsonObject ?? [];
        summary["reconciliation"] = new JsonObject
        {
            ["id"] = snapshot.Id,
            ["blocking_anomalies"] = snapshot.BlockingCount,
            ["warning_anomalies"] = snapshot.WarningCount,
            ["overridden"] = overridden,
        };
        closing.Summary = summary.ToJsonString();
        closings.Update(closing);
    }
}
