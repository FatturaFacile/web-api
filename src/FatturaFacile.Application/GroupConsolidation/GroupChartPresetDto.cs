// <copyright file="GroupChartPresetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The group chart of accounts of one standard.</summary>
public sealed record GroupChartPresetDto
{
    /// <summary>Gets the accounting standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the accounts.</summary>
    public IReadOnlyList<GroupChartAccountDto> Accounts { get; init; } = [];
}
