// <copyright file="CreateGovAuditPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovAuditPlanCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The plan rules.</param>
/// <param name="plans">The plans.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovAuditPlanCommandHandler(GovernanceAccess access, GovernanceAuditPlans rules, IRepository<GovAuditPlan> plans, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovAuditPlanCommand, GovAuditPlanDto>
{
    /// <inheritdoc/>
    public Task<GovAuditPlanDto> Handle(CreateGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditPlanDto> HandleCoreAsync(CreateGovAuditPlanCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await rules.EnsureYearFreeAsync(input.Year!.Value, exceptId: null, cancellationToken).ConfigureAwait(false);
        var plan = new GovAuditPlan { Year = input.Year.Value, Title = input.Title!, Description = input.Description };
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_AUDIT_PLAN_CREATED",
            nameof(GovAuditPlan),
            plan.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = plan.Year },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(plan, withAudits: false, cancellationToken).ConfigureAwait(false);
    }
}
