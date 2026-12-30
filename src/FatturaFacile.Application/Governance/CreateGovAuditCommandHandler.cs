// <copyright file="CreateGovAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovAuditCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The audit rules.</param>
/// <param name="audits">The audits.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="sequence">The progressive codes.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovAuditCommandHandler(GovernanceAccess access, GovernanceAudits rules, IRepository<GovAudit> audits, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovAuditCommand, GovAuditDto>
{
    /// <inheritdoc/>
    public Task<GovAuditDto> Handle(CreateGovAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditDto> HandleCoreAsync(CreateGovAuditCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await rules.EnsurePeopleAsync(input.LeadAuditorId, input.TeamMemberIds, cancellationToken).ConfigureAwait(false);
        await rules.EnsurePlanAcceptsAsync(input.AuditPlanId, input.PlannedStart!.Value, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.GovernanceAudit, clock.Today.Year, cancellationToken).ConfigureAwait(false);
        var audit = new GovAudit
        {
            AuditPlanId = input.AuditPlanId,
            Code = number.Number,
            Title = input.Title!,
            AuditType = input.AuditType!,
            Scope = input.Scope!,
            Objectives = input.Objectives,
            LeadAuditorId = input.LeadAuditorId!.Value,
            TeamMemberIds = [.. (input.TeamMemberIds ?? []).Distinct().Where(id => id != input.LeadAuditorId)],
            PlannedStart = input.PlannedStart.Value,
            PlannedEnd = input.PlannedEnd!.Value,
        };
        await audits.AddAsync(audit, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_AUDIT_PLANNED",
            nameof(GovAudit),
            audit.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["audit_plan_id"] = audit.AuditPlanId, ["planned_start"] = audit.PlannedStart },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}
