// <copyright file="MrpRunSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>A run with its indicators.</summary>
public sealed record MrpRunSummaryDto
{
    /// <summary>Gets the run.</summary>
    public MrpRunDto Run { get; init; } = new();

    /// <summary>Gets the indicators.</summary>
    public MrpRunKpisDto Kpis { get; init; } = new();
}
