// <copyright file="TransitionGovAuditPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovAuditPlanCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The plan rules.</param>
/// <param name="audits">The audits.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovAuditPlanCommandHandler(GovernanceAccess access, GovernanceAuditPlans rules, IRepository<GovAudit> audits, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovAuditPlanCommand, GovAuditPlanDto>
{
    /// <inheritdoc/>
    public Task<GovAuditPlanDto> Handle(TransitionGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditPlanDto> HandleCoreAsync(TransitionGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = (plan.Status, request.Input.Status!);
        GovernanceStatusMachine.EnsureAllowed(GovAuditPlanStatuses.Transitions, from, to);
        var linked = await audits.ListAsync(a => a.AuditPlanId == plan.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(to, GovAuditPlanStatuses.Approved, StringComparison.Ordinal))
        {
            if (linked.All(a => string.Equals(a.Status, GovAuditStatuses.Cancelled, StringComparison.Ordinal)))
            {
                throw GovernanceErrors.PlanNeedsAudit();
            }

            (plan.ApprovedAt, plan.ApprovedBy) = (clock.UtcNow, access.UserId);
        }
        else
        {
            List<string> unfinished = [.. linked.Where(a => a.Status is not (GovAuditStatuses.Closed or GovAuditStatuses.Cancelled)).Select(a => a.Code).Order(StringComparer.Ordinal)];
            if (unfinished.Count > 0)
            {
                throw GovernanceErrors.PlanAuditsUnfinished(unfinished);
            }

            plan.ClosedAt = clock.UtcNow;
        }

        plan.Status = to;
        await ledger.RecordAsync(
            "GOV_AUDIT_PLAN_TRANSITIONED",
            nameof(GovAuditPlan),
            plan.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(plan, withAudits: false, cancellationToken).ConfigureAwait(false);
    }
}
