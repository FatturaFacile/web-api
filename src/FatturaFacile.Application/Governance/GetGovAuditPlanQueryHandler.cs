// <copyright file="GetGovAuditPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovAuditPlanQuery"/>.</summary>
/// <param name="rules">The plan rules.</param>
public sealed class GetGovAuditPlanQueryHandler(GovernanceAuditPlans rules) : IRequestHandler<GetGovAuditPlanQuery, GovAuditPlanDto>
{
    /// <inheritdoc/>
    public Task<GovAuditPlanDto> Handle(GetGovAuditPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditPlanDto> HandleCoreAsync(GetGovAuditPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(plan, withAudits: true, cancellationToken).ConfigureAwait(false);
    }
}
