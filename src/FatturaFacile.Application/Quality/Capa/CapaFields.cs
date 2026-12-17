// <copyright file="CapaFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>The writable fields of a corrective or preventive action.</summary>
public abstract record CapaFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the date of the effectiveness check.</summary>
    public Optional<DateOnly?> EffectivenessCheckDueDate { get; init; }

    /// <summary>Gets the root cause analysis the action answers.</summary>
    public Optional<Guid?> RootCauseAnalysisId { get; init; }

    /// <summary>Gets the verification criteria.</summary>
    public Optional<string?> VerificationCriteria { get; init; }

    /// <summary>Gets the days between completion and effectiveness check.</summary>
    public Optional<int?> VerificationDelayDays { get; init; }
}
