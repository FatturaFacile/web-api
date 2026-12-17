// <copyright file="InspectionLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>The enumerations of the quality inspection records.</summary>
public sealed record InspectionLookupsDto
{
    /// <summary>Gets the trigger stages.</summary>
    public required IReadOnlyList<string> TriggerStages { get; init; }

    /// <summary>Gets the sampling methods.</summary>
    public required IReadOnlyList<string> SamplingMethods { get; init; }

    /// <summary>Gets the check types.</summary>
    public required IReadOnlyList<string> CheckTypes { get; init; }

    /// <summary>Gets the AQL values.</summary>
    public required IReadOnlyList<decimal> AqlLevels { get; init; }

    /// <summary>Gets the inspection levels.</summary>
    public required IReadOnlyList<string> InspectionLevels { get; init; }

    /// <summary>Gets the inspection statuses.</summary>
    public required IReadOnlyList<string> InspectionStatuses { get; init; }

    /// <summary>Gets the inspection results.</summary>
    public required IReadOnlyList<string> InspectionResults { get; init; }

    /// <summary>Gets the report sources.</summary>
    public required IReadOnlyList<string> NcrSources { get; init; }

    /// <summary>Gets the report severities.</summary>
    public required IReadOnlyList<string> NcrSeverities { get; init; }

    /// <summary>Gets the report dispositions.</summary>
    public required IReadOnlyList<string> NcrDispositions { get; init; }

    /// <summary>Gets the report statuses.</summary>
    public required IReadOnlyList<string> NcrStatuses { get; init; }

    /// <summary>Gets the 8D statuses.</summary>
    public required IReadOnlyList<string> EightDStatuses { get; init; }

    /// <summary>Gets the 8D disciplines.</summary>
    public required IReadOnlyList<string> EightDDisciplines { get; init; }

    /// <summary>Gets the action kinds.</summary>
    public required IReadOnlyList<string> ActionKinds { get; init; }

    /// <summary>Gets the action statuses.</summary>
    public required IReadOnlyList<string> ActionStatuses { get; init; }

    /// <summary>Gets the Ishikawa categories.</summary>
    public required IReadOnlyList<string> FishboneCategories { get; init; }

    /// <summary>Gets the verification outcomes.</summary>
    public required IReadOnlyList<string> VerificationOutcomes { get; init; }

    /// <summary>Gets the certificate types.</summary>
    public required IReadOnlyList<string> CertificateTypes { get; init; }
}
