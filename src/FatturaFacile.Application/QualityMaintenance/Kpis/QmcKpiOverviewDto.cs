// <copyright file="QmcKpiOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Both indicator sets with the alerts.</summary>
public sealed record QmcKpiOverviewDto
{
    /// <summary>Gets the quality indicators.</summary>
    public QmsKpiDto Qms { get; init; } = new();

    /// <summary>Gets the maintenance indicators.</summary>
    public CmmsKpiDto Cmms { get; init; } = new();

    /// <summary>Gets the alerts.</summary>
    public IReadOnlyList<QmcAlertDto> Alerts { get; init; } = [];
}
