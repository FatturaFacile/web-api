// <copyright file="GovDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The governance dashboard.</summary>
/// <param name="AsOf">The day of the figures.</param>
/// <param name="Basis">"residual" or "inherent".</param>
/// <param name="Risks">The risks.</param>
/// <param name="Controls">The controls.</param>
/// <param name="Findings">The findings.</param>
/// <param name="Actions">The actions.</param>
/// <param name="Obligations">The obligations.</param>
/// <param name="Audits">The audits.</param>
public sealed record GovDashboardDto(
    DateOnly AsOf,
    string Basis,
    GovDashboardRisksDto Risks,
    GovDashboardControlsDto Controls,
    GovDashboardFindingsDto Findings,
    GovDashboardActionsDto Actions,
    GovDashboardObligationsDto Obligations,
    GovDashboardAuditsDto Audits);
