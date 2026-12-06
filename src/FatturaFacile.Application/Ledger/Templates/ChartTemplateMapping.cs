// <copyright file="ChartTemplateMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// A default cross-standard mapping of a chart template.
/// </summary>
/// <param name="SourceCode">The code of the source account (an account of the template).</param>
/// <param name="TargetCode">The code of the target account.</param>
/// <param name="TargetName">The name of the target account.</param>
/// <param name="TargetStandard">The target standard.</param>
/// <param name="MappingType">The kind of mapping.</param>
/// <param name="IsBidirectional">Whether the mapping can be navigated back.</param>
/// <param name="AllocationPercentage">The share of the source balance that goes to the target.</param>
/// <param name="Notes">The free notes.</param>
public sealed record ChartTemplateMapping(
    string SourceCode,
    string TargetCode,
    string? TargetName,
    string TargetStandard,
    string MappingType,
    bool IsBidirectional,
    decimal AllocationPercentage,
    string? Notes);
