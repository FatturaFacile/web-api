// <copyright file="UpdateGovAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovAuditCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The audit rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovAuditCommandHandler(GovernanceAccess access, GovernanceAudits rules, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovAuditCommand, GovAuditDto>
{
    /// <inheritdoc/>
    public Task<GovAuditDto> Handle(UpdateGovAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditDto> HandleCoreAsync(UpdateGovAuditCommand request, CancellationToken cancellationToken)
    {
        var audit = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(audit.Status, GovAuditStatuses.Closed, StringComparison.Ordinal) || string.Equals(audit.Status, GovAuditStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw GovernanceErrors.AuditLocked(audit.Status);
        }

        var input = request.Input;
        var planned = string.Equals(audit.Status, GovAuditStatuses.Planned, StringComparison.Ordinal);
        bool[] fieldwork = [input.AuditPlanIdSent, input.TitleSent, input.AuditTypeSent, input.ScopeSent, input.ObjectivesSent, input.LeadAuditorIdSent, input.PlannedStartSent, input.PlannedEndSent];
        if (!planned && Array.Exists(fieldwork, sent => sent))
        {
            throw GovernanceErrors.AuditOnlyTeamAndConclusion(audit.Status);
        }

        await rules.EnsurePeopleAsync(input.LeadAuditorId, input.TeamMemberIds, cancellationToken).ConfigureAwait(false);
        var (start, end) = (input.PlannedStart ?? audit.PlannedStart, input.PlannedEnd ?? audit.PlannedEnd);
        if (planned)
        {
            if (end < start)
            {
                throw GovernanceErrors.AuditDatesInverted();
            }

            if (input.AuditPlanIdSent || input.PlannedStartSent)
            {
                await rules.EnsurePlanAcceptsAsync(input.AuditPlanIdSent ? input.AuditPlanId : audit.AuditPlanId, start, cancellationToken).ConfigureAwait(false);
            }
        }

        (audit.PlannedStart, audit.PlannedEnd) = (start, end);
        audit.AuditPlanId = input.AuditPlanIdSent ? input.AuditPlanId : audit.AuditPlanId;
        audit.Title = input.Title ?? audit.Title;
        audit.AuditType = input.AuditType ?? audit.AuditType;
        audit.Scope = input.Scope ?? audit.Scope;
        audit.Objectives = input.ObjectivesSent ? input.Objectives : audit.Objectives;
        audit.Conclusion = input.ConclusionSent ? input.Conclusion : audit.Conclusion;
        audit.LeadAuditorId = input.LeadAuditorId ?? audit.LeadAuditorId;
        if (input.TeamMemberIdsSent || input.LeadAuditorIdSent)
        {
            var team = input.TeamMemberIdsSent ? input.TeamMemberIds ?? [] : [.. audit.TeamMemberIds];
            audit.TeamMemberIds = [.. team.Distinct().Where(id => id != audit.LeadAuditorId)];
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}
