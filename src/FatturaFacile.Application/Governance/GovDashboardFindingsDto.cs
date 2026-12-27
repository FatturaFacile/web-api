// <copyright file="GovDashboardFindingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The finding figures.</summary>
/// <param name="OpenTotal">The findings that still need work.</param>
/// <param name="OpenBySeverity">Those by severity.</param>
/// <param name="RiskAccepted">The findings whose risk was accepted.</param>
public sealed record GovDashboardFindingsDto(
    int OpenTotal,
    IReadOnlyDictionary<string, int> OpenBySeverity,
    int RiskAccepted);
