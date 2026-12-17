// <copyright file="ComplianceEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>The regulatory evaluation of a revision and its bill of materials.</summary>
public sealed record ComplianceEvaluationDto
{
    /// <summary>Gets the strategy.</summary>
    public string StrategyCode { get; init; } = string.Empty;

    /// <summary>Gets the regulations.</summary>
    public IReadOnlyList<string> Regulations { get; init; } = [];

    /// <summary>Gets a value indicating whether everything is met.</summary>
    public bool OverallCompliant { get; init; }

    /// <summary>Gets a value indicating whether RoHS is met.</summary>
    public bool RohsCompliant { get; init; }

    /// <summary>Gets a value indicating whether REACH is met.</summary>
    public bool ReachCompliant { get; init; }

    /// <summary>Gets a value indicating whether the conflict minerals rules are met.</summary>
    public bool ConflictMineralsCompliant { get; init; }

    /// <summary>Gets a value indicating whether the Swiss machinery rules are met.</summary>
    public bool OmacchMraChEuCompliant { get; init; }

    /// <summary>Gets the number of components looked at.</summary>
    public int BomComponentsChecked { get; init; }

    /// <summary>Gets the failing components.</summary>
    public IReadOnlyList<NonCompliantComponentDto> NonCompliantComponents { get; init; } = [];

    /// <summary>Gets the checklist.</summary>
    public IReadOnlyList<ChecklistEntryDto> Checklist { get; init; } = [];

    /// <summary>Gets the audit readiness by standard.</summary>
    public IReadOnlyDictionary<string, AuditReadinessDto> IsoAuditReadiness { get; init; } = new Dictionary<string, AuditReadinessDto>(StringComparer.Ordinal);

    /// <summary>Gets the time of the evaluation.</summary>
    public DateTime EvaluatedAt { get; init; }
}
