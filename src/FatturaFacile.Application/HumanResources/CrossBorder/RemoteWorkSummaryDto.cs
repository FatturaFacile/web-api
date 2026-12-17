// <copyright file="RemoteWorkSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Remote work of the year against the cap.</summary>
public sealed record RemoteWorkSummaryDto
{
    /// <summary>Gets the days used.</summary>
    public decimal DaysUsedYtd { get; init; }

    /// <summary>Gets the yearly working days.</summary>
    public int AnnualBaseline { get; init; }

    /// <summary>Gets the cap.</summary>
    public decimal CapPercent { get; init; }

    /// <summary>Gets the share used.</summary>
    public decimal PercentageYtd { get; init; }

    /// <summary>Gets the alert level.</summary>
    public string AlertLevel { get; init; } = string.Empty;

    /// <summary>Gets the latest entries.</summary>
    public IReadOnlyList<RemoteWorkLogDto> Logs { get; init; } = [];
}
