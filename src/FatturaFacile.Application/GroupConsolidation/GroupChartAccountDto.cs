// <copyright file="GroupChartAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An account of the group chart of accounts.</summary>
public sealed record GroupChartAccountDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the name.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets the nature.</summary>
    public string Nature { get; init; } = string.Empty;

    /// <summary>Gets the statement section.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>Gets the cash flow class of a balance sheet account.</summary>
    public string? CashFlowClass { get; init; }

    /// <summary>Gets the use the consolidation reserves the account for.</summary>
    public string? Reserved { get; init; }
}
