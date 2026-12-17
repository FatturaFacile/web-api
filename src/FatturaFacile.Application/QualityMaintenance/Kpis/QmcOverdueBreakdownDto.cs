// <copyright file="QmcOverdueBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The overdue CAPA and 8D items.</summary>
public sealed record QmcOverdueBreakdownDto
{
    /// <summary>Gets the overdue CAPA actions.</summary>
    public int CapaActions { get; init; }

    /// <summary>Gets the overdue 8D reports.</summary>
    [JsonPropertyName("eight_d_reports")]
    public int EightDReports { get; init; }

    /// <summary>Gets the overdue 8D actions.</summary>
    [JsonPropertyName("eight_d_actions")]
    public int EightDActions { get; init; }
}
