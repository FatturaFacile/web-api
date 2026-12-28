// <copyright file="UpdateGovAuditPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovAuditPlanCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The plan rules.</param>
/// <param name="audits">The audits.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovAuditPlanCommandHandler(GovernanceAccess access, GovernanceAuditPlans rules, IRepository<GovAudit> audits, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovAuditPlanCommand, GovAuditPlanDto>
{
    /// <inheritdoc/>
    public Task<GovAuditPlanDto> Handle(UpdateGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditPlanDto> HandleCoreAsync(UpdateGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(plan.Status, GovAuditPlanStatuses.Closed, StringComparison.Ordinal))
        {
            throw GovernanceErrors.PlanClosed();
        }

        var input = request.Input;
        if (input.Year is { } year && year != plan.Year)
        {
            if (await audits.AnyAsync(a => a.AuditPlanId == plan.Id, cancellationToken).ConfigureAwait(false))
            {
                throw GovernanceErrors.PlanYearLocked();
            }

            await rules.EnsureYearFreeAsync(year, plan.Id, cancellationToken).ConfigureAwait(false);
            plan.Year = year;
        }

        plan.Title = input.TitleSent ? input.Title! : plan.Title;
        plan.Description = input.DescriptionSent ? input.Description : plan.Description;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(plan, withAudits: false, cancellationToken).ConfigureAwait(false);
    }
}
