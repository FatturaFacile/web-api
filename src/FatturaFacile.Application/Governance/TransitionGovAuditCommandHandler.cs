// <copyright file="TransitionGovAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovAuditCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The audit rules.</param>
/// <param name="plans">The plans.</param>
/// <param name="findings">The findings.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovAuditCommandHandler(GovernanceAccess access, GovernanceAudits rules, IRepository<GovAuditPlan> plans, IRepository<GovFinding> findings, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovAuditCommand, GovAuditDto>
{
    /// <inheritdoc/>
    public Task<GovAuditDto> Handle(TransitionGovAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditDto> HandleCoreAsync(TransitionGovAuditCommand request, CancellationToken cancellationToken)
    {
        var audit = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var (from, to, notes) = (audit.Status, request.Input.Status!, request.Input.Notes);
        GovernanceStatusMachine.EnsureAllowed(GovAuditStatuses.Transitions, from, to);
        switch (to)
        {
            case GovAuditStatuses.InProgress when string.Equals(from, GovAuditStatuses.Planned, StringComparison.Ordinal):
                await StartAsync(audit, cancellationToken).ConfigureAwait(false);
                break;
            case GovAuditStatuses.Closed:
                await CloseAsync(audit, notes, cancellationToken).ConfigureAwait(false);
                break;
            case GovAuditStatuses.Cancelled:
                audit.Conclusion = string.IsNullOrWhiteSpace(notes) ? throw GovernanceErrors.AuditCancellationReasonRequired() : notes;
                break;
            default: // reporting, or back to the fieldwork
                break;
        }

        audit.Status = to;
        await ledger.RecordAsync(
            "GOV_AUDIT_TRANSITIONED",
            nameof(GovAudit),
            audit.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(audit, cancellationToken).ConfigureAwait(false);
    }

    private async Task StartAsync(GovAudit audit, CancellationToken cancellationToken)
    {
        var plan = audit.AuditPlanId is { } planId ? await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) : null;
        if (plan is not null && !string.Equals(plan.Status, GovAuditPlanStatuses.Approved, StringComparison.Ordinal))
        {
            throw GovernanceErrors.AuditPlanNotApproved(plan.Status);
        }

        audit.ActualStart = clock.Today;
    }

    private async Task CloseAsync(GovAudit audit, string? notes, CancellationToken cancellationToken)
    {
        var conclusion = string.IsNullOrWhiteSpace(notes) ? audit.Conclusion : notes;
        if (string.IsNullOrWhiteSpace(conclusion))
        {
            throw GovernanceErrors.AuditConclusionRequired();
        }

        var untreated = await findings.ListAsync(
            f => f.AuditId == audit.Id && f.Status == GovFindingStatuses.Open && (f.Severity == GovSeverities.High || f.Severity == GovSeverities.Critical),
            cancellationToken).ConfigureAwait(false);
        if (untreated.Count > 0)
        {
            throw GovernanceErrors.AuditUntreatedFindings(untreated.Select(f => f.Code).Order(StringComparer.Ordinal));
        }

        (audit.Conclusion, audit.ActualEnd) = (conclusion, clock.Today);
    }
}
