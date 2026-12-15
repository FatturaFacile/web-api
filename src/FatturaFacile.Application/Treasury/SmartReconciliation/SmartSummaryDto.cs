// <copyright file="SmartSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The counters of the workbench.</summary>
/// <param name="OpenLines">The open lines.</param>
/// <param name="ReconciledLines">The reconciled lines.</param>
/// <param name="LinesWithProposals">The lines with a pending proposal.</param>
/// <param name="HighConfidence">The lines with a pending proposal of confidence 95 or more.</param>
/// <param name="AppliedProposals">The applied proposals.</param>
public sealed record SmartSummaryDto(
    [property: JsonPropertyName("open_lines")] int OpenLines,
    [property: JsonPropertyName("reconciled_lines")] int ReconciledLines,
    [property: JsonPropertyName("lines_with_proposals")] int LinesWithProposals,
    [property: JsonPropertyName("high_confidence")] int HighConfidence,
    [property: JsonPropertyName("applied_proposals")] int AppliedProposals);
