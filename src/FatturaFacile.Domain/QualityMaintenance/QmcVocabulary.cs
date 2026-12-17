// <copyright file="QmcVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The values used by the quality and maintenance module.</summary>
public static class QmcVocabulary
{
    /// <summary>A plan being written.</summary>
    public const string Draft = "draft";

    /// <summary>The plan revision used to start inspections.</summary>
    public const string Active = "active";

    /// <summary>A replaced plan revision.</summary>
    public const string Obsolete = "obsolete";

    /// <summary>An inspection without results.</summary>
    public const string Pending = "pending";

    /// <summary>An inspection with some results.</summary>
    public const string InProgress = "in_progress";

    /// <summary>An accepted inspection.</summary>
    public const string Passed = "passed";

    /// <summary>An inspection accepted with reservations.</summary>
    public const string ConditionallyApproved = "conditionally_approved";

    /// <summary>A rejected inspection.</summary>
    public const string Rejected = "rejected";

    /// <summary>A measured characteristic with limits.</summary>
    public const string Quantitative = "quantitative";

    /// <summary>A pass or fail characteristic.</summary>
    public const string Qualitative = "qualitative";

    /// <summary>A characteristic counting defects.</summary>
    public const string Attribute = "attribute";

    /// <summary>A satisfied characteristic, also the positive verdict.</summary>
    public const string Pass = "pass";

    /// <summary>A measure inside the limits but close to one.</summary>
    public const string Warning = "warning_near_limit";

    /// <summary>A failed characteristic, also the negative verdict.</summary>
    public const string Fail = "fail";

    /// <summary>The least serious severity.</summary>
    public const string Minor = "minor";

    /// <summary>The middle severity.</summary>
    public const string Major = "major";

    /// <summary>The most serious severity.</summary>
    public const string Critical = "critical";

    /// <summary>Gets the plan scopes, also the inspection types.</summary>
    public static IReadOnlyList<string> Scopes { get; } = ["incoming", "in_process", "final", "periodic"];

    /// <summary>Gets the sampling methods.</summary>
    public static IReadOnlyList<string> SamplingMethods { get; } = ["full", "fixed", "aql"];

    /// <summary>Gets the characteristic types.</summary>
    public static IReadOnlyList<string> CharacteristicTypes { get; } = [Quantitative, Qualitative, Attribute];

    /// <summary>Gets the severities, from the least serious.</summary>
    public static IReadOnlyList<string> Severities { get; } = [Minor, Major, Critical];

    /// <summary>Gets the statuses of an inspection that is still open.</summary>
    public static IReadOnlyList<string> OpenInspectionStatuses { get; } = [Pending, InProgress];

    /// <summary>Gets the statuses of a completed inspection.</summary>
    public static IReadOnlyList<string> FinalInspectionStatuses { get; } = [Passed, ConditionallyApproved, Rejected];

    /// <summary>Gets the kinds of record an inspection can refer to.</summary>
    public static IReadOnlyList<string> ReferenceTypes { get; } = ["supplier", "customer", "production_order", "purchase_receipt", "other"];

    /// <summary>Gets the verdicts of a qualitative characteristic.</summary>
    public static IReadOnlyList<string> Verdicts { get; } = [Pass, Fail];
}
